#!/usr/bin/env python3
"""Build exercises/, solutions/, and exercises/catalog.json from tools/curriculum/*.py.

Each module exports ROWS, one entry per exercise, holding the hint and both bodies. Rerun this after
editing a row; the diff shows the lesson that changed.
"""

from __future__ import annotations

import importlib.util
import json
import pathlib
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
CURRICULUM = pathlib.Path(__file__).resolve().parent / "curriculum"
DIRECTED = ROOT / "Directory.Build.props"

HEADER = "#:project ../../harness/Csharpling.Harness.csproj\n"
USING = "using Csharpling;\n"

WELCOME = """Welcome to csharpling.

Each exercise is a small C# program broken in one of two ways: it does not compile, or it compiles and
a check inside it fails. Open the file, read the TODO, fix it, save.

The check runs again on every save. When it passes, press n for the next exercise. Press h for a hint,
l to see where you are, r to reset the current exercise, and q to quit."""

FINAL = """That is the whole curriculum. You have written generics, LINQ, async, threads, and a disposable
resource the compiler holds you to.

Keep going with something real: a console tool, a small API, a game loop. The language will not run out
of things to teach you."""


def load_rows():
    modules = sorted(CURRICULUM.glob("*.py"))
    if not modules:
        sys.exit("no curriculum modules found")
    rows = []
    for path in modules:
        spec = importlib.util.spec_from_file_location(path.stem, path)
        module = importlib.util.module_from_spec(spec)
        assert spec.loader is not None
        spec.loader.exec_module(module)
        topic = path.stem
        for row in module.ROWS:
            rows.append({"dir": topic, **row})
    return rows


def render(row, key):
    body = row[key].strip("\n")
    usings = row.get("usings", [])
    extra = "".join(f"using {name};\n" for name in usings)
    return f"{HEADER}{USING}{extra}\n{body}\n"


def write(path: pathlib.Path, text: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(text)


def main() -> int:
    rows = load_rows()
    names = [row["name"] for row in rows]
    duplicates = {name for name in names if names.count(name) > 1}
    if duplicates:
        sys.exit(f"duplicate exercise names: {sorted(duplicates)}")

    identical = [
        f"{row['dir']}/{row['name']}"
        for row in rows
        if render(row, "broken") == render(row, "fixed")
    ]
    if identical:
        sys.exit(f"broken and fixed bodies are identical for: {', '.join(identical)}")

    for row in rows:
        write(ROOT / "exercises" / row["dir"] / f"{row['name']}.cs", render(row, "broken"))
        write(ROOT / "solutions" / row["dir"] / f"{row['name']}.cs", render(row, "fixed"))

    pristine = {
        "version": 1,
        "exercises": [
            {"name": row["name"], "dir": row["dir"], "source": render(row, "broken")}
            for row in rows
        ],
    }
    write(ROOT / "exercises" / "pristine.json", json.dumps(pristine, indent=2) + "\n")

    catalog = {
        "version": 1,
        "welcome": WELCOME,
        "final": FINAL,
        "exercises": [
            {"name": row["name"], "dir": row["dir"], "hint": row["hint"].strip()}
            for row in rows
        ],
    }
    write(ROOT / "exercises" / "catalog.json", json.dumps(catalog, indent=2) + "\n")

    by_topic = {}
    for row in rows:
        by_topic[row["dir"]] = by_topic.get(row["dir"], 0) + 1
    print(f"{len(rows)} exercises across {len(by_topic)} topics")
    for topic, count in by_topic.items():
        print(f"  {topic:22s} {count}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
