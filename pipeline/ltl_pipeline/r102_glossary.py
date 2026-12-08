# ruff: noqa: E501
"""Generate and validate content/countries/gb/glossary.json (150 entries) + en-XA (R102.1)."""

from __future__ import annotations

import json
import re
from typing import Any

import jsonschema

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.readability import (
    check_text_readability,
    extract_glossary_abbreviations,
    load_banned_phrases,
)
from ltl_pipeline.schema import REPO_ROOT

OUT_EN = REPO_ROOT / "content" / "countries" / "gb" / "glossary.json"
OUT_XA = REPO_ROOT / "content" / "countries" / "gb" / "glossary.en-XA.json"
SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "glossary.v0.schema.json"
HC_RULES_PATH = REPO_ROOT / "content" / "countries" / "gb" / "hc_rules.json"
SIGNS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
GLOSSARY_STRINGS_PATH = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "glossary.json"


def _e(
    eid: str,
    term: str,
    meaning: str,
    example: str,
    hc_rules: list[str] | None = None,
    sign_ids: list[str] | None = None,
) -> dict[str, Any]:
    row: dict[str, Any] = {"id": eid, "term": term, "meaning": meaning, "example": example}
    if hc_rules:
        row["hcRules"] = hc_rules
    if sign_ids:
        row["signIds"] = sign_ids
    return row


