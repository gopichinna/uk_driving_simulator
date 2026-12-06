# Automatic checks before an APK

Run **one command** before building:

```
tools/prebuild-check.sh          # everything (about 15 to 25 minutes; opens a Unity window for the screen test)
tools/prebuild-check.sh --quick  # engine and content checks only (about 5 to 7 minutes, no Unity)
```

It stops at the first failing step, says which, and prints where the logs are. "ALL CHECKS PASSED" means it is safe to build.

## What it checks

| Step | What it catches |
|---|---|
| **Engine tests** (`core/`, about 540 tests) | Rule logic, scoring, planners, content loaders, and checks of the real content files (clips, routes, signs, plans, achievements) |
| **Pipeline tests** (`pipeline/`, about 330 tests) and **ruff** | Broken or inconsistent content from Hydrogen |
| **Content sanity** | Counts that must not drop: 307 signs, 307 rules, 30 achievements, 14+ hazard clips, 18 routes, 20 theory sets; every sign group lists real signs |
| **Unity compiles** | Any C# error in the game scripts or the editor tools |
| **Scenes build** | The map scenes can be generated from the content |
| **Screen smoke tests** | Opens every map, every screen and a hazard clip in a running game for a few frames and **fails on any error, exception or null reference in the console**. This is the check that catches "a screen that throws when it is drawn" (like the sign card text that was never created). It also checks the UI really was drawn, so it cannot pass by doing nothing |
| **APK size** | The last APK is not suspiciously large (over 250 MB) |

## The screen smoke test

- Code: `unity/Assets/Tests/PlayMode/ScreenSmokeTests.cs`.
- It needs a **real Unity window** (Unity does not draw its on-screen UI in batch mode). The script opens Unity, waits for the result and closes it. Do not click in the window while it runs.
- It opens screens through the game's own methods by name (reflection). **If you rename a screen method the test fails and tells you which name to update**; add new screens to the list in `EveryScreenDrawsWithoutErrors`.
- **Proof it works:** with the old sign-card bug put back (the missing text style), the smoke test fails with "Copied style is null"; with the fix it passes, even when the shared text styles are reset on every frame while driving.
- It does not tap buttons or drive for long, so it does not replace testing on the phone. It checks that nothing throws, not that things look right.

## Run one part yourself

```
cd core && dotnet test LToLocal.Core.slnx                 # engine tests
cd pipeline && uv run pytest -q && uv run ruff check .    # content tests
```
Smoke test only (Unity must not be open on the project): run the script, or in Unity open Window > General > Test Runner > PlayMode > Run All.
