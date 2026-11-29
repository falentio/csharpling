#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string status = "unknown";

try
{
    int.Parse("bad");
    status = "parsed";
}
catch (FormatException)
{
    status = "failed";
}

Check.Eq(status, "failed", "a bad number is recorded as failed");
