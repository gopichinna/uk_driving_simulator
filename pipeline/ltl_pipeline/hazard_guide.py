# ruff: noqa: E501
"""Generate R91.1 hazard guide, R91.2 12 tutorial clips, and R91.4 10 night/rain/fog hazard clips."""

from __future__ import annotations

import json
import math
from pathlib import Path
from typing import Any

import jsonschema

from ltl_pipeline.hazard_clips import _sample_course_path
from ltl_pipeline.rule_diagrams import (
    AMBER,
    ASPHALT,
    CYCLE_GREEN,
    GRASS,
    OTHER_GREY,
    PLAYER_BLUE,
    WHITE,
    DualCanvas,
)
from ltl_pipeline.schema import REPO_ROOT

HAZARD_DIR = REPO_ROOT / "content" / "hazard"
GUIDE_DIR = HAZARD_DIR / "guide"
GUIDE_DIAGRAMS_DIR = GUIDE_DIR / "diagrams"
CITIES_DIR = REPO_ROOT / "content" / "cities"

HAZARD_TYPES: list[dict[str, Any]] = [
    {
        "id": "ht_01_parked_pedestrian",
        "title": "Person stepping out between parked vehicles",
        "whatItLooksLike": "Feet, a shadow, or a head appearing between two parked vans or cars ahead on your left.",
        "earlySigns": ["Feet or movement visible under parked vehicles.", "A parked car door slightly ajar or lights flickering.", "A pedestrian looking across the road from the kerb."],
        "actions": ["Ease off the accelerator early.", "Move slightly right if safe for extra clearance.", "Cover the brake pedal ready to stop."],
        "hcRules": ["163", "205"],
        "clipIds": ["hz_01_parked_pedestrian", "hz_15_night_pedestrian_parked", "tut_01_parked_pedestrian"],
    },
    {
        "id": "ht_02_side_road_pullout",
        "title": "Vehicle pulling out of a side road",
        "whatItLooksLike": "A car or van nosing past the Give Way line on your left or right into your path.",
        "earlySigns": ["Front wheels turning or rolling slowly past the Give Way line.", "Driver looking only one way while creeping forward.", "Brake lights going off as the vehicle prepares to move."],
        "actions": ["Check mirrors and lift off the gas early.", "Prepare to brake smoothly if they pull out.", "Do not flash headlights to invite them out."],
        "hcRules": ["170", "172"],
        "clipIds": ["hz_02_side_road_pullout", "hz_16_rain_side_road_van", "tut_02_side_road_pullout"],
    },
    {
        "id": "ht_03_car_door_opens",
        "title": "Car door opening into the road",
        "whatItLooksLike": "Someone sitting inside a parked car or a door starting to swing open beside your lane.",
        "earlySigns": ["Interior dome light or brake lights switching on.", "A silhouette or hand moving inside the parked car.", "Freshly parked car with wing mirrors still unfolded."],
        "actions": ["Leave at least a door's width (1.5 m) if clear.", "Slow down if oncoming traffic stops you moving out.", "Cover the brake until safely past the car."],
        "hcRules": ["239"],
        "clipIds": ["hz_05_car_door_opens", "tut_03_car_door_opens"],
    },
    {
        "id": "ht_04_cyclist_parked_car",
        "title": "Cyclist moving out round a parked car",
        "whatItLooksLike": "A cyclist ahead glancing over their right shoulder and steering right around a parked vehicle.",
        "earlySigns": ["A parked car ahead in the cyclist's path.", "The cyclist looking back over their right shoulder.", "The cyclist signalling right or drifting towards centre."],
        "actions": ["Hold back behind the cyclist instead of squeezing past.", "Wait until the road ahead is clear and wide.", "Pass with at least 1.5 metres of clearance."],
        "hcRules": ["163", "212"],
        "clipIds": ["hz_04_cyclist_parked_car", "hz_17_dusk_cyclist_puddle", "tut_04_cyclist_parked_car"],
    },
    {
        "id": "ht_05_bus_pulling_out",
        "title": "Bus pulling away from a bus stop",
        "whatItLooksLike": "A stopped bus closing its doors, cancelling hazard lights, and signalling right to rejoin traffic.",
        "earlySigns": ["Passengers finishing boarding and bus doors closing.", "Right indicator flashing on the stopped bus.", "Pedestrians walking away from the front or rear of the bus."],
        "actions": ["Slow down early and let the bus pull out if safe.", "Watch for people crossing behind or in front of the bus.", "Do not race past a signalling bus."],
        "hcRules": ["223"],
        "clipIds": ["hz_03_bus_pulling_out", "hz_18_night_bus_and_ped", "tut_05_bus_pulling_out"],
    },
    {
        "id": "ht_06_school_children",
        "title": "Children near a school or crossing",
        "whatItLooksLike": "Children walking on narrow pavements, running near school gates, or waiting beside a zebra crossing.",
        "earlySigns": ["Flashing amber school warning lights or yellow zig-zags.", "Parents and children gathered near parked cars.", "A school crossing patrol stepping towards the kerb."],
        "actions": ["Drop your speed well below the limit near schools.", "Scan pavements and gaps between parked cars.", "Be ready to stop immediately without harsh swerving."],
        "hcRules": ["205", "208", "210"],
        "clipIds": ["hz_06_school_child_crossing", "hz_07_zebra_approach", "tut_06_school_children"],
    },
    {
        "id": "ht_07_narrow_oncoming",
        "title": "Oncoming vehicle on a narrow road",
        "whatItLooksLike": "A van or lorry approaching on a tight street or rural lane where parked cars block one side.",
        "earlySigns": ["Parked vehicles or road works narrowing your lane ahead.", "Headlights or high vehicle roof visible over a brow.", "A passing place or gap on your left."],
        "actions": ["Slow down early and hold back behind obstructions.", "Pull into a passing place on the left if needed.", "Give way to oncoming vehicles with the clearer lane."],
        "hcRules": ["155", "163"],
        "clipIds": ["hz_09_oncoming_narrow_van", "hz_19_fog_oncoming_headlights", "tut_07_narrow_oncoming"],
    },
    {
        "id": "ht_08_slow_lorry_tractor",
        "title": "Slow lorry or tractor ahead",
        "whatItLooksLike": "A large slow vehicle climbing a hill, pulling out of a farm gate, or travelling far below your speed.",
        "earlySigns": ["Flashing amber beacon on a slow vehicle ahead.", "Large vehicle brake lights or mud on rural tarmac.", "Closing gap to a lorry ahead on a motorway."],
        "actions": ["Ease off early to keep at least a two-second gap.", "Stay back so you can see past the vehicle.", "Overtake only when you have a clear, long view ahead."],
        "hcRules": ["164", "221", "225"],
        "clipIds": ["hz_11_motorway_slow_lorry", "hz_20_rain_tractor_mud", "tut_08_slow_lorry_tractor"],
    },
    {
        "id": "ht_09_queue_ahead",
        "title": "Queue ahead round a bend or in rain",
        "whatItLooksLike": "Lines of red brake lights and hazard warning lights slowing suddenly ahead on a fast road.",
        "earlySigns": ["Overhead amber warning signals or matrix signs.", "Brake lights lighting up several cars ahead.", "Spray or fog hiding the end of a queue."],
        "actions": ["Check mirrors early and brake smoothly in good time.", "Leave a four-second gap in wet weather.", "Switch on hazard lights briefly if slowing suddenly on a motorway."],
        "hcRules": ["116", "126", "227"],
        "clipIds": ["hz_13_wet_queue_braking", "hz_21_fog_tailback_slow_build", "tut_09_queue_ahead"],
    },
    {
        "id": "ht_10_blind_bend",
        "title": "Bend with a blind view",
        "whatItLooksLike": "Hedges, walls, or trees hiding oncoming traffic, cyclists, or stopped vehicles just beyond a sharp corner.",
        "earlySigns": ["Bend warning triangle or black-and-white chevron signs.", "Road surface curving sharply out of sight.", "Trees or hedges blocking your view across the bend."],
        "actions": ["Slow down before entering the bend, not mid-corner.", "Keep well to the left and never cut the corner.", "Stay able to stop within the distance you can see clear."],
        "hcRules": ["125", "154"],
        "clipIds": ["hz_08_rural_blind_bend_cyclist", "hz_22_night_blind_bend_cyclist", "tut_10_blind_bend"],
    },
    {
        "id": "ht_11_animals_in_road",
        "title": "Animals or horse riders in the road",
        "whatItLooksLike": "Horses, dogs, or farm animals on or beside a rural lane or village street.",
        "earlySigns": ["Horse riders wearing hi-vis jackets ahead.", "Animal crossing warning signs or open farm gates.", "Oncoming traffic slowed or stopped round a bend."],
        "actions": ["Slow down to 10 mph or less near horses.", "Leave at least 2 metres of space without revving.", "Be ready to stop if a rider signals."],
        "hcRules": ["214", "215"],
        "clipIds": ["hz_23_dusk_horse_rider", "tut_11_animals_in_road"],
    },
    {
        "id": "ht_12_wet_icy_patch",
        "title": "Wet, flooded, or icy road surface",
        "whatItLooksLike": "Standing water, gleaming ice, or heavy spray reducing tyre grip and hiding potholes.",
        "earlySigns": ["Thermometer near freezing or frost on parked car roofs.", "Dark shiny tarmac or spray rising from tyres ahead.", "Drivers ahead braking early or leaving wide gaps."],
        "actions": ["Increase your following gap to four seconds or more.", "Steer, brake, and accelerate gently without sudden inputs.", "Test brakes gently after driving through shallow water."],
        "hcRules": ["121", "227", "230"],
        "clipIds": ["hz_24_night_rain_double_hazard", "tut_12_wet_icy_patch"],
    },
]

