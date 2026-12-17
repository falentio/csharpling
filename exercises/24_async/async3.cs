#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. The exception is inside a task nobody waited on.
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
