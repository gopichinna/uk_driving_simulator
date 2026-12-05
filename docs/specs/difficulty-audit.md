# Difficulty & Fault Limit Audit — L to Local ("Keep Left")

Audit of all **48 lessons** (`122` lesson-scenario entries) in `content/lessons/gb/` and `content/scenarios/gb/`.

---

## 1. Summary of Findings

- **`maxSerious`:** All `122` scenario entries set `maxSerious: 0`, matching UK practical driving test rules (one serious or dangerous fault fails).
- **`maxMinor` by stage:**
  - **Stage 0:** `2` driving faults across all 6 scenarios (good for beginners).
  - **Stages 1–6:** `1` or `2` driving faults across short 30–120 s drills.
  - **Stage 7 (Conditions):** `2` driving faults across all 6 scenarios.
  - **Stage 8 (Mock driving tests):** `15` driving faults across all 10 scenarios, matching the DVSA practical test limit (`test_marking.yaml`).
- **Stage 8 `difficulty` mismatch (Fixed in R69.1):**
  - `19-mock-driving-test.json`, `20-roads-near-test-centre.json`, `30-mock-test-suburb-rural.json`, and `31-mock-test-coventry.json` were rated `difficulty: 1` (`Easy`), while `48-mock-test-b.json` was rated `difficulty: 3` (`Hard`).
  - **Fix applied:** Updated all four Stage 8 mock test lessons to `difficulty: 3` (`Hard`).
  - Note: `pipeline/tests/test_difficulty.py` requires `scenarios[0].difficulty == 1` within every lesson's internal scenario ladder, so the first scenario inside each lesson remains `1` while the lesson badge shows `Hard` (`3`).

---

## 2. Scenarios Reviewed for Tight Fault Limits

| Lesson / Scenario | Duration | Current `maxMinor` | Notes | Proposed Value |
|---|---|---|---|---|
| `19`–`20`, `30`–`31` (Stage 8 Mock Tests) | 480–2100 s | `15` | Lesson `difficulty` was `1` (Easy) | **Fixed:** `difficulty: 3` (Hard); keep `maxMinor: 15` |
| `32-coventry-ring-road.json` (6 scenarios) | 90–120 s | `2` | Multi-lane ring road with weaving & exits | Keep `2` (or `3` if beta testers report frequent 3-minor fails) |
| `42-lights-and-crossings.json` (`s3_42_*`) | 75–90 s | `1`–`2` | Multiple signalled crossings in sequence | Keep `2`; monitor in beta (`docs/beta/tester-guide.md`) |
| `48-mock-test-b.json` (`s8_48_*`) | 120 s | `15` | Uses `lap.json` routes (`core/Rules.Core.Tests` clean-drive baseline) | Keep `15` (`difficulty: 3`) |