INTRO_CARDS: list[dict[str, Any]] = [
    {
        "id": "intro_1_what_is_hazard",
        "title": "What is a hazard?",
        "body": "A hazard is anything on or near the road that could make you change speed or direction.",
        "diagram": "content/hazard/guide/diagrams/intro_1_what_is_hazard.png",
    },
    {
        "id": "intro_2_developing",
        "title": "Static vs developing hazards",
        "body": "A parked car is static. A person stepping out from behind it is a developing hazard.",
        "diagram": "content/hazard/guide/diagrams/intro_2_developing.png",
    },
    {
        "id": "intro_3_why_early",
        "title": "Why tapping early matters",
        "body": "Spotting early clues gives you extra seconds to slow down calmly instead of braking hard.",
        "diagram": "content/hazard/guide/diagrams/intro_3_why_early.png",
    },
    {
        "id": "intro_4_where_to_look",
        "title": "Where to look first",
        "body": "Scan far ahead, check parked car gaps, side roads, mirrors, and pavements for movement.",
        "diagram": "content/hazard/guide/diagrams/intro_4_where_to_look.png",
    },
    {
        "id": "intro_5_scoring",
        "title": "How scoring works",
        "body": "Each hazard window scores 5 points down to 1. Tap once cleanly; repeated rapid taps score zero.",
        "diagram": "content/hazard/guide/diagrams/intro_5_scoring.png",
    },
]

