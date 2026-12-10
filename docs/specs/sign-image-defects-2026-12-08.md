# Sign pictures that are wrong (owner test + visual check, 2026-12-08)

Found by the owner in the app ("which sign means Zebra crossing ahead" showed two identical pictures; "Queues likely" is only a plate) and then checked by Claude by LOOKING at every picture on real contact sheets (`tools/sign-contact-sheet.swift`, see the end). The R99.2 sheets were HTML pages that nobody could look at, so "0 issues" was not true. **Rule: a picture is only checked when someone has actually looked at the PNG next to its name.**

Format: `sign (id part)`: what the picture shows now -> what it must show.

## A. Different signs that share one identical picture (34 groups, 76 signs; found by file hash)
Each group needs a different, correct picture per sign. Where the real UK signs really are identical, keep ONE sign id in quizzes (set `quizExclude: true` on the others) and say why in `sharedImageReason`.
Staggered junction ahead | Staggered junction (left then right); Traffic merges from the left | Slip road merge ahead; Roundabout ahead | Mini-roundabout ahead (warning); Road narrows on both sides | Single-track road ahead; Dual carriageway ends | End of divided highway; Zebra crossing ahead | Pedestrians in road ahead; Children going to or from school | Playground ahead | School crossing patrol ahead; Wild animals (deer) | Migratory or wild fowl; Tunnel ahead | Opening or swing bridge | Tramway crossing; Overhead electric cable | Electrified railway overhead cable; Temporary lane closure | Lane closed ahead (T-bar); Road ahead closed | Temporary uneven road surface | Works traffic crossing; Level crossing 300 | 200 | 100 yards; Flashing red lights: stop | Wig-wag; Level crossing yellow box | Box junction yellow; Pedestrian signal red man | green man; Puffin WAIT box | Puffin crossing; Mandatory variable speed limit | 10 mph; Broken white centre line | lane line | cycle lane line; Solid white edge line | Hard shoulder no stopping; Bus lane boundary | cycle lane line; No through road on left or right | No through route for goods vehicles; Parking place ahead | Electric vehicle charging point; Emergency telephone ahead | Emergency refuge area; Primary route direction | Primary route map-type advance; Motorway advance direction | Motorway exit direction; Motorway exit 300 | 200 | 100 yards; Give way 100 yds plate | Stop 100 yds plate; No vehicles | Play street | No vehicles except for access; With-flow bus lane | Mandatory cycle lane | Bus lane no motorcycles; Contraflow bus lane | Contraflow cycle lane; No stopping (Clearway) | Red route; CPZ entry | Restricted parking zone; School patrol stop | Patrol stop lollipop.

