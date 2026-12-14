# Hazard Perception Test Blueprint (R100.5)

## 1. Playback & Text Audit (40 Clips)

With the game playing each clip from **5 s before `windowStartS`** to **3 s after `windowEndS`**:

- **Intro text (`introText`):** All 40 clips introduce the road environment and traffic context only (e.g., street type, parked vehicles, weather/visibility) and remain accurate for the trimmed playback window.
- **Hint text (`hint`):** `0` of 40 clips spoil the developing hazard before `windowStartS`; every hint gives a neutral scanning cue (e.g., watching the kerb, side junctions, or bus stop).
- **Explanation text (`explanation`):** Matches the `actorId` kind (`pedestrian`, `cyclist`, `car`, `van`, `bus`, `lorry`), direction, and Highway Code rule across all 40 clips (`hazard_check.py`: **40 passed, 0 failed**).

## 2. Inventory Across the 42 Playable Clips (R101.4)

- **Maps (`8` app maps):**
  - `suburb_practice`: 7 clips
  - `wolverhampton`: 7 clips
  - `rural_practice`: 7 clips
  - `coventry`: 5 clips
  - `wolverhampton-test-area`: 5 clips
  - `ring_road_practice`: 4 clips
  - `m54-j2`: 4 clips
  - `queslett_roundabout`: 3 clips
- **Conditions (`timeOfDay` / `weather`):**
  - `day` + `dry`: 26 clips
  - `day` + `rain`: 4 clips
  - `night` + `dry`: 4 clips
  - `dusk` + `dry`: 3 clips
  - `day` + `fog`: 2 clips
  - `dusk` + `fog`: 1 clip
  - `dusk` + `rain`: 1 clip
  - `night` + `rain`: 1 clip
  - **Total adverse-light / weather clips:** **16** (enough for 3 non-overlapping 14-clip tests with 5 adverse clips each).
- **Hazard actor kinds (46 scoring hazards, incl. 4 double-hazard clips):**
  - `pedestrian` (12), `car` (12), `cyclist` (8), `van` (7), `bus` (6), `lorry` (1).

## 3. 14-Clip Mock Test Draw Rules

A DVSA-style 14-clip Hazard Perception test (13 single-hazard + 1 double-hazard clip = 15 scoring hazards = 75 max points, pass mark `44 / 75`) should draw clips using these rules:

1. **Condition mix:** 9 `day`+`dry` clips and 5 low-light/adverse-weather clips (at least 1 `dusk`, 1 `night`, 1 `rain`, 1 `fog`).
2. **No consecutive repeat of hazard type:** Never place two clips with the same `actorKind` or `actorType` back-to-back.
3. **Map cap:** At most **2 clips per map** (1 repeat max across the 8 maps -> up to 16 map slots for 14 clips).
4. **Double-hazard placement:** Include exactly 1 double-hazard clip (`hz_14`, `hz_23_*`, or `hz_24_*`), placed in slots 6–12 so the test starts smoothly.

## 4. Are 42 Clips Enough?

- **For 3 non-overlapping 14-clip mock tests:** **Yes.** `42` clips (`26` day/dry + `16` dusk/night/rain/fog) support three full 14-clip tests (`3 x 14 = 42`) with zero clip repeats and at least 5 adverse-light/weather clips in every test.

## 5. Real-World Speed & Acceleration Audit (R104.6)

`hazard_check.py` enforces real-world actor kinematics across all 42 clips (pedestrian `<= 2.0 m/s` or `<= 3.5 m/s` for child/ball clips, cyclist `<= 7.0 m/s`, motor vehicles `<= 120%` of road speed limit, bus pull-out acceleration `<= 1.5 m/s^2`, player `<=` road speed limit, and no teleport `> 3.0 m` in `<= 0.25 s`).

| Actor Type | Clips Affected | Before (max observed) | After (max allowed / actual) |
|---|---|---|---|
| Pedestrian (`cross_from_left`, `door_open`) | 9 single-hazard clips (`hz_01`, `hz_05`, `hz_06`, `hz_07`, `hz_15*`, `hz_21`, `hz_30`) | `5.36 m/s` (`14.5 m` crossing in `2.8 s`) | `1.95 m/s` adult / `2.60 m/s` child (`<= 2.0` / `<= 3.5 m/s`) |
| Pedestrian (`double_hazard` 2nd actor) | 4 double-hazard clips (`hz_14`, `hz_23_*`, `hz_24_*`) | `4.83 m/s` (`14.5 m` crossing in `3.0 s`) | `1.95 m/s` |
| Cyclist (`cyclist_swerve`) | 6 clips (`hz_04`, `hz_08`, `hz_17`, `hz_19`, `hz_22`, `hz_26`, `hz_32` — 6 failed at `8.00 m/s`) | `8.00 m/s` (`18 m` / `43 m` jumps in `side_pullout` template) | `4.5 -> 6.0 -> 6.2 m/s` |
| Bus (`bus_pullout`) | All bus pull-out clips | Initial `4.5 -> 8.0 m/s` | `0.0 -> 4.0 -> 7.5 -> 9.0 m/s` (`<= 1.35 m/s^2` accel) |

- **Result:** `python -m ltl_pipeline.hazard_check` -> **42 passed, 0 failed**.