R91_CLIPS: list[dict[str, Any]] = [
    {"id": "hz_15_night_pedestrian_parked", "title": "Night street: pedestrian near parked cars", "course": "suburb_practice", "introText": "Dark residential street with street lights and parked vans. Tap early for developing hazards.", "durationS": 32, "speedMps": 9.0, "conditions": {"timeOfDay": "night", "weather": "dry"}, "actorType": "pedestrian", "parkedKind": "van", "hazards": [{"id": "h_night_ped", "windowStartS": 11.0, "windowEndS": 18.0, "actorId": "hazard_actor_1", "hint": "Look for movement beside the parked van.", "explanation": "A pedestrian steps out at night from behind a parked van; slow down early."}]},
    {"id": "hz_16_rain_side_road_van", "title": "Rainy road: van edging out from side street", "course": "wolverhampton", "introText": "Wet urban road in steady rain. Watch side streets carefully.", "durationS": 34, "speedMps": 10.0, "conditions": {"timeOfDay": "day", "weather": "rain"}, "actorType": "van", "hazards": [{"id": "h_rain_van", "windowStartS": 12.0, "windowEndS": 19.0, "actorId": "hazard_actor_1", "hint": "Check the side road on your left.", "explanation": "A van creeps out in the rain; wet roads double your stopping distance."}]},
    {"id": "hz_17_dusk_cyclist_puddle", "title": "Dusk street: cyclist swerves around parked car", "course": "coventry", "introText": "Dusk light on a busy street with parked cars and cyclists.", "durationS": 32, "speedMps": 9.5, "conditions": {"timeOfDay": "dusk", "weather": "dry"}, "actorType": "cyclist", "parkedKind": "car", "hazards": [{"id": "h_dusk_cyc", "windowStartS": 10.5, "windowEndS": 17.5, "actorId": "hazard_actor_1", "hint": "Watch the cyclist ahead approaching a parked car.", "explanation": "The cyclist pulls right around a parked car; hold back and give space."}]},
    {"id": "hz_18_night_bus_and_ped", "title": "Night bus stop: bus signals to pull out", "course": "wolverhampton", "introText": "Night-time high street with street lamps and bus stops.", "durationS": 34, "speedMps": 9.5, "conditions": {"timeOfDay": "night", "weather": "dry"}, "actorType": "bus", "hazards": [{"id": "h_night_bus", "windowStartS": 13.0, "windowEndS": 20.5, "actorId": "hazard_actor_1", "hint": "Watch the stopped bus ahead on the left.", "explanation": "A bus signals right to pull out at night; yield safely when clear."}]},
    {"id": "hz_19_fog_oncoming_headlights", "title": "Foggy lane: oncoming van past parked cars", "course": "rural_practice", "introText": "Thick morning fog on a narrow country lane.", "durationS": 36, "speedMps": 10.5, "conditions": {"timeOfDay": "day", "weather": "fog"}, "actorType": "van", "parkedKind": "car", "hazards": [{"id": "h_fog_van", "windowStartS": 14.0, "windowEndS": 21.5, "actorId": "hazard_actor_1", "hint": "Watch for headlights appearing through the fog.", "explanation": "An oncoming van appears in fog past parked cars; hold back and wait."}]},
    {"id": "hz_20_rain_tractor_mud", "title": "Wet rural road: slow vehicle ahead", "course": "rural_practice", "introText": "Heavy rain on a country road with hedges.", "durationS": 36, "speedMps": 12.0, "conditions": {"timeOfDay": "day", "weather": "rain"}, "actorType": "van", "hazards": [{"id": "h_rain_slow", "windowStartS": 13.0, "windowEndS": 21.0, "actorId": "hazard_actor_1", "hint": "Watch the slow vehicle ahead in spray.", "explanation": "A slow vehicle ahead kicks up spray; ease off early in wet weather."}]},
    {"id": "hz_21_fog_tailback_slow_build", "title": "Foggy ring road: slow-building queue ahead", "course": "ring_road_practice", "introText": "Patchy fog on the ring road. Watch well ahead for braking traffic.", "durationS": 38, "speedMps": 13.5, "conditions": {"timeOfDay": "dusk", "weather": "fog"}, "actorType": "car", "hazards": [{"id": "h_fog_queue", "windowStartS": 15.0, "windowEndS": 24.0, "actorId": "hazard_actor_1", "hint": "Look for red brake lights through the fog.", "explanation": "Traffic slows gradually into a foggy queue; brake early and gently."}]},
    {"id": "hz_22_night_blind_bend_cyclist", "title": "Night bend: cyclist beyond dark corner", "course": "rural_practice", "introText": "Unlit rural lane at night with sharp bends.", "durationS": 34, "speedMps": 11.5, "conditions": {"timeOfDay": "night", "weather": "dry"}, "actorType": "cyclist", "hazards": [{"id": "h_night_bend", "windowStartS": 13.0, "windowEndS": 20.0, "actorId": "hazard_actor_1", "hint": "Scan around the bend ahead in your headlights.", "explanation": "A cyclist rides around a dark blind bend; stay slow and pass wide."}]},
    {"id": "hz_23_dusk_horse_rider", "title": "Dusk lane: slow traffic round a corner", "course": "suburb_practice", "introText": "Dusk light on a quiet tree-lined lane.", "durationS": 34, "speedMps": 9.5, "conditions": {"timeOfDay": "dusk", "weather": "dry"}, "actorType": "cyclist", "hazards": [{"id": "h_dusk_slow", "windowStartS": 12.0, "windowEndS": 19.5, "actorId": "hazard_actor_1", "hint": "Watch for slow road users near the hedge.", "explanation": "Slow road users appear at dusk; slow to 10 mph or less and leave 2 metres."}]},
    {"id": "hz_24_night_rain_double_hazard", "title": "Night rain: double hazard on wet street", "course": "wolverhampton-test-area", "introText": "Night-time rain in town. This clip has two developing hazards.", "durationS": 42, "speedMps": 9.5, "conditions": {"timeOfDay": "night", "weather": "rain"}, "actorType": "car", "hazards": [{"id": "h_nr_1", "windowStartS": 10.0, "windowEndS": 16.5, "actorId": "hazard_actor_1", "hint": "Watch the car on the left side road.", "explanation": "A car noses out from a wet side road at night; slow down early."}, {"id": "h_nr_2", "windowStartS": 24.0, "windowEndS": 31.5, "actorId": "hazard_actor_2", "hint": "Watch the pedestrian near the crossing ahead.", "explanation": "A pedestrian steps towards a wet crossing; brake early in rain."}]},
]


