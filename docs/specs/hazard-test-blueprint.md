# Hazard Perception Test Blueprint (R100.5)

## 1. Playback & Text Audit (40 Clips)

With the game playing each clip from **5 s before `windowStartS`** to **3 s after `windowEndS`**:

- **Intro text (`introText`):** All 40 clips introduce the road environment and traffic context only (e.g., street type, parked vehicles, weather/visibility) and remain accurate for the trimmed playback window.
- **Hint text (`hint`):** `0` of 40 clips spoil the developing hazard before `windowStartS`; every hint gives a neutral scanning cue (e.g., watching the kerb, side junctions, or bus stop).
- **Explanation text (`explanation`):** Matches the `actorId` kind (`pedestrian`, `cyclist`, `car`, `van`, `bus`, `lorry`), direction, and Highway Code rule across all 40 clips (`hazard_check.py`: **40 passed, 0 failed**).

## 2. Inventory Across the 40 Playable Clips

- **Maps (`8` app maps):**
  - `suburb_practice`: 7 clips
  - `wolverhampton`: 7 clips
  - `rural_practice`: 7 clips
  - `coventry`: 5 clips
  - `wolverhampton-test-area`: 5 clips
  - `ring_road_practice`: 4 clips
  - `m54-j2`: 3 clips
  - `queslett_roundabout`: 2 clips
- **Conditions (`timeOfDay` / `weather`):**
  - `day` + `dry`: 30 clips
  - `night` + `dry`: 3 clips
  - `day` + `rain`: 2 clips
  - `dusk` + `dry`: 2 clips
  - `day` + `fog`: 1 clip
  - `dusk` + `fog`: 1 clip
  - `night` + `rain`: 1 clip
- **Hazard actor kinds (44 scoring hazards, incl. 4 double-hazard clips):**
  - `pedestrian` (12), `car` (11), `cyclist` (7), `van` (7), `bus` (6), `lorry` (1).

## 3. 14-Clip Mock Test Draw Rules

A DVSA-style 14-clip Hazard Perception test (13 single-hazard + 1 double-hazard clip = 15 scoring hazards = 75 max points, pass mark `44 / 75`) should draw clips using these rules:

1. **Condition mix:** 9 `day`+`dry` clips and 5 low-light/adverse-weather clips (at least 1 `dusk`, 1 `night`, 1 `rain`, 1 `fog`).
2. **No consecutive repeat of hazard type:** Never place two clips with the same `actorKind` or `actorType` back-to-back.
3. **Map cap:** At most **2 clips per map** (1 repeat max across the 8 maps -> up to 16 map slots for 14 clips).
4. **Double-hazard placement:** Include exactly 1 double-hazard clip (`hz_14`, `hz_23_*`, or `hz_24_*`), placed in slots 6–12 so the test starts smoothly.

## 4. Are 40 Clips Enough?

- **For 1 full 14-clip test (plus practice rotation):** **Yes.** 40 clips easily satisfy all four draw rules for a 14-clip test.
- **For 3 non-overlapping 14-clip mock tests:** **2 more clips needed** (`42` total = `3 x 14`), plus **5–6 additional dusk/night/rain/fog clips** (especially on `m54-j2` and `queslett_roundabout`) so all 3 tests can each include 5 adverse/low-light clips without repeating weather clips.
