#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

string text = await Fetch();

Check.Eq(text, "loaded", "the fetch finished");

static async Task<string> Fetch()
{
    await Task.Yield();
    return "loaded";
}
