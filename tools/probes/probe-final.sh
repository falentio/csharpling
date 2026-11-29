#!/bin/bash
echo "load: $(cat /proc/loadavg)"
echo
echo "=== A's route: dotnet build + run, 6 checks back to back (unchanged project) ==="
cd /tmp/refroute
for i in $(seq 1 6); do
  /usr/bin/time -f "  A #$i %es" bash -c 'dotnet build -v q --nologo > /dev/null 2>&1 && dotnet bin/Debug/net10.0/ex.dll > /dev/null 2>&1' 2>&1 | grep '  A'
done
echo
echo "=== csc direct + run, 6 checks back to back ==="
SDK=/usr/lib/dotnet/sdk/10.0.115; CSC=$SDK/Roslyn/bincore/csc.dll
REF=$(ls -d /usr/lib/dotnet/packs/Microsoft.NETCore.App.Ref/*/ref/net10.0 | head -1)
R=(); for f in $REF/*.dll; do R+=("-r:$f"); done
cd /tmp/head
for i in $(seq 1 6); do
  /usr/bin/time -f "  C #$i %es" bash -c "dotnet $CSC -nologo -target:exe -out:m1/ex.dll $(printf -- '-r:%s ' $REF/*.dll) m1/ex.cs m1/Check.cs > /dev/null 2>&1 && dotnet m1/ex.dll > /dev/null 2>&1" 2>&1 | grep '  C #'
done
echo
echo "=== cost of an EMBEDDED harness pasted into the learner file (no separate compile unit) ==="
cat > /tmp/head/m1/baked.cs <<'EOF'
public static class Program {
    public static void Main() {
        int x = 5;
        Check.That(x == 5, "x is five");
        System.Console.WriteLine("ok");
    }
}
public static class Check {
    public static void That(bool ok, string what) {
        if (!ok) { System.Console.Error.WriteLine("assertion failed: " + what); System.Environment.Exit(1); }
    }
}
EOF
printf '{"runtimeOptions":{"tfm":"net10.0","framework":{"name":"Microsoft.NETCore.App","version":"10.0.0"}}}' > m1/baked.runtimeconfig.json
for i in $(seq 1 6); do
  /usr/bin/time -f "  B #$i %es" bash -c "dotnet $CSC -nologo -target:exe -out:m1/baked.dll $(printf -- '-r:%s ' $REF/*.dll) m1/baked.cs > /dev/null 2>&1 && dotnet m1/baked.dll > /dev/null 2>&1" 2>&1 | grep '  B #'
done
