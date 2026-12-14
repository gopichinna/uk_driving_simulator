# Lesson Stars & Highway Code Audit (R109)

Date: 2026-12-14  
Branch: `hydrogen/r109-lesson-stars-and-hc`

## 1. Can every lesson reach 3 stars? (`R109.2`)

Audited all **61** lesson files in `content/lessons/gb/gb-*.json` and their quiz files in `content/lessons/gb/quiz/gb-*.json`:

- **Drive end conditions:** Every scenario across all 61 lessons defines a valid end condition (`finish_at`, `finish_after_s`, `take_exit`, or `independent_driving`). None can hang indefinitely.
- **Pass criteria:** Every lesson defines valid `passCriteria` (`maxFaults >= 0`, `maxSeriousFaults == 0`, `maxDangerousFaults == 0`). Zero-fault completion is achievable in all 61 lessons.
- **3-question minimum for 3 stars:** Previously, 26 lessons (`00`–`18` and `21`–`27`) had only 2 quiz questions (`< 3`). Added a 3rd learn-card-answerable question (`q_<num>_r109_3`) to each of those 26 quiz files so all **61 / 61** lessons now have `>= 3` quiz questions.
- **Learn-card star rules (`R109.1`):** Added `lessons.stars_explain` and `lessons.lesson0_stars_explain` to `content/countries/gb/strings/en/ui.json` (and regenerated `en-XA`). Note: `docs/specs/lesson-stars.md` is not yet on `main`, so the shared UI strings are ready for Claude to wire into the learn-card and summary screens.

## 2. In-app Highway Code text (`R109.3`)

Checked every `learnCard.ruleIds` entry across all 61 lessons against:

1. `content/countries/gb/strings/en/rules.json` — **0 missing**. Every referenced `ruleId` has player-facing Highway Code summary text and URLs.
2. `content/countries/gb/hc_rules.json` (`appRuleIds`) — **2 IDs not mapped** in `hc_rules.json`:
   - `GB.TL.RED_AMBER` (traffic light red + amber before green; Highway Code rules 175–176)
   - `GB.VRU.HIERARCHY` (hierarchy of road users; Highway Code rule H1)

Both IDs already have full text in `rules.json` (`0` missing there). Mapping them in `pipeline/ltl_pipeline/hc_catalogue_data_part1.py` / `part2.py` or displaying `rules.json` fallback is noted for follow-up if needed.

## 3. Failed-drive UI strings (`R109.4`)

Added to `content/countries/gb/strings/en/ui.json` (and `en-XA`):

- `drive.failed.title`: `"Not quite yet"`
- `drive.failed.reason`: `"You had {faults} faults; this drive allows {max}."`
- `drive.failed.try_again`: `"Try again"`
