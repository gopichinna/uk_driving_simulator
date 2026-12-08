# Placed Signs Audit (R100.4)

- **App maps audited:** 8
- **Distinct signs placed on maps:** 28 of 307 (plus 0 distinct signs in `sign_drives.json`)
- **Missing / invalid signIds or PNGs:** 0
- **Signs on NO map yet:** 279

## Per-Map Summary

| Map | Warning/Regulatory Signs | Speed Signs | Distinct Sign IDs |
|---|---:|---:|---:|
| `wolverhampton` | 1081 | 123 | 23 |
| `wolverhampton-test-area` | 780 | 81 | 23 |
| `coventry` | 2331 | 390 | 27 |
| `ring_road_practice` | 1934 | 184 | 25 |
| `suburb_practice` | 255 | 31 | 19 |
| `rural_practice` | 210 | 17 | 17 |
| `m54-j2` | 0 | 0 | 0 |
| `queslett_roundabout` | 111 | 36 | 18 |

## Placement Checks

- **PASS:** Every placed `warning_signs.json`, `speed_signs.json`, and `sign_drives.json` sign ID exists in `signs.json`, has a valid 512 px PNG, and satisfies school-proximity (`<= 150 m`) and speed-limit checks.

## Signs Not Placed on Any Map (279 signs) & Suggested Existing Roads

