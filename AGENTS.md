# Repository Guidelines

## Project Structure & Module Organization

Last Dawn is a Unity 6 (6000.3.26f1) 2D URP project. Gameplay C# lives in `Assets/Scripts/`, grouped by feature (`Player/`, `Hazards/`, `Combat/`, `UI/`, and others). Editor-only tools belong in `Assets/Editor/`. Scenes are in `Assets/Scenes/`; the main route uses `MainMenu.unity`, `Nivel1_Bunker.unity`, and `Nivel2_Ciudad.unity`. Prefabs, art, audio, animations, configuration assets, and input assets have their own directories under `Assets/`. Tests are split between `Assets/Tests/EditMode/` and `Assets/Tests/PlayMode/`. Package versions are pinned in `Packages/manifest.json`; project settings live in `ProjectSettings/`.

## Build, Test, and Development Commands

- Open the repository root in Unity Hub with Editor **6000.3.26f1** to run the game and inspect scenes.
- `dotnet build LastDawn.Runtime.csproj --ignore-failed-sources` checks runtime C# compilation. Unity generates this project file; regenerate it in the Editor if missing.
- `unity command test run --mode editor` runs Edit Mode tests through a connected Editor; use `--mode play` for Play Mode tests. Check `unity command test run --help` for the installed CLI's current flags.
- Build a player from Unity's Build Profiles after the Editor compiles cleanly. Do not treat a C# build as proof that scenes or gameplay work.

## Coding Style & Naming Conventions

Use four spaces in C# and follow the style of nearby files. Name types, methods, and public members in `PascalCase`; use `camelCase` for parameters and locals. Keep runtime code in `LastDawn.Runtime` and Editor code in its separate assembly. Preserve Unity `.meta` files and GUIDs when moving or replacing assets. Avoid regenerating hand-edited scenes with level builders.

## Testing Guidelines

Unity Test Framework and NUnit cover Edit Mode and Play Mode tests. Add focused tests for changed behavior; name test files `*Tests.cs` and test methods after the behavior under test. Run the relevant suite, check the Unity Console for errors, and manually verify visual or interaction changes in Play Mode. Report unrun checks explicitly.

## Commit & Pull Request Guidelines

History mixes concise imperative subjects (`Fix Bunker...`) with scoped subjects (`fix(level1): ...`). Use either pattern consistently within a change, and keep commits focused. Pull requests should describe the affected scene or system, tests performed, gameplay checks still needed, and screenshots or short clips for visible changes. Do not commit `Library/`, `Temp/`, `Builds/`, backups, or generated IDE files.

## graphify

This project has a knowledge graph at graphify-out/ with god nodes, community structure, and cross-file relationships.

When the user types `/graphify`, use the installed graphify skill or instructions before doing anything else.

Rules:
- When graphify-out/graph.json exists, use the graph before your first grep, search or source-file read for a codebase question, and put this rule in every subagent prompt that explores code. For a precise structural lookup, run a terse `file:line` command — `graphify def NAME`, `graphify callers NAME` / `graphify callees NAME` (add `--depth 3` for callers of callers), `graphify chain FROM TO`, `graphify importers FILE`, `graphify tests NAME`, or `graphify outline FILE`; `callers` already cross-checks with rg, so do not grep again to confirm. Use `graphify query "<question>"` for a broad question about how a feature spans files. Read raw files only for the lines these commands point to. Use `graphify path "<A>" "<B>"` for relationships and `graphify explain "<concept>"` for focused concepts. When the answer is under a Markdown heading, `graphify section "<heading>"` prints that section's text, so the .md need not be opened. These return a scoped subgraph, usually much smaller than GRAPH_REPORT.md or raw grep output.
- Dirty graphify-out/ files are expected after hooks or incremental updates; dirty graph files are not a reason to skip graphify. Only skip graphify if the task is about stale or incorrect graph output, or the user explicitly says not to use it.
- If graphify-out/wiki/index.md exists, use it for broad navigation instead of raw source browsing.
- Read graphify-out/GRAPH_REPORT.md only for broad architecture review or when query/path/explain do not surface enough context.
- After modifying code, run `graphify update .` to keep the graph current (AST-only, no API cost).
- A committed graphify-out/graph.json is rewritten whole on every build, so a large diff to it in a pull request is expected. Do not flag it as churn or suggest skipping the graph rebuild or its hooks.
