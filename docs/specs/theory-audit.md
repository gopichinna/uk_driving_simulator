# Theory Set Audit Report (R76.5 / R81.2)

- **Total questions audited:** 1905 (`content/quizzes/gb/tests` + `content/theory` + `content/lessons/gb/quiz`)
- **Files tidied:** 0 (normalised `topic` to the 14 DVSA topics, balanced answer positions <= 40%, added `difficulty` 1–3)
- **Duplicate question stems across theory sets:** 0

## Counts per DVSA topic (14 real topics)

| Topic | Questions |
|---|---:|
| `alertness` | 49 |
| `attitude` | 36 |
| `safety_and_your_vehicle` | 48 |
| `safety_margins` | 111 |
| `hazard_awareness` | 41 |
| `vulnerable_road_users` | 215 |
| `other_types_of_vehicle` | 41 |
| `vehicle_handling` | 35 |
| `motorway_rules` | 62 |
| `rules_of_the_road` | 454 |
| `road_and_traffic_signs` | 760 |
| `documents` | 12 |
| `incidents_accidents_emergencies` | 34 |
| `vehicle_loading` | 7 |

## Per-file summary

| Set | Questions | Max Answer Slot % | Missing Difficulty | Invalid/Missing Topic |
|---|---:|---:|---:|---:|
| `tests/set-01.json` | 50 | 26% | 0 | 0 |
| `tests/set-02.json` | 50 | 26% | 0 | 0 |
| `tests/set-03.json` | 50 | 26% | 0 | 0 |
| `tests/set-04.json` | 50 | 26% | 0 | 0 |
| `tests/set-05.json` | 50 | 26% | 0 | 0 |
| `tests/set-06.json` | 50 | 26% | 0 | 0 |
| `tests/set-07.json` | 50 | 26% | 0 | 0 |
| `tests/set-08.json` | 50 | 26% | 0 | 0 |
| `tests/set-09.json` | 50 | 26% | 0 | 0 |
| `tests/set-10.json` | 50 | 26% | 0 | 0 |
| `tests/set-11.json` | 50 | 26% | 0 | 0 |
| `tests/set-12.json` | 50 | 26% | 0 | 0 |
| `tests/set-13.json` | 50 | 26% | 0 | 0 |
| `tests/set-14.json` | 50 | 26% | 0 | 0 |
| `tests/set-15.json` | 50 | 26% | 0 | 0 |
| `theory/bus_and_cycle_lanes.json` | 10 | 30% | 0 | 0 |
| `theory/dual_carriageways.json` | 10 | 30% | 0 | 0 |
| `theory/hc_braking_and_lanes.json` | 24 | 25% | 0 | 0 |
| `theory/hc_breakdowns_and_incidents.json` | 22 | 27% | 0 | 0 |
| `theory/hc_carriageways_and_conduct.json` | 22 | 27% | 0 | 0 |
| `theory/hc_crossings_and_trams.json` | 24 | 25% | 0 | 0 |
| `theory/hc_extra_care_and_weather.json` | 22 | 27% | 0 | 0 |
| `theory/hc_fitness_and_docs.json` | 18 | 28% | 0 | 0 |
| `theory/hc_junctions_and_reversing.json` | 18 | 28% | 0 | 0 |
| `theory/hc_motorways.json` | 20 | 25% | 0 | 0 |
| `theory/hc_roads_and_overtaking.json` | 20 | 25% | 0 | 0 |
| `theory/hc_seatbelts_and_lights.json` | 23 | 26% | 0 | 0 |
| `theory/hc_vulnerable_and_cyclists.json` | 22 | 27% | 0 | 0 |
| `theory/hc_waiting_and_parking.json` | 22 | 27% | 0 | 0 |
| `theory/junction_priority.json` | 10 | 30% | 0 | 0 |
| `theory/mini_roundabouts.json` | 10 | 30% | 0 | 0 |
| `theory/motorways.json` | 10 | 30% | 0 | 0 |
| `theory/regulatory_signs.json` | 10 | 30% | 0 | 0 |
| `theory/road_markings.json` | 10 | 30% | 0 | 0 |
| `theory/roundabout_lanes_and_signals.json` | 10 | 30% | 0 | 0 |
| `theory/school_zones_and_pedestrians.json` | 10 | 30% | 0 | 0 |
| `theory/signalled_crossings.json` | 10 | 30% | 0 | 0 |
| `theory/signals_and_signs.json` | 10 | 30% | 0 | 0 |
| `theory/signs_compulsory_lanes_and_routes.json` | 20 | 25% | 0 | 0 |
| `theory/signs_direction_motorway_signs.json` | 24 | 29% | 0 | 0 |
| `theory/signs_direction_primary_and_local.json` | 20 | 30% | 0 | 0 |
| `theory/signs_information_facilities_and_routes.json` | 20 | 25% | 0 | 0 |
| `theory/signs_information_urban_and_zones.json` | 24 | 33% | 0 | 0 |
| `theory/signs_level_crossings.json` | 20 | 30% | 0 | 0 |
| `theory/signs_motorway_and_lane_signals.json` | 20 | 30% | 0 | 0 |
| `theory/signs_no_entry_and_bans.json` | 20 | 25% | 0 | 0 |
| `theory/signs_officer_and_patrol_signals.json` | 14 | 36% | 0 | 0 |
| `theory/signs_parking_lines_and_bays.json` | 20 | 30% | 0 | 0 |
| `theory/signs_parking_waiting_prohibitions.json` | 20 | 25% | 0 | 0 |
| `theory/signs_pedestrian_and_cycle_zones.json` | 20 | 35% | 0 | 0 |
| `theory/signs_priority_and_narrow_roads.json` | 20 | 30% | 0 | 0 |
| `theory/signs_road_markings_across.json` | 20 | 30% | 0 | 0 |
| `theory/signs_road_markings_along.json` | 24 | 25% | 0 | 0 |
| `theory/signs_road_markings_lanes_and_arrows.json` | 20 | 25% | 0 | 0 |
| `theory/signs_road_works_and_temporary.json` | 24 | 33% | 0 | 0 |
| `theory/signs_roundabout_and_junction_signs.json` | 20 | 30% | 0 | 0 |
| `theory/signs_speed_limits.json` | 20 | 25% | 0 | 0 |
| `theory/signs_stop_and_give_way.json` | 16 | 38% | 0 | 0 |
| `theory/signs_supplementary_plates.json` | 20 | 40% | 0 | 0 |
| `theory/signs_traffic_light_signals.json` | 20 | 35% | 0 | 0 |
| `theory/signs_turns_and_direction_orders.json` | 20 | 40% | 0 | 0 |
| `theory/signs_vehicle_and_size_bans.json` | 20 | 35% | 0 | 0 |
| `theory/signs_vehicle_markings.json` | 20 | 35% | 0 | 0 |
| `theory/signs_warning_bends_and_junctions.json` | 24 | 25% | 0 | 0 |
| `theory/signs_warning_bridges_tunnels_water.json` | 20 | 25% | 0 | 0 |
| `theory/signs_warning_cyclists_animals_hazards.json` | 24 | 25% | 0 | 0 |
| `theory/signs_warning_pedestrians_and_schools.json` | 20 | 35% | 0 | 0 |
| `theory/signs_warning_road_layout.json` | 20 | 30% | 0 | 0 |
| `theory/speed_limits_and_zones.json` | 10 | 30% | 0 | 0 |
| `theory/vulnerable_road_users.json` | 10 | 30% | 0 | 0 |
| `theory/warning_signs.json` | 10 | 30% | 0 | 0 |
| `theory/weather_and_night_driving.json` | 10 | 30% | 0 | 0 |
| `quiz/gb-s0-00-try-the-controls.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s0-01-keep-left-controls.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s0-02-moving-off-msm.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s0-03-speed-limits.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s1-04-give-way-tjunctions.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s1-05-pedestrians-h2.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s1-06-position-after-turning.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s1-29-turning-left-right.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s2-07-traffic-lights-amber.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s2-08-advanced-stop-lines.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s2-09-zebra-zigzags.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s2-10-box-junctions.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s2-45-zebra-crossings.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s3-11-roundabout-give-way.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s3-12-roundabout-lanes-signals.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s3-13-roundabout-stay-in-lane.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s3-14-roundabout-cyclists.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s3-42-lights-and-crossings.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s4-15-overtaking-cyclists.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s4-16-following-distance-town.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s4-28-school-zones.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s4-32-coventry-ring-road.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s4-33-queslett-roundabout.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s4-39-mini-roundabouts.json` | 4 | 100% | 0 | 0 |
| `quiz/gb-s4-41-people-in-the-road.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s4-43-bus-and-cycle-lanes.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s4-46-school-streets.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s4-49-birmingham-city-centre.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s4-51-parking-and-stopping.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s5-17-dual-carriageway-lanes.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s5-18-two-second-rule-speed.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s5-34-single-carriageway-overtaking.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s5-35-national-speed-limit.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s5-36-rural-roads-conditions.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s5-40-dual-carriageways.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s5-44-speed-limit-changes.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s5-47-dual-carriageway-driving.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s6-24-motorway-joining-leaving.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s6-25-motorway-lane-discipline.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s6-26-motorway-red-x-limits.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s6-27-motorway-breakdowns.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s6-37-motorway-leaving-slip-roads.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s6-38-motorway-safe-distance.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s7-21-night-dipped-headlights.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s7-22-rain-stopping-distances.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s7-23-fog-low-visibility.json` | 2 | 100% | 0 | 0 |
| `quiz/gb-s7-52-driving-in-rain-and-dark.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s8-19-mock-driving-test.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s8-20-roads-near-test-centre.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s8-30-mock-test-suburb-rural.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s8-31-mock-test-coventry.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s8-48-mock-test-b.json` | 3 | 100% | 0 | 0 |
| `quiz/gb-s8-50-mock-test-c-birmingham.json` | 3 | 100% | 0 | 0 |
