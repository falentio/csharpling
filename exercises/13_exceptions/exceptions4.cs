#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. Nothing here throws, so one of the appended words never happens.
string log = "";

try
{
    log += "try ";
}
catch (InvalidOperationException)
{
    log += "catch ";
}
finally
{
    log += "finally ";
}

Check.Eq(log, "try catch finally ", "without a throw the catch never runs");
