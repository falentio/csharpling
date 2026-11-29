#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;

using Tool = Workshop.Left.Tool;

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
