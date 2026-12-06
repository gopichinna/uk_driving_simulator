# Emergency Stop Specification (`GB.TEST.EMERGENCY_STOP`, R79.7)

Source checked (2026-12-06):
- [What happens during the test — GOV.UK](https://www.gov.uk/driving-test/what-happens-during-test)
- [Highway Code Rule 126 (Stopping distances)](https://www.gov.uk/guidance/the-highway-code/general-rules-techniques-and-advice-for-all-drivers-and-riders-103-to-158#rule126)

## 1. How the Real Exercise Works
- Asked in roughly **1 in 3** practical tests.
- The examiner asks you to pull up on the left, explains in advance that they will ask you to do an emergency stop later, and checks it is safe before giving a hand signal and saying **"Stop!"**.
- You must stop as quickly and safely as possible, under full control, in a straight line without hitting the kerb.
- Before moving off again, you must check mirrors and both blind spots.

## 2. Examiner Lines (`content/virtual_test/examiner.json`)
- Briefing: `"Shortly I will ask you to stop in an emergency. Stay safe."`
- Signal: `"Stop!"`
- Completion: `"Thank you. Move off when you are ready."`

## 3. Thresholds for `core/Rules.Core/EmergencyStopRule.cs`
Based on Highway Code Rule 126 (dry road, ~`0.7 s` thinking time + ~`6.5 m/s²` braking):
- **20 mph (8.94 m/s):** Rule 126 = **12 m** total (6 m thinking + 6 m braking). Good stop <= `15.0 m` (`1.25x`).
- **30 mph (13.41 m/s):** Rule 126 = **23 m** total (9 m thinking + 14 m braking). Good stop <= `28.8 m` (`1.25x`).

| Metric | Good Practice | Driving Fault (Minor) | Serious Fault | Dangerous Fault | Verification |
|---|---|---|---|---|---|
| **Reaction time** (`Signal` -> braking) | <= `1.2 s` (`ThinkingS = 0.7 s`) | `ReactMinorS = 1.5 s` (`> 1.5 s`) | `ReactSeriousS = 2.5 s` (`> 2.5 s`) | Never brakes | `UNVERIFIED` (ADI review) |
| **Stopping distance** | <= `1.25x` Rule 126 (`GoodFactor`) | `> 1.5x` (`DistanceMinorFactor`) | `> 2.0x` (`DistanceSeriousFactor`) | Fails to stop | `UNVERIFIED` (ADI review) |
| **Lane / kerb control** | Straight inside lane | Minor drift (`<= 0.8 m`) | Swerve `> 1.8 m` or kerb touch | Leaves road / mounts kerb | `UNVERIFIED` (ADI review) |

## 4. Fixtures, Explainer, Diagram & Scenarios
- Fixtures: `content/fixtures/rules/GB.TEST.EMERGENCY_STOP.json` (2 pass, 1 minor, 1 serious).
- Explainer & voice: `GB.TEST.EMERGENCY_STOP` in `explainers.json` and `voice.json`.
- Diagram: `content/lessons/gb/diagrams/gb-test-emergency-stop.svg` (and `.png`).
- Practice scenarios: `s5_est_suburb_20`, `s5_est_suburb_30` (`suburb_practice`), and `s5_est_rural_30` (`rural_practice`).
