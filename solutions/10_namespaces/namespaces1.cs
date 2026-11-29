#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

using Workshop;

var stamp = new Clock();

Check.Eq(stamp.Now().Year, 2024, "the stamp is from 2024");

namespace Workshop
{
    public sealed class Clock
    {
        public DateTime Now() => new(2024, 1, 1);
    }
}
