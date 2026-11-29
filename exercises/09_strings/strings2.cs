#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this compiles and fails. The placeholder counting is off by one.
string name = "Ada";
int year = 1843;

string line = string.Format("In {1}, {2} wrote the first program.", year, name);

Check.Eq(line, "In 1843, Ada wrote the first program.", "the sentence");
