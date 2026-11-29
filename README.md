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

## The screen

The loop takes the terminal, draws a full screen, and gives it back on `q`:

    csharpling [################]  exercises/03_if/if3.cs                     fail compile 178 ms
     CS0029  7:9  Cannot implicitly convert type 'int' to 'bool'
       7 | if (temperature = 30)
         |     ^

     nearby
    > [x] exercises/03_if/if1.cs
      [x] exercises/03_if/if2.cs
      [ ] exercises/04_primitive_types/primitive_types1.cs

     fix the line, save, and this block re-checks.

     n next  p prev  l map  h hint  s solution  r reset  : jump  q quit

The header, the action line and the keybar are pinned: they sit at the same height on every exercise, so
you read them once. The middle holds the verdict's explanation and the exercises near you. `l` gives the
whole 86-row map the full screen, and esc comes back.

Saving the exercise file re-checks it. You do not press anything: the loop watches the file and repaints
when the verdict changes. That is the whole feature.

A resize repaints from scratch. Every row is addressed absolutely, so a shorter terminal just writes
fewer rows and the old frame cannot leave a tail behind.

`q` hands your screen back with its contents intact, and restores the terminal even when the loop is
killed by SIGTERM or SIGHUP while blocked on a key.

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
