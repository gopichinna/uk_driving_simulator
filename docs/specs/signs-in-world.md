# Signs in the World (R78.4)

## 1. What Unity draws in the 3D world today
Audited `unity/Assets/Editor/ProjectSetup.Wolverhampton.cs`, `ProjectSetup.cs`, and `Scripts/WolverhamptonCourse.cs` (read-only):
- `direction_signs.json` — green/white/blue advance direction boards.
- `speed_signs.json` — circular speed limit signs (`start` and `repeater`, 20–70 mph).
- `warning_signs.json` — currently renders `kind == "school"` triangles/plates only; other kinds are safely ignored until Unity adds meshes.
- `bus_stops.json` — bus stop flags along bus routes.
- `motorway_signs.json` — blue motorway advance/exit boards, 300/200/100 yd countdowns, and orange Emergency Refuge Area signs.
- Road markings & signals — zebra crossings, signalled crossings, and traffic light poles from `roadpack.json` + crossing packs.

## 2. Placed `warning_signs.json` counts after R78.4 pipeline update

| Pack | school | roundabout_ahead | traffic_signals_ahead | give_way | bend_ahead | road_narrows | pedestrians_in_road | cycle_route_ahead | one_way | dual_carriageway_ends | queues_likely | Total |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| `birmingham-centre` | 52 | 13 | 117 | 131 | 25 | 136 | 8 | 0 | 828 | 0 | 11 | 2727 |
| `coventry` | 65 | 27 | 32 | 151 | 71 | 111 | 22 | 0 | 604 | 3 | 3 | 2331 |
| `leeds-centre` | 0 | 4 | 196 | 192 | 47 | 188 | 16 | 0 | 1020 | 4 | 16 | 3554 |
| `queslett_roundabout` | 0 | 3 | 2 | 2 | 1 | 3 | 0 | 0 | 28 | 3 | 1 | 111 |
| `ring_road_practice` | 14 | 4 | 68 | 85 | 52 | 134 | 13 | 0 | 505 | 3 | 19 | 1934 |
| `rural_practice` | 3 | 9 | 0 | 25 | 9 | 6 | 0 | 0 | 33 | 0 | 0 | 210 |
| `suburb_practice` | 17 | 0 | 1 | 36 | 10 | 2 | 0 | 0 | 11 | 0 | 0 | 255 |
| `wolverhampton` | 4 | 2 | 40 | 47 | 27 | 79 | 7 | 0 | 303 | 0 | 7 | 1081 |
| `wolverhampton-test-area` | 26 | 10 | 16 | 34 | 13 | 24 | 0 | 0 | 151 | 11 | 6 | 780 |

## 3. Proposals to teach signs where the learner meets them
1. **Render the 10 new `warning_signs.json` kinds in Unity:** `WolverhamptonCourse` / `ProjectSetup` already loads `warning_signs.json`; mapping `kind` to the corresponding 512px PNG texture from `content/countries/gb/signs/` puts real UK signs at every junction, bend, roundabout, and one-way street.
2. **Trigger sign toast / coach prompt on approach:** When passing a `warning_signs.json` entry within 35 m, Guided Coach (R79.5) can show the sign card and its `whatToDo` line.
3. **Link scenario briefings to nearby signs:** Scenarios on `wolverhampton`, `coventry`, and `suburb_practice` can reference the exact `warning_signs.json` IDs along the route.

## 4. Full 307-sign catalogue OSM placement feasibility

