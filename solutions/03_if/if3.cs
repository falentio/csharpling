#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int score = 95;
string grade = "";

if (score >= 90)
{
    grade = "distinction";
}
else if (score >= 60)
{
    grade = "pass";
}
else
{
    grade = "fail";
}

Check.Eq(grade, "distinction", "95 out of 100 is a distinction");
