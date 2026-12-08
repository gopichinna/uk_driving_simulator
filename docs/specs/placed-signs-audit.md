# Placed Signs Audit (R100.4)

- **App maps audited:** 8
- **Distinct signs placed on maps:** 240 of 307 (plus 20 distinct signs in `sign_drives.json`)
- **Missing / invalid signIds or PNGs:** 0
- **Signs on NO map yet:** 67

## Per-Map Summary

| Map | Warning/Regulatory Signs | Speed Signs | Distinct Sign IDs |
|---|---:|---:|---:|
| `wolverhampton` | 1116 (277.5 KB) | 123 (21.2 KB) | 58 |
| `wolverhampton-test-area` | 802 (210.0 KB) | 81 (14.1 KB) | 45 |
| `coventry` | 2375 (609.0 KB) | 390 (66.0 KB) | 58 |
| `ring_road_practice` | 1983 (496.1 KB) | 184 (31.4 KB) | 52 |
| `suburb_practice` | 277 (76.9 KB) | 31 (5.7 KB) | 41 |
| `rural_practice` | 250 (65.2 KB) | 17 (3.4 KB) | 57 |
| `m54-j2` | 33 (8.5 KB) | 10 (2.3 KB) | 37 |
| `queslett_roundabout` | 121 (31.6 KB) | 36 (6.5 KB) | 28 |

## Placement Checks

- **PASS:** Every placed `warning_signs.json`, `speed_signs.json`, and `sign_drives.json` sign ID exists in `signs.json`, has a valid 512 px PNG, and satisfies school-proximity (`<= 150 m`) and speed-limit checks.

## Signs Not Placed on Any Map (67 signs) & Suggested Existing Roads

