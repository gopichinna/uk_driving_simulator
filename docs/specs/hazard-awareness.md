# Hazard Awareness Specification (R79.1 / R79.1b / R81.4)

## 1. Purpose and Original Content
DVSA hazard perception clips cannot be used. Instead, **L to Local** plays 24 original, replayable 3D drives (`content/hazard/hz_01_*.json` – `hz_24_*.json`) built on real `roadpack.json` routes across all 10 maps in the app, using `content/conditions.json` variants (daylight, `Dusk traffic`, `Dusk dual`, `Dusk pickup`, `Wet weather`, `Rainy dusk`, `Busy town`, `Peak hour`).

## 2. Clip Format (`content/schemas/hazardclip.v0.schema.json`)
- **Reader:** `core/Rules.Core/HazardClip.cs`
- **Duration:** 30–42 seconds per clip (`player` keyframes at 1-second intervals, 1.6 m left of link centreline).
- **Actors:** `car`, `van`, `bus`, `cyclist`, `pedestrian` (parked vehicles use 1 keyframe with `speedMps: 0`).
- **Mock Exam Set:** A 14-clip mock exam draws 13 single-hazard clips + 1 double-hazard clip (15 scorable hazards × 5 = 75 points, pass 44/75).

## 3. Scoring (`core/Rules.Core/HazardScoring.cs`)
- **Five-part window:** Each hazard window `[windowStartS, windowEndS]` is split into 5 equal time slices. Tapping in the first slice scores **5 points**, stepping down to **1 point** in the final slice.
- **Outside window:** Tapping before `windowStartS` or after `windowEndS` scores **0 points**.
- **Anti-spam protection:**
  - More than `MaxTapsPerClip = 6` taps in one clip scores **0** for the entire clip (`"Too many taps. Tap once when you see a hazard start to develop."`).
  - Three taps within `PatternWithinS = 1.5 s` are treated as rhythmic/random tapping and score **0** for the clip.
  - See `docs/specs/hazard-scoring-review.md` (R81.5) for recommended tuning.
- **Pass mark:** `PassFraction = 44.0 / 75.0` (58.7%, matching the GB theory hazard pass mark of 44 out of 75).

## 4. Difficulty Ladder and Map Index (24 Clips)

| # | Clip ID | Map (`course`) | Duration | Conditions | Difficulty | Hazards |
|---:|---|---|---:|---|---|---:|
| 1 | `hz_01_parked_pedestrian` | `suburb_practice` | 32 s | Daylight | Easy | 1 |
| 2 | `hz_02_side_road_pullout` | `suburb_practice` | 32 s | Daylight | Easy | 1 |
| 3 | `hz_03_bus_pulling_out` | `wolverhampton` | 34 s | Daylight | Easy | 1 |
| 4 | `hz_04_cyclist_parked_car` | `wolverhampton` | 32 s | Daylight | Medium | 1 |
| 5 | `hz_05_car_door_opens` | `coventry` | 32 s | Daylight | Medium | 1 |
| 6 | `hz_06_school_child_crossing` | `wolverhampton-test-area` | 32 s | Daylight | Easy | 1 |
| 7 | `hz_07_zebra_approach` | `coventry` | 34 s | Daylight | Easy | 1 |
| 8 | `hz_08_rural_blind_bend_cyclist` | `rural_practice` | 36 s | Daylight | Medium | 1 |
| 9 | `hz_09_oncoming_narrow_van` | `rural_practice` | 34 s | Daylight | Medium | 1 |
| 10 | `hz_10_ring_road_lane_cut` | `ring_road_practice` | 34 s | Daylight | Medium | 1 |
| 11 | `hz_11_motorway_slow_lorry` | `m54-j2` | 38 s | Daylight | Medium | 1 |
| 12 | `hz_12_motorway_slip_merge` | `m54-j2` | 36 s | Daylight | Medium | 1 |
| 13 | `hz_13_wet_queue_braking` | `wolverhampton-test-area` | 34 s | Wet weather | Medium | 1 |
| 14 | `hz_14_double_hazard_town` | `wolverhampton` | 42 s | Busy town | Hard (2 hazards) | 2 |
| 15 | `hz_15_leeds_zebra_ped` | `leeds-centre` | 32 s | Wet weather | Easy | 1 |
| 16 | `hz_16_birmingham_bus_pullout` | `birmingham-centre` | 34 s | Busy town | Easy | 1 |
| 17 | `hz_17_queslett_entry_merge` | `queslett_roundabout` | 32 s | Dusk traffic | Easy | 1 |
| 18 | `hz_18_coventry_door_rain` | `coventry` | 34 s | Wet weather | Medium | 1 |
| 19 | `hz_19_rural_dusk_cyclist` | `rural_practice` | 36 s | Rainy dusk | Medium | 1 |
| 20 | `hz_20_ring_dusk_lane_cut` | `ring_road_practice` | 34 s | Dusk dual | Medium | 1 |
| 21 | `hz_21_suburb_dusk_pickup` | `suburb_practice` | 32 s | Dusk pickup | Medium | 1 |
| 22 | `hz_22_m54_rain_slow_lorry` | `m54-j2` | 40 s | Wet weather | Hard (slow hazard in spray) | 1 |
| 23 | `hz_23_leeds_double_rain` | `leeds-centre` | 42 s | Rainy dusk | Hard (2 hazards) | 2 |
| 24 | `hz_24_birmingham_double_peak` | `birmingham-centre` | 42 s | Peak hour | Hard (2 hazards) | 2 |
