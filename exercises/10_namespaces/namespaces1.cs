#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. The type lives in a namespace nobody imported.
var stamp = new Workshop.Clock();

Check.Eq(stamp.Now().Year, 2024, "the stamp is from 2024");

namespace Workshop
{
    public sealed class Clock
    {
        public DateTime Now() => new(2024, 1, 1);
    }
}
