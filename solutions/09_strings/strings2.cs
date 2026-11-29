#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string name = "Ada";
int year = 1843;

string line = $"In {year}, {name} wrote the first program.";

Check.Eq(line, "In 1843, Ada wrote the first program.", "the sentence");
