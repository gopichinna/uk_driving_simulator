# Achievements Feasibility Audit (R95.2)

Audit of all 30 achievements in `content/progress/achievements.json` against `core/Rules.Core` (`ProgressSummary.cs`, `CoachFade.cs`, `SignMastery.cs`, `FlashCards.cs`, `QuestionReview.cs`, `HazardScoring.cs`) and `unity/Assets/Scripts`.

## Summary
- **Ready now (`ready`):** 13 achievements (backed by `ProgressData` / `CoachFade`).
- **Needs persisted counter (`needs_data`):** 16 achievements.
- **Cut (`cut`):** 1 achievement (`ach_smtm_ready`).

| Achievement ID | Counter | Threshold | Status | Notes / Data Required |
|---|---|---:|---|---|
| `ach_ten_signs` | `signs_learned` | 10 | `ready` | `ProgressData.SignsKnown` |
| `ach_fifty_signs` | `signs_learned` | 50 | `ready` | `ProgressData.SignsKnown` |
| `ach_hundred_signs` | `signs_learned` | 100 | `ready` | `ProgressData.SignsKnown` |
| `ach_all_signs` | `signs_learned` | 307 | `ready` | `ProgressData.SignsKnown` |
| `ach_first_theory_pass` | `theory_tests_passed` | 1 | `ready` | `ProgressData.TheorySetsPassed` |
| `ach_five_theory_passes` | `theory_tests_passed` | 5 | `ready` | `ProgressData.TheorySetsPassed` |
| `ach_ten_theory_passes` | `theory_tests_passed` | 10 | `ready` | `ProgressData.TheorySetsPassed` |
| `ach_first_hazard` | `hazard_clips_completed` | 1 | `ready` | `ProgressData.HazardClipsTried` |
| `ach_ten_hazards` | `hazard_clips_completed` | 10 | `ready` | `ProgressData.HazardClipsTried` |
| `ach_first_drive` | `lessons_completed` | 1 | `ready` | `ProgressData.LessonsDone` |
| `ach_five_three_stars` | `lessons_three_stars` | 5 | `ready` | `ProgressData.ThreeStarLessons` |
| `ach_twenty_three_stars` | `lessons_three_stars` | 20 | `ready` | `ProgressData.ThreeStarLessons` |
| `ach_coach_light` | `coach_faded_light` | 1 | `ready` | `ProgressData.CoachLevel` (`Light`) |
| `ach_first_sign_group` | `sign_quizzes_passed` | 1 | `needs_data` | Record passed sign-group quiz count |
| `ach_five_sign_quizzes` | `sign_quizzes_passed` | 5 | `needs_data` | Record passed sign-group quiz count |
| `ach_fifteen_sign_quizzes` | `sign_quizzes_passed` | 15 | `needs_data` | Record passed sign-group quiz count |
| `ach_thirty_sign_quizzes` | `sign_quizzes_passed` | 30 | `needs_data` | Record passed sign-group quiz count |
| `ach_lookalike_pro` | `lookalikes_cleared` | 20 | `needs_data` | Record look-alike quiz questions cleared |
| `ach_roadside_spotter` | `signs_seen_driving` | 50 | `needs_data` | Persist `SignSpotter` spotted-sign total |
| `ach_flash_starter` | `flashcards_known` | 25 | `needs_data` | Persist `FlashCards` known count |
| `ach_flash_master` | `flashcards_known` | 100 | `needs_data` | Persist `FlashCards` known count |
| `ach_review_cleared` | `theory_questions_reviewed` | 25 | `needs_data` | Persist cumulative `QuestionReview` completions |
| `ach_hazard_pass` | `best_hazard_score` | 44 | `needs_data` | Record best 14-clip mock test score (/75); `BestHazardPoints` is single-clip (/5) |
| `ach_hazard_sharp` | `best_hazard_score` | 60 | `needs_data` | Record best 14-clip mock test score (/75) |
| `ach_clean_estop` | `emergency_stops_clean` | 3 | `needs_data` | Increment persisted counter on clean `EmergencyStopRule` pass |
| `ach_first_mock_pass` | `clean_mock_tests` | 1 | `needs_data` | Increment persisted counter on Stage 8 mock test pass |
| `ach_three_mock_passes` | `clean_mock_tests` | 3 | `needs_data` | Increment persisted counter on Stage 8 mock test pass |
| `ach_three_day_streak` | `streak_days` | 3 | `needs_data` | Persist `last_active_date` + `streak_days` locally |
| `ach_seven_day_streak` | `streak_days` | 7 | `needs_data` | Persist `last_active_date` + `streak_days` locally |
| `ach_smtm_ready` | `smtm_correct` | 10 | `cut` | Cut: no observation/SMTM busywork in drives; re-scope to `VehicleSafetyQuestions` if desired |
