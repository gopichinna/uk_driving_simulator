# Hazard Clip Check (R86.4)

- **Scope:** All **14** hazard perception clips (`content/hazard/hz_01_parked_pedestrian.json` through `hz_14_double_hazard_town.json`).
- **Checks Performed:**
  1. **Lane geometry:** Every player keyframe sits within `1.60 m` of its course's `roadpack.json` link centreline (exact left-hand lane offset).
  2. **Buildings:** All 12 non-motorway clips reference courses with `472` to `4,496` buildings in `buildings.json`; `m54-j2` (`hz_11`, `hz_12`) is a rural motorway junction (`0` buildings).
  3. **Realistic speeds:** `8.5 m/s` (~19 mph) in school zones up to `22.0 m/s` (~49 mph) on the M54.
  4. **Timing windows:** Every `hazards[]` entry has `0 <= windowStartS < windowEndS <= durationS`.
  5. **Duration:** All 14 clips run `32 s`–`42 s` (within `20`–`60 s`).
- **Automated Test:** `pipeline/tests/test_hazard_clips_r86.py`.
