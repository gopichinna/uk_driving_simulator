# Guided Coach Script Specification (R79.5 / R82.5)

## 1. Purpose
`core/Rules.Core/GuidedCoach.cs` gives **proactive** plain-English prompts *before* a hazard or manoeuvre, like a calm instructor in the passenger seat. Mock tests run with `CoachLevel.Off`.

## 2. Three Guidance Levels
- **`full` (`CoachLevel.Full`):** All 10 situation prompts fire at full approach distance (50–90 m, 4–6 s ahead). Default for Stage 0–3 and first attempts on any new route.
- **`light` (`CoachLevel.Light`):** Only critical prompts (`coach.junction`, `coach.roundabout`, `coach.crossing`, `coach.school_zone`, `coach.cyclist_ahead`) fire at shorter distance (45–50 m).
- **`off` (`CoachLevel.Off`):** Silent. Mandatory in Stage 8 mock tests (`19`, `20`, `30`, `31`, `48`, `50`) and when all rules in the current stage reach mastery.

## 3. Exact Testable Fade Rule (`content/coach/prompts.json` `levels`)

### 3.1 Clean Approach Definition
An approach to a prompted feature is **clean** if:
1. The player enters the prompt's trigger zone (`[0, distanceM]` before the feature) and completes the feature (to `25 m` past the node/crossing or `10 s` after the prompt fires, whichever comes first), **and**
2. **Zero faults** (no driving, serious, or dangerous fault) are raised on any rule ID in that prompt's `ruleIds` list during that window.

### 3.2 Step-Down Rules (Fade Out)
- **`full` -> `light`:** For a prompt/rule group, when `cleanStreak >= 3` (3 consecutive clean approaches), that prompt fades from `full` to `light` (prompts without `"light"` in their `levels` array become silent). Global `CoachLevel` steps from `Full` to `Light` once **all** prompts relevant to the current lesson/stage have `cleanStreak >= 3`.
- **`light` -> `off`:** Once **every** rule taught in the current stage reaches mastery (`cleanStreak >= 3` and stage pass achieved), `CoachLevel` steps down from `Light` to `Off` for subsequent free drives in that stage.

### 3.3 Step-Up Rules (After Faults)
- **Serious or dangerous fault:** Any `Serious` or `Dangerous` fault on a rule in `ruleIds` resets `cleanStreak = 0` and immediately steps that prompt (and practice `CoachLevel`) back up to **`full`**.
- **Repeated driving (minor) faults:** **2 driving faults** on the same `ruleIds` group within a rolling window of 3 approaches reset `cleanStreak = 0` and step up one level (`off` -> `light`, or `light` -> `full`).

### 3.4 Worked Examples
1. **Clean streak step-down:** Player approaches 3 junctions cleanly (`GB.JCT.GIVE_WAY`, `GB.OBS.MSM`, `GB.SIG.TIMELY` all 0 faults) -> `cleanStreak` reaches `3` -> `coach.junction` drops from `75 m` (`full`) to `45 m` (`light`).
2. **Serious fault reset:** While on `light`, player runs a red light (`GB.TL.RED`, `Serious`) -> `cleanStreak` resets to `0` and `coach.crossing` / global level steps back up to `full` on the next approach.
3. **Minor fault step-up:** While on `off` after mastering Stage 3, player gets 2 driving faults on `GB.RBT.SIGNAL_EXIT` in 2 consecutive roundabouts -> `cleanStreak = 0` and `coach.roundabout` steps up from `off` to `light`.

## 4. Prompt Table & Voice Keys (`content/coach/prompts.json`)
Every prompt in `content/coach/prompts.json` is <= 12 words in plain B1 English and has a matching WAV at `content/audio/voice/en/voice.<id>.wav` (e.g. `coach.junction` -> `voice.coach.junction.wav`).
