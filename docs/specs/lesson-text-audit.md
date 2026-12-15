# Lesson & Scenario Text Audit (R103.4)

Audited all `61` lessons (`content/lessons/gb/[0-9][0-9]-*.json`) and `258` scenarios (`content/scenarios/gb/*.json`) for:
- B1 plain English (`ltl_pipeline.readability` — `0` errors)
- `<= 20` words per goal, starting with an imperative action verb
- Zero references to outdated controls (`seven buttons`, `look button`, `steering wheel`, `bigger brake`)

## Changes Applied (1)

- `content/lessons/gb/02-moving-off-msm.json` (`s0_02_move_off_town` `goal`): shortened from 23 words to 14 words (`"Pull away from the kerb only when clear so traffic behind does not slow."`).

## R116.3 Learn-Card Readability Audit (2026-12-15)

Audited all `61` lesson `learnCard` texts (`content/lessons/gb/[0-9][0-9]-*.json`) for `<= 70` words total, `<= 15` words per sentence, and plain one-line definitions for key terms (`MSM`, `ASL`, `box junction`, `give way`):

- `01-keep-left-and-lanes.json`: tightened to `<= 70` words and `<= 15` words/sentence, keeping Stage 0 speed focus clear.
- `02-moving-off-msm.json`: shortened sentences to `<= 15` words while keeping MSM (Mirror, Signal, Manoeuvre) plain-English explanation and Stage 0 speed focus.
- `04-give-way-tjunctions.json`: added plain one-line explanation of **give way** (`"Broken double white lines mean give way (slow or stop for main-road traffic)."`).
- `08-traffic-lights.json`: added plain one-line explanation of **Advanced Stop Line (ASL)** (`"An Advanced Stop Line (ASL) is a cycle box at the front."`).
- `10-box-junctions-and-yellow-lines.json`: added plain one-line explanation of **box junction** (`"A box junction is a yellow grid painted across a junction."`).
- Regenerated `content/countries/gb/strings/en-XA/lessons.json` via `ltl_pipeline.pseudolocale`; all `61/61` learn cards now have `<= 70` words and `<= 15` words per sentence.
