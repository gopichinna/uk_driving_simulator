# Content Freeze Checklist (R89.1)

**Date:** 2026-12-06  
**Unverified rules in `rules.yaml`:** `0` / `146`  
**Assumptions in `rules.yaml`:** `0` / `146`

## 1. Content Areas & Verification Gate (Ordered by Risk)

| Risk | Content Area | Count / Scope | Required Checks & Tests | Last Result (2026-12-06) |
|---|---|---|---|---|
| High | Rules (`rules.yaml`, `docs/02-rules-catalogue.md`) | `146` GB rules, `38` judged in `Rules.Core` | `test_rules_yaml_valid`, `ltl_pipeline.thresholds_check`, `ltl_pipeline.release_check`, `dotnet test` | PASS (`0` unverified) |
| High | Highway Code (`hc_rules.json`) | `307` rules, `8` annexes | `test_hc_catalogue.py`, GOV.UK summary audit (`hc-summary-review.md`) | PASS (`0` numeric errors) |
| High | Theory (`content/theory/*.json`) | `1,031` English questions + `en-XA` | `ltl_pipeline.theory_lint`, `test_theory_audit.py`, `test_theory_lint_r86.py` | PASS (`0` issues) |
| Medium | Virtual Test (`content/virtual_test/`) | `18` routes, `15` SMTM diagrams, `24` DL25 categories | `test_virtual_routes_r82.py`, `VirtualRouteTests` (4/4), `test_virtual_test_and_coach.py` | PASS |
| Medium | Signs (`signs.yaml`, `sign_groups.json`, `sign_drives.json`) | `307` signs, `30` groups, `13` sign drives | `test_sign_groups.py`, `test_sign_questions.py`, `test_world_signs_r87.py` | PASS |
| Medium | Hazard Clips (`content/hazard/`) | `24` clips (`30`–`42` s) | `test_hazard_clips.py`, `test_hazard_clips_r86.py` | PASS |
| Low | Lessons, Quizzes & Scenarios (`content/lessons/gb/`, `content/scenarios/gb/`) | `61` lessons (incl. 8 stage tests), `258` scenarios | `test_lessons.py`, `test_quizzes.py`, `test_scenarios.py`, `test_difficulty.py`, `test_round88.py` | PASS |
| Low | Voice & SFX (`content/audio/`) | `390+` voice WAVs, `25+` SFX WAVs | `test_audio.py` | PASS |
| Low | Diagrams & Badges | `61` lesson diagrams & badges, `40` rule diagrams, `32` knowledge diagrams, `30` achievement icons, `9` car icons | `test_diagrams.py`, `test_art_assets.py`, `test_round90.py` | PASS |
| Low | Strings & Readability (`content/countries/gb/strings/`) | `en` + `en-XA` parity | `ltl_pipeline.readability`, `test_pseudolocale.py` | PASS (`0` errors) |

## 2. One-Page Instructor Review Before Launch (`docs/adi-review/`)

An Approved Driving Instructor (ADI) should sign off on the four files in `docs/adi-review/` before public launch:
1. **`docs/adi-review/review-sheet.md`** — Check every `Rules.Core` timing and clearance threshold (`2.0 s` following gap, `1.5 m` cyclist clearance up to `30 mph`, `10 mph` / `2.0 m` horse clearance, `15` driving faults / `0` serious or dangerous).
2. **`docs/adi-review/thresholds.md`** — Confirm minor vs serious/dangerous escalation boundaries match real DL25 examiner expectations.
3. **`docs/adi-review/scenarios-to-watch.md`** — Drive-check the priority junction, roundabout, zebra, and motorway scenarios in Unity.
4. **`docs/adi-review/questions.md`** — Review the open ADI judgement questions and sign off any borderline tolerances.

