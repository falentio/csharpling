#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. Order decides which branch a score hits.
int score = 95;
string grade = "";

if (score >= 60)
{
    grade = "pass";
}
else if (score >= 90)
{
    grade = "distinction";
}

Check.Eq(grade, "distinction", "95 out of 100 is a distinction");
