# ruff: noqa: E501
"""Generate and lint 20 'Who goes first?' junction puzzles + en-XA mirror (R90.3)."""

from __future__ import annotations

import json
from typing import Any

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT

OUT_EN = REPO_ROOT / "content" / "puzzles" / "who_goes_first.json"
OUT_XA = REPO_ROOT / "content" / "puzzles" / "en-XA" / "who_goes_first.json"

LAYOUTS = {
    "crossroads",
    "t_junction",
    "roundabout",
    "mini_roundabout",
    "narrow_road_parked_cars",
    "zebra",
    "side_road",
    "lights_out_of_order",
}

PUZZLES: list[dict[str, Any]] = [
    {
        "id": "wgf_01",
        "layout": "t_junction",
        "prompt": "A blue car waits at a Give Way line on the side road while a grey car approaches on the main road.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "left", "signal": "left"},
            {"id": "grey_car", "type": "car", "arm": "west", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The grey car on the main road", "The blue car turning left", "Both at the same time"],
        "answerIndex": 0,
        "hcRule": "172",
        "reason": "Traffic on the main road has priority over vehicles emerging at Give Way lines.",
    },
    {
        "id": "wgf_02",
        "layout": "side_road",
        "prompt": "A blue car on the main road signals left into a side road where a pedestrian is waiting to cross.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "left", "signal": "left"},
            {"id": "pedestrian", "type": "pedestrian", "arm": "west", "lane": "pavement", "travel": "cross", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The pedestrian crossing the side road", "The blue car turning left", "Whoever reaches the kerb first"],
        "answerIndex": 0,
        "hcRule": "H2",
        "reason": "Give way to pedestrians crossing or waiting to cross a road you are turning into.",
    },
    {
        "id": "wgf_03",
        "layout": "crossroads",
        "prompt": "A blue car wants to turn right across an oncoming grey car going straight ahead.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "right", "travel": "right", "signal": "right"},
            {"id": "grey_car", "type": "car", "arm": "north", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The oncoming grey car going straight ahead", "The blue car turning right", "Both must reverse"],
        "answerIndex": 0,
        "hcRule": "179",
        "reason": "Give way to oncoming traffic going straight ahead before turning right.",
    },
    {
        "id": "wgf_04",
        "layout": "roundabout",
        "prompt": "A blue car approaches a roundabout while a bus is already circulating from the right.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "bus", "type": "bus", "arm": "east", "lane": "left", "travel": "right", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The bus already on the roundabout", "The blue car entering from the south", "Both enter together"],
        "answerIndex": 0,
        "hcRule": "185",
        "reason": "Give priority to traffic approaching from your right on a roundabout.",
    },
    {
        "id": "wgf_05",
        "layout": "mini_roundabout",
        "prompt": "A blue car reaches a mini-roundabout as a cyclist enters from the right arm.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "cyclist", "type": "cyclist", "arm": "east", "lane": "left", "travel": "right", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The cyclist approaching from the right", "The blue car because it is larger", "Whoever sounds the horn"],
        "answerIndex": 0,
        "hcRule": "188",
        "reason": "Give way to traffic from the right at a mini-roundabout, including cyclists.",
    },
    {
        "id": "wgf_06",
        "layout": "narrow_road_parked_cars",
        "prompt": "Parked cars block your left lane while an oncoming grey car has a clear lane.",
        "parked": [
            {"side": "left", "kind": "car", "along": 0.42},
            {"side": "left", "kind": "car", "along": 0.65},
        ],
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "grey_car", "type": "car", "arm": "north", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The oncoming grey car with the clear lane", "The blue car", "Both squeeze past together"],
        "answerIndex": 0,
        "hcRule": "163",
        "reason": "Hold back and give way to oncoming traffic when your side is blocked.",
    },
    {
        "id": "wgf_07",
        "layout": "zebra",
        "prompt": "A pedestrian steps onto a zebra crossing as a blue car approaches.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "pedestrian", "type": "pedestrian", "arm": "west", "lane": "pavement", "travel": "cross", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The pedestrian on the zebra crossing", "The blue car if travelling under 20 mph", "Only if a traffic warden is there"],
        "answerIndex": 0,
        "hcRule": "195",
        "reason": "You must give way when someone has stepped onto a zebra crossing.",
    },
    {
        "id": "wgf_08",
        "layout": "lights_out_of_order",
        "prompt": "Traffic lights at a crossroads have failed completely as a blue car and a grey car arrive.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "grey_car", "type": "car", "arm": "east", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["Neither has automatic priority; treat it as an unmarked junction", "The faster vehicle", "The vehicle on the north-south arm"],
        "answerIndex": 0,
        "hcRule": "176",
        "reason": "When traffic lights fail, approach carefully and treat the junction as unmarked.",
    },
    {
        "id": "wgf_09",
        "layout": "crossroads",
        "prompt": "An ambulance with blue lights and sirens approaches a junction where a blue car is waiting.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "ambulance", "type": "ambulance", "arm": "west", "lane": "left", "travel": "ahead", "signal": "blue_lights"},
        ],
        "question": "Who goes first?",
        "options": ["The ambulance using blue lights and sirens", "The blue car first", "Only if the road is a motorway"],
        "answerIndex": 0,
        "hcRule": "219",
        "reason": "Look and listen for emergency vehicles and give way safely without breaking laws.",
    },
    {
        "id": "wgf_10",
        "layout": "side_road",
        "prompt": "A blue car turns left off a main road while a cyclist rides straight ahead on the left.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "left", "signal": "left"},
            {"id": "cyclist", "type": "cyclist", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The cyclist going straight ahead", "The blue car turning left", "Whoever is faster"],
        "answerIndex": 0,
        "hcRule": "H3",
        "reason": "Do not cut across cyclists going straight ahead when turning into a side road.",
    },
    {
        "id": "wgf_11",
        "layout": "t_junction",
        "prompt": "A blue car on a side road waits to turn right while a grey car turns left from the main road.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "right", "travel": "right", "signal": "right"},
            {"id": "grey_car", "type": "car", "arm": "west", "lane": "left", "travel": "right", "signal": "left"},
        ],
        "question": "Who goes first?",
        "options": ["The grey car on the main road", "The blue car from the side road", "Both turn together"],
        "answerIndex": 0,
        "hcRule": "172",
        "reason": "Wait at the Give Way line until main-road traffic has passed.",
    },
    {
        "id": "wgf_12",
        "layout": "roundabout",
        "prompt": "A blue car is at the Give Way line while a lorry on the roundabout is exiting before reaching it.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "lorry", "type": "lorry", "arm": "north", "lane": "left", "travel": "left", "signal": "left"},
        ],
        "question": "Who goes first?",
        "options": ["Wait until the lorry has clearly left, then the blue car enters", "Race ahead before the lorry", "Reverse away from the roundabout"],
        "answerIndex": 0,
        "hcRule": "185",
        "reason": "Watch the lorry's position and speed, and enter only when it is clearly turning off.",
    },
    {
        "id": "wgf_13",
        "layout": "narrow_road_parked_cars",
        "prompt": "An oncoming lorry approaches while a parked van blocks your left lane.",
        "parked": [
            {"side": "left", "kind": "van", "along": 0.55},
        ],
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "lorry", "type": "lorry", "arm": "north", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The oncoming lorry", "The blue car", "Both stop and leave the cars"],
        "answerIndex": 0,
        "hcRule": "163",
        "reason": "Wait behind the parked van so the wide oncoming lorry can pass safely.",
    },
    {
        "id": "wgf_14",
        "layout": "zebra",
        "prompt": "A pedestrian with a white stick stands at a zebra crossing waiting to cross.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "pedestrian", "type": "pedestrian", "arm": "east", "lane": "pavement", "travel": "cross", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["Stop and let the pedestrian cross", "Drive past quickly before they step out", "Sound the horn to warn them"],
        "answerIndex": 0,
        "hcRule": "195",
        "reason": "Look out for people waiting to cross, especially disabled pedestrians, and be ready to stop.",
    },
    {
        "id": "wgf_15",
        "layout": "crossroads",
        "prompt": "Both the blue car and oncoming grey car are turning right across the crossroads.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "right", "travel": "right", "signal": "right"},
            {"id": "grey_car", "type": "car", "arm": "north", "lane": "right", "travel": "right", "signal": "right"},
        ],
        "question": "Who goes first?",
        "options": ["Pass offside-to-offside slowly when clear, checking for hidden vehicles", "Always turn nearside-to-nearside at speed", "Sound the horn and go first"],
        "answerIndex": 0,
        "hcRule": "181",
        "reason": "Normally pass right-side to right-side when both vehicles turn right, checking for traffic behind.",
    },
    {
        "id": "wgf_16",
        "layout": "mini_roundabout",
        "prompt": "Three cars arrive at a mini-roundabout from south, east, and north at the same moment.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "grey_car", "type": "car", "arm": "east", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "bus", "type": "bus", "arm": "north", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The bus (no one on its right), then grey car, then blue car", "The blue car first", "All three enter together"],
        "answerIndex": 0,
        "hcRule": "188",
        "reason": "Traffic with a clear right side moves first, then each driver gives way to the right.",
    },
    {
        "id": "wgf_17",
        "layout": "side_road",
        "prompt": "A blue car wants to turn right from a main road into a side road where a pedestrian is crossing.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "right", "travel": "right", "signal": "right"},
            {"id": "pedestrian", "type": "pedestrian", "arm": "east", "lane": "pavement", "travel": "cross", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The pedestrian crossing the side road", "The blue car turning right", "The blue car if it signals early"],
        "answerIndex": 0,
        "hcRule": "H2",
        "reason": "Give way to pedestrians crossing a side road you are turning into.",
    },
    {
        "id": "wgf_18",
        "layout": "t_junction",
        "prompt": "A bus signals to pull out from a bus stop just ahead of a blue car in town traffic.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "bus", "type": "bus", "arm": "south", "lane": "left", "travel": "ahead", "signal": "right"},
        ],
        "question": "Who goes first?",
        "options": ["Give priority to the bus signalling to pull out if safe", "Accelerate past the bus quickly", "Move into the oncoming lane without looking"],
        "answerIndex": 0,
        "hcRule": "223",
        "reason": "Give priority to buses signalling to pull out from bus stops when safe to do so.",
    },
    {
        "id": "wgf_19",
        "layout": "lights_out_of_order",
        "prompt": "At failed traffic lights, a pedestrian is already halfway across the junction as a blue car arrives.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "pedestrian", "type": "pedestrian", "arm": "west", "lane": "pavement", "travel": "cross", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The pedestrian already crossing", "The blue car because the lights are off", "Whoever waves first"],
        "answerIndex": 0,
        "hcRule": "176",
        "reason": "Wait for pedestrians already crossing and proceed only when the junction is clear.",
    },
    {
        "id": "wgf_20",
        "layout": "roundabout",
        "prompt": "A blue car in the right lane of a roundabout wants to exit left across a cyclist in the left lane.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "right", "travel": "left", "signal": "left"},
            {"id": "cyclist", "type": "cyclist", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The cyclist continuing around the outer lane", "The blue car cutting across to exit", "Both accelerate together"],
        "answerIndex": 0,
        "hcRule": "187",
        "reason": "Watch for cyclists continuing round the outside lane and never cut across their path.",
    },
    {
        "id": "wgf_21",
        "layout": "side_road",
        "prompt": "A blue car turns right into a side road while a pedestrian waits on the kerb to cross that side road.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "right", "travel": "right", "signal": "right"},
            {"id": "pedestrian", "type": "pedestrian", "arm": "east", "lane": "pavement", "travel": "cross", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The pedestrian crossing the side road", "The blue car turning right", "Whoever accelerates first"],
        "answerIndex": 0,
        "hcRule": "H2",
        "reason": "Give way to pedestrians crossing or waiting to cross a road you are turning into.",
    },
    {
        "id": "wgf_22",
        "layout": "t_junction",
        "prompt": "A red bus signals right to pull out from a marked bus stop while a grey car approaches from behind.",
        "actors": [
            {"id": "red_bus", "type": "bus", "arm": "south", "lane": "left", "travel": "ahead", "signal": "right"},
            {"id": "grey_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who should be given priority if safe?",
        "options": ["The red bus pulling out from the stop", "The grey car speeding past", "Neither vehicle slows down"],
        "answerIndex": 0,
        "hcRule": "223",
        "reason": "Rule 223 says give way to buses signalling to pull away from stops when safe.",
    },
    {
        "id": "wgf_23",
        "layout": "crossroads",
        "prompt": "An ambulance with flashing blue lights approaches a crossroads from the east while a blue car has a green light from the south.",
        "actors": [
            {"id": "ambulance", "type": "van", "arm": "east", "lane": "left", "travel": "ahead", "signal": "flashing"},
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The ambulance with flashing lights", "The blue car on green", "Both enter the centre together"],
        "answerIndex": 0,
        "hcRule": "219",
        "reason": "Rule 219 says look, listen, and give way safely to emergency vehicles with flashing lights.",
    },
    {
        "id": "wgf_24",
        "layout": "crossroads",
        "prompt": "A blue car from the south and a grey car from the north both signal right at a wide crossroads.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "right", "travel": "right", "signal": "right"},
            {"id": "grey_car", "type": "car", "arm": "north", "lane": "right", "travel": "right", "signal": "right"},
        ],
        "question": "How should they pass each other?",
        "options": ["Turn right in front of each other (offside to offside)", "Wait for one to reverse", "Drive round behind each other first"],
        "answerIndex": 0,
        "hcRule": "181",
        "reason": "At wide junctions, turning right offside-to-offside keeps both drivers' views clear.",
    },
    {
        "id": "wgf_25",
        "layout": "roundabout",
        "prompt": "A cyclist is already circling a roundabout in the left lane as a blue car arrives at the south Give Way line.",
        "actors": [
            {"id": "cyclist", "type": "cyclist", "arm": "west", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The cyclist approaching from the right", "The blue car entering quickly", "Both share the same space"],
        "answerIndex": 0,
        "hcRule": "185",
        "reason": "Give way to all traffic, including cyclists, approaching from your right on a roundabout.",
    },
    {
        "id": "wgf_26",
        "layout": "narrow_road_parked_cars",
        "prompt": "Cars park on both sides. The blue car is already in the narrow gap before the grey car arrives.",
        "parked": [
            {"side": "left", "kind": "car", "along": 0.50},
            {"side": "right", "kind": "van", "along": 0.55},
        ],
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "middle", "travel": "ahead", "signal": "none"},
            {"id": "grey_car", "type": "car", "arm": "north", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The blue car already in the narrow gap", "The grey car", "Both drive onto the pavement"],
        "answerIndex": 0,
        "hcRule": "163",
        "reason": "Let the vehicle already in a single-lane gap clear it first.",
    },
    {
        "id": "wgf_27",
        "layout": "crossroads",
        "prompt": "A blue car from the south has a green right-turn filter arrow while oncoming traffic from the north is held on red.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "right", "travel": "right", "signal": "right"},
            {"id": "grey_car", "type": "car", "arm": "north", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The blue car with the green filter arrow", "The grey car waiting on red", "Neither until all lights flash"],
        "answerIndex": 0,
        "hcRule": "177",
        "reason": "A green filter arrow lets you turn in that direction while conflicting traffic stops.",
    },
    {
        "id": "wgf_28",
        "layout": "t_junction",
        "prompt": "A blue car waits behind a solid white Stop line on the south side road while a grey car approaches from the west.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "left", "signal": "left"},
            {"id": "grey_car", "type": "car", "arm": "west", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The grey car on the main road", "The blue car rolling past the Stop line", "Whoever sounds their horn first"],
        "answerIndex": 0,
        "hcRule": "171",
        "reason": "At a Stop sign you must stop completely and give way to main-road traffic.",
    },
    {
        "id": "wgf_29",
        "layout": "zebra",
        "prompt": "A pedestrian steps onto a zebra crossing from the west kerb while a blue car approaches from the south.",
        "actors": [
            {"id": "pedestrian", "type": "pedestrian", "arm": "west", "lane": "pavement", "travel": "cross", "signal": "none"},
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The pedestrian on the zebra crossing", "The blue car before they reach the middle", "Both cross together"],
        "answerIndex": 0,
        "hcRule": "195",
        "reason": "You must give way when anyone has stepped onto a zebra crossing.",
    },
    {
        "id": "wgf_30",
        "layout": "mini_roundabout",
        "prompt": "A blue car from the south and a grey car from the west both arrive at a mini-roundabout at the same time.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "grey_car", "type": "car", "arm": "west", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The blue car (it is to the grey car's right)", "The grey car from the west", "Both enter at the same time"],
        "answerIndex": 0,
        "hcRule": "185",
        "reason": "Give way to traffic from your right; the south car is to the west car's right.",
    },
    {
        "id": "wgf_31",
        "layout": "t_junction",
        "prompt": "A blue car from the south turns right off the main road into a side road while a grey car comes straight from the north.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "right", "travel": "right", "signal": "right"},
            {"id": "grey_car", "type": "car", "arm": "north", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The grey car going straight ahead", "The blue car cutting across", "Both turn together"],
        "answerIndex": 0,
        "hcRule": "179",
        "reason": "Wait and give way to oncoming traffic before turning right across its path.",
    },
    {
        "id": "wgf_32",
        "layout": "side_road",
        "prompt": "A blue car on the main road waits to turn left into a side road where a cyclist is riding ahead on the left.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "left", "signal": "left"},
            {"id": "cyclist", "type": "cyclist", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The cyclist going straight ahead", "The blue car turning left across them", "Whoever is faster"],
        "answerIndex": 0,
        "hcRule": "H3",
        "reason": "Rule H3 says do not cut across cyclists going straight ahead when turning.",
    },
    {
        "id": "wgf_33",
        "layout": "lights_out_of_order",
        "prompt": "Traffic lights at a crossroads are switched off. A blue car from the south and a grey car from the east meet.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "grey_car", "type": "car", "arm": "east", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "What should both drivers do?",
        "options": ["Treat it as an unmarked junction and proceed with extreme care", "Drive straight through at 30 mph", "Only traffic from the north stops"],
        "answerIndex": 0,
        "hcRule": "176",
        "reason": "When lights are out, nobody has priority; approach slowly and be ready to stop.",
    },
    {
        "id": "wgf_34",
        "layout": "narrow_road_parked_cars",
        "prompt": "Parked vans block the right lane. Your left lane is clear as a grey car approaches.",
        "parked": [
            {"side": "right", "kind": "van", "along": 0.42},
            {"side": "right", "kind": "car", "along": 0.65},
        ],
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "grey_car", "type": "car", "arm": "north", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The blue car with the clear lane", "The grey car", "Both stop"],
        "answerIndex": 0,
        "hcRule": "163",
        "reason": "Your lane is clear, so the oncoming grey car must wait behind the parked vans.",
    },
    {
        "id": "wgf_35",
        "layout": "roundabout",
        "prompt": "A blue car from the south wants to go straight ahead (second exit) at a two-lane roundabout while a grey car enters from the north going straight.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "grey_car", "type": "car", "arm": "north", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Can both cars enter safely?",
        "options": ["Yes, neither crosses the other's path on entry", "No, the north car must reverse", "Only one car may be on a roundabout"],
        "answerIndex": 0,
        "hcRule": "185",
        "reason": "Traffic on opposite arms going straight ahead stays on opposite sides of the island.",
    },
    {
        "id": "wgf_36",
        "layout": "crossroads",
        "prompt": "A blue car from the south waits on green to turn right while a pedestrian crosses the east exit road on a green man.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "right", "travel": "right", "signal": "right"},
            {"id": "pedestrian", "type": "pedestrian", "arm": "east", "lane": "pavement", "travel": "cross", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The pedestrian crossing on the green signal", "The blue car turning right", "Both move at the same time"],
        "answerIndex": 0,
        "hcRule": "H2",
        "reason": "Give way to pedestrians crossing the road you are turning into.",
    },
    {
        "id": "wgf_37",
        "layout": "t_junction",
        "prompt": "A blue car emerges from a minor road on the south turning right while a cyclist approaches on the main road from the east.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "right", "travel": "right", "signal": "right"},
            {"id": "cyclist", "type": "cyclist", "arm": "east", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The cyclist on the main road", "The blue car turning right", "Whoever is heavier"],
        "answerIndex": 0,
        "hcRule": "172",
        "reason": "Give way to all main-road users, including cyclists, before emerging from a side road.",
    },
    {
        "id": "wgf_38",
        "layout": "crossroads",
        "prompt": "A fire engine with flashing blue lights approaches from the west while a blue car waits in the right-turn pocket from the south.",
        "actors": [
            {"id": "fire_engine", "type": "bus", "arm": "west", "lane": "left", "travel": "ahead", "signal": "flashing"},
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "right", "travel": "right", "signal": "right"},
        ],
        "question": "Who goes first?",
        "options": ["The fire engine with flashing lights", "The blue car turning right", "Both cross together"],
        "answerIndex": 0,
        "hcRule": "219",
        "reason": "Hold position safely and let the emergency vehicle pass.",
    },
    {
        "id": "wgf_39",
        "layout": "mini_roundabout",
        "prompt": "A blue car signals right at a mini-roundabout from the south while a grey car approaches from the east going straight.",
        "actors": [
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "right", "travel": "right", "signal": "right"},
            {"id": "grey_car", "type": "car", "arm": "east", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "Who goes first?",
        "options": ["The grey car approaching from the right (east)", "The blue car from the south", "Both accelerate together"],
        "answerIndex": 0,
        "hcRule": "188",
        "reason": "At a mini-roundabout, give way to traffic approaching from your right.",
    },
    {
        "id": "wgf_40",
        "layout": "zebra",
        "prompt": "A grey car stops at a zebra crossing for a pedestrian while a blue car approaches behind the grey car.",
        "actors": [
            {"id": "grey_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
            {"id": "blue_car", "type": "car", "arm": "south", "lane": "left", "travel": "ahead", "signal": "none"},
        ],
        "question": "What must the blue car do?",
        "options": ["Stop behind the grey car and never overtake at the crossing", "Overtake the grey car on the right", "Sound the horn to hurry the pedestrian"],
        "answerIndex": 0,
        "hcRule": "191",
        "reason": "Rule 191 forbids overtaking the leading vehicle approaching or stopped at a crossing.",
    },
]


def lint_puzzles(puzzles: list[dict[str, Any]]) -> list[str]:
    errs: list[str] = []
    seen: set[str] = set()
    for p in puzzles:
        pid = p["id"]
        if pid in seen:
            errs.append(f"duplicate id {pid}")
        seen.add(pid)
        if p["layout"] not in LAYOUTS:
            errs.append(f"{pid}: invalid layout {p['layout']}")
        if not (3 <= len(p["options"]) <= 4):
            errs.append(f"{pid}: options must be 3 or 4")
        if not (0 <= p["answerIndex"] < len(p["options"])):
            errs.append(f"{pid}: bad answerIndex")
        if not p.get("actors"):
            errs.append(f"{pid}: empty actors")
        if not p.get("diagramNote"):
            errs.append(f"{pid}: missing diagramNote")
    return errs


def _with_diagram_notes(puzzles: list[dict[str, Any]]) -> list[dict[str, Any]]:
    out: list[dict[str, Any]] = []
    for p in puzzles:
        np = dict(p)
        if not np.get("diagramNote"):
            winner = np["options"][np["answerIndex"]]
            why = np["reason"][0].lower() + np["reason"][1:] if np["reason"] else ""
            np["diagramNote"] = f"{winner} goes first because {why}"
        out.append(np)
    return out


def main() -> int:
    enriched = _with_diagram_notes(PUZZLES)
    errs = lint_puzzles(enriched)
    if errs:
        print("Puzzle lint errors:", errs)
        return 1
    OUT_EN.parent.mkdir(parents=True, exist_ok=True)
    OUT_XA.parent.mkdir(parents=True, exist_ok=True)
    OUT_EN.write_text(
        json.dumps({"puzzleFormatVersion": "0.1", "country": "GB", "puzzles": enriched}, indent=2, ensure_ascii=False) + "\n",
        encoding="utf-8",
    )
    xa_puzzles = []
    for p in enriched:
        np = dict(p)
        np["prompt"] = pseudolocalise(p["prompt"])
        np["question"] = pseudolocalise(p["question"])
        np["options"] = [pseudolocalise(o) for o in p["options"]]
        np["reason"] = pseudolocalise(p["reason"])
        np["diagramNote"] = pseudolocalise(p["diagramNote"])
        xa_puzzles.append(np)
    OUT_XA.write_text(
        json.dumps({"puzzleFormatVersion": "0.1", "country": "GB", "language": "en-XA", "puzzles": xa_puzzles}, indent=2, ensure_ascii=False) + "\n",
        encoding="utf-8",
    )
    print(f"Wrote {len(PUZZLES)} puzzles to {OUT_EN} and en-XA mirror.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
