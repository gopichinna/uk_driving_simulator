# Queslett / Aldridge Road Roundabout Pack — QA Report

- **Pack ID:** `queslett_roundabout`
- **Status:** **Not yet playable in-game** — `TwoLaneRoundabout` in `core/Sim.Core/TwoLaneRoundabout.cs` currently hardcodes symmetric 90° 4-arm bearings (`0, 90, 180, 270`) and 2-in/2-out arms; this pack will become playable once Claude extends `TwoLaneRoundabout` for asymmetric 4-exit geometry and 1-lane exit arms (`Bakers Lane`, `Aldridge Road`).
- **Source:** OpenStreetMap (`west-midlands-latest.osm.pbf`, ODbL © OpenStreetMap contributors), centred at `52.565552, -1.885967`.
- **Size:** All files combined are well under 5 MB.
- **Contents:** `roadpack.json` (97 nodes, 116 links, 70 `laneConnections`), `buildings.json`, `roundabout_furniture.json`, `routes.json` (3 legal connected routes covering 3 different exits).
- Lane-change tapers: 0 of 54 entries (lane_drop=0, lane_gain=0, slip_merge=0, slip_diverge=0)
- Slip-road joins: 0 (merge=0, diverge=0)
- Furniture: direction_signs=14, speed_signs=40, street_names=66, bus_stops=5, warning_signs=0, pois=5, anchors=1
- World props: street_lights=169, trees=109, crossing_furniture=2, small_furniture=3

## Bus & Cycle Lanes (R58.2)
- Bus lanes: 0
- Cycle lanes: 0

## Zebra Crossings (R61.2)
- Zebra crossings: 0
- Parallel crossings: 0