| Sign ID | Name | Category | Suggested Existing App Map / Road |
|---|---|---|---|
| `GB.SIGN.LIGHT_RED_AMBER` | Traffic light: red and amber together | `traffic_light_signals` | Traffic-light lens/aspect (rendered on signal heads, not separate sign posts) |
| `GB.SIGN.LIGHT_GREEN` | Traffic light: steady green | `traffic_light_signals` | Traffic-light lens/aspect (rendered on signal heads, not separate sign posts) |
| `GB.SIGN.LIGHT_AMBER` | Traffic light: steady amber | `traffic_light_signals` | Traffic-light lens/aspect (rendered on signal heads, not separate sign posts) |
| `GB.SIGN.LIGHT_GREEN_ARROW` | Green filter arrow | `traffic_light_signals` | Traffic-light lens/aspect (rendered on signal heads, not separate sign posts) |
| `GB.SIGN.PED_RED_MAN` | Pedestrian signal: red standing figure | `traffic_light_signals` | Traffic-light lens/aspect (rendered on signal heads, not separate sign posts) |
| `GB.SIGN.PED_GREEN_MAN` | Pedestrian signal: green walking figure | `traffic_light_signals` | Traffic-light lens/aspect (rendered on signal heads, not separate sign posts) |
| `GB.SIGN.PUFFIN_WAIT_BOX` | Puffin or toucan crossing WAIT box | `traffic_light_signals` | Traffic-light lens/aspect (rendered on signal heads, not separate sign posts) |
| `GB.SIGN.CYCLE_TRAFFIC_LIGHT` | Cycle traffic light aspect | `traffic_light_signals` | Traffic-light lens/aspect (rendered on signal heads, not separate sign posts) |
| `GB.SIGN.BUS_SIGNAL_BAR` | Bus priority white bar signal | `traffic_light_signals` | Traffic-light lens/aspect (rendered on signal heads, not separate sign posts) |
| `GB.SIGN.POLICE_STOP_FRONT` | Police stop signal from the front | `officer_signals` | Hand signal by police/patrol (not a fixed roadside post) |
| `GB.SIGN.POLICE_STOP_REAR` | Police stop signal from behind | `officer_signals` | Hand signal by police/patrol (not a fixed roadside post) |
| `GB.SIGN.POLICE_STOP_BOTH` | Police stop traffic from front and back | `officer_signals` | Hand signal by police/patrol (not a fixed roadside post) |
| `GB.SIGN.POLICE_BECKON_FRONT` | Police beckon traffic on from front | `officer_signals` | Hand signal by police/patrol (not a fixed roadside post) |
| `GB.SIGN.POLICE_BECKON_SIDE` | Police beckon traffic on from the side | `officer_signals` | Hand signal by police/patrol (not a fixed roadside post) |
| `GB.SIGN.TRAFFIC_OFFICER_STOP` | National Highways traffic officer stop | `officer_signals` | Hand signal by police/patrol (not a fixed roadside post) |
| `GB.SIGN.PATROL_STOP_LOLLIPOP` | School crossing patrol stop sign | `officer_signals` | Hand signal by police/patrol (not a fixed roadside post) |
| `GB.SIGN.STOP_LINE_LIGHTS` | Solid white stop line (traffic lights) | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.PED_CROSSING_ZIGZAG` | White zig-zag lines at crossing | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.SCHOOL_KEEP_CLEAR_ZIGZAG` | School keep clear yellow zig-zags | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.BOX_JUNCTION_YELLOW` | Box junction yellow criss-cross | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.KEEP_CLEAR_WHITE` | White Keep Clear road marking | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.ASL_CYCLE_BOX` | Advanced stop line (cycle box) | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.GIVE_WAY_CYCLE_TRACK` | Give way to cyclists across side road | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.SPEED_CAMERA_MARKING` | Speed camera calibration marks | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.STOP_WORD_MARKING` | Painted STOP marking on road | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.CENTRE_LINE_BROKEN` | Broken white centre line | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.HAZARD_WARNING_LINE` | Hazard warning centre line | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.DOUBLE_WHITE_BOTH_SOLID` | Double solid white lines | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.DOUBLE_WHITE_SOLID_NEAR` | Double white lines: solid nearest you | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.DOUBLE_WHITE_BROKEN_NEAR` | Double white lines: broken nearest you | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.LANE_LINE_BROKEN` | Broken white lane line | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.EDGE_LINE_SOLID` | Solid white edge line | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.HATCHED_BROKEN_BORDER` | Diagonal hatched area (broken border) | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.HATCHED_SOLID_BORDER` | Diagonal hatched area (solid border) | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.CHEVRON_MARKINGS` | Chevron markings between traffic streams | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.RAISED_RIB_EDGE` | Raised rib edge line (rumble strip) | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.RUMBLE_STRIPS` | Yellow or white rumble strips | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.MINI_ROUNDABOUT_MARKING` | Mini-roundabout white circle marking | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.LANE_ARROW_AHEAD` | Directional lane arrow: ahead | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.LANE_ARROW_TURN` | Directional lane arrow: turn left or right | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.LANE_DROP_ARROW` | Lane drop or merge arrow on road | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.BUS_LANE_SOLID_LINE` | Solid white bus lane boundary line | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.CYCLE_LANE_SOLID_LINE` | Solid white cycle lane line | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.CYCLE_LANE_BROKEN_LINE` | Broken white cycle lane line | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.ROAD_SPEED_ROUNDEL` | Painted speed limit roundel on road | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.ROAD_SLOW_TEXT` | Painted SLOW road marking | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.ROAD_BUS_TAXI_TEXT` | Painted Bus Lane or Taxi text | `road_markings` | Road-surface marking (not a roadside post; taught in signs & markings) |
| `GB.SIGN.PLATE_DISTANCE_200YDS` | Distance to hazard: 200 yds | `warning` | Supplementary sub-plate (paired beneath primary signs) |
| `GB.SIGN.PLATE_FOR_2_MILES` | Distance hazard extends: For 2 miles | `warning` | Supplementary sub-plate (paired beneath primary signs) |
| `GB.SIGN.PLATE_ICE_SNOWFLAKE` | Supplementary plate: Ice | `warning` | Supplementary sub-plate (paired beneath primary signs) |
| `GB.SIGN.PLATE_HUMPS_1_MILE` | Humps for 1 mile plate | `warning` | Supplementary sub-plate (paired beneath primary signs) |
| `GB.SIGN.PLATE_GIVE_WAY_100YDS` | Give way 100 yds plate | `warning` | Supplementary sub-plate (paired beneath primary signs) |
| `GB.SIGN.PLATE_STOP_100YDS` | Stop 100 yds plate | `warning` | Supplementary sub-plate (paired beneath primary signs) |
| `GB.SIGN.PLATE_EXCEPT_BUSES` | Exemption plate: Except buses | `regulatory` | Supplementary sub-plate (paired beneath primary signs) |
| `GB.SIGN.PLATE_EXCEPT_CYCLES` | Exemption plate: Except cycles | `regulatory` | Supplementary sub-plate (paired beneath primary signs) |
| `GB.SIGN.PLATE_AT_ANY_TIME` | Plate: At any time | `regulatory` | Supplementary sub-plate (paired beneath primary signs) |
| `GB.SIGN.PLATE_TIME_WINDOW` | Time-restricted parking plate | `regulatory` | Supplementary sub-plate (paired beneath primary signs) |
| `GB.SIGN.L_PLATE` | Learner driver L-plate | `vehicle_markings` | Vehicle-mounted plate/marker (not a roadside post) |
| `GB.SIGN.P_PLATE` | Newly qualified P-plate | `vehicle_markings` | Vehicle-mounted plate/marker (not a roadside post) |
| `GB.SIGN.D_PLATE` | Learner driver D-plate (Wales) | `vehicle_markings` | Vehicle-mounted plate/marker (not a roadside post) |
| `GB.SIGN.BEACON_AMBER` | Flashing amber vehicle beacon | `vehicle_markings` | Vehicle-mounted plate/marker (not a roadside post) |
| `GB.SIGN.BEACON_BLUE` | Flashing blue emergency beacon | `vehicle_markings` | Vehicle-mounted plate/marker (not a roadside post) |
| `GB.SIGN.BEACON_GREEN` | Flashing green doctor beacon | `vehicle_markings` | Vehicle-mounted plate/marker (not a roadside post) |
| `GB.SIGN.REAR_CHEVRON_HEAVY` | Rear marker plates on heavy vehicles | `vehicle_markings` | Vehicle-mounted plate/marker (not a roadside post) |
| `GB.SIGN.SLOW_VEHICLE_TRIANGLE` | Slow-moving vehicle red triangle | `vehicle_markings` | Vehicle-mounted plate/marker (not a roadside post) |
| `GB.SIGN.SCHOOL_BUS_PLATE` | School bus yellow sign | `vehicle_markings` | Vehicle-mounted plate/marker (not a roadside post) |
| `GB.SIGN.ABNORMAL_LOAD_MARKER` | Wide or long abnormal load marker | `vehicle_markings` | Vehicle-mounted plate/marker (not a roadside post) |
