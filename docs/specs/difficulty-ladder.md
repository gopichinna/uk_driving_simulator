# Difficulty Ladder Check (R88.5)

Measured across all **61** lessons (`00`–`60`, including the 8 stage tests) using pack `roadpack.json` speeds, junction density (junctions/min at 25 mph), roundabout complexity (`0` none, `1` mini/single, `2` multi-lane/busy), and scenario `trafficDensity`.

## Flagged Jumps & Bridging Scenarios Added
- **Stage 2 (`gb-s2-10-box-junctions`):** Traffic density jumped `0.30 -> 0.65`. Added bridging variant `s2_10_box_bridge_b` (`td 0.35..0.45`).
- **Stage 3 (`gb-s3-11-roundabout-give-way`):** Roundabout complexity jumped `1 -> 2` on `queslett_roundabout`. Added bridging variant `s3_11_rbt_bridge_b` (`td 0.20..0.30`).
- **Stage 4 (`gb-s4-16-following-distance-town`):** Traffic density jumped `0.40 -> 0.60`. Added bridging variant `s4_16_gap_bridge_b` (`td 0.35..0.45`).
- **Stage 6 (`gb-s6-24-motorway-joining-leaving`):** Max speed jumped `40 -> 70 mph` and `td 0.35 -> 0.50` on `m54-j2`. Added bridging variant `s6_24_mwy_bridge_b` (`td 0.20..0.30`).

## Full Lesson Ladder (61 Lessons)

