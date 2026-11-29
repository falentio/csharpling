#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. Nothing sets the status when the parse throws.
string status = "unknown";

try
{
    int.Parse("bad");
    status = "parsed";
}
catch (FormatException)
{
}

Check.Eq(status, "failed", "a bad number is recorded as failed");