| Sign ID | Name | Category | Suggested Existing App Map / Road |
|---|---|---|---|
| `GB.SIGN.GIVE_WAY_ONCOMING` | Give way to oncoming vehicles | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.PRIORITY_ONCOMING` | Priority over oncoming vehicles | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.STOP_LINE_SOLID` | Solid white stop line (Stop sign) | `road_markings` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.GIVE_WAY_LINE_BROKEN` | Double broken white give way line | `road_markings` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.GIVE_WAY_TRIANGLE_MARKING` | Give way triangle on road | `road_markings` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.SCHOOL_PATROL_STOP` | Stop for school crossing patrol | `officer_signals` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.SPEED_60` | 60 mph speed limit | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NATIONAL_SPEED_LIMIT` | National speed limit | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.ZONE_20` | 20 mph zone entry | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.ZONE_20_END` | End of 20 mph zone | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.MIN_SPEED_30` | Minimum speed 30 mph | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.TURN_LEFT_ONLY` | Turn left only | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.TURN_RIGHT_ONLY` | Turn right only | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.TURN_LEFT_AHEAD` | Turn left ahead | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.TURN_RIGHT_AHEAD` | Turn right ahead | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.KEEP_RIGHT` | Keep right | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.PASS_EITHER_SIDE` | Pass either side | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_VEHICLES` | No vehicles | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_MOTOR_VEHICLES` | No motor vehicles | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_CARS_MOTORCYCLES` | No cars or motorcycles | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_MOTORCYCLES` | No motorcycles | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_OVERTAKING` | No overtaking | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_RIGHT_TURN` | No right turn | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_LEFT_TURN` | No left turn | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_U_TURNS` | No U-turns | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.END_NO_OVERTAKING` | End of no overtaking zone | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_HGV_OVER_WEIGHT` | No goods vehicles over weight shown | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_BUSES` | No buses | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_CARAVANS` | No towed caravans | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_CYCLING` | No cycling | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_PEDESTRIANS` | No pedestrians | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_HORSE_DRAWN` | No horse-drawn vehicles | `regulatory` | `rural_practice` (country lanes, bends, and verges) |
| `GB.SIGN.NO_EXPLOSIVES` | No vehicles carrying explosives | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.WIDTH_LIMIT` | Width limit 6 ft 6 in | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.HEIGHT_LIMIT` | Height limit 14 ft 6 in | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.WEIGHT_LIMIT` | Maximum gross weight 7.5 tonnes | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.BUS_LANE` | With-flow bus lane | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.CONTRAFLOW_BUS_LANE` | Contraflow bus lane | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.CYCLE_LANE` | Mandatory cycle lane | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.CYCLES_ONLY` | Route for pedal cycles only | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.SEGREGATED_CYCLE_PED` | Segregated cycle and pedestrian route | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.SHARED_CYCLE_PED` | Shared cycle and pedestrian route | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.TRAMS_ONLY` | Trams only | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.BUSES_CYCLES_ONLY` | Buses and cycles only | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.END_BUS_LANE` | End of bus lane | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.END_CYCLE_ROUTE` | End of cycle route | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.NO_WAITING` | No waiting | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.NO_STOPPING_CLEARWAY` | No stopping (Clearway) | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.URBAN_CLEARWAY` | Urban clearway | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.RED_ROUTE_NO_STOPPING` | Red route: no stopping | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.NO_LOADING` | No loading | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.CPZ_ENTRY` | Controlled parking zone entry | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.CPZ_END` | Controlled parking zone ends | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.RESTRICTED_PARKING_ZONE` | Restricted parking zone | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.DISABLED_BAY_SIGN` | Disabled badge holders only | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.PERMIT_HOLDERS_SIGN` | Permit holders only | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.DOUBLE_YELLOW_LINES` | Double yellow lines | `road_markings` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.SINGLE_YELLOW_LINE` | Single yellow line | `road_markings` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.DOUBLE_RED_LINES` | Double red lines | `road_markings` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.SINGLE_RED_LINE` | Single red line | `road_markings` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.DOUBLE_KERB_BLIPS` | Double yellow kerb blips | `road_markings` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.SINGLE_KERB_BLIP` | Single yellow kerb blip | `road_markings` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.WHITE_PARKING_BAY` | White parking bay marking | `road_markings` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.LOADING_BAY_MARKING` | Loading bay road marking | `road_markings` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.DISABLED_BAY_MARKING` | Disabled bay road marking | `road_markings` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.EV_CHARGING_BAY` | Electric vehicle charging bay | `road_markings` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.STAGGERED_JUNCTION` | Staggered junction ahead | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.MERGE_FROM_LEFT` | Traffic merges from the left | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.MERGE_INTO_MAIN` | Your lane merges into main carriageway | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.ROAD_NARROWS_RIGHT` | Road narrows on the right | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.ROAD_NARROWS_LEFT` | Road narrows on the left | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.TWO_WAY_TRAFFIC_AHEAD` | Two-way traffic straight ahead | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.TWO_WAY_CROSSES_ONE_WAY` | Two-way traffic crosses one-way road | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.STEEP_HILL_DOWN` | Steep hill downwards | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.STEEP_HILL_UP` | Steep hill upwards | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.UNEVEN_ROAD` | Uneven road ahead | `warning` | `rural_practice` (country lanes, bends, and verges) |
| `GB.SIGN.ROAD_HUMP` | Road hump or humps ahead | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.ELDERLY_PEDESTRIANS` | Frail or elderly pedestrians likely | `warning` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.DISABLED_PEDESTRIANS` | Disabled people likely to cross | `warning` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.PLAYGROUND_AHEAD` | Playground ahead | `warning` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.SIGNALS_NOT_IN_USE` | Traffic signals not in use | `warning` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.WORDED_SLOW_AHEAD` | Worded warning: SLOW | `warning` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.SCHOOL_PATROL_AHEAD` | School crossing patrol ahead | `warning` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.CYCLE_ROUTE_AHEAD` | Cycle route ahead | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.HORSES_PONIES` | Wild horses or ponies | `warning` | `rural_practice` (country lanes, bends, and verges) |
| `GB.SIGN.ACCOMPANIED_HORSES` | Accompanied horses or ponies | `warning` | `rural_practice` (country lanes, bends, and verges) |
| `GB.SIGN.CATTLE_CROSSING` | Cattle crossing ahead | `warning` | `rural_practice` (country lanes, bends, and verges) |
| `GB.SIGN.SHEEP_CROSSING` | Sheep on unfenced road ahead | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.WILD_ANIMALS` | Wild animals (deer) ahead | `warning` | `rural_practice` (country lanes, bends, and verges) |
| `GB.SIGN.WILD_FOWL` | Migratory or wild fowl crossing | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.SLIPPERY_ROAD` | Slippery road ahead | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.FALLING_ROCKS` | Falling or fallen rocks ahead | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.SIDE_WINDS` | Strong side winds likely | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.LOW_FLYING_AIRCRAFT` | Low-flying aircraft or sudden noise | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.QUAYSIDE_RIVER_BANK` | Quayside or unfenced river bank | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.HUMP_BRIDGE` | Hump bridge ahead | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.TUNNEL_AHEAD` | Tunnel ahead | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.LOW_BRIDGE_ARCH` | Low bridge headroom limit ahead | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.LOW_BRIDGE_WIDTH` | Available width at arch bridge | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.OPENING_BRIDGE` | Opening or swing bridge ahead | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.FORD_AHEAD` | Ford or water across road ahead | `warning` | `rural_practice` (country lanes, bends, and verges) |
| `GB.SIGN.OVERHEAD_CABLE` | Overhead electric cable ahead | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.ICE_SNOWDRIFT` | Risk of ice or snowdrifts | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.OTHER_DANGER` | Other danger ahead (see plate) | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.ROAD_WORKS_AHEAD` | Road works ahead | `road_works` | `ring_road_practice` or `m54-j2` (works tapers and temporary limits) |
| `GB.SIGN.LOOSE_CHIPPINGS` | Loose chippings on road | `road_works` | `ring_road_practice` or `m54-j2` (works tapers and temporary limits) |
| `GB.SIGN.TEMP_LANE_CLOSURE` | Temporary lane closure ahead | `road_works` | `ring_road_practice` or `m54-j2` (works tapers and temporary limits) |
| `GB.SIGN.CONTRAFLOW_AHEAD` | Contraflow ahead | `road_works` | `ring_road_practice` or `m54-j2` (works tapers and temporary limits) |
| `GB.SIGN.ROAD_CLOSED_AHEAD` | Road ahead closed | `road_works` | `ring_road_practice` or `m54-j2` (works tapers and temporary limits) |
| `GB.SIGN.TEMP_MAX_SPEED` | Temporary maximum speed advisory | `road_works` | `ring_road_practice` or `m54-j2` (works tapers and temporary limits) |
| `GB.SIGN.TEMP_UNEVEN_SURFACE` | Temporary uneven road surface | `road_works` | `rural_practice` (country lanes, bends, and verges) |
| `GB.SIGN.TEMP_RAMP_AHEAD` | Temporary ramp ahead | `road_works` | `ring_road_practice` or `m54-j2` (works tapers and temporary limits) |
| `GB.SIGN.WORKS_TRAFFIC_EXIT` | Works traffic crossing or exiting | `road_works` | `ring_road_practice` or `m54-j2` (works tapers and temporary limits) |
| `GB.SIGN.CONVOY_NO_OVERTAKING` | Convoy vehicle: do not overtake | `road_works` | `ring_road_practice` or `m54-j2` (works tapers and temporary limits) |
| `GB.SIGN.DIVERSION_ARROW` | Diversion route direction arrow | `road_works` | `ring_road_practice` or `m54-j2` (works tapers and temporary limits) |
| `GB.SIGN.TEMP_KEEP_RIGHT_CHEVRON` | Temporary keep right / left chevron | `road_works` | `ring_road_practice` or `m54-j2` (works tapers and temporary limits) |
| `GB.SIGN.LC_WITH_BARRIER` | Level crossing with barrier or gate ahead | `level_crossings` | `rural_practice` or `suburb_practice` (rail crossing approaches) |
| `GB.SIGN.LC_WITHOUT_BARRIER` | Level crossing without barrier ahead | `level_crossings` | `rural_practice` or `suburb_practice` (rail crossing approaches) |
| `GB.SIGN.LC_OPEN_CROSS` | Open level crossing (St Andrew's cross) | `level_crossings` | `rural_practice` or `suburb_practice` (rail crossing approaches) |
| `GB.SIGN.LC_COUNTDOWN_300` | Level crossing 300 yards ahead | `level_crossings` | `rural_practice` or `suburb_practice` (rail crossing approaches) |
| `GB.SIGN.LC_COUNTDOWN_200` | Level crossing 200 yards ahead | `level_crossings` | `rural_practice` or `suburb_practice` (rail crossing approaches) |
| `GB.SIGN.LC_COUNTDOWN_100` | Level crossing 100 yards ahead | `level_crossings` | `rural_practice` or `suburb_practice` (rail crossing approaches) |
| `GB.SIGN.TRAMWAY_CROSSING` | Tramway crossing ahead | `level_crossings` | `rural_practice` or `suburb_practice` (rail crossing approaches) |
| `GB.SIGN.OVERHEAD_CABLE_PLATE` | Electrified railway overhead cable | `level_crossings` | `rural_practice` or `suburb_practice` (rail crossing approaches) |
| `GB.SIGN.LC_TWIN_RED_LIGHTS` | Flashing red lights: stop | `level_crossings` | `rural_practice` or `suburb_practice` (rail crossing approaches) |
| `GB.SIGN.LC_KEEP_CLEAR_BOX` | Level crossing yellow box marking | `level_crossings` | `rural_practice` or `suburb_practice` (rail crossing approaches) |
| `GB.SIGN.LIGHT_RED` | Traffic light: steady red | `traffic_light_signals` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.LIGHT_RED_AMBER` | Traffic light: red and amber together | `traffic_light_signals` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.LIGHT_GREEN` | Traffic light: steady green | `traffic_light_signals` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.LIGHT_AMBER` | Traffic light: steady amber | `traffic_light_signals` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.LIGHT_GREEN_ARROW` | Green filter arrow | `traffic_light_signals` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.PED_RED_MAN` | Pedestrian signal: red standing figure | `traffic_light_signals` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.PED_GREEN_MAN` | Pedestrian signal: green walking figure | `traffic_light_signals` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.PUFFIN_WAIT_BOX` | Puffin or toucan crossing WAIT box | `traffic_light_signals` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.CYCLE_TRAFFIC_LIGHT` | Cycle traffic light aspect | `traffic_light_signals` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.BUS_SIGNAL_BAR` | Bus priority white bar signal | `traffic_light_signals` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.MWY_RED_X` | Motorway Red X: lane closed | `traffic_light_signals` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.MWY_AMBER_FLASH` | Flashing amber lights on motorway | `traffic_light_signals` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.MWY_MATRIX_SPEED` | Matrix advisory speed limit | `traffic_light_signals` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.MWY_MATRIX_CHANGE_LANE` | Matrix lane-change arrow | `traffic_light_signals` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.MWY_MATRIX_END` | Motorway restriction ends (END) | `traffic_light_signals` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.WIG_WAG_RED` | Wig-wag flashing red lights | `traffic_light_signals` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.LANE_OPEN_GREEN_ARROW` | Green downward arrow: lane open | `traffic_light_signals` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.LANE_MOVE_WHITE_DIAGONAL` | White diagonal arrow: move lane | `traffic_light_signals` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.SMART_MWY_VARIABLE` | Mandatory variable speed limit | `traffic_light_signals` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.MWY_FOG_ICE_MATRIX` | Motorway fog or ice matrix warning | `traffic_light_signals` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.POLICE_STOP_FRONT` | Police stop signal from the front | `officer_signals` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.POLICE_STOP_REAR` | Police stop signal from behind | `officer_signals` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.POLICE_STOP_BOTH` | Police stop traffic from front and back | `officer_signals` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.POLICE_BECKON_FRONT` | Police beckon traffic on from front | `officer_signals` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.POLICE_BECKON_SIDE` | Police beckon traffic on from the side | `officer_signals` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.TRAFFIC_OFFICER_STOP` | National Highways traffic officer stop | `officer_signals` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.PATROL_STOP_LOLLIPOP` | School crossing patrol stop sign | `officer_signals` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.STOP_LINE_LIGHTS` | Solid white stop line (traffic lights) | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.ZEBRA_STRIPES` | Zebra crossing black and white stripes | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.PED_CROSSING_ZIGZAG` | White zig-zag lines at crossing | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.SCHOOL_KEEP_CLEAR_ZIGZAG` | School keep clear yellow zig-zags | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.BOX_JUNCTION_YELLOW` | Box junction yellow criss-cross | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.KEEP_CLEAR_WHITE` | White Keep Clear road marking | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.ASL_CYCLE_BOX` | Advanced stop line (cycle box) | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.GIVE_WAY_CYCLE_TRACK` | Give way to cyclists across side road | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.SPEED_CAMERA_MARKING` | Speed camera calibration marks | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.STOP_WORD_MARKING` | Painted STOP marking on road | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.CENTRE_LINE_BROKEN` | Broken white centre line | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.HAZARD_WARNING_LINE` | Hazard warning centre line | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.DOUBLE_WHITE_BOTH_SOLID` | Double solid white lines | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.DOUBLE_WHITE_SOLID_NEAR` | Double white lines: solid nearest you | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.DOUBLE_WHITE_BROKEN_NEAR` | Double white lines: broken nearest you | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.LANE_LINE_BROKEN` | Broken white lane line | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.EDGE_LINE_SOLID` | Solid white edge line | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.HATCHED_BROKEN_BORDER` | Diagonal hatched area (broken border) | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.HATCHED_SOLID_BORDER` | Diagonal hatched area (solid border) | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.CHEVRON_MARKINGS` | Chevron markings between traffic streams | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.RAISED_RIB_EDGE` | Raised rib edge line (rumble strip) | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.RUMBLE_STRIPS` | Yellow or white rumble strips | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.MINI_ROUNDABOUT_MARKING` | Mini-roundabout white circle marking | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.LANE_ARROW_AHEAD` | Directional lane arrow: ahead | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.LANE_ARROW_TURN` | Directional lane arrow: turn left or right | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.LANE_DROP_ARROW` | Lane drop or merge arrow on road | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.BUS_LANE_SOLID_LINE` | Solid white bus lane boundary line | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.CYCLE_LANE_SOLID_LINE` | Solid white cycle lane line | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.CYCLE_LANE_BROKEN_LINE` | Broken white cycle lane line | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.ROAD_SPEED_ROUNDEL` | Painted speed limit roundel on road | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.ROAD_SLOW_TEXT` | Painted SLOW road marking | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.ROAD_BUS_TAXI_TEXT` | Painted Bus Lane or Taxi text | `road_markings` | `wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes) |
| `GB.SIGN.NO_THROUGH_ROAD` | No through road (dead end) | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.NO_THROUGH_SIDE` | No through road on left or right | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.HOSPITAL_AHEAD` | Hospital ahead (with A&E) | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.PARKING_BLUE_P` | Parking place ahead | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.PARK_AND_RIDE` | Park and Ride facility | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.PASSING_PLACE_WHITE` | Passing place on single-track road | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.TAXI_RANK_SIGN` | Taxi rank | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.BUS_STOP_FLAG` | Bus stop | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.HOME_ZONE_ENTRY` | Home zone entry | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.HOME_ZONE_END` | Home zone ends | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.CLEAN_AIR_ZONE` | Clean Air or Congestion Zone | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.SPEED_CAMERA_SIGN` | Speed camera ahead | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.LAYBY_AHEAD` | Lay-by ahead | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.TOURIST_ATTRACTION_BROWN` | Tourist attraction sign | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.PICNIC_AREA` | Picnic area ahead | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.EMERGENCY_PHONE_SIGN` | Emergency telephone ahead | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.FUEL_STATION_SIGN` | Fuel or petrol station ahead | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.EV_CHARGING_SIGN` | Electric vehicle charging point | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.CYCLE_ROUTE_NUMBER` | Numbered cycle route sign | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.NATIONAL_CYCLE_NET` | National Cycle Network route | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.PUBLIC_FOOTPATH` | Public footpath or bridleway | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.RECOMMENDED_CYCLE_ROUTE` | Recommended route for pedal cycles | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.PRIMARY_ROUTE_GREEN` | Primary route direction sign (green) | `direction_and_motorway` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.PRIMARY_ADVANCE_MAP` | Primary route map-type advance sign | `direction_and_motorway` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.NON_PRIMARY_WHITE` | Non-primary route direction (white) | `direction_and_motorway` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.LOCAL_DIRECTION_BLUE_BORDER` | Local direction sign (blue border) | `direction_and_motorway` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.TOURIST_DIRECTION_BROWN` | Tourist route direction sign (brown) | `direction_and_motorway` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.ROUTE_CONFIRMATORY` | Route confirmatory distance sign | `direction_and_motorway` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.DIVERSION_SYMBOL` | Emergency diversion route symbol | `direction_and_motorway` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.RING_ROAD_SIGN` | Ring road direction sign | `direction_and_motorway` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.CITY_CENTRE_SIGN` | Town or city centre direction | `direction_and_motorway` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.AIRPORT_SIGN` | Airport direction sign | `direction_and_motorway` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.MOTORWAY_START` | Start of motorway | `direction_and_motorway` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.MOTORWAY_END` | End of motorway | `direction_and_motorway` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.MOTORWAY_ADVANCE_BLUE` | Motorway advance direction sign | `direction_and_motorway` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.MOTORWAY_EXIT_BLUE` | Motorway exit direction sign | `direction_and_motorway` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.MWY_COUNTDOWN_300` | Motorway exit 300 yards | `direction_and_motorway` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.MWY_COUNTDOWN_200` | Motorway exit 200 yards | `direction_and_motorway` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.MWY_COUNTDOWN_100` | Motorway exit 100 yards | `direction_and_motorway` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.MWY_LANE_GAIN` | Motorway lane gain ahead | `direction_and_motorway` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.MWY_LANE_DROP` | Motorway lane drop ahead | `direction_and_motorway` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.MWY_SERVICES_AHEAD` | Motorway services ahead | `direction_and_motorway` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.EMERGENCY_REFUGE_AREA` | Emergency refuge area (SOS) | `direction_and_motorway` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.HARD_SHOULDER_NO_STOP` | Hard shoulder: no stopping except emergency | `direction_and_motorway` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.PLATE_DISTANCE_200YDS` | Distance to hazard: 200 yds | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.PLATE_FOR_2_MILES` | Distance hazard extends: For 2 miles | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.PLATE_ICE_SNOWFLAKE` | Supplementary plate: Ice | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.PLATE_HUMPS_1_MILE` | Humps for 1 mile plate | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.PLATE_GIVE_WAY_100YDS` | Give way 100 yds plate | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.PLATE_STOP_100YDS` | Stop 100 yds plate | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.PLATE_EXCEPT_BUSES` | Exemption plate: Except buses | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.PLATE_EXCEPT_CYCLES` | Exemption plate: Except cycles | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.PLATE_AT_ANY_TIME` | Plate: At any time | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.PLATE_TIME_WINDOW` | Time-restricted parking plate | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.L_PLATE` | Learner driver L-plate | `vehicle_markings` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.P_PLATE` | Newly qualified P-plate | `vehicle_markings` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.D_PLATE` | Learner driver D-plate (Wales) | `vehicle_markings` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.BEACON_AMBER` | Flashing amber vehicle beacon | `vehicle_markings` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.BEACON_BLUE` | Flashing blue emergency beacon | `vehicle_markings` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.BEACON_GREEN` | Flashing green doctor beacon | `vehicle_markings` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.REAR_CHEVRON_HEAVY` | Rear marker plates on heavy vehicles | `vehicle_markings` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.SLOW_VEHICLE_TRIANGLE` | Slow-moving vehicle red triangle | `vehicle_markings` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.SCHOOL_BUS_PLATE` | School bus yellow sign | `vehicle_markings` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.ABNORMAL_LOAD_MARKER` | Wide or long abnormal load marker | `vehicle_markings` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.WEAK_BRIDGE_WEIGHT` | Weak bridge weight limit | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.AXLE_WEIGHT_LIMIT` | Axle weight limit | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.LENGTH_LIMIT` | Vehicle length limit | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.NO_TRAILERS` | No towed trailers | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.SPEED_10` | 10 mph speed limit | `regulatory` | `coventry` or `wolverhampton` (urban regulatory zones) |
| `GB.SIGN.SINGLE_TRACK_ROAD` | Single-track road ahead | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.PASSING_PLACE_AHEAD` | Passing place sign ahead | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.UNSUITABLE_FOR_HGV` | Unsuitable for heavy goods vehicles | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.NO_THROUGH_FOR_HGV` | No through route for goods vehicles | `information` | `wolverhampton` or `ring_road_practice` (arterial routes) |
| `GB.SIGN.END_DUAL_CARRIAGEWAY_ORDER` | End of divided highway (single ahead) | `warning` | `rural_practice` or `suburb_practice` (hazard approaches) |
| `GB.SIGN.PEDESTRIAN_ZONE_ENTRY` | Pedestrian zone entry | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.PEDESTRIAN_ZONE_END` | Pedestrian zone ends | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.SCHOOL_STREET_SIGN` | School Street: no motor vehicles | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.PLAY_STREET_SIGN` | Play street: access only | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.QUIET_LANE_SIGN` | Quiet lane | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.TOUCAN_CROSSING_SIGN` | Toucan crossing (pedestrians and cyclists) | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.PEGASUS_CROSSING_SIGN` | Pegasus crossing (horses) | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.PUFFIN_CROSSING_SIGN` | Puffin crossing (sensor controlled) | `information` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.CYCLE_CONTRAFLOW` | Contraflow cycle lane in one-way street | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.NO_MOTORCYCLES_BUS_LANE` | Bus lane: no motorcycles | `regulatory` | `wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings) |
| `GB.SIGN.ROUNDABOUT_MAP_GREEN` | Roundabout map sign (primary route) | `direction_and_motorway` | `queslett_roundabout` or `coventry` (multi-lane / mini roundabouts) |
| `GB.SIGN.ROUNDABOUT_MAP_WHITE` | Roundabout map sign (local route) | `direction_and_motorway` | `queslett_roundabout` or `coventry` (multi-lane / mini roundabouts) |
| `GB.SIGN.MINI_ROUNDABOUT_WARNING` | Mini-roundabout ahead (warning) | `warning` | `queslett_roundabout` or `coventry` (multi-lane / mini roundabouts) |
| `GB.SIGN.SHARP_DEVIATION_CHEVRON` | Sharp deviation of route chevron | `warning` | `queslett_roundabout` or `coventry` (multi-lane / mini roundabouts) |
| `GB.SIGN.STAGGERED_LEFT_RIGHT` | Staggered junction (left then right) | `warning` | `queslett_roundabout` or `coventry` (multi-lane / mini roundabouts) |
| `GB.SIGN.JUNCTION_ON_BEND` | Side road on a bend ahead | `warning` | `queslett_roundabout` or `coventry` (multi-lane / mini roundabouts) |
| `GB.SIGN.MWY_QUEUES_MATRIX` | Motorway matrix: Queues Ahead | `traffic_light_signals` | `m54-j2` (motorway carriageway / gantries / slip roads) |
| `GB.SIGN.SLIP_ROAD_MERGE_SIGN` | Slip road merge ahead | `direction_and_motorway` | `queslett_roundabout` or `coventry` (multi-lane / mini roundabouts) |
| `GB.SIGN.LANE_CLOSED_T_BAR` | Lane closed ahead (red T-bar) | `road_works` | `queslett_roundabout` or `coventry` (multi-lane / mini roundabouts) |
| `GB.SIGN.NO_VEHICLES_EXCEPT_ACCESS` | No vehicles except for access | `regulatory` | `queslett_roundabout` or `coventry` (multi-lane / mini roundabouts) |
