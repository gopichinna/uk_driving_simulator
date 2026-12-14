# Google Play Store Listing — `en-GB` (R107.1)

- **App Name (`<= 30` chars):** `L to Local: Keep Left` (`21` chars)
- **Short Title (`<= 30` chars):** `L to Local: Keep Left` (`21` chars)
- **Short Description (`<= 80` chars):** `Learn UK Highway Code rules by driving 3D scenarios with instant feedback.` (`74` chars — verified against `content/lessons/gb/`, `core/Rules.Core/`)
- **Age Rating:** `18+` *(confirmed in `docs/store/content-rating.md` & `AGENTS.md`)*
- **Pricing:** Free to try (`4` free Stage 0–1 lessons incl. controls warm-up + first 3 lessons: `content/lessons/gb/00..03-*.json`), `£14.99` one-off Full Licence unlock (`DriveGame.Paywall.cs`, `docs/store/paywall-review.md`).

## Full Description (`< 4,000` chars; no "official DVSA" claim)

Learn to drive in Great Britain by actually driving the rules — not just memorising cards.

**L to Local ("Keep Left")** puts you behind the wheel in low-poly 3D UK driving scenarios and gives you plain-English feedback tied directly to the Highway Code. Built for UK newcomers and learners aged 18+.

**Drive real UK road situations**
- Practise 61 structured lessons across 8 stages, including 8 stage tests (`content/lessons/gb/[00-60]-*.json`, `test_lessons.py`).
- Drive on UK-style maps including Wolverhampton, Coventry, dual carriageways, rural lanes, ring roads, Queslett roundabout, and an M54 motorway section (`content/cities/`, `test_roadpack_integrity.py`).
- Instant, explained debriefs linked to Highway Code rule numbers (`core/Rules.Core/`, `content/countries/gb/rules.yaml`).

**Theory, signs, and hazard perception in one place**
- **1,000+ original theory questions** plus **24 timed 50-question mock theory sets** including sign-picture sets (`content/theory/`, `content/quizzes/gb/tests/set-01..24.json`, `test_theory_lint_r86.py`).
- **307 UK road signs & signals** with look-alike comparisons, spaced-repetition flashcards, and 13 sign drives (`content/countries/gb/signs.json`, `sign_lookalikes.json`, `sign_drives.json`, `test_sign_unique_images_r104.py`).
- **42 hazard perception clips** across 8 maps (including night, dusk, rain, and fog) scored on the 5-to-1 DVSA-style timing window (`content/hazard/hz_*.json`, `hazard_check.py`).
- **40 "Who goes first?" junction puzzles**, **150-term UK driving glossary**, and **14-day Today study plans** (`content/puzzles/who_goes_first.json`, `glossary.json`, `daily_plan_days.json`).

**Designed for clarity and privacy**
- Plain English (B1 reading level) with coach voice lines and adjustable text size (`readability.py`, `content/audio/voice/en/manifest.json`, `UiScale.cs`).
- Works offline with local-only progress storage — no account, no ads, and no tracking (`docs/store/privacy.md`).
- First 4 Stage 0–1 lessons are free (`00-try-the-controls` through `03-speed-limits`); unlock everything for a single £14.99 purchase (`content/lessons/gb/progression.json`).

*Note: L to Local is an independent training app and is not affiliated with or endorsed by the DVSA.*
*Map data © OpenStreetMap contributors (ODbL).*

## 8 Screenshot Captions

1. **Sign Quiz:** `Spot look-alike UK signs before they catch you out.` *(Proved by `sign_lookalikes.json`, `sign_groups.json`)*
2. **Lesson Card:** `Plain-English Highway Code cards before every drive.` *(Proved by `content/lessons/gb/*.json`, `readability.py`)*
3. **Hazard Clip:** `Tap developing hazards early in 42 real-speed UK clips.` *(Proved by `content/hazard/hz_*.json`, `hazard_check.py`)*
4. **Mock Test:** `10-minute mock drives scored on the 15-fault limit.` *(Proved by `content/virtual_test/`, `test_marking.yaml`)*
5. **Debrief:** `See every fault explained with its Highway Code rule.` *(Proved by `core/Rules.Core/`, `rules.json`)*
6. **Car Colour:** `Pick your car colour and controls layout in Settings.` *(Proved by `DriveGame.Settings.cs`, `content/ui/cars/`)*
7. **Mirrors:** `Check centre and side mirrors at a glance as you drive.` *(Proved by `HudLayout.cs`, `DriveGame.cs`)*
8. **Theory:** `Practise 24 full 50-question UK mock theory tests.` *(Proved by `content/quizzes/gb/tests/set-01..24.json`)*

## Keywords

`UK driving test, Highway Code, learn to drive UK, hazard perception, UK road signs, keep left, driving theory test, UK roundabout`

## What's New (v1.0 Launch)

- Full 61-lesson GB curriculum across 8 stages, plus 42 hazard clips, 24 mock theory sets, 307 road signs, and 40 "Who goes first?" puzzles (`CONTENT_HEALTH.md`, `test_r106_markings_lanes.py`).
