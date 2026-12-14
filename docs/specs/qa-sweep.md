# QA Sweep (R113.5)

Date: 2026-12-14  
Branch: `hydrogen/r113-lesson-quizzes-hc-hazards-signs`

## Validators & test suites

| Check | Scope | Result |
|---|---|---|
| `ruff check .` | `pipeline/` Python lint | PASS (0 errors) |
| `ltl_pipeline.readability` | B1 plain English, jargon, glossary abbreviations | PASS (0 errors) |
| `ltl_pipeline.release_check` | Licences, claims, `UNVERIFIED`, 18+/£14.99/OSM, placeholders | PASS (5/5 groups, 0 failures) |
| `ltl_pipeline.hazard_check` | All 48 hazard clips (`hz_01`..`hz_38`) | PASS (48/48 passed, 0 failed) |
| `dotnet test LToLocal.Core.slnx --no-build` | `Sim.Core.Tests` + `Rules.Core.Tests` | PASS (`109` + `440` passed, 0 failed) |
| `pytest -q` | Full Python pipeline suite | PASS |

## Reports under `docs/specs/` reviewed (since R103)

| Report | Status | Notes |
|---|---|---|
| `sign-text-audit.md` | Green | All 307 signs audited and passing |
| `sign-image-qa.md` | Amber (owner review) | 0 duplicate PNG hashes; 28 R105.2 + R104 items marked `needsOwnerReview` for visual sign-off |
| `colour-audit.md` | Green | 16 `a11y.cue.*` keys added in R108; Unity wiring tracked for Claude |
| `lesson-text-audit.md` | Green | Titles `<= 28` chars, first goals `<= 90` chars |
| `launch-readiness.md` | Green | Content checks green; owner sign-off items tracked in `needs-owner.md` |
| `hazard-test-blueprint.md` | Green | 48 clips on app maps, real-world speeds |
| `hazard-clips-qa.md` | Green | Updated in R113.3 for `hz_33`–`hz_38` (all `>= 6.49 m` closest approach) |
| `voice-coverage.md` | Green | 100% coach voice coverage across Lessons 1–60 |
| `theory-verify.md` | Green | 240 priority mock-theory questions verified |
| `lesson-stars-audit.md` | Green | 61/61 lessons have end conditions, `passCriteria`, and `3` pool-backed quiz questions (R113.1) |
| `highway-code-coverage.md` | Green | 307/307 numbered rules + 8/8 annexes present with B1 summaries in `hc_rules.json` (R113.2) |
| `theory-pool-report.md` | Green | 1,975 pool questions across 14 categories (`>= 26` each) |
| `mock-tests-qa.md` | Green | 20/20 mock tests pass blueprint, overlap `5/50`, 30% picture share, A–D balance |