ENTRIES: list[dict[str, Any]] = [
    # 1. Road and junction words (50)
    _e("carriageway", "Carriageway", "The paved part of a road where vehicles drive, excluding verges and pavements.", "Keep left on a two-way carriageway unless overtaking.", ["Rule 137"], ["GB.SIGN.DUAL_CARRIAGEWAY_ENDS"]),
    _e("dual_carriageway", "Dual carriageway", "A road with a central barrier or grass strip separating opposite directions of traffic.", "Wait in the gap only if your car fits safely.", ["Rule 137"], ["GB.SIGN.DUAL_CARRIAGEWAY_ENDS"]),
    _e("central_reservation", "Central reservation", "The grass or barrier strip separating opposite traffic on a dual carriageway or motorway.", "Never cross a central reservation at a closed gap.", ["Rule 137"]),
    _e("hard_shoulder", "Hard shoulder", "An emergency lane at the left edge of a motorway for breakdowns only.", "Stop on the hard shoulder only in an emergency.", ["Rule 264", "Rule 277"]),
    _e("slip_road", "Slip road", "A joining or leaving lane linking a motorway or dual carriageway to another road.", "Match traffic speed on the slip road before merging.", ["Rule 259", "Rule 273"], ["GB.SIGN.SLIP_ROAD_MERGE_SIGN"]),
    _e("filter_lane", "Filter lane", "An extra lane marked for traffic turning left or right at a junction.", "Move into the right filter lane before the traffic lights.", ["Rule 177"]),
    _e("box_junction", "Box junction", "Yellow criss-cross road markings at busy junctions that you must not stop inside.", "Wait behind the box until your exit road is clear.", ["Rule 174"], ["GB.SIGN.BOX_JUNCTION_YELLOW"]),
    _e("mini_roundabout", "Mini-roundabout", "A small junction with a painted white circle in the centre that you drive around.", "Give way to traffic from your right at mini-roundabouts.", ["Rule 188"]),
    _e("pelican_crossing", "Pelican crossing", "A light-controlled pedestrian crossing with a flashing amber phase after red.", "Wait on flashing amber if anyone is still crossing.", ["Rule 196"], ["GB.SIGN.PEDESTRIAN_CROSSING_AHEAD"]),
    _e("puffin_crossing", "Puffin crossing", "A pedestrian crossing with sensors that keeps traffic red until walkers finish crossing.", "Stop at the white line when the puffin light turns red.", ["Rule 196"], ["GB.SIGN.PUFFIN_WAIT_BOX"]),
    _e("toucan_crossing", "Toucan crossing", "A wide signal crossing shared by both pedestrians and cyclists.", "Watch for cyclists riding across a toucan crossing.", ["Rule 196"]),
    _e("pegasus_crossing", "Pegasus crossing", "A signal-controlled crossing with high buttons designed for horse riders.", "Stop well back at a pegasus crossing so horses stay calm.", ["Rule 196"]),
    _e("zebra_crossing", "Zebra crossing", "Black and white road stripes with flashing amber beacons where pedestrians have priority.", "Slow down early when someone waits by a zebra crossing.", ["Rule 195"], ["GB.SIGN.BEACON_AMBER"]),
    _e("zig_zag_lines", "Zig-zag lines", "Wavy white or yellow lines near crossings or schools banning parking and overtaking.", "Never overtake the lead car inside zebra zig-zag lines.", ["Rule 191"], ["GB.SIGN.PED_CROSSING_ZIGZAG"]),
    _e("hatched_markings", "Hatched markings", "Diagonal white stripes painted on the road to separate traffic lanes or protect turns.", "Avoid entering hatched areas bordered by a solid white line.", ["Rule 130"], ["GB.SIGN.HATCHED_SOLID_BORDER"]),
    _e("red_route", "Red route", "A busy city road with red kerb lines where stopping is strictly banned.", "Do not stop to drop off passengers on a double red line.", ["Rule 247"], ["GB.SIGN.RED_ROUTE_NO_STOPPING"]),
    _e("clearway", "Clearway", "A stretch of road where stopping on the carriageway is prohibited at all times.", "Keep driving past a clearway sign; never pull up there.", ["Rule 240"], ["GB.SIGN.NO_STOPPING_CLEARWAY"]),
    _e("bus_gate", "Bus gate", "A short road section open only to buses, taxis, and authorised vehicles.", "Check blue signs early so you do not enter a bus gate.", ["Rule 141"]),
    _e("contraflow", "Contraflow", "A temporary layout where traffic travels in the opposite direction to normal.", "Expect oncoming traffic on your right through roadworks contraflow.", ["Rule 288"], ["GB.SIGN.CONTRAFLOW_BUS_LANE"]),
    _e("give_way", "Give way", "Slow down and stop if needed so priority traffic can pass safely.", "Yield to traffic on the major road at a give way line.", ["Rule 172"], ["GB.SIGN.GIVE_WAY"]),
    _e("priority", "Priority", "The right to proceed before another road user under Highway Code rules.", "Traffic already on a roundabout has priority over joining cars.", ["Rule 185"]),
    _e("right_of_way", "Right of way", "A common phrase for priority; nobody should force another driver to brake.", "Even when you have priority, watch for drivers pulling out.", ["Rule 146"]),
    _e("single_carriageway", "Single carriageway", "A road with no central barrier separating traffic moving in opposite directions.", "The national speed limit for cars here is 60 mph.", ["Rule 124"]),
    _e("motorway", "Motorway", "A high-speed multi-lane road restricted to motor vehicles over 50 cc.", "Learners may drive on motorways only with an approved instructor.", ["Rule 253"]),
    _e("smart_motorway", "Smart motorway", "A motorway using overhead signs to set limits and open or close lanes.", "Never drive in a lane marked with a red X sign.", ["Rule 258"]),
    _e("gantry", "Gantry", "An overhead bridge carrying motorway direction signs and variable speed signals.", "Read every gantry signal early to spot lane closures.", ["Rule 258"]),
    _e("emergency_area", "Emergency area", "An orange-surfaced refuge bay beside a motorway without a full hard shoulder.", "Use an emergency area if your car breaks down on a smart motorway.", ["Rule 277"]),
    _e("roundabout", "Roundabout", "A circular junction where UK traffic travels clockwise around a central island.", "Look right before entering and signal left before your exit.", ["Rule 185"], ["GB.SIGN.ROUNDABOUT_AHEAD"]),
    _e("t_junction", "T-junction", "A three-way junction where a minor road meets a through road at right angles.", "Check both ways carefully before emerging from a T-junction.", ["Rule 172"]),
    _e("staggered_junction", "Staggered junction", "Two opposite side roads joining a main road slightly offset from each other.", "Watch for cars turning across you at a staggered junction.", ["Rule 170"], ["GB.SIGN.STAGGERED_JUNCTION"]),
    _e("crossroads", "Crossroads", "A four-way junction where two roads cross each other.", "Check all four arms for turning vehicles at unmarked crossroads.", ["Rule 170"], ["GB.SIGN.CROSSROADS_AHEAD"]),
    _e("unmarked_junction", "Unmarked junction", "A junction with no stop or give way signs or painted road lines.", "Approach slowly because no road user has automatic priority here.", ["Rule 176"]),
    _e("stop_line", "Stop line", "A solid white line across your lane paired with an octagonal red Stop sign.", "Bring all wheels to a full stop behind the stop line.", ["Rule 171"], ["GB.SIGN.STOP"]),
    _e("give_way_line", "Give way line", "Double broken white lines across your lane at a junction or roundabout.", "Slow down and be ready to stop at the give way line.", ["Rule 172"]),
    _e("asl", "Advanced stop line", "A painted box ahead of the main traffic light line reserved for cyclists.", "Stop behind the first line at red so cyclists stay safe.", ["Rule 178"], ["GB.SIGN.ASL_CYCLE_BOX"]),
    _e("bus_lane", "Bus lane", "A lane marked for buses, cycles, and sometimes taxis during signed hours.", "Check the blue time plate before driving in a bus lane.", ["Rule 141"]),
    _e("cycle_lane", "Cycle lane", "A road lane marked for bicycles with a solid or broken white line.", "Never drive or park inside a solid-line cycle lane.", ["Rule 140"]),
    _e("school_zone", "School zone", "A street near a school often marked with 20 mph limits and zig-zags.", "Expect children crossing near parked cars during school times.", ["Rule 208"], ["GB.SIGN.SCHOOL_CHILDREN"]),
    _e("yellow_lines", "Yellow lines", "Single or double yellow kerb lines showing waiting and parking rules.", "Double yellow lines ban waiting at any time unless signed.", ["Rule 238"], ["GB.SIGN.DOUBLE_YELLOW_LINES"]),
    _e("kerb", "Kerb", "The raised stone edge separating the road carriageway from the pavement.", "Pull up smoothly close to the kerb without touching it.", ["Rule 239"]),
    _e("verge", "Verge", "The grass or earth strip beside a rural road where no pavement exists.", "Slow down on narrow lanes in case walkers step onto the verge.", ["Rule 154"]),
    _e("passing_place", "Passing place", "A widened bay on a single-track road used to let vehicles pass safely.", "Wait opposite a passing place if it is on your right.", ["Rule 155"], ["GB.SIGN.PASSING_PLACE_AHEAD"]),
    _e("level_crossing", "Level crossing", "A place where a road crosses a railway line with lights or barriers.", "Stop immediately when the twin red lights start flashing.", ["Rule 291"]),
    _e("tramway", "Tramway", "Road lanes with rails used by trams, which cannot steer around you.", "Never park across tram rails or cut ahead of a tram.", ["Rule 300"], ["GB.SIGN.TRAMWAY_CROSSING"]),
    _e("one_way_street", "One-way street", "A road where traffic may travel in one signed direction only.", "Position on the right when turning right from a one-way street.", ["Rule 143"]),
    _e("no_entry", "No entry", "A red circle with a white bar forbidding vehicles from entering ahead.", "Never turn into a street marked with a No Entry sign.", ["Rule 144"], ["GB.SIGN.NO_ENTRY"]),
    _e("cul_de_sac", "Cul-de-sac", "A dead-end street with no through exit for motor vehicles.", "Look for turning space before driving down a narrow cul-de-sac.", ["Rule 201"], ["GB.SIGN.NO_THROUGH_ROAD"]),
    _e("pedestrian_zone", "Pedestrian zone", "A town area closed to motor vehicles during posted hours.", "Check entry times before driving into a pedestrian zone.", ["Rule 144"]),
    _e("traffic_calming", "Traffic calming", "Road humps, chicanes, or narrowings built to keep vehicle speeds low.", "Slow smoothly before speed humps instead of braking hard late.", ["Rule 153"]),
    _e("crawler_lane", "Crawler lane", "An extra uphill lane on steep hills for slow heavy vehicles.", "Use the left crawler lane if your vehicle is climbing slowly.", ["Rule 136"]),
    # 2. Vehicle and driver words (45)
    _e("nearside", "Nearside", "The side of a car nearest the kerb, which is the left in the UK.", "Keep near the nearside when driving normally on two-way roads.", ["Rule 160"]),
    _e("offside", "Offside", "The side of a car nearest the centre line (right side in the UK).", "Check your offside blind spot before pulling away from a kerb.", ["Rule 159"]),
    _e("blind_spot", "Blind spot", "Areas beside and behind your car that mirrors cannot show.", "Look over your shoulder before changing lanes on a dual carriageway.", ["Rule 159"]),
    _e("msm", "MSM routine", "Mirrors, Signal, Manoeuvre: the safety check used before changing speed or path.", "Use MSM early before every turn, lane change, or stop.", ["Rule 159"]),
    _e("psl", "PSL routine", "Position, Speed, Look: how to set up safely when approaching a junction.", "Select the right lane and slow down before looking to emerge.", ["Rule 170"]),
    _e("following_distance", "Following distance", "The gap in seconds between your front bumper and the car ahead.", "Keep at least a two-second gap in dry weather.", ["Rule 126"]),
    _e("two_second_rule", "Two-second rule", "A dry-road gap check: pass a fixed object two seconds after the car ahead.", "Say 'only a fool breaks the two-second rule' to measure gap.", ["Rule 126"]),
    _e("stopping_distance", "Stopping distance", "Thinking distance plus braking distance from spotting a hazard to stopping.", "At 30 mph on dry roads, stopping distance is 23 metres.", ["Rule 126"]),
    _e("thinking_distance", "Thinking distance", "The metres travelled while you spot a hazard and press the brake.", "Tiredness or distractions make your thinking distance much longer.", ["Rule 126"]),
    _e("braking_distance", "Braking distance", "The metres your car travels from pressing the brake until stopping.", "Wet roads double your braking distance compared with dry tarmac.", ["Rule 126"]),
    _e("tailgating", "Tailgating", "Driving too close to the vehicle ahead with no safe stopping room.", "Drop back smoothly if someone ahead brakes or you feel pressured.", ["Rule 126"]),
    _e("overtaking", "Overtaking", "Passing a slower moving road user in front when the road ahead is clear.", "Never overtake before a blind bend, brow, or pedestrian crossing.", ["Rule 163"], ["GB.SIGN.NO_OVERTAKING"]),
    _e("undertaking", "Undertaking", "Passing a vehicle on its left side, allowed only in slow-moving queues.", "Do not weave left on a motorway to pass faster traffic.", ["Rule 268"]),
    _e("hgv", "HGV", "Heavy Goods Vehicle: a large lorry weighing over 3.5 tonnes.", "Give HGVs wide room at roundabouts because their rear cuts in.", ["Rule 221"], ["GB.SIGN.NO_HGV_OVER_WEIGHT"]),
    _e("lgv", "LGV", "Large Goods Vehicle: modern legal term for heavy lorries over 3.5 tonnes.", "Stay out of a large lorry's blind spots on motorway slip roads.", ["Rule 221"]),
    _e("pcv", "PCV", "Passenger Carrying Vehicle, such as a public bus or coach.", "Slow down safely to let a signalling bus pull out.", ["Rule 223"]),
    _e("vru", "Vulnerable road users", "People with least crash protection: walkers, cyclists, horse riders, and motorcyclists.", "Leave 1.5 metres when passing cyclists up to 30 mph.", ["Rule 204"]),
    _e("learner_plate", "L-plate", "A red L on a white square showing a provisional licence holder is driving.", "Give drivers showing L-plates extra patience and room.", ["Rule 146"], ["GB.SIGN.L_PLATE"]),
    _e("provisional_licence", "Provisional licence", "A driving licence allowing learners to practise while supervised.", "You must hold a valid provisional licence before driving on roads.", ["Rule 90"]),
    _e("cpc", "Driver CPC", "Certificate of Professional Competence required for commercial lorry and bus drivers.", "Commercial lorry and bus drivers complete periodic safety training.", ["Rule 89"]),
    _e("mot", "MOT test", "An annual safety and emissions check for cars over three years old.", "It is illegal to drive without a valid annual safety test.", ["Rule 89"]),
    _e("road_tax", "Vehicle tax", "Annual vehicle tax required before keeping or driving a car on roads.", "Check your car is taxed and insured before every trip.", ["Rule 89"]),
    _e("insurance", "Motor insurance", "Mandatory cover for injury or damage caused to others in a crash.", "Third-party cover is the legal minimum on UK roads.", ["Rule 89"]),
    _e("clutch", "Clutch", "The pedal or mechanism disconnecting engine power from the wheels.", "Keep the clutch down only when changing gear or stopping.", ["Rule 122"]),
    _e("coasting", "Coasting", "Rolling with the clutch pressed or in neutral, reducing control and braking.", "Keep a gear engaged downhill instead of coasting in neutral.", ["Rule 122"]),
    _e("engine_braking", "Engine braking", "Using a lower gear to help slow the car gently on steep hills.", "Select a lower gear early before a long steep descent.", ["Rule 122"], ["GB.SIGN.STEEP_HILL_DOWN"]),
    _e("handbrake", "Parking brake", "The brake holding a stopped car still, also called a handbrake.", "Apply the parking brake when waiting in a long red-light queue.", ["Rule 114"]),
    _e("abs", "ABS", "Anti-lock Braking System that stops wheels locking during hard emergency braking.", "Press and hold the brake firmly if anti-lock braking pulses.", ["Rule 120"]),
    _e("esc", "ESC", "Electronic Stability Control helping keep the car steady during sudden swerves.", "Stability control reduces skid risk, but smooth speed control comes first.", ["Rule 120"]),
    _e("tyre_tread", "Tyre tread", "The grooves on a tyre that clear water; legal minimum is 1.6 mm.", "Check tyre tread across the central three-quarters before long drives.", ["Rule 97"]),
    _e("tyre_pressure", "Tyre pressure", "Air pressure inside each tyre, checked cold against the car handbook.", "Under-inflated tyres increase braking distance and wear edges fast.", ["Rule 97"]),
    _e("head_restraint", "Head restraint", "The padded rest behind your head that limits neck injury in rear crashes.", "Adjust the head restraint level with the top of your head.", ["Rule 97"]),
    _e("seatbelt", "Seatbelt", "Safety strap worn by drivers and passengers on every journey.", "Everyone in the car must wear a seatbelt if fitted.", ["Rule 99"]),
    _e("airbag", "Airbag", "An inflatable cushion that deploys in a collision alongside seatbelts.", "Switch off the front passenger airbag before fitting a rear-facing seat.", ["Rule 100"]),
    _e("child_seat", "Child car seat", "An approved safety seat required for children under 135 cm or 12 years.", "Make sure every child restraint is fitted tightly before moving off.", ["Rule 100"]),
    _e("pillion", "Pillion passenger", "A passenger riding behind the rider on a motorcycle.", "Both rider and pillion must wear properly fastened safety helmets.", ["Rule 83"]),
    _e("lifesaver_glance", "Lifesaver glance", "A quick shoulder check into your blind spot just before moving sideways.", "Riders and drivers check blind spots before changing lanes.", ["Rule 159"]),
    _e("horn", "Horn", "A warning sound used only to alert others of danger while moving.", "Never sound your horn aggressively or between 11.30 pm and 7 am.", ["Rule 112"]),
    _e("hazard_lights", "Hazard warning lights", "Both indicator sides flashing together to warn of a breakdown or sudden queue.", "Switch on hazard lights if your car breaks down or traffic stops ahead.", ["Rule 116"]),
    _e("indicator", "Indicator", "Flashing amber signals showing other road users your planned direction.", "Cancel your indicator as soon as you complete a turn.", ["Rule 103"]),
    _e("speedometer", "Speedometer", "Dashboard dial showing your current road speed in mph.", "Glance at your speedometer regularly when entering lower speed zones.", ["Rule 124"]),
    _e("reversing_lights", "Reversing lights", "White rear lights that come on automatically when reverse gear is selected.", "Check all around your car before engaging reverse gear.", ["Rule 202"]),
    _e("brake_lights", "Brake lights", "Bright red rear lights warning following drivers that you are slowing.", "Touch the brake early to warn cars behind of slow traffic.", ["Rule 114"]),
    _e("demister", "Demister", "Heated air blower or rear-glass wires clearing mist from windows.", "Clear all steamed glass with the demister before pulling away.", ["Rule 97"]),
    _e("windscreen_wipers", "Windscreen wipers", "Blades sweeping rain and spray off the glass for clear vision.", "Switch wipers and washer fluid on before overtaking in spray.", ["Rule 97"]),
    # 3. Test and driving-rule words (30)
    _e("examiner", "Driving examiner", "The official test assessor who gives route directions and marks your drive.", "Listen calmly to the examiner's next direction before acting.", ["Rule 103"]),
    _e("dl25", "DL25 marking sheet", "The official test form listing driving, serious, and dangerous faults.", "Up to 15 driving faults are allowed if there are zero serious ones.", ["Rule 103"]),
    _e("driving_fault", "Driving fault", "A minor mistake that is not dangerous, sometimes called a minor fault.", "Fifteen or fewer driving faults pass if there is no serious fault.", ["Rule 103"]),
    _e("serious_fault", "Serious fault", "A mistake that could be dangerous and causes an immediate test fail.", "Failing to stop at a red light is a serious fault.", ["Rule 109"]),
    _e("dangerous_fault", "Dangerous fault", "An action putting you, the examiner, or someone else in real danger.", "Forcing an oncoming car to swerve causes a dangerous fault.", ["Rule 163"]),
    _e("show_me_tell_me", "Show me, tell me", "Two vehicle safety questions asked before and during the practical test.", "Show how to wash the windscreen while driving on a straight road.", ["Rule 97"]),
    _e("independent_driving", "Independent driving", "About 20 minutes of the practical test following a sat-nav or road signs.", "Follow the sat-nav calmly; a wrong turn is not a fault if safe.", ["Rule 146"]),
    _e("emergency_stop", "Emergency stop", "Stopping as quickly and safely as possible in your lane on signal.", "Brake firmly right away when the examiner says Stop.", ["Rule 120"]),
    _e("reverse_park", "Reverse bay park", "Backing cleanly into a marked parking bay between white lines.", "Check all around and steer smoothly into the parking bay.", ["Rule 202"]),
    _e("parallel_park", "Parallel park", "Reversing into a roadside space behind a parked vehicle close to the kerb.", "Stop for passing cyclists or pedestrians while parallel parking.", ["Rule 202"]),
    _e("pull_up_on_right", "Pull up on right", "Stopping safely on the right-hand side, reversing two car lengths, and rejoining.", "Never pull up opposite a junction or on yellow lines.", ["Rule 242"]),
    _e("hazard_perception", "Hazard perception", "Spotting developing hazards early on video before they make you slow or steer.", "Tap once as soon as a parked pedestrian begins stepping out.", ["Rule 146"]),
    _e("developing_hazard", "Developing hazard", "Something on or near the road that starts forcing you to slow or steer.", "A bus indicating right to pull away is a developing hazard.", ["Rule 223"]),
    _e("theory_test", "Theory test", "The 50-question multiple-choice exam plus 14 hazard perception clips.", "You need 43 out of 50 multiple-choice answers to pass.", ["Rule 103"]),
    _e("pass_mark", "Pass mark", "The minimum score needed to pass: 43/50 theory and 44/75 hazard.", "Practice mock tests until you regularly score above the pass mark.", ["Rule 103"]),
    _e("national_speed_limit", "National speed limit", "The default top speed where no lower limit is signed: 60 single, 70 dual.", "A white circle with a black diagonal stripe shows national speed limit.", ["Rule 124"], ["GB.SIGN.NATIONAL_SPEED_LIMIT"]),
    _e("speed_limit", "Speed limit", "The legal maximum speed on a road, shown in a red-bordered circle.", "A 30 mph limit applies on street-lit roads unless signed otherwise.", ["Rule 124"], ["GB.SIGN.SPEED_30"]),
    _e("variable_limit", "Variable speed limit", "A temporary motorway speed limit shown inside a red ring on overhead gantries.", "Slow down before passing under a 50 mph gantry sign.", ["Rule 258"]),
    _e("average_speed_check", "Average speed check", "Cameras measuring your travel time between two points to enforce speed limits.", "Keep a steady legal speed through all average-speed roadworks.", ["Rule 288"], ["GB.SIGN.SPEED_CAMERA_SIGN"]),
    _e("school_crossing_patrol", "School crossing patrol", "An authorised person holding a Stop sign to help children cross safely.", "You must stop whenever a school patrol raises their Stop sign.", ["Rule 210"]),
    _e("traffic_officer", "Traffic officer", "National Highways staff managing motorway incidents; their signals must be obeyed.", "Follow a traffic officer's hand or red light signals.", ["Rule 108"], ["GB.SIGN.POLICE_STOP_FRONT"]),
    _e("blue_lights", "Emergency blue lights", "Flashing lights on police, fire, or ambulance vehicles needing clear passage.", "Pull over safely where clear; never mount a kerb or jump red lights.", ["Rule 219"]),
    _e("amber_beacon", "Amber beacon", "Flashing orange roof light on slow works, breakdown, or recovery vehicles.", "Give vehicles showing flashing amber beacons extra space.", ["Rule 225"], ["GB.SIGN.BEACON_AMBER"]),
    _e("green_beacon", "Green beacon", "Flashing green roof light used by doctors attending urgent medical calls.", "Allow a doctor's car with a green beacon to pass when safe.", ["Rule 219"], ["GB.SIGN.BEACON_GREEN"]),
    _e("filtering", "Filtering", "Motorcyclists or cyclists riding carefully past slow or stopped traffic queues.", "Check your mirrors and blind spot before opening a door or turning.", ["Rule 160"]),
    _e("double_white_lines", "Double white lines", "Two centre lines; solid on your side means no crossing or overtaking.", "Wait behind a tractor until the solid white line becomes broken.", ["Rule 129"]),
    _e("stop_and_go", "Stop/Go board", "A manual sign rotated at roadworks to hold or release single-file traffic.", "Wait behind the line while the works board shows Stop.", ["Rule 288"]),
    _e("diversion", "Diversion", "A temporary signed route guiding traffic around closed roads or roadworks.", "Follow matching black shapes on yellow diversion signs.", ["Rule 288"]),
    _e("weight_limit", "Weight limit", "A ban on vehicles heavier than the tonnes shown on the sign.", "Check bridge weight limits before entering narrow village roads.", ["Rule 103"], ["GB.SIGN.WEIGHT_LIMIT"]),
    _e("clean_air_zone", "Clean Air Zone", "An urban area charging older high-emission vehicles to enter.", "Look for green cloud Clean Air Zone signs on city approaches.", ["Rule 103"], ["GB.SIGN.CLEAN_AIR_ZONE"]),
    # 4. Weather and condition words (25)
    _e("aquaplaning", "Aquaplaning", "When water builds up under tyres so the car slides without steering grip.", "Ease off the accelerator smoothly if steering feels light in standing water.", ["Rule 227"]),
    _e("black_ice", "Black ice", "Thin transparent ice on tarmac that looks like wet road but is slippery.", "Drive gently with big gaps if the road feels silent and steering is light.", ["Rule 230"]),
    _e("dazzle", "Dazzle", "Temporary blinding caused by oncoming main-beam headlights or low sun.", "Look toward the left kerb and slow down if oncoming headlights dazzle you.", ["Rule 115"]),
    _e("dipped_headlights", "Dipped headlights", "Lower-angled headlights used at night, in rain, or in tunnels without dazzling others.", "Switch to dipped headlights in rain or street-lit night driving.", ["Rule 113"]),
    _e("main_beam", "Main beam", "Full-power headlights for unlit dark roads when no one is ahead.", "Dip your headlights as soon as you see an oncoming car or cyclist.", ["Rule 114"]),
    _e("fog_lights", "Fog lights", "Bright front or rear lights used only when visibility drops below 100 metres.", "Turn fog lights off as soon as visibility improves past 100 metres.", ["Rule 236"]),
    _e("sidelights", "Sidelights", "Dim marker lights used when parked at night on fast roads, not for driving.", "Use dipped headlights rather than sidelights when moving in dusk or rain.", ["Rule 113"]),
    _e("visibility_100m", "100-metre rule", "The distance below which you should switch fog lights on and slow down.", "If you cannot see 100 metres ahead in fog, use fog lights.", ["Rule 236"]),
    _e("spray", "Road spray", "Fine mist thrown up by tyres on wet roads, especially behind lorries.", "Leave extra distance behind HGVs in spray so your view stays clear.", ["Rule 227"]),
    _e("flood_water", "Flood water", "Deep standing water on the road that can stall engines or hide potholes.", "Test your brakes gently after driving through shallow flood water.", ["Rule 227"]),
    _e("crosswind", "Crosswind", "Strong side winds blowing across bridges, motorways, or open hills.", "Hold the steering wheel firmly when passing high-sided lorries in wind.", ["Rule 232"], ["GB.SIGN.SIDE_WINDS"]),
    _e("frost_fog", "Freezing fog", "Thick fog below zero that leaves ice on windscreens and road surfaces.", "Keep wipers ready and leave four-second gaps in freezing fog.", ["Rule 235"]),
    _e("low_sun", "Low sun", "Bright sun near the horizon that hides traffic lights and crossings.", "Use your sun visor and keep your windscreen clean inside and out.", ["Rule 237"]),
    _e("snow_chains", "Snow and ice grip", "Gentle acceleration and high gears used to prevent wheelspin on snow.", "Pull away smoothly in second gear on icy or snowy streets.", ["Rule 230"]),
    _e("four_second_gap", "Four-second gap", "The minimum following distance needed in rain or wet conditions.", "Double your dry two-second gap to four seconds when roads are wet.", ["Rule 227"]),
    _e("ten_times_gap", "Icy stopping gap", "On icy roads, stopping distances can be up to ten times longer.", "Slow right down early before bends and junctions in frost.", ["Rule 230"]),
    _e("dusk", "Dusk", "Half-light after sunset when dark cars and cyclists become hard to spot.", "Turn dipped headlights on early at dusk so others see you.", ["Rule 113"]),
    _e("night_driving", "Night driving", "Driving after lighting-up time when speed and hazards are harder to judge.", "Drive within the distance you can see clearly inside your headlights.", ["Rule 115"]),
    _e("rear_demister", "Rear screen heater", "Electric wires in the back window that clear condensation and frost.", "Turn off the heated rear window once the glass is clear.", ["Rule 97"]),
    _e("gritter", "Gritter lorry", "A maintenance truck spreading salt to prevent ice on winter roads.", "Leave extra room behind a gritter lorry and pass only when safe.", ["Rule 230"]),
    _e("skid", "Skid", "Loss of tyre grip causing wheels to slide rather than steer.", "Release the brake and steer gently in the direction you want to go.", ["Rule 230"], ["GB.SIGN.SLIPPERY_ROAD"]),
    _e("brake_fade", "Brake fade", "Loss of braking power when brakes overheat on long downhill slopes.", "Use a low gear downhill to avoid overheating your brakes.", ["Rule 122"]),
    _e("cornering_speed", "Cornering speed", "Slowing to a safe speed before entering a bend, not mid-corner.", "Brake in a straight line before turning into a sharp rural bend.", ["Rule 154"], ["GB.SIGN.BEND_LEFT"]),
    _e("surface_water", "Standing water", "Puddles collecting near kerbs that can pull the steering to one side.", "Slow down before hitting deep puddles near the kerb.", ["Rule 227"]),
    _e("fatigue", "Driver tiredness", "Drowsiness that slows reactions and causes fatal crashes on motorways.", "Take at least a 15-minute break every two hours on long trips.", ["Rule 91"]),
]


