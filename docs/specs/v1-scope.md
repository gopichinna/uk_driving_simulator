# v1 Public Launch Scope Recommendation (R77.3)

Based on `docs/specs/product-focus-plan.md` and current repo assets (37 implemented C# rules, 53 lessons, frozen maps, 307 signs + 614 sign questions, 1,264 theory questions, 14 hazard awareness clips, virtual test scripts, guided coach, and store metadata).

## 1. Scope Table

| Feature | Bucket | Status Today | Gap / Risk | Effort |
|---|---|---|---|---|
| **307 Signs & Markings Library + 30 Groups** | **Must have** | Data, 256px PNGs, `signs.json`, `sign_groups.json`, 614 questions done | Unity `Signs` screen QA on phone | Low |
| **Theory Mock Tests (10×50) + Quick 10 + Spaced Repetition** | **Must have** | All 1,264 questions balanced & tagged; spaced repetition wired | None | Done |
| **Hazard Awareness (14 Original 3D Clips)** | **Must have** | 14 clips + `HazardClip.cs` + `HazardScoring.cs` (44/75) | Phone play-test of all 14 clips | Low |
| **Guided Coach + Virtual Driving Test + Emergency Stop** | **Must have** | Scripts, voice WAVs, `GuidedCoach.cs`, `ResultSheet.cs`, `EmergencyStopRule.cs` | Wire `prompts.json` & `examiner.json` audio + `UNVERIFIED` ADI thresholds | Medium |
| **Core Driving Rules (37 rules) & 53 Lessons (excl. Bham/Leeds)** | **Must have** | 37 rules green; Lessons 49–51 moved to Coventry | Phone check on `B1`/`B2` & `ASSUMPTION` grace windows (ADI review) | Medium |
| **4-Card Drive Tutorial + Try-the-Controls (Lesson 0)** | **Must have** | Strings, voice, lesson 0 ready | Update `LessonTests.cs` FreeTier count if pending | Done |
| **Privacy Policy, Terms, Credits, ODbL, Play Store Listing** | **Must have** | All docs & `credits.json` ready | `OWNER:` host privacy/support URLs, Play Console signing | Low |
| **Flash-Cards Screen (111 cards)** | **Should have** | `flashcards.json` + `en-XA` ready | Claude UI screen wiring | Low |
| **Extra World Warning Signs (10 kinds)** | **Should have** | `warning_signs.json` populated in 9 packs | Unity prefab mapping beyond `school` | Low |
| **Manoeuvres (Reverse, Parallel & Bay Park)** | **Can wait (v1.1)** | Spec in `docs/specs/manoeuvres-v1-1.md` | Needs reverse gear, camera, bay data, new rules | Very High |
| **iOS App Store Launch** | **Can wait (v1.1)** | Readiness & listing specs done (`ios-readiness.md`, `listing-ios.md`) | Needs Mac/Xcode build, Apple Developer account, safe areas | Medium |
| **Welsh (`cy`) & Leeds/Birmingham Maps** | **Can wait (v1.1)** | Plan & packs exist (`welsh-plan.md`), excluded from v1 build | Download size & QA cost | Medium |

## 2. Open `ASSUMPTION` / `UNVERIFIED` Risks Before Launch
- **ADI sign-off:** Run `docs/adi-review/review-sheet.md` with a UK ADI to clear `ASSUMPTION` grace timings and `UNVERIFIED` `EmergencyStopRule` thresholds.
- **Owner-only release items:** Privacy/support URLs, Google Play signing key, age-18+ store declaration, and final device test on `docs/OWNER_TEST_LIST.md`.
