#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string status = "ok";

try
{
    await Fail();
}
catch (InvalidOperationException)
{
    status = "failed";
}

Check.Eq(status, "failed", "the failure was observed");

static async Task Fail()
{
    await Task.Yield();
    throw new InvalidOperationException("boom");
}