def build_glossary() -> int:
    assert len(ENTRIES) == 150, f"Expected 150 entries, got {len(ENTRIES)}"
    seen_ids: set[str] = set()
    hc_data = json.loads(HC_RULES_PATH.read_text(encoding="utf-8"))
    valid_hc = {str(r["number"]) for r in hc_data["rules"]}
    valid_signs = {s["id"] for s in json.loads(SIGNS_JSON.read_text(encoding="utf-8"))["signs"]}
    glossary_words = extract_glossary_abbreviations(
        json.loads(GLOSSARY_STRINGS_PATH.read_text(encoding="utf-8"))
    )
    banned = load_banned_phrases()

    for row in ENTRIES:
        eid = row["id"]
        assert eid not in seen_ids, f"Duplicate glossary id: {eid}"
        seen_ids.add(eid)
        assert len(row["meaning"].split()) <= 25, f"{eid} meaning > 25 words"
        assert len(row["example"].split()) <= 20, f"{eid} example > 20 words"
        for hr in row.get("hcRules", []):
            m = re.match(r"^Rule (\d{1,3})$", hr)
            assert m and m.group(1) in valid_hc, f"{eid} invalid hcRule {hr}"
        for sid in row.get("signIds", []):
            assert sid in valid_signs, f"{eid} invalid signId {sid}"
        for fld in ("meaning", "example"):
            errs = check_text_readability(
                row[fld], context=f"glossary.{eid}.{fld}", banned_phrases=banned, allowed_abbrevs=glossary_words
            )
            assert not errs, f"Readability error in {eid}.{fld}: {errs}"

    doc = {
        "glossaryFormatVersion": "0.1",
        "country": "GB",
        "language": "en",
        "entries": ENTRIES,
    }
    schema = json.loads(SCHEMA_PATH.read_text(encoding="utf-8"))
    jsonschema.validate(instance=doc, schema=schema)
    OUT_EN.write_text(json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    xa_entries = []
    for row in ENTRIES:
        xa_row = {
            "id": row["id"],
            "term": pseudolocalise(row["term"]),
            "meaning": pseudolocalise(row["meaning"]),
            "example": pseudolocalise(row["example"]),
        }
        if "hcRules" in row:
            xa_row["hcRules"] = row["hcRules"]
        if "signIds" in row:
            xa_row["signIds"] = row["signIds"]
        xa_entries.append(xa_row)
    xa_doc = {
        "glossaryFormatVersion": "0.1",
        "country": "GB",
        "language": "en-XA",
        "entries": xa_entries,
    }
    OUT_XA.write_text(json.dumps(xa_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    print(f"Wrote {len(ENTRIES)} glossary entries to {OUT_EN.name} and {OUT_XA.name}")
    return len(ENTRIES)


if __name__ == "__main__":
    build_glossary()
