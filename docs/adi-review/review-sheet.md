# ADI Review Sheet v3 — L to Local ("Keep Left")

## How to Review (For Instructors Short on Time)
You do not need to read code or install anything. Scan the table below and mark each row **OK**, **Too strict**, or **Too lenient** (or note a better UK threshold in seconds/metres). Everything here comes directly from the live `core/Rules.Core/*.cs` rules engine.

---

## Thresholds & Marking Rules to Sign Off

| Topic & Rule ID | What the Game Judges (`Rules.Core`) | Minor (Driving) | Serious / Dangerous | Your Verdict |
|---|---|---|---|---|
| **Bus lane** (`GB.BUS.LANE_HOURS`) | Staying in an active bus lane (`> 20 m` from junction, not signalling left) | `1.5 s` in lane | `4.0 s` or `30 m`, or bus/traffic within `30 m` braking `>= 1.5 m/s²` (Serious) | |
| **Mandatory cycle lane** (`GB.VRU.CYCLE_LANE_SOLID`) | Any intrusion into solid-line cycle lane (exempt when turning left) | `0.3 s` | `2.5 s` (Serious); cyclist within `15 m` (Dangerous) | |
| **Advisory cycle lane** (`GB.VRU.CYCLE_LANE_BROKEN`) | Cruising in broken-line cycle lane (short pass around parked car OK) | `3.0 s` | Cyclist within `15 m` (Serious) | |
| **Crossing lights** (`GB.XNG.LIGHT_CROSSINGS`) | Pelican/puffin/toucan lights (`AmberDecelMps2 = 4.5 m/s²`, `4 m` deck) | Blocking crossing `2.0 s` or creeping `<= 2.0 m/s` | Blocking `4.0 s` (Serious); passing red or `> 3.0 m/s` with person within `4 m` (Dangerous) | |
| **Speed limit drop** (`GB.SPD.ZONE_CHANGE`) | Drops of `>= 10 mph` (`1.0 mph` tolerance, `0.5 s` debounce) | Still over `2.5 s` after sign | Sustained excess after lower limit sign (Serious) | |
| **Zig-zag stopping** (`GB.PARK.ZIGZAG`) | Stopping inside crossing zig-zags (`14 m` person check, `9 m` queue ahead) | `2.0 s` stopped | `3.0 s` stopped when clear (Serious) | |
| **Following gap (dry & wet)** (`GB.GAP.TWO_SECOND`, `GB.WX.WET_GAP`) | Measured above `20 mph` (`PlayerLength = 4.3 m`) | Dry `< 2.0 s` for `3.0 s`; Wet `< 4.0 s` for `3.0 s` | Dry `< 1.0 s` for `2.0 s` (Serious); Wet `< 2.5 s` (Serious) | |
| **Emergency stop** (`GB.TEST.EMERGENCY_STOP`) | `ThinkingS = 0.7 s`, `BrakeMps2 = 6.5 m/s²`, stopped `< 0.3 m/s` | React `1.5 s`, distance `1.5x` expected, veer `1.0 m` | React `2.5 s`, distance `2.0x` expected, veer `1.8 m`, or no stop after `7 s` | |
| **Coach fade rule** (`CoachFade.cs`) | Prompt window `10 s` per approach | `>= 2` minor faults in last 3 approaches step prompt back up | `3` clean approaches step `Full -> Light -> Off`; any Serious/Dangerous resets to `Full` | |
| **Hazard scoring** (`HazardScoring.cs`) | Window split into 5 equal bands (`5` down to `1` points) | — | Tap-spam / rhythmic / early-spam rules award `0` points for that clip | |
| **Mock test marking** (`ResultSheet.cs`, `test_marking.yaml`) | Official 18/24 DL25 categories | Pass: `<= 15` driving faults | Fail: `>= 16` driving faults, or `>= 1` serious/dangerous fault | |
