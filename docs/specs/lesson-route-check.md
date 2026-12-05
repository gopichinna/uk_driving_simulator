# Lesson Route Check: Lessons 39–45 (`R65.4`)

Paper play-test of all scenarios and variants in Lessons 39 to 45 against `anchors.json`, `lap.json`, and city pack overlay files (`2026-12-05`).

| Lesson | Course (`anchor`) | `anchor` Valid | In `lap.json` | Taught Feature Present on Pack | Notes |
|---|---|---|---|---|---|
| **39: Mini-roundabouts** | `coventry` (`start`), `ring_road_practice` (`start`), `wolverhampton-test-area` (`start`) | Yes (all 6) | Yes (all 6) | `miniRoundabouts`: 8 (`coventry`), 3 (`ring_road_practice`), 1 (`wolverhampton-test-area`) | All anchors sit on connected `lap.json` routes. |
| **40: Dual carriageways** | `ring_road_practice` (`start`), `dual_carriageway` (`start`) | Yes (all 5) | Yes (`ring_road_practice`), procedural (`dual_carriageway`) | `dual_carriageways`: 441 links (`ring_road_practice`), procedural 2-lane 70 mph (`dual_carriageway`) | Starts on multilane link (`lanesForward >= 2`). |
| **41: People in the road** | `rural_practice` (`start`) | Yes (all 5) | `start` (`l_1064876601_0`) differs from `lap.json` (`l_122683107_0`) | Rural carriageway links + 41 speed zones + pedestrian routes | Valid `start` anchor; `lap.json` uses a separate rural loop. |
| **42: Lights and crossings** | `coventry` (`start`) | Yes (all 5) | Yes (all 5) | `signalled_crossings`: 19 (`coventry`, puffin/toucan) | All scenarios start on connected `lap.json` routes. |
| **43: Bus and cycle lanes** | `wolverhampton` (`start`), `ring_road_practice` (`start`), `coventry` (`start`) | Yes (all 5) | Yes (all 5) | `bus_lanes` / `cycle_lanes`: 7/31 (`wolverhampton`), 7/33 (`ring_road_practice`), 3/6 (`coventry`) | Both bus and cycle lanes present on every target pack. |
| **44: Speed limit changes** | `coventry` (`start`), `ring_road_practice` (`start`), `wolverhampton` (`start`) | Yes (all 5) | Yes (all 5) | `speed_zones`: 194 (`coventry`), 133 (`ring_road_practice`), 111 (`wolverhampton`) | Stepped limit transitions and school zones present. |
| **45: Zebra crossings** | `coventry` (`start`), `ring_road_practice` (`start`), `wolverhampton` (`start`) | Yes (all 5) | Yes (all 5) | `zebra_crossings`: 32 (`coventry`), 5 (`ring_road_practice`), 3 (`wolverhampton`) | Zebra crossings + zig-zags present on all 3 packs. |

**Summary:** `36 / 36` scenario and variant entries across Lessons 39–45 have valid `start` anchors and the taught road features present on their target packs. No data fixes were required.

---

## Lessons 49–51 & Parking Data Coverage (`R70.1`–`R70.2`)

| Pack | `parking_restrictions.json` Entries | Used For |
|---|---|---|
| `birmingham-centre` | **76** | Lesson 49 (`City centre driving`), Lesson 50 (`Mock test C: Birmingham`), Lesson 51 (`Parking and stopping`) |
| `coventry` | **45** | Lesson 51 (`s4_51_cov_zigzag_crossing`) |
| `m54-j2` | **21** | Motorway corridor (not suitable for urban kerbside parking lessons) |
| `wolverhampton`, `wolverhampton-test-area`, `queslett_roundabout`, `suburb_practice`, `rural_practice`, `ring_road_practice` | **0** | **OSM data gap:** 0 kerbside parking restriction tags in current OSM extract, so Lesson 51 uses `birmingham-centre` and `coventry` instead. |
