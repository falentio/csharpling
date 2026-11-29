#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

var actions = new List<Func<int>>();

for (var index = 0; index < 3; index++)
{
    var captured = index;
    actions.Add(() => captured);
}

Check.Eq(string.Join(",", actions.Select(action => action())), "0,1,2", "each lambda saw its own moment");
