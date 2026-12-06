# RoadPack QA Report: Birmingham City Centre & Ring Road

- **Pack ID:** `birmingham-centre` (format `0.6`)
- **Extract:** `geofabrik west-midlands-latest.osm.pbf` (`2026-12-03T23:00:51Z`)
- **Totals:** 2609 nodes, 2979 links, 450 crossings, 215 turn restrictions

## Links by confidence band
| Band | Count |
|---|---|
| High (>= 0.80) | 1128 |
| Medium (0.50–0.79) | 1090 |
| Low (< 0.50) | 761 |

## Speed limits & crossings
- **Links using default speed limit:** 815 / 2979
- **Crossings with unknown/uncontrolled type:** 376 / 450

## Graph connectivity
- **Connected components:** 14
- **Largest component:** 2579 / 2609 nodes

## Very short links (< 2.0 m)
- **Count:** 45
  - `l_1011012003_7`: 1.63 m
  - `l_10499054_2`: 1.32 m
  - `l_1053883539_1`: 1.74 m
  - `l_120340831_1`: 1.5 m
  - `l_120557203_1`: 1.77 m
  - `l_1227811564_1`: 1.58 m
  - `l_1227811565_4`: 1.71 m
  - `l_1237863511_0`: 1.04 m
  - `l_1350477277_0`: 1.89 m
  - `l_1492534935_0`: 1.86 m
  - `l_1537421688_1`: 1.77 m
  - `l_1538559308_0`: 1.04 m
  - `l_1539486136_0`: 1.64 m
  - `l_1539486137_0`: 0.88 m
  - `l_1540125488_0`: 0.55 m
  - `l_1546139047_0`: 1.49 m
  - `l_1546540475_0`: 1.69 m
  - `l_1547410349_0`: 1.21 m
  - `l_1554887426_1`: 1.96 m
  - `l_1557376971_0`: 1.53 m
  - `l_1558892731_1`: 1.45 m
  - `l_1558892731_2`: 1.89 m
  - `l_163781301_1`: 1.96 m
  - `l_202262773_0`: 0.83 m
  - `l_22870815_3`: 1.7 m
  - `l_23157703_1`: 1.73 m
  - `l_23167222_2`: 1.75 m
  - `l_23363687_2`: 1.44 m
  - `l_245391978_2`: 1.3 m
  - `l_261538660_0`: 1.13 m
  - `l_261538660_1`: 1.74 m
  - `l_28167903_4`: 1.4 m
  - `l_28167903_5`: 1.84 m
  - `l_28167904_3`: 1.43 m
  - `l_28171650_3`: 1.05 m
  - `l_28286879_2`: 1.65 m
  - `l_331770407_1`: 1.51 m
  - `l_372841463_1`: 1.43 m
  - `l_37855392_2`: 1.77 m
  - `l_452444470_1`: 1.56 m
  - `l_452462997_1`: 0.79 m
  - `l_46249149_1`: 1.71 m
  - `l_466127982_2`: 1.84 m
  - `l_632894961_1`: 1.73 m
  - `l_843178523_0`: 1.59 m

## Junction priority & signal plans
- **Junction priority entries:** 1552 (high 255, medium 864, low 433)
- **Inferred signal plans:** 225

| controlledBy | Count |
|---|---|
| `give_way` | 155 |
| `roundabout` | 52 |
| `signals` | 223 |
| `stop` | 48 |
| `uncontrolled` | 1074 |

## Width & sidewalk coverage
- **Tagged carriageway width:** 39 / 2979 (rest estimated at 3.25 m/lane)
- **Tagged sidewalk:** 679 / 2979 (rest inferred from roadClass)

## Buildings
- **Total buildings (>= 15 m²):** 1868
- **Height sources:** tagged=232, levels=446, default=1190

## Main AI network (strongly connected)
- **Main network:** 2085 links, 1740 nodes
- **Excluded dead-end / disconnected links:** 894 / 2979
- **Spawn points:** 12

## Lane connections
- **Total lane connections:** 1411 (high 88, medium 1323, low 0)

## Links under 10 m (after degree-2 merging)
- **Count:** 925 / 2979 total links
  - `l_10059520_0` (2.67 m): between `junction` and `junction`
  - `l_10059521_1` (2.85 m): between `crossing` and `crossing`
  - `l_10059521_2` (6.87 m): between `crossing` and `end`
  - `l_10059524_2` (6.53 m): between `junction` and `junction`
  - `l_10059527_1` (5.81 m): between `crossing` and `crossing`
  - `l_10059527_2` (8.0 m): between `crossing` and `junction`
  - `l_10063222_0` (6.82 m): between `junction` and `junction`
  - `l_10063626_1` (6.58 m): between `junction` and `junction`
  - `l_1010761557_3` (4.23 m): between `junction` and `junction`
  - `l_1011012003_0` (3.25 m): between `junction` and `junction`
  - `l_1011012003_1` (6.64 m): between `junction` and `junction`
  - `l_1011012003_14` (2.98 m): between `crossing` and `end`
  - `l_1011012003_15` (5.6 m): between `end` and `junction`
  - `l_1011012003_2` (5.46 m): between `junction` and `junction`
  - `l_1011012003_4` (2.8 m): between `junction` and `junction`
  - `l_1011012003_6` (3.89 m): between `crossing` and `end`
  - `l_1011012003_7` (1.63 m): between `end` and `junction`
  - `l_1011012003_8` (5.05 m): between `junction` and `junction`
  - `l_1011012003_9` (7.3 m): between `junction` and `end`
  - `l_1011012004_2` (2.37 m): between `end` and `end`

## Zebra Crossings (R61.2)
- Zebra crossings: 5
- Parallel crossings: 0

## Parking Restrictions (R64.4)
- Tagged links: 76 / 2979 (2.55%)
- Restriction entries: 76
- Coverage note: OSM rarely tags kerbside yellow lines; where untagged, the game can assume no stopping within 10 m of junctions (Rule 243), on crossing zig-zags (Rule 191), and on red/clearway primary arteries.
- World props: street_lights=60, trees=1200, crossing_furniture=440, small_furniture=629

## Parked Vehicles (R74.5)
- Vehicles placed: **3537**
