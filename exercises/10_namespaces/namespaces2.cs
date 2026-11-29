#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

// TODO: this does not compile. The two imported namespaces both define Tool.
using Workshop.Left;
using Workshop.Right;

var tool = new Tool();

Check.Eq(tool.Name(), "left", "the left tool wins");

namespace Workshop.Left
{
    public sealed class Tool
    {
        public string Name() => "left";
    }
}

namespace Workshop.Right
{
    public sealed class Tool
    {
        public string Name() => "right";
    }
}
