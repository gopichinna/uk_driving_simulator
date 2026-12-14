# Lesson & Scenario Text Audit (R103.4)

Audited all `61` lessons (`content/lessons/gb/[0-9][0-9]-*.json`) and `258` scenarios (`content/scenarios/gb/*.json`) for:
- B1 plain English (`ltl_pipeline.readability` — `0` errors)
- `<= 20` words per goal, starting with an imperative action verb
- Zero references to outdated controls (`seven buttons`, `look button`, `steering wheel`, `bigger brake`)

## Changes Applied (1)

- `content/lessons/gb/02-moving-off-msm.json` (`s0_02_move_off_town` `goal`): shortened from 23 words to 14 words (`"Pull away from the kerb only when clear so traffic behind does not slow."`).
