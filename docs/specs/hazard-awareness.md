# Hazard Awareness Specification (R79.1 / R79.1b)

## 1. Purpose and Original Content
DVSA hazard perception clips cannot be used. Instead, **L to Local** plays 14 original, replayable 3D drives (`content/hazard/hz_01_*.json` – `hz_14_*.json`) built on real `roadpack.json` routes and `parked_vehicles.json` positions.

## 2. Clip Format (`content/schemas/hazardclip.v0.schema.json`)
- **Reader:** `core/Rules.Core/HazardClip.cs`
- **Duration:** 30–42 seconds per clip (`player` keyframes at 1-second intervals, 1.6 m left of link centreline).
- **Actors:** `car`, `van`, `bus`, `cyclist`, `pedestrian` (parked vehicles use 1 keyframe with `speedMps: 0`).
- **Hazards:** 15 total developing hazards across 14 clips (`hz_14_double_hazard_town` has 2 hazards, matching the 75-point scale: 15 × 5 = 75).

## 3. Scoring (`core/Rules.Core/HazardScoring.cs`)
- **Five-part window:** Each hazard window `[windowStartS, windowEndS]` is split into 5 equal time slices. Tapping in the first slice scores **5 points**, stepping down to **1 point** in the final slice.
- **Outside window:** Tapping before `windowStartS` or after `windowEndS` scores **0 points**.
- **Anti-spam protection:**
  - More than `MaxTapsPerClip = 6` taps in one clip scores **0** for the entire clip (`"Too many taps. Tap once when you see a hazard start to develop."`).
  - Three taps within `PatternWithinS = 1.5 s` are treated as rhythmic/random tapping and score **0** for the clip.
- **Pass mark:** `PassFraction = 44.0 / 75.0` (58.7%, matching the GB theory hazard pass mark of 44 out of 75).

## 4. Clip Index
1. `hz_01_parked_pedestrian` (`suburb_practice`, 32 s) — Pedestrian steps out from behind parked van.
2. `hz_02_side_road_pullout` (`suburb_practice`, 32 s) — Car noses out from side road on left.
3. `hz_03_bus_pulling_out` (`wolverhampton`, 34 s) — Bus signals right to pull away from stop (Rule 223).
4. `hz_04_cyclist_parked_car` (`wolverhampton`, 32 s) — Cyclist pulls right past parked cars.
5. `hz_05_car_door_opens` (`coventry`, 32 s) — Driver opens door beside parked cars.
6. `hz_06_school_child_crossing` (`wolverhampton-test-area`, 32 s) — Child runs toward kerb near school (Rule 208).
7. `hz_07_zebra_approach` (`coventry`, 34 s) — Pedestrian walks up to zebra crossing (Rule 195).
8. `hz_08_rural_blind_bend_cyclist` (`rural_practice`, 36 s) — Slow cyclist beyond rural bend.
9. `hz_09_oncoming_narrow_van` (`rural_practice`, 34 s) — Oncoming van squeezes past parked car.
10. `hz_10_ring_road_lane_cut` (`ring_road_practice`, 34 s) — Car changes lane across your path.
11. `hz_11_motorway_slow_lorry` (`m54-j2`, 38 s) — Slow van ahead on motorway approach.
12. `hz_12_motorway_slip_merge` (`m54-j2`, 36 s) — Car joins from left slip road (Rule 259).
13. `hz_13_wet_queue_braking` (`wolverhampton-test-area`, 34 s) — Lead car brakes hard for queuing traffic.
14. `hz_14_double_hazard_town` (`wolverhampton`, 42 s) — Double hazard: bus pulls out + pedestrian steps out.
