# Lesson stars and unlocking

Plain-English rules for how a drive passes, how a lesson earns 0 to 3 stars, and what unlocks the next lesson. Code: `core/Rules.Core/Lessons.cs` (Stars, ScenarioResult, LessonProgress) and `core/Rules.Core/LessonRules.cs`.

## 1. A drive (scenario) passes when

All three are true (`ScenarioResult.Passed`, Lessons.cs:184):
1. The drive was **completed** (it reached its finish, or its timer ran out after the car really moved at least 20 m; quitting early or sitting still is not completed).
2. It has **no dangerous faults**.
3. It has no more serious faults than the lesson allows (`maxSerious`, usually 0) and no more minor faults than `maxMinor` (usually 2; lesson 0 allows 3).

The result screen shows "Well driven" when the drive passed and "Not quite yet" when not (DriveGame.Lessons.cs:626-628).

## 2. Stars for a lesson (`Stars.For`, Lessons.cs:194)

Stars are worked out once, at the very end of the lesson (after every drive AND the quiz), by `LessonSession.Finish` (LessonSession.cs:269). Only the best result is kept (`LessonProgress.Record`, Lessons.cs:260).

| Stars | Meaning |
|---|---|
| 0 | Not every drive was completed (or the lesson was left before the end). |
| 1 | Every drive completed, but at least one did not pass. |
| 2 | Every drive passed. |
| 3 | Every drive passed with zero faults of any kind, AND every quiz answer right. |

Rule of the screens: a failed drive now offers only "Try again", never "Next" (section 5). So in normal play a lesson ends at 2 or 3 stars; 1 star is only a safety net (old saves).

## 3. What unlocks things

- Lessons inside a stage are all open from the start. Stage 0 is always open.
- A later stage opens when the stage it names has enough stars **added up across its lessons** (`progression.json` "unlockAfter", e.g. stage 1 needs 3 stars from stage 0). Lessons the build cannot play yet are skipped (`Unlocked`, Lessons.cs:276).
- Without progression data the fallback is: every lesson of the previous stage has at least 1 star (Lessons.cs:294).
- Free tier is a separate check (`Ent.CanPlayLesson(l.FreeTier)`), untouched.
- NEW, optional: `LessonRules.UnlockedInOrder` also demands that the lesson before it in the same stage has at least 1 star. Not wired into the UI yet; the owner decides.

## 4. Lesson 0 ("Try the controls")

Two drives on suburb_practice. Both end by timer (`finish_after_s`: 35 s and 45 s), allow 3 minor faults, 0 serious, and judge only speeding. Zero faults is achievable: drive gently under the limit.

| Stars | What the player must do |
|---|---|
| 1 | Finish both drives, but go over the limit enough to fail one (4+ minor, or any serious). Now blocked from continuing, so they retry instead. |
| 2 | Pass both drives (3 or fewer minor faults each), and any quiz result. |
| 3 | Both drives with zero faults, and all quiz answers right. |

## 5. Why "Well driven" could still show 1 star (root cause)

1. "Well driven" is per drive. Stars appear only after the second drive and the quiz. Leaving with the top-bar back button (DriveGame.Lessons.cs:628) calls `LessonSession.End()` and records nothing, so the menu still shows the old star count.
2. Before the fix, "Next" was offered even after "Not quite yet", and a failed drive made the lesson 1 star. Combined with (1), 1 star could look like the result of a drive that "felt fine".
3. Bug found: `finish_after_s` ended the drive as completed even if the car never moved (ScenarioDirector.cs, finish_after_s case; only the timer safety net checked movement). Just steering with no speed gave 0 faults and "Well driven". Fixed: it now needs 20 m of real driving.

## 6. New rules

- Pass/fail screen: `LessonRules.CanContinue(result, scenarioRef)`. Show Next only when true; always show Try again.
- Stars unchanged (ladder above). Hint text: `LessonRules.NextStarHint`.
- Next-lesson rule: stage totals from progression.json (as today); optional per-lesson order rule `UnlockedInOrder`.
