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

In the loop: `n` next, `p` previous, `l` list, `h` hint, `s` solution, `r` reset, `q` quit.

`reset` restores the exercise as it shipped, from `exercises/pristine.json`. It never copies the
solution: the solution is what `csharpling solution` prints, and handing it over would mark the exercise
done without the learner writing anything.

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