def _build_actor_list(spec: dict[str, Any], player: list[dict[str, Any]]) -> list[dict[str, Any]]:
    actors: list[dict[str, Any]] = []
    h0 = spec["hazards"][0]
    t_mid = int((h0["windowStartS"] + h0["windowEndS"]) / 2)
    anchor = player[min(t_mid, len(player) - 1)]
    rad = math.radians(anchor["headingDeg"])
    lx, lz = -math.cos(rad), math.sin(rad)

    if "parkedKind" in spec:
        p_ref = player[max(0, t_mid - 2)]
        prad = math.radians(p_ref["headingDeg"])
        actors.append(
            {
                "id": "parked_1",
                "kind": spec["parkedKind"],
                "keyframes": [
                    {
                        "t": 0.0,
                        "x": round(p_ref["x"] - math.cos(prad) * 2.2, 3),
                        "z": round(p_ref["z"] + math.sin(prad) * 2.2, 3),
                        "headingDeg": p_ref["headingDeg"],
                        "speedMps": 0.0,
                    }
                ],
            }
        )

    for idx, hz in enumerate(spec["hazards"]):
        aid = hz["actorId"]
        t_m = int((hz["windowStartS"] + hz["windowEndS"]) / 2)
        anc = player[min(t_m, len(player) - 1)]
        r = math.radians(anc["headingDeg"])
        alx, alz = -math.cos(r), math.sin(r)
        ts = max(0, int(hz["windowStartS"]) - 1)
        te = min(len(player) - 1, int(hz["windowEndS"]) + 2)
        atype = "pedestrian" if idx == 1 else spec["actorType"]
        actors.append(
            {
                "id": aid,
                "kind": atype,
                "keyframes": [
                    {"t": float(ts), "x": round(anc["x"] + alx * 3.5, 3), "z": round(anc["z"] + alz * 3.5, 3), "headingDeg": anc["headingDeg"], "speedMps": 1.2 if atype == "pedestrian" else 6.0},
                    {"t": float(t_m), "x": round(anc["x"] + alx * 1.2, 3), "z": round(anc["z"] + alz * 1.2, 3), "headingDeg": anc["headingDeg"], "speedMps": 1.4 if atype == "pedestrian" else 7.0},
                    {"t": float(te), "x": round(anc["x"], 3), "z": round(anc["z"], 3), "headingDeg": anc["headingDeg"], "speedMps": 0.5 if atype == "pedestrian" else 8.0},
                ],
            }
        )
    _ = (lx, lz)
    return actors


