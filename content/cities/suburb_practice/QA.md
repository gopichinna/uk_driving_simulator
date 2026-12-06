# suburb_practice RoadPack QA

- **Nodes:** 525
- **Links:** 563
- **Schema & integrity:** Verified by `ltl_pipeline.schema` and `test_practice_areas.py` / `test_suburb_practice.py`.

## Zebra Crossings (R61.2)
- Zebra crossings: 0
- Parallel crossings: 0

## Parking Restrictions (R64.4)
- Tagged links: 0 / 563 (0.0%)
- Restriction entries: 0
- Coverage note: OSM rarely tags kerbside yellow lines; where untagged, the game can assume no stopping within 10 m of junctions (Rule 243), on crossing zig-zags (Rule 191), and on red/clearway primary arteries.
- World props: street_lights=0, trees=13, crossing_furniture=2, small_furniture=11

## Parked Vehicles (R74.5)
- Vehicles placed: **3134**
## Virtual Test Routes (R82.1)

- `suburb_practice_1` (mixed): **9.06 min** (5835 m, 61 links, E-stop `l_86128112_2`)
- `suburb_practice_2` (mixed): **9.01 min** (5798 m, 46 links, E-stop `l_852018217_2`)
- `suburb_practice_3` (signs): **9.15 min** (5892 m, 79 links, E-stop `l_23486317_6`)
