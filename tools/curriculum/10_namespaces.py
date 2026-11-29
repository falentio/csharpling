ROWS = [
    dict(
        name="namespaces1",
        hint="A type in a namespace is reached through that namespace, or through a using directive.",
        broken='''
// TODO: this does not compile. The type lives in a namespace nobody imported.
var stamp = new Clock();

Check.Eq(stamp.Now().Year, 2024, "the stamp is from 2024");

namespace Workshop
{
    public sealed class Clock
    {
        public DateTime Now() => new(2024, 1, 1);
    }
}
''',
        fixed='''
using Workshop;

var stamp = new Clock();

Check.Eq(stamp.Now().Year, 2024, "the stamp is from 2024");

namespace Workshop
{
    public sealed class Clock
    {
        public DateTime Now() => new(2024, 1, 1);
    }
}
''',
    ),
    dict(
        name="namespaces2",
        hint="Two types with the same name do not collide when a using alias says which one you mean.",
        broken='''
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
''',
        fixed='''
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
''',
    ),
]
