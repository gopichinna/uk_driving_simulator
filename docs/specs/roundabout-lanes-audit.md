# Roundabout Lanes Audit

**Generated from:** `content/cities/*/roundabout_lanes.json` + `pipeline/cache/west-midlands-latest.osm.pbf` (`2026-11-28`).  
**Rule reference:** Highway Code Rule 186 (`https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203`).

## Summary per city pack

| Pack | Roundabouts | `osm_turn_lanes` (tag-derived) | `markings_guess` (Rule 186 default) | `destination:lanes` arms | Total entry lanes |
|---|---:|---:|---:|---:|---:|
| `coventry` | 15 | 4 | 60 | 0 | 64 |
| `m54-j2` | 9 | 0 | 36 | 0 | 36 |
| `queslett_roundabout` | 2 | 0 | 8 | 0 | 8 |
| `ring_road_practice` | 3 | 0 | 10 | 0 | 10 |
| `rural_practice` | 3 | 0 | 14 | 0 | 14 |
| `suburb_practice` | 1 | 0 | 5 | 0 | 5 |
| `wolverhampton` | 1 | 0 | 5 | 0 | 5 |
| `wolverhampton-test-area` | 7 | 0 | 29 | 0 | 29 |
| **Total** | **41** | **4** | **167** | **0** | **171** |

Only 4 of 171 entry lanes (all in `coventry`) carry explicit OSM `turn:lanes` tags in `west-midlands-latest.osm.pbf`, and 0 carry `destination:lanes`. The remaining 167 entry lanes use the UK default (`markings_guess`: lane 0 serves exits `[1, 2]`, right-hand lane serves exits `[3..N]`).

---

## Top 10 roundabouts for real-world Street View arrow checks

1. **`coventry` — `rbt_012` (Gosford Street / Lower Ford Street / Sky Blue Way):** 4 ring lanes, 4 exits, 4 entry arms, 6 `markings_guess` lanes. Signalised spiral/multi-lane ring-road junction where painted arrows often override the Rule 186 default.
2. **`m54-j2` — `rbt_003` (Coven Heath Interchange / Stafford Road, A449):** 3 ring lanes, 4 exits, 4 entry arms, 10 `markings_guess` lanes. High-speed motorway/trunk interchange with dedicated left/ahead filter markings.
3. **`m54-j2` — `rbt_002` (Bescot Road / Wood Green Road):** 3 ring lanes, 4 exits, 4 entry arms, 10 `markings_guess` lanes. Multi-lane interchange where middle-lane straight-ahead arrows are common.
4. **`coventry` — `rbt_013` (Radford Road / Upper Well Street):** 2 ring lanes, 4 exits, 5 entry arms, 9 `markings_guess` lanes. Five-arm city ring-road junction with non-uniform exit angles.
5. **`queslett_roundabout` — `rbt_001` (Queslett Road East / Aldridge Road / Bakers Lane):** 2 ring lanes, 4 exits, 4 entry arms, 6 `markings_guess` lanes. Dedicated Lesson 33 roundabout where lane-choice judging is planned next.
6. **`wolverhampton-test-area` — `rbt_003` (Black Country Route):** 2 ring lanes, 4 exits, 4 entry arms, 6 `markings_guess` lanes. Dual-carriageway test-area roundabout on mock test routes.
7. **`rural_practice` — `rbt_002` (Kenilworth Road / Hallmeadow Road):** 2 ring lanes, 4 exits, 4 entry arms, 6 `markings_guess` lanes. Two-lane rural/trunk junction where approach arrows often allow straight-ahead from both lanes.
8. **`coventry` — `rbt_001` (Warwick Road):** 2 ring lanes, 3 exits, 4 entry arms, 6 `markings_guess` lanes. Ring-road entry/exit roundabout on Lesson 32.
9. **`rural_practice` — `rbt_003` (Kenilworth Road / Park Lane):** 2 ring lanes, 2 exits, 3 entry arms, 5 `markings_guess` lanes. Asymmetric 3-arm junction where left/right lane split may differ from standard 4-exit defaults.
10. **`wolverhampton` — `rbt_001` (Wulfruna Street):** 1 ring lane, 5 exits, 5 entry arms, 5 `markings_guess` lanes. Five-exit city-centre roundabout used in Stage 3 / Stage 8 drives.