- **2026-12-06 (R95.5):** Content freeze refreshed after Rounds 93–95 (30 hazard clips, 8x8 stage tests, 40 puzzles, 40 loading tips, 14-day daily plans, refreshed store copy).
- **2026-12-06 (R96.5):** Store & beta paperwork refreshed (paywall review, privacy, Data Safety, tester guide, support/refunds).
- **2026-12-06 (R97.5):** Content freeze refreshed after Round 97 (rule coverage, 40 sign look-alikes, 151 flash-cards, 40 puzzle diagramNotes).
- **2026-12-08 (R99.5):** Content freeze refreshed after Round R99 (307/307 signs with real DfT/vector pictures and 0 QA issues, 40/40 hazard clips visible within 22–35 m at `windowStartS`, and scenario endings audited against `ScenarioDirector.cs`).
- **2026-12-08 (R100.6):** Content freeze refreshed after Round R100 (51/51 rule cards titled in `en`/`en-XA` + `RuleCardTitleTests`, top 20 uncovered rules taught via 10 knowledge cards + 10 flashcards + 20 theory questions reducing `not_covered` from 70 to 50, 668 sign quiz questions across 30 groups without name giveaways in `docs/specs/sign-quiz-depth.md`, placed-signs audit `0` issues in `docs/specs/placed-signs-audit.md`, and `docs/specs/hazard-test-blueprint.md`).
- **2026-12-08 (R101.5):** Content freeze refreshed after Round R101 (`m54-j2/warning_signs.json` + `speed_signs.json` added, 240 distinct signs placed across all 8 maps + 13 sign drives verified in `placed-signs-audit.md`, and 42 hazard clips including 16 adverse-light/weather clips passing `hazard_check.py`).
- **2026-12-08 (R102.4):** Content freeze refreshed after Round R102 (150-term `content/countries/gb/glossary.json` + `glossary.en-XA.json` + `glossary.v0.schema.json` + `test_glossary_r102.py`, refreshed `help.json` + `docs/CHANGELOG.md`, and `onboarding.experience.*` keys in `ui.json` + `en-XA`).
- **2026-12-14 (R103.6):** Content freeze refreshed after Round R103 (307/307 sign texts audited & fixed in `sign-text-audit.md`, 24 mock theory sets `set-01`..`set-24` incl. 30% picture sets 21–24, `docs/specs/colour-audit.md`, `docs/specs/lesson-text-audit.md`, and `docs/specs/launch-readiness.md`).
- **2026-12-14 (R104.7):** Content freeze refreshed after Round R104 (79 Section A & B sign picture defects redrawn via `r104_sign_fixes.py` leaving 0 duplicate PNG hashes + `test_sign_unique_images_r104.py`, 4 Swift contact sheets visually inspected in `docs/specs/sign-image-qa.md`, all `GB.*` codes removed from `content/revision/*.md`, and all 42 hazard clips regenerated at real-world speeds passing `hazard_check.py` 42/42 in `docs/specs/hazard-test-blueprint.md`).
- **2026-12-14 (R105.6):** Content freeze refreshed after Round R105 (PR #111 voice/lesson/quiz-bank fixes merged; `POLICE_STOP_FRONT` redrawn arm-up; 28 R105.2 signs visually inspected on `r105_28_signs_1..2.png` and documented in `docs/specs/sign-image-qa.md`; GOV.UK Rules 126/140/207/273 verified; `GB.RBT.GIVE_WAY` folded into `GB.RBT.GIVE_WAY_RIGHT`; Unity `speed_limits_and_zones.json` verified matching `content/theory/`).
- **2026-12-14 (R106.7):** Content freeze refreshed after Round R106 (`markings.v0.schema.json` + `markings.json` and `lanes.v0.schema.json` + `lanes.json` generated across Wolverhampton, Coventry, ring road, M54, and Queslett from OSM + roadpack; 28 `town` / Lesson 29 scenarios updated with explicit `finish_at` and `durationS >= 120`; `docs/specs/hazard-clips-qa.md` confirming 42/42 clips on app maps; 14 lesson titles/first goals shortened to `<= 28`/`<= 90` chars + `en-XA` + audio sync; `docs/specs/people-cyclists-assets.md` with 5 verified CC0 packs).
- **2026-12-14 (R107.8):** Content freeze refreshed after Round R107 (`docs/store/listing-en-GB.md` with claim citations, refreshed `docs/store/privacy.md` & `data-safety.md` with `owner to confirm` notes, `docs/store/beta-guide.md`, `docs/specs/voice-coverage.md` + 12 missing Lessons 1–20 rule voice lines & WAVs, `R107.4`/`R107.5` `core/` requests flagged to Claude, and `test_r107_lookalike_quizzes.py` fixing 231 look-alike distractor collisions in `content/theory/signs_*.json`).
- **2026-12-14 (R108.7):** Content freeze refreshed after Round R108 (100% coach voice coverage across Lessons 1–60 with 14 more rule voice lines + Piper WAVs; 42-clip `docs/specs/hazard-clips-qa.md` audit; 10 varied 3rd practice scenarios on `town`/`wolverhampton`; 16 `a11y.cue.*` keys in `ui.json` + `en-XA`; 240 mock theory explanations audited in `docs/specs/theory-verify.md`; `docs/specs/needs-owner.md` & `launch-readiness.md` refreshed).
- **2026-12-14 (R109.5):** Content freeze refreshed after Round R109 (added `lessons.stars_explain`, `lessons.lesson0_stars_explain`, `drive.failed.*` strings in `ui.json` + `en-XA`; expanded 26 lesson quizzes to 3 questions so all 61/61 lessons have `>= 3`; audited 61/61 lessons' end conditions, `passCriteria`, and `learnCard.ruleIds` into `docs/specs/lesson-stars-audit.md` with 0 missing in `rules.json`).
- **2026-12-14 (R110.7):** Content freeze refreshed after Round R110 (tagged all `tests/set-*.json` + `en-XA` and `bank/*.json` with the 14 DVSA `category` values; built deduplicated 1,855-question `content/quizzes/gb/pool.json` + `pool.en-XA.json` with `<= 15`-word `hint`s and `>= 20` questions per category; wrote `mock_blueprint.json` (`UNVERIFIED` assumption) and 20 deterministic mock tests `mock-01`..`mock-20` + `en-XA` with max pairwise overlap `5 / 50`; added `theory.category.*`, `theory.practice.*`, `theory.filter.*`, `theory.popup.*`, and `theory.mock.*` UI keys).
- **2026-12-14 (R111.5):** Content freeze refreshed after Round R111 (added `result.*` and `hazard.hub.*` / `hazard.popup.*` UI strings in `ui.json` + `en-XA`; wrote `content/hazard/guide/hub_pages.json` + `en-XA` and `content/countries/gb/hc_hub.json` + `en-XA` verified against GOV.UK on `2026-12-14`).
