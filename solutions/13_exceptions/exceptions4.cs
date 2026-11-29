#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string log = "";

try
{
    log += "try ";
    throw new InvalidOperationException("boom");
}
catch (InvalidOperationException)
{
    log += "catch ";
}
finally
{
    log += "finally ";
}

Check.Eq(log, "try catch finally ", "the whole sequence ran");
