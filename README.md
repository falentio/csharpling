<img src="assets/icon.svg" width="64" height="64" alt="">

# csharpling

A C# port of [rustlings](https://github.com/rust-lang/rustlings). Each exercise is a small top-level
program that is broken in one of two ways: it does not compile, or it compiles and a check inside it
fails. You open the file, read the `// TODO:`, fix it, and save. The check reruns on every save.

## Running it

    dotnet build csharpling.slnx
    ./src/Csharpling/bin/Debug/net10.0/csharpling

Or run one exercise without the tool at all:

    dotnet run exercises/00_intro/intro1.cs

On the shipped file that prints a compiler error, which is the exercise. Fix the file and it prints
`Hello, C#!`. This path needs no tool, no catalog, and no build of `csharpling`.

## Commands

    csharpling                  interactive loop over the remaining exercises
    csharpling run [name]       check one exercise once; nonzero exit on failure
    csharpling list             every exercise with its done state
    csharpling hint [name]      print the hint from the catalog
    csharpling solution [name]  print the solution file's path and body
    csharpling reset [name]     put the exercise back to its broken form and clear its done flag
    csharpling check-all        the gate: every broken form must fail, every solution must pass
    csharpling doctor           the resolved layout: dotnet root, ref pack, roslyn, harness, worker

In the loop: `n` next, `p` previous, `l` map, `h` hint, `s` solution, `r` reset, `:` jump to an
exercise by name, `q` quit.

## The loop

The loop draws one block and redraws it in place. It never appends, so your scrollback keeps only what
your own shell put there.

    csharpling [################]  exercises/03_if/if3.cs                     fail compile 178 ms
     CS0029  7:9  Cannot implicitly convert type 'int' to 'bool'
       7 | if (temperature = 30)
         |     ^
     fix the line, save, and this block re-checks.
     n next  p prev  l map  h hint  s solution  r reset  : jump  q quit

Saving the exercise file re-checks it. You do not press anything: the block watches the file and
repaints when the verdict changes. That is the whole feature, and it is why the block is inline
instead of a full-screen dashboard. Your editor, your build output, and the last thing you ran stay
where they were.

`n` only moves when the current exercise passes, so the map never shows progress you did not earn.
`l` opens the full 86-row map on the alternate screen, where `j` and `k` move, enter switches, and
`esc` hands your screen back with the scrollback intact.

A redirected stdout, `TERM=dumb`, or `NO_COLOR` takes a plain path instead: one text frame per event,
no escape bytes at all, so a script that drives the loop with `printf 'n\nq\n' | csharpling` reads
what a person would.

`q` restores the terminal: cursor visible, colours reset, main screen back, and canonical, echo, and
signals on. The same restore runs on SIGTERM, SIGINT, and SIGHUP, which is not free: a signal that
arrives while the loop is blocked on a keypress kills the process inside the runtime's own tty
handling, and the pty stays at `-icanon -echo` unless the tool snapshots termios first and puts it
back. The tests and the probes here measured that, so the snapshot is not defensive coding.

What a repaint costs, measured on this machine with 20000 frames:

    csharpling __bench-tui 20000
      compose only       p50     2.28 us   p90     3.31 us        0 bytes/frame
      idle repaint       p50    12.26 us   p90    16.23 us        0 bytes/frame
      one note changes   p50    11.77 us   p90    15.81 us       29 bytes/frame
      new verdict        p50    11.92 us   p90    17.32 us        0 bytes/frame
      full redraw        p50     5.92 us   p90     6.34 us      388 bytes/frame

An idle tick writes nothing at all, and the most expensive frame is 0.003% of the 178 ms a check
costs. The block is 6 to 12 rows depending on the verdict, so a row diff beats a cell grid by enough
that the grid was not worth writing.

`reset` restores the exercise as it shipped, from `exercises/pristine.json`. It never copies the
solution: the solution is what `csharpling solution` prints, and handing it over would mark the
exercise done without the learner writing anything.

## How a check works

Warm in-process Roslyn compiles the exercise against the ref pack that matches the running runtime and
the harness dll that sits beside the tool. With the process already up, one check costs about
**13 ms p50** (compile) and about **178 ms p50** in the loop, where the compiled exercise runs in a
fresh child. A cold `csharpling run` from a shell is about **0.7 s**, most of it loading Roslyn.
Measure any of these yourself:

    ./src/Csharpling/bin/Debug/net10.0/csharpling __bench intro1 60
 A compiled exercise then runs in a re-executed child
process over a length-prefixed pipe, so `Environment.Exit`, a stack overflow, and an infinite loop each
become a reported runtime failure instead of taking the tool down.

```
csharpling run NAME
├── Repo.Locate        walks up to the directory holding exercises/catalog.json
├── Catalog.Load       parses the manifest once, into Exercise records
├── Checker.Check
│   ├── ExerciseSource.Load        blanks #:project to a same-length comment
│   ├── Compiler.Compile           warm Roslyn, ref pack + harness, warnings as errors
│   └── Executor.Execute           child process, image on stdin, 10s deadline
└── Render             pass, CompileError with a repo-relative path, or RuntimeFailure
```

## Containment

Three fixtures under `exercises/90_pathological/` stay out of the catalog: a program that calls
`Environment.Exit`, one that recurses until the stack overflows, and one that loops forever. Verify
them, and that reset restores the broken form, with one command:

    dotnet build csharpling.slnx && dotnet tests/Csharpling.Tests/bin/Debug/net10.0/csharpling-tests.dll

## The curriculum

86 exercises across 25 topics, from `00_intro` to `24_async`, plus three quizzes. Both shapes appear
throughout: 39 exercises fail to compile, 47 compile and fail an assertion.

## Contributing an exercise

The curriculum is generated. Edit a row in `tools/curriculum/<topic>.py`, then:

    python3 tools/gen_curriculum.py
    ./src/Csharpling/bin/Debug/net10.0/csharpling check-all

The generator refuses a row whose broken and fixed bodies are the same, and `check-all` refuses an
exercise file identical to its solution, or a solution file no catalog row owns. All three guards
exist because an exercise with nothing to fix teaches nothing, and a stray solution is a row that
was renamed without its fix.
