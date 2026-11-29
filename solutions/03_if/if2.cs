#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

int age = 20;
string category = "neither";

if (age >= 18 || age < 13)
{
    category = "out of school or working";
}

Check.Eq(category, "out of school or working", "twenty is an adult or a child, never neither");
