# Coventry Pack — QA Report

- **Pack ID:** `coventry` (`content/cities/coventry/`)
- **Nodes:** 2,288 | **Links:** 2,639 | **Signal plans:** 47 | **Crossings:** 196
- **File sizes:** Largest file is `roadpack.json` at ~3.08 MB (all files under the 5 MB limit).
- **Attribution:** © OpenStreetMap contributors (ODbL 1.0).
- **Routes:** `routes.json` includes a 10-minute legal connected mock driving test route covering signals, crossings, ring-road / urban speed changes, and multiple junctions.
- **Start anchor (R45.2):** `start` in `anchors.json` is placed on `l_132750868_0` (Ringway Whitefriars, A4053, `lanesForward: 2`, `speedLimitMph: 40`).

## Bus & Cycle Lanes (R58.2)
- Bus lanes: 3
- Cycle lanes: 6

## Zebra Crossings (R61.2)
- Zebra crossings: 31
- Parallel crossings: 1

## Parking Restrictions (R64.4)
- Tagged links: 42 / 2639 (1.59%)
- Restriction entries: 45
- Coverage note: OSM rarely tags kerbside yellow lines; where untagged, the game can assume no stopping within 10 m of junctions (Rule 243), on crossing zig-zags (Rule 191), and on red/clearway primary arteries.
- World props: street_lights=48, trees=227, crossing_furniture=195, small_furniture=248

## Parked Vehicles (R74.5)
- Vehicles placed: **3579**
## Virtual Test Routes (R82.1)

- `coventry_1` (mixed): **9.09 min** (4784 m, 108 links, E-stop `l_25384744_1`)
- `coventry_2` (mixed): **9.03 min** (6898 m, 90 links, E-stop `l_134921296_0`)
- `coventry_3` (signs): **9.00 min** (5012 m, 180 links, E-stop `l_275580839_2`)