## B. The picture shows a different sign (wrong or the wrong part of the sign)
**Warning signs**
- `QUEUES_LIKELY` "Traffic queues likely ahead": only the small plate "Queues likely" -> the red triangle with the three cars (TSRGD 584), optionally with the plate "Queues likely in peak periods" below it (the real sign is one panel; the owner's photo shows it).
- `TRAFFIC_SIGNALS_AHEAD` "Traffic signals ahead": the plate "Part time signals" -> the red triangle with traffic lights.
- "Low bridge headroom limit ahead": the plate "Overhanging building" -> the low bridge headroom sign.
- "Opening or swing bridge ahead": a tunnel -> the opening-bridge triangle.
- "Tramway crossing ahead": a tunnel -> the tram triangle.
- "Ford or water across road ahead": "Try your brakes" -> the ford / water triangle.
- "Wild animals (deer) ahead" and "Migratory or wild fowl crossing": both a toad -> a deer triangle and a wild-fowl (ducks) triangle.
- "Wild horses or ponies": a horse rider -> wild horses or ponies triangle. "Accompanied horses or ponies": check it matches (shows a horse and cart).
- "Cattle crossing ahead": the plate "When lights show 200 yds" -> the cattle triangle.
- "Cycle route ahead": the plate "Child cycle tests" -> the cyclist triangle.
- "Road works ahead": the plate "Line painting" -> the roadworks (man digging) triangle.
- "Road ahead closed", "Temporary uneven road surface", "Works traffic crossing or exiting": all "SLOW WET TAR". "Temporary ramp ahead": "NO ROAD MARKINGS FOR 2 MILES". Each needs its own correct picture.
- "Level crossing 300, 200, 100 yards ahead": all the same "Drivers of LARGE or SLOW VEHICLES" panel -> the countdown marker boards (three, two, one red diagonal bars) or the correct level-crossing advance signs.
- "Playground ahead" and "School crossing patrol ahead": the children-going-to-school picture -> their own pictures.
**Regulatory and information signs**
- `AHEAD_ONLY` "Ahead only": a LEFT arrow -> an up arrow.
- `END_NO_OVERTAKING`: the STOP POLICE roundel -> the grey circle with two cars and a black diagonal bar.
- `NO_BUSES` "No buses": a grey crossed-out lorry -> no buses (bus in a red circle), or remove the sign if it is not a TSRGD sign.
- `NO_CARAVANS` "No towed caravans": the "No articulated vehicles" sign -> a car pulling a caravan.
- `NO_HORSE_DRAWN` "No horse-drawn vehicles": a rider on a horse -> a horse and cart.
- `BUS_LANE` "With-flow bus lane" and `CONTRAFLOW_BUS_LANE`, `NO_MOTORCYCLES_BUS_LANE`: a bicycle sign -> a bus lane sign with a bus.
- `WIDTH_LIMIT` "Width limit 6 ft 6 in": a lorry with the length arrows (32'6") -> the width limit sign (arrows pointing inwards, 6'6").
- `HOSPITAL_AHEAD` "Hospital ahead (with A&E)": the sign says "No A&E" -> the H sign with A&E (opposite meaning today!).
- `NO_THROUGH_SIDE` "No through road on left or right": an "Escape lane ahead" sign -> the side-road dead-end sign.
- `NO_THROUGH_FOR_HGV`: the escape lane sign -> the correct HGV sign.
- `TAXI_RANK_SIGN` "Taxi rank": a "No stopping except taxis" clearway plate -> a taxi rank sign.
- `BUS_STOP_FLAG` "Bus stop": a "No stopping except buses" plate -> a bus stop sign.
- `EV_CHARGING_SIGN` "Electric vehicle charging point": a plain P sign -> the EV charging sign.
- `PUBLIC_FOOTPATH` "Public footpath or bridleway": a "Public library / Council offices" sign -> a footpath / bridleway sign.
- `SPEED_10` "10 mph speed limit": shows 40 -> 10.
- `MWY_COUNTDOWN_300/200/100` "Motorway exit 300/200/100 yards": a Services panel -> the countdown marker boards with three, two, one diagonal bars.
- `MWY_LANE_GAIN`, `MWY_LANE_DROP`: an A505 panel and an "M1 The North" panel -> lane gain and lane drop signs.
- `PED_RED_MAN`, `PED_GREEN_MAN`: both show the same two dim figures -> one lit red man, one lit green man.
- `PLATE_DISTANCE_200YDS` "200 yds": shows "400 yds". `PLATE_HUMPS_1_MILE` "Humps for 1 mile": shows "Humps for 1/2 mile". `PLATE_STOP_100YDS` "Stop 100 yds": shows a give way triangle.
- `PLAY_STREET_SIGN`, `NO_VEHICLES_EXCEPT_ACCESS`: an empty red circle -> the circle with its plate ("Play street", "Except for access").
- `HARD_SHOULDER_NO_STOP`: a plain road drawing -> the hard shoulder sign or marking.
- `CYCLE_ROUTE_NUMBER`, `HOME_ZONE_END`: check.

## C. Not yet checked
This list covers all 307 signs by eye but only at thumbnail size: after the fixes, someone must look again at the whole set.

## How to look at the pictures
`swiftc -O tools/sign-contact-sheet.swift -o /tmp/sheet` then `/tmp/sheet out.png content/countries/gb/signs "file.png|Name" "file2.png|Name2" ...` makes one PNG sheet (5 across, name under each picture). Open the PNG and read it. If you cannot view images, say so in the report and mark the signs `needsOwnerReview`; do not report "0 issues".


## Status, 2026-12-08 evening (Claude, Hydrogen away for two days)
**Root cause:** `ltl_pipeline/dft_signs.py` looked a diagram up by its base number and, because variants sort first, took the variant (for "543" it took "543.1", the plate, not "543", the sign). The signs.json `tsrgdDiagram` values are also wrong for some signs (Tramway crossing says 529.1, which is the tunnel).
**Fixed (49 signs)** with `tools/fix_sign_images.py` (official DfT pictures from the packs, same licence): Queues likely (triangle plus plate), Traffic signals ahead, Low bridge headroom, Opening bridge, Tramway crossing, Ford, Wild animals (deer), Wild fowl, Wild horses, Accompanied horses, Cattle, Cycle route, Road works, Playground (triangle plus plate), School crossing patrol (triangle plus plate), Pedestrians in road, Zebra crossing, Ahead only, No buses, No towed caravans, No horse-drawn, Width limit, Bus lane, Contraflow bus lane and cycle lane, Cycle lane, No through road (side), Taxi rank, Bus stop, Public footpath, Pedestrian red and green man, Stop 100 yds and Give way 50 yds plates, Play street, No vehicles except access, level crossing and motorway countdown markers, Motorway lane gain and drop, Hospital (renamed "no A&E" because that is what the official picture says), Humps plate (renamed "half a mile"), Temporary ramp, Works exit. All are 64-colour 512 px PNGs.
**Still open (no matching official picture in the packs, or needs a decision):** `ROAD_CLOSED_AHEAD`, `TEMP_UNEVEN_SURFACE` (still "SLOW WET TAR"), `END_NO_OVERTAKING` (shows STOP POLICE), `SPEED_10` (shows 40), `NO_THROUGH_FOR_HGV`, `EV_CHARGING_SIGN` (plain P), `PLATE_DISTANCE_200YDS` (shows 400 yds), `HARD_SHOULDER_NO_STOP`, `MINI_ROUNDABOUT_WARNING` (same as roundabout), `NO_TRAILERS` (same as caravans), `MWY_ADVANCE/EXIT` direction pair, and the other pairs in the 22 groups that still share a picture. The quiz code never puts two look-alike pictures in one question.
