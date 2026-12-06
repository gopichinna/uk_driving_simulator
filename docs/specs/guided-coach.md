# Guided Coach Script Specification (R79.5)

## 1. Purpose
`core/Rules.Core/GuidedCoach.cs` gives **proactive** plain-English prompts *before* a hazard or manoeuvre, like a calm instructor in the passenger seat. Mock tests run with `CoachLevel.Off`.

## 2. Three Guidance Levels and Fade-Out
- **`full` (`CoachLevel.Full`):** All 10 situation prompts fire at 45–90 m (4–6 s ahead). Used in Stage 0–3 and first attempts on any new route.
- **`light` (`CoachLevel.Light`):** Only high-risk prompts (`junction`, `roundabout`, `crossing`, `school_zone`, `cyclist_ahead`) fire at shorter distance (~45–50 m). Automatic fade-down triggers after **3 consecutive clean approaches** on that situation without a minor or serious fault.
- **`off` (`CoachLevel.Off`):** Silent. Used in Stage 8 mock tests (`19`, `20`, `30`, `31`, `50`) and when the player selects Test Mode.

## 3. Prompt Table (`content/coach/prompts.json`)
Every line is <= 12 words, plain B1 English, kind and calm, with TTS WAVs generated for `full` level (`voice.coach.*`).
