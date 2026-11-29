ROWS = [
    dict(
        name="async1",
        hint="An async method hands back a Task. Getting the value out of it is what awaits.",
        broken='''
// TODO: this does not compile. A Task<string> is not a string.
string text = Fetch();

Check.Eq(text, "loaded", "the fetch finished");

static async Task<string> Fetch()
{
    await Task.Yield();
    return "loaded";
}
''',
        fixed='''
string text = await Fetch();

Check.Eq(text, "loaded", "the fetch finished");

static async Task<string> Fetch()
{
    await Task.Yield();
    return "loaded";
}
''',
    ),
    dict(
        name="async2",
        hint="A fire-and-forget async call runs on its own schedule. Without an await the statement after it can run first.",
        broken='''
// TODO: this compiles and fails. Nothing waits for the write to finish.
var log = new List<string>();
Record(log);

Check.Eq(log.Count, 1, "the write already happened");

static async Task Record(List<string> log)
{
    await Task.Yield();
    log.Add("wrote");
}
''',
        fixed='''
var log = new List<string>();
await Record(log);

Check.Eq(log.Count, 1, "the write already happened");

static async Task Record(List<string> log)
{
    await Task.Yield();
    log.Add("wrote");
}
''',
    ),
    dict(
        name="async3",
        hint="Try-finally around an await still runs its finally, but an unawaited call never reaches the catch that was written for it.",
        broken='''
// TODO: this compiles and fails. The exception is inside a task nobody waited on.
string status = "ok";

try
{
    Fail();
}
catch (InvalidOperationException)
{
    status = "failed";
}

Check.Eq(status, "failed", "the failure was observed");

static async Task Fail()
{
    await Task.Yield();
    throw new InvalidOperationException("boom");
}
''',
        fixed='''
string status = "ok";

try
{
    await Fail();
}
catch (InvalidOperationException)
{
    status = "failed";
}

Check.Eq(status, "failed", "the failure was observed");

static async Task Fail()
{
    await Task.Yield();
    throw new InvalidOperationException("boom");
}
''',
    ),
    dict(
        name="async4",
        hint="Task.WhenAll takes the tasks and finishes when all of them do. Awaiting each in turn serializes them instead.",
        broken='''
// TODO: this compiles and fails. The tasks are started but never awaited, so nothing has finished.
var log = new List<string>();

var first = Record(log, "a");
var second = Record(log, "b");

Check.Eq(log.Count, 2, "both writes finished");

static async Task Record(List<string> log, string value)
{
    await Task.Yield();
    log.Add(value);
}
''',
        fixed='''
var log = new List<string>();

var first = Record(log, "a");
var second = Record(log, "b");
await Task.WhenAll(first, second);

Check.Eq(log.Count, 2, "both writes finished");

static async Task Record(List<string> log, string value)
{
    await Task.Yield();
    log.Add(value);
}
''',
    ),
]
