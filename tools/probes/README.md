# Probes

These are the measurement scripts from the design arena, kept so a reviewer can read what was
actually run. They are **not** runnable from a fresh clone: each one `cd`s into a scratch directory
under `/tmp` from the design week and expects artifacts there.

The measurements the project rests on are reproducible without them:

    ./src/Csharpling/bin/Debug/net10.0/csharpling __bench intro1 60   # warm compile+run path
    ./src/Csharpling/bin/Debug/net10.0/csharpling check-all           # the gate, end to end

`probe-synth.sh` was here and has been deleted. It measured a fresh `Emit` per round rather than the
tool's warm path, its `List<long>`/double mismatch (CS1503) meant its summary line never printed, and
the `p50 4.2ms` figure once logged from it does not reproduce. `__bench` replaces it.
