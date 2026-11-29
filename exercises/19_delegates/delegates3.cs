#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. Every lambda reads the same variable when it runs.
var actions = new List<Func<int>>();
var counter = 0;

for (var index = 0; index < 3; index++)
{
    actions.Add(() => counter);
    counter++;
}

Check.Eq(string.Join(",", actions.Select(action => action())), "0,1,2", "each lambda saw its own moment");
