# Virtual Driving Test Direction-Sign Audit (R82.2)

Checks sign-following sections (`route 3`) across all 6 mock-test packs against `direction_signs.json`.

| Pack | Sign Route | Decision Points in Sign Section | Existing Direction Signs Nearby (<= 60 m) | Missing Decision Points |
|---|---|---:|---:|---:|
| `wolverhampton` | `wolverhampton_3` | 22 | 10 | 12 |
| `coventry` | `coventry_3` | 36 | 7 | 29 |
| `m54-j2` | `m54-j2_3` | 15 | 0 | 15 |
| `ring_road_practice` | `ring_road_practice_3` | 32 | 6 | 26 |
| `suburb_practice` | `suburb_practice_3` | 38 | 4 | 34 |
| `rural_practice` | `rural_practice_3` | 39 | 0 | 39 |

## Findings

- `wolverhampton`, `coventry`, and `ring_road_practice` already have dense `direction_signs.json` coverage at major junctions.
- `m54-j2` and `rural_practice` currently have `0` entries in `direction_signs.json`, and `suburb_practice` has `16`. On those packs, `signs`-mode routes should fall back to sat-nav or have OSM/synthetic direction signs added before enabling sign-only independent driving.
