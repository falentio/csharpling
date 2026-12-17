#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. Every lambda reads the same variable when it runs.
var actions = new List<Func<int>>();

for (var index = 0; index < 3; index++)
{
    int i = index;
    actions.Add(() => i);
}

Check.Eq(string.Join(",", actions.Select(action => action())), "0,1,2", "each lambda saw its own moment");
