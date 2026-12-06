# rural_practice RoadPack QA

- **Nodes:** 317
- **Links:** 347
- **Schema & integrity:** Verified by `ltl_pipeline.schema` and `test_practice_areas.py` / `test_suburb_practice.py`.

## Zebra Crossings (R61.2)
- Zebra crossings: 1
- Parallel crossings: 0

## Parking Restrictions (R64.4)
- Tagged links: 0 / 347 (0.0%)
- Restriction entries: 0
- Coverage note: OSM rarely tags kerbside yellow lines; where untagged, the game can assume no stopping within 10 m of junctions (Rule 243), on crossing zig-zags (Rule 191), and on red/clearway primary arteries.
- World props: street_lights=35, trees=202, crossing_furniture=11, small_furniture=8

## Parked Vehicles (R74.5)
- Vehicles placed: **1372**
## Virtual Test Routes (R82.1)

- `rural_practice_1` (mixed): **9.13 min** (6073 m, 82 links, E-stop `l_41987465_2`)
- `rural_practice_2` (mixed): **9.02 min** (6216 m, 76 links, E-stop `l_4020606_0`)
- `rural_practice_3` (signs): **9.04 min** (6838 m, 87 links, E-stop `l_4017321_3`)
