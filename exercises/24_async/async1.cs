#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. A Task<string> is not a string.
var text = await Fetch();

Check.Eq(text, "loaded", "the fetch finished");

static async Task<string> Fetch()
{
    await Task.Yield();
    return "loaded";
}
