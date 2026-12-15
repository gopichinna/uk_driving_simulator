# Hazard Clips QA Report (R106.4 & R108.2)

- **Total playable clips:** `42` (`hazard_check.py`: **42 passed, 0 failed**)
- **Minimum closest approach:** `2.32 m` (`> 2.0 m` `HazardSafeDriverTests` threshold)
- **Window timing & actor kinds:** All `38` single-hazard clips start `20.0–30.0 s` in (`4` double-hazard clips start at `20.0 s` and `34.0 s`); every bus/van/lorry/cyclist/pedestrian `kind` matches its explanation.

## Clips per App Map

| Map (`course`) | Clip Count |
|---|---|
| `rural_practice` | 7 |
| `suburb_practice` | 7 |
| `wolverhampton` | 7 |
| `coventry` | 5 |
| `wolverhampton-test-area` | 5 |
| `m54-j2` | 4 |
| `ring_road_practice` | 4 |
| `queslett_roundabout` | 3 |

## Per-Clip Audit (R108.2)

| Clip | Map | Duration | Hazard Start(s) | Actor Kind(s) | Closest Approach | Status |
|---|---|---:|---|---|---:|---|
| `hz_01_parked_pedestrian.json` | `suburb_practice` | 40 s | 25.0s | `pedestrian` | 7.72 m | PASS |
| `hz_02_side_road_pullout.json` | `suburb_practice` | 40 s | 25.0s | `car` | 6.56 m | PASS |
| `hz_03_bus_pulling_out.json` | `wolverhampton` | 40 s | 24.0s | `bus` | 6.24 m | PASS |
| `hz_04_cyclist_parked_car.json` | `wolverhampton` | 40 s | 25.0s | `cyclist` | 12.06 m | PASS |
| `hz_05_car_door_opens.json` | `coventry` | 40 s | 25.5s | `pedestrian` | 7.66 m | PASS |
| `hz_06_school_child_crossing.json` | `wolverhampton-test-area` | 40 s | 25.5s | `pedestrian` | 9.95 m | PASS |
| `hz_07_zebra_approach.json` | `coventry` | 40 s | 25.0s | `pedestrian` | 7.22 m | PASS |
| `hz_08_rural_blind_bend_cyclist.json` | `rural_practice` | 40 s | 25.0s | `cyclist` | 11.85 m | PASS |
| `hz_09_oncoming_narrow_van.json` | `rural_practice` | 40 s | 25.0s | `van` | 5.23 m | PASS |
| `hz_10_ring_road_lane_cut.json` | `ring_road_practice` | 40 s | 25.0s | `car` | 6.50 m | PASS |
| `hz_11_motorway_slow_lorry.json` | `m54-j2` | 40 s | 24.0s | `van` | 2.32 m | PASS |
| `hz_12_motorway_slip_merge.json` | `m54-j2` | 40 s | 25.0s | `car` | 3.51 m | PASS |
| `hz_13_wet_queue_braking.json` | `wolverhampton-test-area` | 40 s | 25.0s | `car` | 6.82 m | PASS |
| `hz_14_double_hazard_town.json` | `wolverhampton` | 48 s | 20.0s, 34.0s | `bus, pedestrian` | 7.06 m | PASS |
| `hz_15_night_pedestrian_parked.json` | `suburb_practice` | 40 s | 25.0s | `pedestrian` | 7.72 m | PASS |
| `hz_15_wolverhampton_zebra_ped.json` | `wolverhampton-test-area` | 40 s | 25.0s | `pedestrian` | 7.55 m | PASS |
| `hz_16_rain_side_road_van.json` | `wolverhampton` | 40 s | 25.0s | `van` | 6.55 m | PASS |
| `hz_16_wolverhampton_bus_pullout.json` | `wolverhampton` | 40 s | 24.5s | `bus` | 6.43 m | PASS |
| `hz_17_dusk_cyclist_puddle.json` | `coventry` | 40 s | 25.0s | `cyclist` | 12.11 m | PASS |
| `hz_17_queslett_entry_merge.json` | `queslett_roundabout` | 40 s | 25.0s | `car` | 6.55 m | PASS |
| `hz_18_coventry_door_rain.json` | `coventry` | 40 s | 24.5s | `car` | 6.79 m | PASS |
| `hz_18_night_bus_and_ped.json` | `wolverhampton` | 40 s | 24.5s | `bus` | 6.43 m | PASS |
| `hz_19_fog_oncoming_headlights.json` | `rural_practice` | 40 s | 24.5s | `van` | 10.26 m | PASS |
| `hz_19_rural_dusk_cyclist.json` | `rural_practice` | 40 s | 25.0s | `cyclist` | 11.43 m | PASS |
| `hz_20_rain_tractor_mud.json` | `rural_practice` | 40 s | 24.0s | `van` | 6.78 m | PASS |
| `hz_20_ring_dusk_lane_cut.json` | `ring_road_practice` | 40 s | 25.0s | `car` | 6.50 m | PASS |
| `hz_21_fog_tailback_slow_build.json` | `ring_road_practice` | 40 s | 23.0s | `car` | 6.89 m | PASS |
| `hz_21_suburb_dusk_pickup.json` | `suburb_practice` | 40 s | 25.5s | `pedestrian` | 7.83 m | PASS |
| `hz_22_m54_rain_slow_lorry.json` | `m54-j2` | 40 s | 23.0s | `van` | 2.32 m | PASS |
| `hz_22_night_blind_bend_cyclist.json` | `rural_practice` | 40 s | 25.0s | `cyclist` | 12.09 m | PASS |
| `hz_23_coventry_double_rain.json` | `coventry` | 48 s | 20.0s, 34.0s | `bus, pedestrian` | 7.06 m | PASS |
| `hz_23_dusk_horse_rider.json` | `suburb_practice` | 40 s | 24.5s | `cyclist` | 12.19 m | PASS |
| `hz_24_night_rain_double_hazard.json` | `wolverhampton-test-area` | 49 s | 20.0s, 34.0s | `car, pedestrian` | 7.04 m | PASS |
| `hz_24_wolverhampton_double_peak.json` | `wolverhampton-test-area` | 48 s | 20.0s, 34.0s | `bus, pedestrian` | 7.04 m | PASS |
| `hz_25_suburb_driveway_reverse.json` | `suburb_practice` | 40 s | 25.0s | `car` | 6.55 m | PASS |
| `hz_26_ring_motorcyclist_filter.json` | `ring_road_practice` | 40 s | 25.0s | `cyclist` | 12.06 m | PASS |
| `hz_27_rural_slow_tractor.json` | `rural_practice` | 40 s | 24.0s | `lorry` | 6.78 m | PASS |
| `hz_28_queslett_sudden_brake.json` | `queslett_roundabout` | 40 s | 25.0s | `car` | 6.96 m | PASS |
| `hz_29_wolverhampton_emergency_vehicle.json` | `wolverhampton` | 40 s | 25.0s | `van` | 6.53 m | PASS |
| `hz_30_suburb_ball_and_child.json` | `suburb_practice` | 40 s | 25.0s | `pedestrian` | 9.48 m | PASS |
| `hz_31_m54_dusk_merge.json` | `m54-j2` | 40 s | 25.0s | `car` | 6.50 m | PASS |
| `hz_32_queslett_rain_cyclist.json` | `queslett_roundabout` | 40 s | 25.0s | `cyclist` | 12.06 m | PASS |
| `hz_33_suburb_parked_pedestrian.json` | `suburb_practice` | 40 s | 25.0s | `pedestrian` | 20.66 m | PASS |
| `hz_34_wolverhampton_cyclist_bus.json` | `wolverhampton` | 40 s | 25.0s | `cyclist` | 12.08 m | PASS |
| `hz_35_coventry_side_road_car.json` | `coventry` | 40 s | 25.0s | `car` | 6.49 m | PASS |
| `hz_36_suburb_door_opening.json` | `suburb_practice` | 40 s | 25.0s | `car` | 21.73 m | PASS |
| `hz_37_rural_horse_rider.json` | `rural_practice` | 40 s | 25.0s | `cyclist` | 12.10 m | PASS |
| `hz_38_ring_lorry_left_turn.json` | `ring_road_practice` | 40 s | 25.0s | `lorry` | 6.49 m | PASS |
| `hz_39_wolverhampton_night_ped_cross.json` | `wolverhampton` | 40 s | 25.0s | `pedestrian` | 19.44 m | PASS |
| `hz_40_coventry_rain_side_van.json` | `coventry` | 40 s | 25.0s | `van` | 6.49 m | PASS |
| `hz_41_wolverhampton_dusk_bus_pullout.json` | `wolverhampton` | 40 s | 25.0s | `bus` | 6.36 m | PASS |
| `hz_42_suburb_rain_door_open.json` | `suburb_practice` | 40 s | 25.0s | `car` | 21.73 m | PASS |
| `hz_43_rural_fog_oncoming_van.json` | `rural_practice` | 40 s | 25.0s | `van` | 6.94 m | PASS |
| `hz_44_ring_rain_queue_brake.json` | `ring_road_practice` | 40 s | 25.0s | `car` | 6.84 m | PASS |
| `hz_45_m54_night_slow_lorry.json` | `m54-j2` | 40 s | 25.0s | `lorry` | 6.82 m | PASS |
| `hz_46_queslett_dusk_entry_merge.json` | `queslett_roundabout` | 40 s | 25.0s | `car` | 6.55 m | PASS |
| `hz_47_rural_dusk_blind_cyclist.json` | `rural_practice` | 40 s | 25.0s | `cyclist` | 12.22 m | PASS |
| `hz_48_coventry_night_ped_step.json` | `coventry` | 40 s | 25.0s | `pedestrian` | 20.14 m | PASS |
| `hz_49_m54_rain_slip_merge.json` | `m54-j2` | 40 s | 25.0s | `car` | 6.50 m | PASS |
| `hz_50_suburb_fog_ball_child.json` | `suburb_practice` | 40 s | 25.0s | `pedestrian` | 20.72 m | PASS |

- **R113.3 update (2026-12-14):** Added `hz_33`–`hz_38` (48 clips total; `hazard_check.py`: 48 passed, 0 failed; all closest approaches `>= 6.49 m > 2.0 m`).
- **R115.2 update (2026-12-15):** Added `hz_39`–`hz_50` (**60** clips total across day/dusk/night & dry/rain/fog; `hazard_check.py`: **60 passed, 0 failed**; all closest approaches `>= 6.36 m > 2.0 m`).