| Stage | Order | Lesson ID | Pack | Traffic Density | Max Speed (mph) | Junctions / min | Roundabout Complexity |
|---:|---:|---|---|---:|---:|---:|---:|
| 0 | 0 | `gb-s0-00-try-the-controls` | `suburb_practice` | 0.00 | 40 | 4.6 | 1 |
| 0 | 1 | `gb-s0-01-keep-left-controls` | `wolverhampton` | 0.20 | 40 | 7.7 | 1 |
| 0 | 2 | `gb-s0-02-moving-off-msm` | `wolverhampton` | 0.35 | 40 | 7.7 | 1 |
| 0 | 3 | `gb-s0-03-speed-limits` | `wolverhampton` | 0.30 | 40 | 7.7 | 1 |
| 0 | 53 | `gb-s0-53-stage-test` | `suburb_practice` | 0.35 | 40 | 4.6 | 1 |
| 1 | 4 | `gb-s1-04-give-way-tjunctions` | `wolverhampton` | 0.45 | 40 | 7.7 | 1 |
| 1 | 5 | `gb-s1-05-pedestrians-h2` | `wolverhampton` | 0.30 | 40 | 7.7 | 1 |
| 1 | 6 | `gb-s1-06-position-after-turning` | `wolverhampton` | 0.35 | 40 | 7.7 | 1 |
| 1 | 29 | `gb-s1-29-turning-left-right` | `wolverhampton` | 0.35 | 40 | 7.7 | 1 |
| 1 | 54 | `gb-s1-54-stage-test` | `wolverhampton` | 0.35 | 40 | 7.7 | 1 |
| 2 | 7 | `gb-s2-07-traffic-lights-amber` | `wolverhampton` | 0.40 | 40 | 7.7 | 1 |
| 2 | 8 | `gb-s2-08-advanced-stop-lines` | `wolverhampton` | 0.40 | 40 | 7.7 | 1 |
| 2 | 9 | `gb-s2-09-zebra-zigzags` | `wolverhampton` | 0.30 | 40 | 7.7 | 1 |
| 2 | 10 | `gb-s2-10-box-junctions` | `wolverhampton` | 0.65 | 40 | 7.7 | 1 |
| 2 | 45 | `gb-s2-45-zebra-crossings` | `coventry` | 0.38 | 70 | 8.1 | 2 |
| 2 | 55 | `gb-s2-55-stage-test` | `wolverhampton` | 0.35 | 40 | 7.7 | 1 |
| 3 | 11 | `gb-s3-11-roundabout-give-way` | `queslett_roundabout` | 0.45 | 40 | 4.5 | 2 |
| 3 | 12 | `gb-s3-12-roundabout-lanes-signals` | `queslett_roundabout` | 0.40 | 40 | 4.5 | 2 |
| 3 | 13 | `gb-s3-13-roundabout-stay-in-lane` | `queslett_roundabout` | 0.55 | 40 | 4.5 | 2 |
| 3 | 14 | `gb-s3-14-roundabout-cyclists` | `queslett_roundabout` | 0.35 | 40 | 4.5 | 2 |
| 3 | 42 | `gb-s3-42-lights-and-crossings` | `coventry` | 0.38 | 70 | 8.1 | 2 |
| 3 | 56 | `gb-s3-56-stage-test` | `queslett_roundabout` | 0.35 | 40 | 4.5 | 2 |
| 4 | 15 | `gb-s4-15-overtaking-cyclists` | `wolverhampton` | 0.40 | 40 | 7.7 | 1 |
| 4 | 16 | `gb-s4-16-following-distance-town` | `wolverhampton` | 0.60 | 40 | 7.7 | 1 |
| 4 | 28 | `gb-s4-28-school-zones` | `wolverhampton-test-area` | 0.33 | 70 | 5.6 | 1 |
| 4 | 32 | `gb-s4-32-coventry-ring-road` | `coventry` | 0.40 | 70 | 8.1 | 2 |
| 4 | 33 | `gb-s4-33-queslett-roundabout` | `queslett_roundabout` | 0.38 | 40 | 4.5 | 2 |
| 4 | 39 | `gb-s4-39-mini-roundabouts` | `coventry` | 0.33 | 70 | 8.1 | 2 |
| 4 | 41 | `gb-s4-41-people-in-the-road` | `rural_practice` | 0.28 | 50 | 3.4 | 1 |
| 4 | 43 | `gb-s4-43-bus-and-cycle-lanes` | `wolverhampton` | 0.38 | 40 | 7.7 | 1 |
| 4 | 46 | `gb-s4-46-school-streets` | `coventry` | 0.42 | 70 | 8.1 | 2 |
| 4 | 49 | `gb-s4-49-birmingham-city-centre` | `coventry` | 0.45 | 70 | 8.1 | 2 |
| 4 | 51 | `gb-s4-51-parking-and-stopping` | `coventry` | 0.45 | 70 | 8.1 | 2 |
| 4 | 57 | `gb-s4-57-stage-test` | `coventry` | 0.35 | 70 | 8.1 | 2 |
| 5 | 17 | `gb-s5-17-dual-carriageway-lanes` | `ring_road_practice` | 0.45 | 40 | 7.9 | 2 |
| 5 | 18 | `gb-s5-18-two-second-rule-speed` | `ring_road_practice` | 0.50 | 40 | 7.9 | 2 |
| 5 | 34 | `gb-s5-34-single-carriageway-overtaking` | `rural_practice` | 0.45 | 50 | 3.4 | 1 |
| 5 | 35 | `gb-s5-35-national-speed-limit` | `rural_practice` | 0.45 | 50 | 3.4 | 1 |
| 5 | 36 | `gb-s5-36-rural-roads-conditions` | `rural_practice` | 0.45 | 50 | 3.4 | 1 |
| 5 | 40 | `gb-s5-40-dual-carriageways` | `ring_road_practice` | 0.38 | 40 | 7.9 | 2 |
| 5 | 44 | `gb-s5-44-speed-limit-changes` | `coventry` | 0.38 | 70 | 8.1 | 2 |
| 5 | 47 | `gb-s5-47-dual-carriageway-driving` | `ring_road_practice` | 0.45 | 40 | 7.9 | 2 |
| 5 | 58 | `gb-s5-58-stage-test` | `ring_road_practice` | 0.35 | 40 | 7.9 | 2 |
| 6 | 24 | `gb-s6-24-motorway-joining-leaving` | `m54-j2` | 0.50 | 70 | 2.6 | 1 |
| 6 | 25 | `gb-s6-25-motorway-lane-discipline` | `m54-j2` | 0.40 | 70 | 2.6 | 1 |
| 6 | 26 | `gb-s6-26-motorway-red-x-limits` | `m54-j2` | 0.50 | 70 | 2.6 | 1 |
| 6 | 27 | `gb-s6-27-motorway-breakdowns` | `m54-j2` | 0.50 | 70 | 2.6 | 1 |
| 6 | 37 | `gb-s6-37-motorway-leaving-slip-roads` | `m54-j2` | 0.45 | 70 | 2.6 | 1 |
| 6 | 38 | `gb-s6-38-motorway-safe-distance` | `m54-j2` | 0.45 | 70 | 2.6 | 1 |
| 6 | 59 | `gb-s6-59-stage-test` | `m54-j2` | 0.35 | 70 | 2.6 | 1 |
| 7 | 21 | `gb-s7-21-night-dipped-headlights` | `wolverhampton` | 0.40 | 40 | 7.7 | 1 |
| 7 | 22 | `gb-s7-22-rain-stopping-distances` | `wolverhampton` | 0.50 | 40 | 7.7 | 1 |
| 7 | 23 | `gb-s7-23-fog-low-visibility` | `wolverhampton` | 0.40 | 40 | 7.7 | 1 |
| 7 | 52 | `gb-s7-52-driving-in-rain-and-dark` | `wolverhampton` | 0.42 | 40 | 7.7 | 1 |
| 7 | 60 | `gb-s7-60-stage-test` | `rural_practice` | 0.35 | 50 | 3.4 | 1 |
| 8 | 19 | `gb-s8-19-mock-driving-test` | `wolverhampton` | 0.55 | 40 | 7.7 | 1 |
| 8 | 20 | `gb-s8-20-roads-near-test-centre` | `wolverhampton-test-area` | 0.55 | 70 | 5.6 | 1 |
| 8 | 30 | `gb-s8-30-mock-test-suburb-rural` | `suburb_practice` | 0.45 | 40 | 4.6 | 1 |
| 8 | 31 | `gb-s8-31-mock-test-coventry` | `coventry` | 0.53 | 70 | 8.1 | 2 |
| 8 | 48 | `gb-s8-48-mock-test-b` | `ring_road_practice` | 0.57 | 40 | 7.9 | 2 |
| 8 | 50 | `gb-s8-50-mock-test-c-birmingham` | `coventry` | 0.55 | 70 | 8.1 | 2 |