| Sign ID | Name | Category | Placeable from OSM? | OSM tags / data needed |
|---|---|---|---|---|
| `GB.SIGN.STOP` | Stop and give way | regulatory | yes | `highway=give_way/stop/traffic_signals`, `junction=roundabout`, `oneway=yes`, `busway`, `cycleway`, `amenity=school` |
| `GB.SIGN.GIVE_WAY` | Give way | regulatory | yes | `highway=give_way/stop/traffic_signals`, `junction=roundabout`, `oneway=yes`, `busway`, `cycleway`, `amenity=school` |
| `GB.SIGN.GIVE_WAY_ONCOMING` | Give way to oncoming vehicles | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PRIORITY_ONCOMING` | Priority over oncoming vehicles | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.STOP_LINE_SOLID` | Solid white stop line (Stop sign) | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.GIVE_WAY_LINE_BROKEN` | Double broken white give way line | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.GIVE_WAY_TRIANGLE_MARKING` | Give way triangle on road | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.SCHOOL_PATROL_STOP` | Stop for school crossing patrol | officer_signals | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.SPEED_20` | 20 mph speed limit | regulatory | yes | `maxspeed`, `zone:maxspeed`, `traffic_sign=GB:670/671` |
| `GB.SIGN.SPEED_30` | 30 mph speed limit | regulatory | yes | `maxspeed`, `zone:maxspeed`, `traffic_sign=GB:670/671` |
| `GB.SIGN.SPEED_40` | 40 mph speed limit | regulatory | yes | `maxspeed`, `zone:maxspeed`, `traffic_sign=GB:670/671` |
| `GB.SIGN.SPEED_50` | 50 mph speed limit | regulatory | yes | `maxspeed`, `zone:maxspeed`, `traffic_sign=GB:670/671` |
| `GB.SIGN.SPEED_60` | 60 mph speed limit | regulatory | yes | `maxspeed`, `zone:maxspeed`, `traffic_sign=GB:670/671` |
| `GB.SIGN.SPEED_70` | 70 mph speed limit | regulatory | yes | `maxspeed`, `zone:maxspeed`, `traffic_sign=GB:670/671` |
| `GB.SIGN.NATIONAL_SPEED_LIMIT` | National speed limit | regulatory | yes | `maxspeed`, `zone:maxspeed`, `traffic_sign=GB:670/671` |
| `GB.SIGN.ZONE_20` | 20 mph zone entry | regulatory | yes | `maxspeed`, `zone:maxspeed`, `traffic_sign=GB:670/671` |
| `GB.SIGN.ZONE_20_END` | End of 20 mph zone | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.MIN_SPEED_30` | Minimum speed 30 mph | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.AHEAD_ONLY` | Ahead only | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.TURN_LEFT_ONLY` | Turn left only | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.TURN_RIGHT_ONLY` | Turn right only | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.TURN_LEFT_AHEAD` | Turn left ahead | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.TURN_RIGHT_AHEAD` | Turn right ahead | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.KEEP_LEFT` | Keep left | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.KEEP_RIGHT` | Keep right | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PASS_EITHER_SIDE` | Pass either side | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.MINI_ROUNDABOUT_ORDER` | Mini-roundabout | regulatory | yes | `highway=give_way/stop/traffic_signals`, `junction=roundabout`, `oneway=yes`, `busway`, `cycleway`, `amenity=school` |
| `GB.SIGN.ONE_WAY` | One-way traffic | information | yes | `highway=give_way/stop/traffic_signals`, `junction=roundabout`, `oneway=yes`, `busway`, `cycleway`, `amenity=school` |
| `GB.SIGN.NO_ENTRY` | No entry | regulatory | yes | `highway=give_way/stop/traffic_signals`, `junction=roundabout`, `oneway=yes`, `busway`, `cycleway`, `amenity=school` |
| `GB.SIGN.NO_VEHICLES` | No vehicles | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_MOTOR_VEHICLES` | No motor vehicles | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_CARS_MOTORCYCLES` | No cars or motorcycles | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_MOTORCYCLES` | No motorcycles | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_OVERTAKING` | No overtaking | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_RIGHT_TURN` | No right turn | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_LEFT_TURN` | No left turn | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_U_TURNS` | No U-turns | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.END_NO_OVERTAKING` | End of no overtaking zone | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_HGV_OVER_WEIGHT` | No goods vehicles over weight shown | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_BUSES` | No buses | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_CARAVANS` | No towed caravans | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_CYCLING` | No cycling | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_PEDESTRIANS` | No pedestrians | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_HORSE_DRAWN` | No horse-drawn vehicles | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_EXPLOSIVES` | No vehicles carrying explosives | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.WIDTH_LIMIT` | Width limit 6 ft 6 in | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.HEIGHT_LIMIT` | Height limit 14 ft 6 in | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.WEIGHT_LIMIT` | Maximum gross weight 7.5 tonnes | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.BUS_LANE` | With-flow bus lane | regulatory | yes | `highway=give_way/stop/traffic_signals`, `junction=roundabout`, `oneway=yes`, `busway`, `cycleway`, `amenity=school` |
| `GB.SIGN.CONTRAFLOW_BUS_LANE` | Contraflow bus lane | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.CYCLE_LANE` | Mandatory cycle lane | regulatory | yes | `highway=give_way/stop/traffic_signals`, `junction=roundabout`, `oneway=yes`, `busway`, `cycleway`, `amenity=school` |
| `GB.SIGN.CYCLES_ONLY` | Route for pedal cycles only | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.SEGREGATED_CYCLE_PED` | Segregated cycle and pedestrian route | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.SHARED_CYCLE_PED` | Shared cycle and pedestrian route | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.TRAMS_ONLY` | Trams only | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.BUSES_CYCLES_ONLY` | Buses and cycles only | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.END_BUS_LANE` | End of bus lane | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.END_CYCLE_ROUTE` | End of cycle route | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_WAITING` | No waiting | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_STOPPING_CLEARWAY` | No stopping (Clearway) | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.URBAN_CLEARWAY` | Urban clearway | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.RED_ROUTE_NO_STOPPING` | Red route: no stopping | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_LOADING` | No loading | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.CPZ_ENTRY` | Controlled parking zone entry | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.CPZ_END` | Controlled parking zone ends | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.RESTRICTED_PARKING_ZONE` | Restricted parking zone | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.DISABLED_BAY_SIGN` | Disabled badge holders only | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PERMIT_HOLDERS_SIGN` | Permit holders only | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.DOUBLE_YELLOW_LINES` | Double yellow lines | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.SINGLE_YELLOW_LINE` | Single yellow line | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.DOUBLE_RED_LINES` | Double red lines | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.SINGLE_RED_LINE` | Single red line | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.DOUBLE_KERB_BLIPS` | Double yellow kerb blips | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.SINGLE_KERB_BLIP` | Single yellow kerb blip | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.WHITE_PARKING_BAY` | White parking bay marking | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.LOADING_BAY_MARKING` | Loading bay road marking | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.DISABLED_BAY_MARKING` | Disabled bay road marking | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.EV_CHARGING_BAY` | Electric vehicle charging bay | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.BEND_RIGHT` | Sharp bend to the right ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.BEND_LEFT` | Sharp bend to the left ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.DOUBLE_BEND_LEFT` | Double bend first to the left | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.DOUBLE_BEND_RIGHT` | Double bend first to the right | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.CROSSROADS_AHEAD` | Crossroads ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.SIDE_ROAD_RIGHT` | Side road on the right ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.SIDE_ROAD_LEFT` | Side road on the left ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.STAGGERED_JUNCTION` | Staggered junction ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.T_JUNCTION_PRIORITY` | T-junction with priority over right | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.MERGE_FROM_LEFT` | Traffic merges from the left | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.MERGE_INTO_MAIN` | Your lane merges into main carriageway | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.ROUNDABOUT_AHEAD` | Roundabout ahead | warning | yes | `highway=give_way/stop/traffic_signals`, `junction=roundabout`, `oneway=yes`, `busway`, `cycleway`, `amenity=school` |
| `GB.SIGN.ROAD_NARROWS_BOTH` | Road narrows on both sides | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.ROAD_NARROWS_RIGHT` | Road narrows on the right | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.ROAD_NARROWS_LEFT` | Road narrows on the left | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.DUAL_CARRIAGEWAY_ENDS` | Dual carriageway ends ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.TWO_WAY_TRAFFIC_AHEAD` | Two-way traffic straight ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.TWO_WAY_CROSSES_ONE_WAY` | Two-way traffic crosses one-way road | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.STEEP_HILL_DOWN` | Steep hill downwards | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.STEEP_HILL_UP` | Steep hill upwards | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.UNEVEN_ROAD` | Uneven road ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.ROAD_HUMP` | Road hump or humps ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PEDESTRIAN_CROSSING_AHEAD` | Zebra crossing ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.SCHOOL_CHILDREN` | Children going to or from school | warning | yes | `highway=give_way/stop/traffic_signals`, `junction=roundabout`, `oneway=yes`, `busway`, `cycleway`, `amenity=school` |
| `GB.SIGN.PEDESTRIANS_IN_ROAD` | Pedestrians in road ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.ELDERLY_PEDESTRIANS` | Frail or elderly pedestrians likely | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.DISABLED_PEDESTRIANS` | Disabled people likely to cross | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PLAYGROUND_AHEAD` | Playground ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.TRAFFIC_SIGNALS_AHEAD` | Traffic signals ahead | warning | yes | `highway=give_way/stop/traffic_signals`, `junction=roundabout`, `oneway=yes`, `busway`, `cycleway`, `amenity=school` |
| `GB.SIGN.SIGNALS_NOT_IN_USE` | Traffic signals not in use | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.WORDED_SLOW_AHEAD` | Worded warning: SLOW | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.SCHOOL_PATROL_AHEAD` | School crossing patrol ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.CYCLE_ROUTE_AHEAD` | Cycle route ahead | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.HORSES_PONIES` | Wild horses or ponies | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.ACCOMPANIED_HORSES` | Accompanied horses or ponies | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.CATTLE_CROSSING` | Cattle crossing ahead | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.SHEEP_CROSSING` | Sheep on unfenced road ahead | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.WILD_ANIMALS` | Wild animals (deer) ahead | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.WILD_FOWL` | Migratory or wild fowl crossing | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.SLIPPERY_ROAD` | Slippery road ahead | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.FALLING_ROCKS` | Falling or fallen rocks ahead | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.SIDE_WINDS` | Strong side winds likely | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.LOW_FLYING_AIRCRAFT` | Low-flying aircraft or sudden noise | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.QUAYSIDE_RIVER_BANK` | Quayside or unfenced river bank | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.HUMP_BRIDGE` | Hump bridge ahead | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.TUNNEL_AHEAD` | Tunnel ahead | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.LOW_BRIDGE_ARCH` | Low bridge headroom limit ahead | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.LOW_BRIDGE_WIDTH` | Available width at arch bridge | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.OPENING_BRIDGE` | Opening or swing bridge ahead | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.FORD_AHEAD` | Ford or water across road ahead | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.OVERHEAD_CABLE` | Overhead electric cable ahead | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.ICE_SNOWDRIFT` | Risk of ice or snowdrifts | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.QUEUES_LIKELY` | Traffic queues likely ahead | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.OTHER_DANGER` | Other danger ahead (see plate) | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.ROAD_WORKS_AHEAD` | Road works ahead | road_works | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.LOOSE_CHIPPINGS` | Loose chippings on road | road_works | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.TEMP_LANE_CLOSURE` | Temporary lane closure ahead | road_works | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.CONTRAFLOW_AHEAD` | Contraflow ahead | road_works | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.ROAD_CLOSED_AHEAD` | Road ahead closed | road_works | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.TEMP_MAX_SPEED` | Temporary maximum speed advisory | road_works | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.TEMP_UNEVEN_SURFACE` | Temporary uneven road surface | road_works | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.TEMP_RAMP_AHEAD` | Temporary ramp ahead | road_works | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.WORKS_TRAFFIC_EXIT` | Works traffic crossing or exiting | road_works | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.CONVOY_NO_OVERTAKING` | Convoy vehicle: do not overtake | road_works | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.DIVERSION_ARROW` | Diversion route direction arrow | road_works | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.TEMP_KEEP_RIGHT_CHEVRON` | Temporary keep right / left chevron | road_works | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.LC_WITH_BARRIER` | Level crossing with barrier or gate ahead | level_crossings | yes | `railway=level_crossing`, `crossing:barrier`, `crossing:light`, `railway=tram_level_crossing` |
| `GB.SIGN.LC_WITHOUT_BARRIER` | Level crossing without barrier ahead | level_crossings | yes | `railway=level_crossing`, `crossing:barrier`, `crossing:light`, `railway=tram_level_crossing` |
| `GB.SIGN.LC_OPEN_CROSS` | Open level crossing (St Andrew's cross) | level_crossings | yes | `railway=level_crossing`, `crossing:barrier`, `crossing:light`, `railway=tram_level_crossing` |
| `GB.SIGN.LC_COUNTDOWN_300` | Level crossing 300 yards ahead | level_crossings | yes | `railway=level_crossing`, `crossing:barrier`, `crossing:light`, `railway=tram_level_crossing` |
| `GB.SIGN.LC_COUNTDOWN_200` | Level crossing 200 yards ahead | level_crossings | yes | `railway=level_crossing`, `crossing:barrier`, `crossing:light`, `railway=tram_level_crossing` |
| `GB.SIGN.LC_COUNTDOWN_100` | Level crossing 100 yards ahead | level_crossings | yes | `railway=level_crossing`, `crossing:barrier`, `crossing:light`, `railway=tram_level_crossing` |
| `GB.SIGN.TRAMWAY_CROSSING` | Tramway crossing ahead | level_crossings | yes | `railway=level_crossing`, `crossing:barrier`, `crossing:light`, `railway=tram_level_crossing` |
| `GB.SIGN.OVERHEAD_CABLE_PLATE` | Electrified railway overhead cable | level_crossings | yes | `railway=level_crossing`, `crossing:barrier`, `crossing:light`, `railway=tram_level_crossing` |
| `GB.SIGN.LC_TWIN_RED_LIGHTS` | Flashing red lights: stop | level_crossings | yes | `railway=level_crossing`, `crossing:barrier`, `crossing:light`, `railway=tram_level_crossing` |
| `GB.SIGN.LC_KEEP_CLEAR_BOX` | Level crossing yellow box marking | level_crossings | yes | `railway=level_crossing`, `crossing:barrier`, `crossing:light`, `railway=tram_level_crossing` |
| `GB.SIGN.LIGHT_RED` | Traffic light: steady red | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.LIGHT_RED_AMBER` | Traffic light: red and amber together | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.LIGHT_GREEN` | Traffic light: steady green | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.LIGHT_AMBER` | Traffic light: steady amber | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.LIGHT_GREEN_ARROW` | Green filter arrow | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.PED_RED_MAN` | Pedestrian signal: red standing figure | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.PED_GREEN_MAN` | Pedestrian signal: green walking figure | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.PUFFIN_WAIT_BOX` | Puffin or toucan crossing WAIT box | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.CYCLE_TRAFFIC_LIGHT` | Cycle traffic light aspect | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.BUS_SIGNAL_BAR` | Bus priority white bar signal | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.MWY_RED_X` | Motorway Red X: lane closed | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.MWY_AMBER_FLASH` | Flashing amber lights on motorway | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.MWY_MATRIX_SPEED` | Matrix advisory speed limit | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.MWY_MATRIX_CHANGE_LANE` | Matrix lane-change arrow | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.MWY_MATRIX_END` | Motorway restriction ends (END) | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.WIG_WAG_RED` | Wig-wag flashing red lights | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.LANE_OPEN_GREEN_ARROW` | Green downward arrow: lane open | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.LANE_MOVE_WHITE_DIAGONAL` | White diagonal arrow: move lane | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.SMART_MWY_VARIABLE` | Mandatory variable speed limit | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.MWY_FOG_ICE_MATRIX` | Motorway fog or ice matrix warning | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.POLICE_STOP_FRONT` | Police stop signal from the front | officer_signals | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.POLICE_STOP_REAR` | Police stop signal from behind | officer_signals | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.POLICE_STOP_BOTH` | Police stop traffic from front and back | officer_signals | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.POLICE_BECKON_FRONT` | Police beckon traffic on from front | officer_signals | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.POLICE_BECKON_SIDE` | Police beckon traffic on from the side | officer_signals | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.TRAFFIC_OFFICER_STOP` | National Highways traffic officer stop | officer_signals | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.PATROL_STOP_LOLLIPOP` | School crossing patrol stop sign | officer_signals | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.STOP_LINE_LIGHTS` | Solid white stop line (traffic lights) | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.ZEBRA_STRIPES` | Zebra crossing black and white stripes | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.PED_CROSSING_ZIGZAG` | White zig-zag lines at crossing | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.SCHOOL_KEEP_CLEAR_ZIGZAG` | School keep clear yellow zig-zags | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.BOX_JUNCTION_YELLOW` | Box junction yellow criss-cross | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.KEEP_CLEAR_WHITE` | White Keep Clear road marking | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.ASL_CYCLE_BOX` | Advanced stop line (cycle box) | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.GIVE_WAY_CYCLE_TRACK` | Give way to cyclists across side road | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.SPEED_CAMERA_MARKING` | Speed camera calibration marks | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.STOP_WORD_MARKING` | Painted STOP marking on road | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.CENTRE_LINE_BROKEN` | Broken white centre line | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.HAZARD_WARNING_LINE` | Hazard warning centre line | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.DOUBLE_WHITE_BOTH_SOLID` | Double solid white lines | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.DOUBLE_WHITE_SOLID_NEAR` | Double white lines: solid nearest you | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.DOUBLE_WHITE_BROKEN_NEAR` | Double white lines: broken nearest you | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.LANE_LINE_BROKEN` | Broken white lane line | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.EDGE_LINE_SOLID` | Solid white edge line | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.HATCHED_BROKEN_BORDER` | Diagonal hatched area (broken border) | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.HATCHED_SOLID_BORDER` | Diagonal hatched area (solid border) | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.CHEVRON_MARKINGS` | Chevron markings between traffic streams | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.RAISED_RIB_EDGE` | Raised rib edge line (rumble strip) | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.RUMBLE_STRIPS` | Yellow or white rumble strips | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.MINI_ROUNDABOUT_MARKING` | Mini-roundabout white circle marking | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.LANE_ARROW_AHEAD` | Directional lane arrow: ahead | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.LANE_ARROW_TURN` | Directional lane arrow: turn left or right | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.LANE_DROP_ARROW` | Lane drop or merge arrow on road | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.BUS_LANE_SOLID_LINE` | Solid white bus lane boundary line | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.CYCLE_LANE_SOLID_LINE` | Solid white cycle lane line | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.CYCLE_LANE_BROKEN_LINE` | Broken white cycle lane line | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.ROAD_SPEED_ROUNDEL` | Painted speed limit roundel on road | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.ROAD_SLOW_TEXT` | Painted SLOW road marking | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.ROAD_BUS_TAXI_TEXT` | Painted Bus Lane or Taxi text | road_markings | yes with assumptions | `crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry |
| `GB.SIGN.NO_THROUGH_ROAD` | No through road (dead end) | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_THROUGH_SIDE` | No through road on left or right | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.HOSPITAL_AHEAD` | Hospital ahead (with A&E) | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PARKING_BLUE_P` | Parking place ahead | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PARK_AND_RIDE` | Park and Ride facility | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PASSING_PLACE_WHITE` | Passing place on single-track road | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.TAXI_RANK_SIGN` | Taxi rank | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.BUS_STOP_FLAG` | Bus stop | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.HOME_ZONE_ENTRY` | Home zone entry | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.HOME_ZONE_END` | Home zone ends | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.CLEAN_AIR_ZONE` | Clean Air or Congestion Zone | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.SPEED_CAMERA_SIGN` | Speed camera ahead | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.LAYBY_AHEAD` | Lay-by ahead | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.TOURIST_ATTRACTION_BROWN` | Tourist attraction sign | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PICNIC_AREA` | Picnic area ahead | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.EMERGENCY_PHONE_SIGN` | Emergency telephone ahead | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.FUEL_STATION_SIGN` | Fuel or petrol station ahead | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.EV_CHARGING_SIGN` | Electric vehicle charging point | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.CYCLE_ROUTE_NUMBER` | Numbered cycle route sign | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NATIONAL_CYCLE_NET` | National Cycle Network route | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PUBLIC_FOOTPATH` | Public footpath or bridleway | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.RECOMMENDED_CYCLE_ROUTE` | Recommended route for pedal cycles | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PRIMARY_ROUTE_GREEN` | Primary route direction sign (green) | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.PRIMARY_ADVANCE_MAP` | Primary route map-type advance sign | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.NON_PRIMARY_WHITE` | Non-primary route direction (white) | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.LOCAL_DIRECTION_BLUE_BORDER` | Local direction sign (blue border) | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.TOURIST_DIRECTION_BROWN` | Tourist route direction sign (brown) | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.ROUTE_CONFIRMATORY` | Route confirmatory distance sign | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.DIVERSION_SYMBOL` | Emergency diversion route symbol | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.RING_ROAD_SIGN` | Ring road direction sign | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.CITY_CENTRE_SIGN` | Town or city centre direction | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.AIRPORT_SIGN` | Airport direction sign | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.MOTORWAY_START` | Start of motorway | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.MOTORWAY_END` | End of motorway | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.MOTORWAY_ADVANCE_BLUE` | Motorway advance direction sign | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.MOTORWAY_EXIT_BLUE` | Motorway exit direction sign | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.MWY_COUNTDOWN_300` | Motorway exit 300 yards | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.MWY_COUNTDOWN_200` | Motorway exit 200 yards | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.MWY_COUNTDOWN_100` | Motorway exit 100 yards | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.MWY_LANE_GAIN` | Motorway lane gain ahead | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.MWY_LANE_DROP` | Motorway lane drop ahead | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.MWY_SERVICES_AHEAD` | Motorway services ahead | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.EMERGENCY_REFUGE_AREA` | Emergency refuge area (SOS) | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.HARD_SHOULDER_NO_STOP` | Hard shoulder: no stopping except emergency | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.PLATE_DISTANCE_200YDS` | Distance to hazard: 200 yds | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PLATE_FOR_2_MILES` | Distance hazard extends: For 2 miles | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PLATE_ICE_SNOWFLAKE` | Supplementary plate: Ice | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PLATE_HUMPS_1_MILE` | Humps for 1 mile plate | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PLATE_GIVE_WAY_100YDS` | Give way 100 yds plate | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PLATE_STOP_100YDS` | Stop 100 yds plate | warning | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PLATE_EXCEPT_BUSES` | Exemption plate: Except buses | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PLATE_EXCEPT_CYCLES` | Exemption plate: Except cycles | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PLATE_AT_ANY_TIME` | Plate: At any time | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PLATE_TIME_WINDOW` | Time-restricted parking plate | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.L_PLATE` | Learner driver L-plate | vehicle_markings | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.P_PLATE` | Newly qualified P-plate | vehicle_markings | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.D_PLATE` | Learner driver D-plate (Wales) | vehicle_markings | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.BEACON_AMBER` | Flashing amber vehicle beacon | vehicle_markings | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.BEACON_BLUE` | Flashing blue emergency beacon | vehicle_markings | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.BEACON_GREEN` | Flashing green doctor beacon | vehicle_markings | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.REAR_CHEVRON_HEAVY` | Rear marker plates on heavy vehicles | vehicle_markings | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.SLOW_VEHICLE_TRIANGLE` | Slow-moving vehicle red triangle | vehicle_markings | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.SCHOOL_BUS_PLATE` | School bus yellow sign | vehicle_markings | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.ABNORMAL_LOAD_MARKER` | Wide or long abnormal load marker | vehicle_markings | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.WEAK_BRIDGE_WEIGHT` | Weak bridge weight limit | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.AXLE_WEIGHT_LIMIT` | Axle weight limit | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.LENGTH_LIMIT` | Vehicle length limit | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_TRAILERS` | No towed trailers | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.SPEED_10` | 10 mph speed limit | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.SINGLE_TRACK_ROAD` | Single-track road ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PASSING_PLACE_AHEAD` | Passing place sign ahead | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.UNSUITABLE_FOR_HGV` | Unsuitable for heavy goods vehicles | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_THROUGH_FOR_HGV` | No through route for goods vehicles | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.END_DUAL_CARRIAGEWAY_ORDER` | End of divided highway (single ahead) | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PEDESTRIAN_ZONE_ENTRY` | Pedestrian zone entry | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PEDESTRIAN_ZONE_END` | Pedestrian zone ends | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.SCHOOL_STREET_SIGN` | School Street: no motor vehicles | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PLAY_STREET_SIGN` | Play street: access only | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.QUIET_LANE_SIGN` | Quiet lane | information | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.TOUCAN_CROSSING_SIGN` | Toucan crossing (pedestrians and cyclists) | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PEGASUS_CROSSING_SIGN` | Pegasus crossing (horses) | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.PUFFIN_CROSSING_SIGN` | Puffin crossing (sensor controlled) | information | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.CYCLE_CONTRAFLOW` | Contraflow cycle lane in one-way street | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.NO_MOTORCYCLES_BUS_LANE` | Bus lane: no motorcycles | regulatory | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.ROUNDABOUT_MAP_GREEN` | Roundabout map sign (primary route) | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.ROUNDABOUT_MAP_WHITE` | Roundabout map sign (local route) | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.MINI_ROUNDABOUT_WARNING` | Mini-roundabout ahead (warning) | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.SHARP_DEVIATION_CHEVRON` | Sharp deviation of route chevron | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.STAGGERED_LEFT_RIGHT` | Staggered junction (left then right) | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.JUNCTION_ON_BEND` | Side road on a bend ahead | warning | yes with assumptions | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
| `GB.SIGN.MWY_QUEUES_MATRIX` | Motorway matrix: Queues Ahead | traffic_light_signals | yes with assumptions | `highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags |
| `GB.SIGN.SLIP_ROAD_MERGE_SIGN` | Slip road merge ahead | direction_and_motorway | yes with assumptions | `highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction` |
| `GB.SIGN.LANE_CLOSED_T_BAR` | Lane closed ahead (red T-bar) | road_works | no | Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM) |
| `GB.SIGN.NO_VEHICLES_EXCEPT_ACCESS` | No vehicles except for access | regulatory | no | `traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking` |
