#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. Think about what Reset actually receives.
var counter = new Counter { Value = 5 };
Reset(counter);

Check.Eq(counter.Value, 0, "reset put the counter back to zero");

void Reset(Counter target)
{
    target = new Counter();
}

sealed class Counter
{
    public int Value { get; set; }
}
