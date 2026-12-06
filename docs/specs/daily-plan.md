# Daily Plan ("Today") Specification (R85.2)

Pure, deterministic client-side planner that builds a **Today** screen from local phone state without any server.

## 1. Time Budgets (5, 15, or 30 Minutes)

| Time Budget | Target Items | Breakdown |
|---|---|---|
| **5 minutes** | 2 items | (1) Up to **5 due theory reviews** (or **5 new signs** from `sign_order.json` if 0 due), plus (2) **10 flash-cards** from the weakest rule topic |
| **15 minutes** | 3–4 items | (1) Due theory reviews (up to 10), (2) **1 sign group** (or 8 new/due signs), (3) **1 driving lesson** (or **1 hazard clip** if driving is skipped/locked), (4) **5 flash-cards** |
| **30 minutes** | 5 items | (1) Due theory reviews (up to 15), (2) **1 sign quiz** (`signs_*.json`), (3) **1 driving lesson** + **1 hazard clip**, (4) **15-question mini-mock** (or 1 **virtual test route** once Stage 4+ is unlocked) |

## 2. Adaptation Rules (Weakest-First Priority)

1. **Due theory reviews first:** Read `PlayerPrefs["theory_review"]` (`QuestionReview.DueIds`). If any questions are due today, schedule them as Item 1.
2. **Fault-to-study next:** Look at the player's most recent driving faults (`LessonSession` / `ResultSheet`) and map each faulted `ruleId` through `content/countries/gb/fault_to_study.json`:
   - Pick the highest-priority unfinished `lessonId` or `scenarioId` for the driving slot.
   - Pick the matching `theorySetFiles[0]` or `flashcardIds` for the study slot.
3. **Sign introduction:** Read `content/countries/gb/sign_order.json` and pick the first `N` signs whose mastery state (`docs/specs/sign-mastery.md`) is `not_seen` or `learning`, prioritising any look-alike pair recently confused.
4. **Hazard awareness rotation:** Pick the lowest-best-score clip in `PlayerPrefs["hazard_best_<clipId>"]` (`content/hazard/hz_01..hz_24`), stepping up the difficulty ladder (`Easy` -> `Medium` -> `Hard`) once prior tiers score >= 4/5.

## 3. Data Inputs (All Local / Bundled)
- `content/countries/gb/fault_to_study.json` (R84.4)
- `content/countries/gb/sign_order.json` (R85.3)
- `content/countries/gb/strings/en/flashcards.json` (R76.3)
- `content/lessons/gb/progression.json`
- `content/hazard/hz_*.json`
- `PlayerPrefs`: `theory_review`, `flash_review`, `flash_known`, `hazard_best_*`, `lesson_progress`, `sign_mastery_*`, `daily_budget_min` (`5` | `15` | `30`).

## 4. Test Plan (Pure C# Logic in `Rules.Core`)
1. `ZeroStateFiveMinPlan`: New player with 0 faults and 0 due reviews gets top-priority signs from `sign_order.json` + Stage 0/1 flash-cards.
2. `DueReviewsTakePriority`: With 7 due theory questions, Item 1 is `TheoryReview(count=5)` for 5 min and `TheoryReview(count=7)` for 15 min.
3. `FaultDrivesLessonAndFlashcards`: After a `GB.RBT.GIVE_WAY_RIGHT` fault, `Today` picks the roundabout lesson & flashcards from `fault_to_study.json`.
4. `DeterministicSameDay`: Calling `DailyPlan.Build(state, date, budget)` twice on the same date returns the exact same ordered list.
