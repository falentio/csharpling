ROWS = [
    dict(
        name="threads1",
        hint="Read, modify, write is three steps, and another thread can fit between them. The barrier below forces both threads into the gap, so the lost update happens every run.",
        broken='''
// TODO: this compiles and fails. Both threads read before either writes.
int counter = 0;
using var together = new Barrier(2);

var first = Task.Run(() => Bump());
var second = Task.Run(() => Bump());
Task.WaitAll(first, second);

Check.Eq(counter, 2, "both bumps landed");

void Bump()
{
    var current = counter;
    together.SignalAndWait();
    counter = current + 1;
}
''',
        fixed='''
int counter = 0;

var first = Task.Run(() => Bump());
var second = Task.Run(() => Bump());
Task.WaitAll(first, second);

Check.Eq(counter, 2, "both bumps landed");

void Bump() => Interlocked.Increment(ref counter);
''',
    ),
    dict(
        name="threads2",
        hint="A task's exception is held until something observes it. Reading Result on a failed task throws.",
        broken='''
// TODO: this compiles and throws. The task failed, and the result is read anyway.
var task = Task.Run(() => int.Parse("bad"));

Check.Eq(task.Result, 0, "a bad number reads as zero");
''',
        fixed='''
var task = Task.Run(() => int.Parse("bad"));

int value;
try
{
    value = task.Result;
}
catch (AggregateException exception) when (exception.InnerException is FormatException)
{
    value = 0;
}

Check.Eq(value, 0, "a bad number reads as zero");
''',
    ),
    dict(
        name="threads3",
        hint="Task.Run takes the work itself. A lambda that builds the work without calling it queues a value, not the work.",
        broken='''
// TODO: this compiles and does nothing. The task returns the action instead of running it.
var log = new List<string>();
var task = Task.Run(() => Record(log));
task.Wait();

Check.Eq(log.Count, 1, "the task recorded once");

static Action Record(List<string> log) => () => log.Add("ran");
''',
        fixed='''
var log = new List<string>();
var task = Task.Run(Record(log));
task.Wait();

Check.Eq(log.Count, 1, "the task recorded once");

static Action Record(List<string> log) => () => log.Add("ran");
''',
    ),
]