def generate_all_r91_hazards() -> None:
    hc_schema = json.loads((REPO_ROOT / "content" / "schemas" / "hazardclip.v0.schema.json").read_text(encoding="utf-8"))
    GUIDE_DIR.mkdir(parents=True, exist_ok=True)
    GUIDE_DIAGRAMS_DIR.mkdir(parents=True, exist_ok=True)

    # 1. 5 intro diagrams
    for idx, card in enumerate(INTRO_CARDS):
        c = DualCanvas(512, bg=GRASS)
        c.rect(176, 0, 160, 512, ASPHALT)
        c.rect(252, 0, 8, 512, WHITE)
        c.car(216, 360, 38, 66, PLAYER_BLUE)
        if idx == 0:
            c.car(216, 160, 38, 66, OTHER_GREY)
        elif idx == 1:
            c.car(170, 210, 38, 66, OTHER_GREY)
            c.circle(205, 190, 18, AMBER)
        elif idx == 2:
            c.rect(196, 170, 40, 140, AMBER)
        elif idx == 3:
            c.rect(176, 120, 44, 120, CYCLE_GREEN)
            c.circle(216, 170, 22, AMBER)
        else:
            for k, col in enumerate((CYCLE_GREEN, AMBER, OTHER_GREY)):
                c.rect(190, 110 + k * 55, 132, 36, col)
        stem = Path(card["diagram"]).stem
        c.write(GUIDE_DIAGRAMS_DIR / f"{stem}.svg", GUIDE_DIAGRAMS_DIR / f"{stem}.png")

    guide_doc = {"schemaVersion": "0.1", "introCards": INTRO_CARDS, "hazardTypes": HAZARD_TYPES}
    (GUIDE_DIR / "hazard_types.json").write_text(
        json.dumps(guide_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )

    # 2. 12 tutorial clips (8-12s on suburb_practice)
    tut_player = _sample_course_path("suburb_practice", 10, 8.5)
    for i, ht in enumerate(HAZARD_TYPES, 1):
        tid = f"tut_{i:02d}_{ht['id'][6:]}"
        spec = {
            "id": tid,
            "kind": "tutorial",
            "title": f"Tutorial: {ht['title']}",
            "course": "suburb_practice",
            "introText": f"Watch for: {ht['earlySigns'][0]}",
            "durationS": 10,
            "actorType": "pedestrian" if "pedestrian" in tid or "school" in tid else ("cyclist" if "cyclist" in tid or "bend" in tid else "car"),
            "hazards": [
                {
                    "id": f"h_{tid}",
                    "windowStartS": 3.0,
                    "windowEndS": 7.5,
                    "actorId": "hazard_actor_1",
                    "hint": ht["earlySigns"][0],
                    "explanation": ht["actions"][0],
                }
            ],
        }
        clip = {
            "hazardClipFormatVersion": "0.1",
            "id": tid,
            "kind": "tutorial",
            "title": spec["title"],
            "course": "suburb_practice",
            "introText": spec["introText"],
            "durationS": 10,
            "player": tut_player,
            "actors": _build_actor_list(spec, tut_player),
            "hazards": spec["hazards"],
        }
        out_p = GUIDE_DIR / f"{tid}.json"
        out_p.write_text(json.dumps(clip, indent=2) + "\n", encoding="utf-8")
        jsonschema.validate(instance=clip, schema=hc_schema)

    # 3. 10 round-3 hazard clips (hz_15_night..hz_24_night) using R93 careful paths & timing
    from ltl_pipeline.hazard_clips import _apply_careful_driver, _build_actors, _normalized_spec

    for raw_spec in R91_CLIPS:
        cid = raw_spec["id"]
        akind = raw_spec["actorType"]
        if len(raw_spec["hazards"]) > 1:
            btype = "double_hazard"
        elif "oncoming" in cid:
            btype = "oncoming_squeeze"
        elif any(k in cid for k in ("tractor", "tailback", "horse")):
            btype = "slow_ahead"
        elif akind == "pedestrian":
            btype = "cross_from_left"
        elif akind == "cyclist":
            btype = "cyclist_swerve"
        elif akind == "bus":
            btype = "bus_pullout"
        else:
            btype = "side_pullout"
        spec = _normalized_spec({**raw_spec, "actorKind": akind, "actorType": btype})
        course = spec["course"]
        player = _sample_course_path(course, spec["durationS"], spec["speedMps"])
        actors = _build_actors(spec, player)
        player = _apply_careful_driver(player, actors, spec["durationS"])
        clip = {
            "hazardClipFormatVersion": "0.1",
            "id": spec["id"],
            "kind": "practice",
            "title": spec["title"],
            "course": course,
            "introText": spec["introText"],
            "durationS": spec["durationS"],
            "conditions": spec["conditions"],
            "player": player,
            "actors": actors,
            "hazards": spec["hazards"],
        }
        out_p = HAZARD_DIR / f"{spec['id']}.json"
        out_p.write_text(json.dumps(clip, indent=2) + "\n", encoding="utf-8")
        jsonschema.validate(instance=clip, schema=hc_schema)

    print("Generated hazard_types.json, 5 intro diagrams, 12 tutorial clips, and 10 round-3 hazard clips.")


if __name__ == "__main__":
    generate_all_r91_hazards()
