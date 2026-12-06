# Beta Bug Triage Guide (Owner)

How to sort incoming beta feedback into four clear buckets and route each one to the right owner.

---

## 1. The Four Buckets

| Bucket | Examples | Who Fixes It | Where It Lives |
|---|---|---|---|
| **Rule bug** | Fault triggered when player followed the Highway Code, wrong severity (Minor vs Serious), missed fault, wrong threshold | **Claude** (`core/`) | `core/Rules.Core/`, `core/Simulation/` |
| **Map data bug** | Sign inside road/building, wrong speed limit on a link, broken roundabout lane connection, floating prop, missing crossing | **Hydrogen** (`pipeline/`, `content/`) | `content/cities/*/`, `pipeline/ltl_pipeline/` |
| **UI bug** | Button clipped on small screen, unreadable text, crash/freeze, touch steering/pedal issue, missing `PlayerPrefs` save | **Claude** (`unity/`) | `unity/Assets/Scripts/`, `unity/Assets/Editor/` |
| **Content bug** | Confusing wording, typo, wrong Highway Code rule link, quiz answer unclear, voice clip mismatch | **Hydrogen** (`content/`) | `content/countries/gb/`, `content/lessons/gb/`, `content/quizzes/` |

---

## 2. Triage Steps

1. **Read the pasted bug report (`docs/specs/bug-report-v2.md`):**
   - Check `Scene` + `Course` + `Pos (x, z)` to locate the exact road link or crossing.
   - Check `Controls` (`Assist`, `FreeLook`) to tell steering/camera issues from rule faults.
   - Check `FPS` (`worst frame > 33 ms`) and `RAM` for performance/memory spikes.
   - Check `Last 10 Errors` for exceptions (route straight to **Claude** if non-empty).
2. **Check if it is a known item:** Compare against `docs/specs/fixture-status.md`, `docs/specs/lesson-route-check.md`, and `docs/TESTING.md`.
3. **Assign severity:**
   - **P0 (Blocker):** App crash, stuck screen, cannot finish a free lesson, or purchase/unlock broken.
   - **P1 (Fairness / Clarity):** False serious fault on clean driving, unreadable UI, or wrong rule explanation.
   - **P2 (Polish):** Minor prop placement, voice phrasing tweak, or cosmetic overlap.
4. **Log it:** Add a short bullet under the matching branch's task file (`docs/tasks/hydrogen-roadmap.md` or Claude's task list) with the lesson ID, course, and expected vs actual behaviour.
