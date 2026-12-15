# ruff: noqa: E501
"""Generate and lint 14 original 30-40 s hazard awareness clips (R79.1 / R79.1b)."""

from __future__ import annotations

import json
import math
from pathlib import Path
from typing import Any

import jsonschema

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT

CITIES_DIR = REPO_ROOT / "content" / "cities"
HAZARD_DIR = REPO_ROOT / "content" / "hazard"
HAZARD_SCHEMA = REPO_ROOT / "content" / "schemas" / "hazardclip.v0.schema.json"
VOICE_EN_PATH = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "voice.json"
VOICE_XA_PATH = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "voice.json"

# 14 distinct scenarios (15 total scoring hazards -> 75 max points, matching 44/75 pass threshold)
CLIP_SPECS: list[dict[str, Any]] = [
    {
        "id": "hz_01_parked_pedestrian",
        "title": "Pedestrian steps out from behind a parked van",
        "course": "suburb_practice",
        "introText": "Quiet residential street with parked vans. Tap when you see a hazard start to develop.",
        "durationS": 32,
        "speedMps": 9.0,
        "actorKind": "pedestrian",
        "actorType": "cross_from_left",
        "parkedKind": "van",
        "hazards": [
            {
                "id": "h_ped_step_out",
                "windowStartS": 11.0,
                "windowEndS": 18.0,
                "explanation": "A person steps out from behind a parked van; slow down early and be ready to stop.",
            }
        ],
    },
    {
        "id": "hz_02_side_road_pullout",
        "title": "Car noses out from a side road on the left",
        "course": "suburb_practice",
        "introText": "Suburban road with side junctions. Tap when a vehicle becomes a developing hazard.",
        "durationS": 32,
        "speedMps": 11.0,
        "actorKind": "car",
        "actorType": "side_pullout",
        "hazards": [
            {
                "id": "h_side_pullout",
                "windowStartS": 12.0,
                "windowEndS": 19.0,
                "explanation": "The car at the side road edges past the give way line into your path.",
            }
        ],
    },
    {
        "id": "hz_03_bus_pulling_out",
        "title": "Bus signals right to pull away from a stop",
        "course": "wolverhampton",
        "introText": "Town street with bus stops ahead. Tap when you see a hazard start to develop.",
        "durationS": 34,
        "speedMps": 10.0,
        "actorKind": "bus",
        "actorType": "bus_pullout",
        "hazards": [
            {
                "id": "h_bus_signal",
                "windowStartS": 13.0,
                "windowEndS": 21.0,
                "explanation": "Rule 223: the bus signals right to pull out; hold back and let it merge safely.",
            }
        ],
    },
    {
        "id": "hz_04_cyclist_parked_car",
        "title": "Cyclist pulls right past parked cars",
        "course": "wolverhampton",
        "introText": "Urban street with parked cars and cyclists. Tap when you spot the developing hazard.",
        "durationS": 32,
        "speedMps": 10.0,
        "actorKind": "cyclist",
        "actorType": "cyclist_swerve",
        "parkedKind": "car",
        "hazards": [
            {
                "id": "h_cyclist_swerve",
                "windowStartS": 10.0,
                "windowEndS": 17.0,
                "explanation": "The cyclist moves out into your lane to pass a parked car; hold back behind them.",
            }
        ],
    },
    {
        "id": "hz_05_car_door_opens",
        "title": "Driver opens door into the road beside parked cars",
        "course": "coventry",
        "introText": "Busy town street with kerbside parking. Tap when you see a hazard developing.",
        "durationS": 32,
        "speedMps": 9.5,
        "actorKind": "pedestrian",
        "actorType": "door_open",
        "parkedKind": "car",
        "hazards": [
            {
                "id": "h_door_open",
                "windowStartS": 12.0,
                "windowEndS": 18.5,
                "explanation": "Someone steps out on the traffic side of a parked car; leave at least one metre room.",
            }
        ],
    },
    {
        "id": "hz_06_school_child_crossing",
        "title": "Child runs toward the kerb near a school",
        "course": "wolverhampton-test-area",
        "introText": "Passing a school area at 20 mph. Tap when you spot a developing hazard.",
        "durationS": 32,
        "speedMps": 8.5,
        "actorKind": "pedestrian",
        "actorType": "cross_from_left",
        "hazards": [
            {
                "id": "h_school_child",
                "windowStartS": 11.0,
                "windowEndS": 17.5,
                "explanation": "Rule 208: watch the kerb near schools and slow down as a child moves toward the road.",
            }
        ],
    },
    {
        "id": "hz_07_zebra_approach",
        "title": "Pedestrian walks up to a zebra crossing",
        "course": "coventry",
        "introText": "Approaching a pedestrian crossing in town. Tap when you see the hazard developing.",
        "durationS": 34,
        "speedMps": 10.0,
        "actorKind": "pedestrian",
        "actorType": "cross_from_left",
        "hazards": [
            {
                "id": "h_zebra_ped",
                "windowStartS": 14.0,
                "windowEndS": 21.0,
                "explanation": "Rule 195: a pedestrian reaches the zebra crossing; slow down and prepare to stop.",
            }
        ],
    },
    {
        "id": "hz_08_rural_blind_bend_cyclist",
        "title": "Slow cyclist just beyond a rural bend",
        "course": "rural_practice",
        "introText": "Country lane with hedges and bends. Tap when you see a hazard start to develop.",
        "durationS": 36,
        "speedMps": 13.0,
        "actorKind": "cyclist",
        "actorType": "slow_ahead",
        "hazards": [
            {
                "id": "h_rural_cyclist",
                "windowStartS": 15.0,
                "windowEndS": 22.0,
                "explanation": "A slow cyclist appears ahead on a narrow lane; slow down and wait for a safe view to pass.",
            }
        ],
    },
    {
        "id": "hz_09_oncoming_narrow_van",
        "title": "Oncoming van squeezes past a parked car",
        "course": "rural_practice",
        "introText": "Narrow village road with oncoming traffic. Tap when a hazard starts to develop.",
        "durationS": 34,
        "speedMps": 11.0,
        "actorKind": "van",
        "actorType": "oncoming_squeeze",
        "parkedKind": "car",
        "hazards": [
            {
                "id": "h_oncoming_van",
                "windowStartS": 12.0,
                "windowEndS": 19.0,
                "explanation": "An oncoming van pulls across the centre line past a parked car; ease off and give space.",
            }
        ],
    },
    {
        "id": "hz_10_ring_road_lane_cut",
        "title": "Car changes lane across your path without space",
        "course": "ring_road_practice",
        "introText": "Multi-lane ring road with busy traffic. Tap when you see a hazard developing.",
        "durationS": 34,
        "speedMps": 14.0,
        "actorKind": "car",
        "actorType": "lane_cut",
        "hazards": [
            {
                "id": "h_lane_cut",
                "windowStartS": 13.0,
                "windowEndS": 20.0,
                "explanation": "A car from the adjacent lane drifts into your gap; drop back to restore a two-second space.",
            }
        ],
    },
    {
        "id": "hz_11_motorway_slow_lorry",
        "title": "Slow vehicle ahead on the motorway approach in rain",
        "course": "m54-j2",
        "introText": "Motorway lane driving in heavy spray. Tap when you see a developing hazard.",
        "durationS": 38,
        "speedMps": 22.0,
        "conditions": {"timeOfDay": "day", "weather": "rain"},
        "actorKind": "van",
        "actorType": "slow_ahead",
        "hazards": [
            {
                "id": "h_mwy_slow",
                "windowStartS": 14.0,
                "windowEndS": 22.0,
                "explanation": "You are closing quickly on a slow goods van ahead; check mirrors and plan an early lane change.",
            }
        ],
    },
    {
        "id": "hz_12_motorway_slip_merge",
        "title": "Car joins from the left slip road at night",
        "course": "m54-j2",
        "introText": "Passing a motorway entry slip road at night. Tap when you spot the developing hazard.",
        "durationS": 36,
        "speedMps": 22.0,
        "conditions": {"timeOfDay": "night", "weather": "dry"},
        "actorKind": "car",
        "actorType": "side_pullout",
        "hazards": [
            {
                "id": "h_slip_merge",
                "windowStartS": 13.0,
                "windowEndS": 20.0,
                "explanation": "Rule 259: a vehicle is merging from the slip road; adjust speed or move right if clear.",
            }
        ],
    },
    {
        "id": "hz_13_wet_queue_braking",
        "title": "Lead car brakes hard for queuing traffic",
        "course": "wolverhampton-test-area",
        "introText": "Approach to a busy junction in town. Tap when you see a hazard developing.",
        "durationS": 34,
        "speedMps": 12.0,
        "actorKind": "car",
        "actorType": "slow_ahead",
        "hazards": [
            {
                "id": "h_queue_brake",
                "windowStartS": 14.0,
                "windowEndS": 21.0,
                "explanation": "Traffic ahead slows sharply for a queue; brake early to keep a safe stopping gap.",
            }
        ],
    },
    {
        "id": "hz_14_double_hazard_town",
        "title": "Bus pulls out and a pedestrian steps out",
        "course": "wolverhampton",
        "introText": "Busy high street with two developing hazards. Tap once as each hazard starts.",
        "durationS": 42,
        "speedMps": 9.5,
        "actorKind": "bus",
        "actorType": "double_hazard",
        "parkedKind": "van",
        "hazards": [
            {
                "id": "h_double_bus",
                "windowStartS": 10.0,
                "windowEndS": 16.5,
                "explanation": "Rule 223: the bus signals to pull out from the kerb ahead.",
            },
            {
                "id": "h_double_ped",
                "windowStartS": 24.0,
                "windowEndS": 31.0,
                "explanation": "Rule 206: a pedestrian steps into the road past a parked van.",
            },
        ],
    },
    {
        "id": "hz_15_wolverhampton_zebra_ped",
        "title": "Pedestrian approaches zebra crossing in wet weather",
        "course": "wolverhampton-test-area",
        "introText": "Wet weather in Wolverhampton. Tap when you see a hazard start to develop.",
        "durationS": 32,
        "speedMps": 9.5,
        "actorKind": "pedestrian",
        "actorType": "cross_from_left",
        "parkedKind": "car",
        "hazards": [
            {
                "id": "h_leeds_zebra",
                "windowStartS": 11.0,
                "windowEndS": 18.0,
                "explanation": "Rule 195: a pedestrian walks up to the crossing in rain; allow double stopping distance.",
            }
        ],
    },
    {
        "id": "hz_16_wolverhampton_bus_pullout",
        "title": "City bus pulls out in busy town traffic",
        "course": "wolverhampton",
        "introText": "Busy town street in Wolverhampton. Tap when you see a developing hazard.",
        "durationS": 34,
        "speedMps": 9.5,
        "actorKind": "bus",
        "actorType": "bus_pullout",
        "hazards": [
            {
                "id": "h_bham_bus",
                "windowStartS": 13.0,
                "windowEndS": 20.5,
                "explanation": "Rule 223: the bus signals right to leave the stop; hold back safely.",
            }
        ],
    },
    {
        "id": "hz_17_queslett_entry_merge",
        "title": "Car noses out on roundabout approach at dusk",
        "course": "queslett_roundabout",
        "introText": "Dusk traffic approaching Queslett roundabout. Tap when a vehicle becomes a hazard.",
        "durationS": 32,
        "speedMps": 11.0,
        "conditions": {"timeOfDay": "dusk", "weather": "rain"},
        "actorKind": "car",
        "actorType": "side_pullout",
        "hazards": [
            {
                "id": "h_queslett_pull",
                "windowStartS": 12.0,
                "windowEndS": 19.0,
                "explanation": "A car creeps out past the give-way line in dusk light; ease off early.",
            }
        ],
    },
    {
        "id": "hz_18_coventry_door_rain",
        "title": "Car door opens beside parked row in rain",
        "course": "coventry",
        "introText": "Wet weather along a parked Coventry street. Tap when you see a hazard start to develop.",
        "durationS": 34,
        "speedMps": 10.0,
        "actorKind": "car",
        "actorType": "door_open",
        "hazards": [
            {
                "id": "h_cov_door_rain",
                "windowStartS": 12.0,
                "windowEndS": 19.5,
                "explanation": "Rule 239: watch for drivers opening doors on wet streets and leave extra clearance.",
            }
        ],
    },
    {
        "id": "hz_19_rural_dusk_cyclist",
        "title": "Cyclist swerves round a puddle in rainy dusk",
        "course": "rural_practice",
        "introText": "Rainy dusk on a narrow country road. Tap when you spot the developing hazard.",
        "durationS": 36,
        "speedMps": 12.5,
        "actorKind": "cyclist",
        "actorType": "cyclist_swerve",
        "hazards": [
            {
                "id": "h_rural_dusk_cyc",
                "windowStartS": 13.5,
                "windowEndS": 20.5,
                "explanation": "Rule 212: the cyclist swings right round surface water in poor light; hold back.",
            }
        ],
    },
    {
        "id": "hz_20_ring_dusk_lane_cut",
        "title": "Car cuts into your lane on dusk dual carriageway",
        "course": "ring_road_practice",
        "introText": "Dusk dual traffic on the ring road. Tap when you see a hazard developing.",
        "durationS": 34,
        "speedMps": 14.0,
        "actorKind": "car",
        "actorType": "lane_cut",
        "hazards": [
            {
                "id": "h_ring_dusk_cut",
                "windowStartS": 13.0,
                "windowEndS": 20.0,
                "explanation": "A car drifts into your lane at dusk; ease off to restore a safe gap.",
            }
        ],
    },
    {
        "id": "hz_21_suburb_dusk_pickup",
        "title": "Pedestrian steps out near parked van at dusk",
        "course": "suburb_practice",
        "introText": "Dusk pickup outside homes and parked vans. Tap when you see a developing hazard.",
        "durationS": 32,
        "speedMps": 9.0,
        "actorKind": "pedestrian",
        "actorType": "cross_from_left",
        "parkedKind": "van",
        "hazards": [
            {
                "id": "h_suburb_dusk_ped",
                "windowStartS": 11.5,
                "windowEndS": 18.0,
                "explanation": "Rule 205: a pedestrian steps from behind a parked van in dim dusk light.",
            }
        ],
    },
    {
        "id": "hz_22_m54_rain_slow_lorry",
        "title": "Slow van ahead in motorway spray",
        "course": "m54-j2",
        "introText": "Wet weather and spray on the motorway approach. Tap early when you see the slow vehicle.",
        "durationS": 40,
        "speedMps": 22.0,
        "actorKind": "van",
        "actorType": "slow_ahead",
        "hazards": [
            {
                "id": "h_m54_spray_slow",
                "windowStartS": 14.0,
                "windowEndS": 23.0,
                "explanation": "Rule 227: closing distance grows fast in spray; spot the slow van early and plan ahead.",
            }
        ],
    },
    {
        "id": "hz_23_coventry_double_rain",
        "title": "Double hazard in rainy dusk: bus pulls out then pedestrian crosses",
        "course": "coventry",
        "introText": "Rainy dusk in Coventry with two developing hazards. Tap once as each hazard starts.",
        "durationS": 42,
        "speedMps": 9.5,
        "actorKind": "bus",
        "actorType": "double_hazard",
        "parkedKind": "van",
        "hazards": [
            {
                "id": "h_leeds_d_bus",
                "windowStartS": 10.0,
                "windowEndS": 16.5,
                "explanation": "Rule 223: the bus signals right to pull out in rainy dusk.",
            },
            {
                "id": "h_leeds_d_ped",
                "windowStartS": 24.0,
                "windowEndS": 31.0,
                "explanation": "Rule 205: a pedestrian steps into the road past a parked van.",
            },
        ],
    },
    {
        "id": "hz_24_wolverhampton_double_peak",
        "title": "Double hazard in peak hour: bus pulls out then pedestrian crosses",
        "course": "wolverhampton-test-area",
        "introText": "Peak hour traffic in Wolverhampton with two developing hazards. Tap once as each starts.",
        "durationS": 42,
        "speedMps": 9.5,
        "actorKind": "bus",
        "actorType": "double_hazard",
        "parkedKind": "van",
        "hazards": [
            {
                "id": "h_bham_d_bus",
                "windowStartS": 10.0,
                "windowEndS": 16.5,
                "explanation": "Rule 223: the bus pulls out into peak-hour traffic.",
            },
            {
                "id": "h_bham_d_ped",
                "windowStartS": 24.0,
                "windowEndS": 31.0,
                "explanation": "Rule 206: a pedestrian steps out from behind a parked van.",
            },
        ],
    },
    {
        "id": "hz_25_suburb_driveway_reverse",
        "title": "Car reverses out of a residential driveway",
        "course": "suburb_practice",
        "introText": "Quiet residential street with driveways. Tap when you see a developing hazard.",
        "durationS": 42,
        "speedMps": 9.0,
        "actorKind": "car",
        "actorType": "side_pullout",
        "hazards": [
            {
                "id": "h_suburb_driveway",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Check the driveways and hedges on your left.",
                "explanation": "Rule 201: a car reverses out of a driveway into your path; slow down early.",
            }
        ],
    },
    {
        "id": "hz_26_ring_motorcyclist_filter",
        "title": "Motorcyclist filters past queuing ring-road traffic",
        "course": "ring_road_practice",
        "introText": "Busy ring-road lanes. Tap when you spot a two-wheeler becoming a hazard.",
        "durationS": 42,
        "speedMps": 12.0,
        "actorKind": "cyclist",
        "actorType": "cyclist_swerve",
        "hazards": [
            {
                "id": "h_ring_filter",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the lane lines for two-wheeled riders filtering through.",
                "explanation": "Rule 211: watch for riders filtering between slow lanes.",
            }
        ],
    },
    {
        "id": "hz_27_rural_slow_tractor",
        "title": "Slow tractor ahead after a rural bend",
        "course": "rural_practice",
        "introText": "Country road with bends and farm entrances. Tap when you see a slow vehicle.",
        "durationS": 44,
        "speedMps": 12.0,
        "actorKind": "lorry",
        "actorType": "slow_ahead",
        "hazards": [
            {
                "id": "h_rural_tractor",
                "windowStartS": 23.0,
                "windowEndS": 31.0,
                "hint": "Look as far round the bend ahead as you can.",
                "explanation": "Rule 154: slow farm vehicles appear around country bends; hold back safely.",
            }
        ],
    },
    {
        "id": "hz_28_queslett_sudden_brake",
        "title": "Car ahead brakes suddenly in fog on roundabout approach",
        "course": "queslett_roundabout",
        "introText": "Misty approach to Queslett roundabout. Tap when traffic ahead becomes a hazard.",
        "durationS": 42,
        "speedMps": 11.0,
        "conditions": {"timeOfDay": "day", "weather": "fog"},
        "actorKind": "car",
        "actorType": "slow_ahead",
        "hazards": [
            {
                "id": "h_queslett_brake",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the brake lights of the car ahead.",
                "explanation": "Rule 126: keep a two-second gap so sudden braking ahead never catches you out.",
            }
        ],
    },
    {
        "id": "hz_29_wolverhampton_emergency_vehicle",
        "title": "Emergency vehicle approaches from side street",
        "course": "wolverhampton",
        "introText": "Town street with side junctions. Tap when an emergency vehicle becomes a hazard.",
        "durationS": 42,
        "speedMps": 9.5,
        "actorKind": "van",
        "actorType": "side_pullout",
        "hazards": [
            {
                "id": "h_wolv_emergency",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Scan side streets ahead for approaching vehicles.",
                "explanation": "Rule 219: look and listen for emergency vehicles and give way safely.",
            }
        ],
    },
    {
        "id": "hz_30_suburb_ball_and_child",
        "title": "Ball rolls into the road near parked cars",
        "course": "suburb_practice",
        "introText": "Suburban street near front gardens. Tap when you see a hazard developing.",
        "durationS": 42,
        "speedMps": 9.0,
        "actorKind": "pedestrian",
        "actorType": "cross_from_left",
        "parkedKind": "car",
        "hazards": [
            {
                "id": "h_suburb_ball",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the pavement edge beside the parked cars.",
                "explanation": "Rule 206: a ball in the road often means a child will follow; slow down.",
            }
        ],
    },
    {
        "id": "hz_31_m54_dusk_merge",
        "title": "Dusk lane cut near M54 motorway slip road",
        "course": "m54-j2",
        "introText": "Dusk traffic near a motorway slip road. Tap when you see a developing hazard.",
        "durationS": 40,
        "speedMps": 15.0,
        "conditions": {"timeOfDay": "dusk", "weather": "dry"},
        "actorKind": "car",
        "actorType": "lane_cut",
        "hazards": [
            {
                "id": "h_m54_dusk_merge",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the lane beside you near the slip road.",
                "explanation": "Rule 259: a car moves across from the left lane at dusk; hold back smoothly.",
            }
        ],
    },
    {
        "id": "hz_32_queslett_rain_cyclist",
        "title": "Cyclist pulls out on wet roundabout approach",
        "course": "queslett_roundabout",
        "introText": "Wet weather approaching Queslett roundabout. Tap when you see a developing hazard.",
        "durationS": 40,
        "speedMps": 10.5,
        "conditions": {"timeOfDay": "day", "weather": "rain"},
        "actorKind": "cyclist",
        "actorType": "cyclist_swerve",
        "parkedKind": "car",
        "hazards": [
            {
                "id": "h_queslett_rain_cyc",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the kerb ahead on your left in the rain.",
                "explanation": "Rule 163: the cyclist moves out to clear a parked car in rain; hold back and give room.",
            }
        ],
    },
    {
        "id": "hz_33_suburb_parked_pedestrian",
        "title": "Pedestrian steps between parked cars",
        "course": "suburb_practice",
        "introText": "Suburban street lined with parked cars. Tap when you see a hazard start to develop.",
        "durationS": 44,
        "speedMps": 9.0,
        "conditions": {"timeOfDay": "day", "weather": "dry"},
        "actorKind": "pedestrian",
        "actorType": "cross_from_left",
        "parkedKind": "car",
        "hazards": [
            {
                "id": "h_suburb_parked_ped",
                "windowStartS": 21.0,
                "windowEndS": 28.0,
                "hint": "Watch the gap between parked cars on your left.",
                "explanation": "Rule 206: a pedestrian steps out from between parked cars; slow early and prepare to stop.",
            }
        ],
    },
    {
        "id": "hz_34_wolverhampton_cyclist_bus",
        "title": "Cyclist overtakes a stopped bus ahead",
        "course": "wolverhampton",
        "introText": "Busy town road with a bus ahead. Tap when you see a hazard start to develop.",
        "durationS": 46,
        "speedMps": 9.5,
        "conditions": {"timeOfDay": "day", "weather": "dry"},
        "actorKind": "cyclist",
        "actorType": "cyclist_swerve",
        "parkedKind": "bus",
        "hazards": [
            {
                "id": "h_wolv_cyc_bus",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch behind the stopped bus on the left.",
                "explanation": "Rule 163 and 211: a cyclist pulls out to overtake the bus; hold back and leave room.",
            }
        ],
    },
    {
        "id": "hz_35_coventry_side_road_car",
        "title": "Car emerges from a side road ahead",
        "course": "coventry",
        "introText": "City approach with side junctions. Tap when you see a developing hazard.",
        "durationS": 48,
        "speedMps": 10.0,
        "conditions": {"timeOfDay": "day", "weather": "dry"},
        "actorKind": "car",
        "actorType": "side_pullout",
        "hazards": [
            {
                "id": "h_cov_side_car",
                "windowStartS": 23.0,
                "windowEndS": 30.0,
                "hint": "Watch the side road mouth on your left.",
                "explanation": "Rule 172: the side-road car noses out past give way; ease off early.",
            }
        ],
    },
    {
        "id": "hz_36_suburb_door_opening",
        "title": "Driver door opens on parked car",
        "course": "suburb_practice",
        "introText": "Narrow street with parked cars. Tap when you see a hazard start to develop.",
        "durationS": 45,
        "speedMps": 9.0,
        "conditions": {"timeOfDay": "day", "weather": "dry"},
        "actorKind": "car",
        "actorType": "door_open",
        "hazards": [
            {
                "id": "h_suburb_door_open",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the driver side of parked cars ahead.",
                "explanation": "Rule 239: a parked car door swings open into your lane; slow and give door-width clearance.",
            }
        ],
    },
    {
        "id": "hz_37_rural_horse_rider",
        "title": "Horse rider ahead on rural bend",
        "course": "rural_practice",
        "introText": "Country lane with hedgerows. Tap when you see a hazard start to develop.",
        "durationS": 50,
        "speedMps": 10.5,
        "conditions": {"timeOfDay": "day", "weather": "dry"},
        "actorKind": "cyclist",
        "actorType": "cyclist_swerve",
        "hazards": [
            {
                "id": "h_rural_horse_rider",
                "windowStartS": 24.0,
                "windowEndS": 31.0,
                "hint": "Watch the left verge round the country lane.",
                "explanation": "Rule 215: slow down to under 10 mph and pass the horse rider at least 2 metres wide.",
            }
        ],
    },
    {
        "id": "hz_38_ring_lorry_left_turn",
        "title": "Long lorry swings out to turn left",
        "course": "ring_road_practice",
        "introText": "Multi-lane ring road. Tap when you see a developing hazard.",
        "durationS": 48,
        "speedMps": 11.5,
        "conditions": {"timeOfDay": "day", "weather": "dry"},
        "actorKind": "lorry",
        "actorType": "lane_cut",
        "hazards": [
            {
                "id": "h_ring_lorry_turn",
                "windowStartS": 23.0,
                "windowEndS": 30.0,
                "hint": "Watch the long lorry in the lane beside you.",
                "explanation": "Rule 221: a long lorry needs extra room to turn left; hold back and do not undertake.",
            }
        ],
    },
    {
        "id": "hz_39_wolverhampton_night_ped_cross",
        "title": "Pedestrian crosses from between parked vans at night",
        "course": "wolverhampton",
        "introText": "Lit town street at night. Tap when you see a hazard start to develop.",
        "durationS": 44,
        "speedMps": 9.5,
        "conditions": {"timeOfDay": "night", "weather": "dry"},
        "actorKind": "pedestrian",
        "actorType": "cross_from_left",
        "parkedKind": "van",
        "hazards": [
            {
                "id": "h_wolv_night_ped",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the gap between parked vans under the street lights.",
                "explanation": "Rule 206: a pedestrian steps out at night; slow early and prepare to stop.",
            }
        ],
    },
    {
        "id": "hz_40_coventry_rain_side_van",
        "title": "Delivery van noses out from a wet side road",
        "course": "coventry",
        "introText": "City street in rain. Tap when you see a developing hazard.",
        "durationS": 46,
        "speedMps": 10.0,
        "conditions": {"timeOfDay": "day", "weather": "rain"},
        "actorKind": "van",
        "actorType": "side_pullout",
        "hazards": [
            {
                "id": "h_cov_rain_van",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the wet side junction on your left.",
                "explanation": "Rule 172 and 227: the van edges past give way on wet tarmac; ease off early.",
            }
        ],
    },
    {
        "id": "hz_41_wolverhampton_dusk_bus_pullout",
        "title": "Bus signals right to pull out at dusk",
        "course": "wolverhampton",
        "introText": "Dusk town street with bus stops. Tap when you see a developing hazard.",
        "durationS": 44,
        "speedMps": 9.5,
        "conditions": {"timeOfDay": "dusk", "weather": "dry"},
        "actorKind": "bus",
        "actorType": "bus_pullout",
        "hazards": [
            {
                "id": "h_wolv_dusk_bus",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the bus stop ahead on your left.",
                "explanation": "Rule 223: the bus signals right at dusk; hold back and let it pull out.",
            }
        ],
    },
    {
        "id": "hz_42_suburb_rain_door_open",
        "title": "Car door opens on a wet suburban street",
        "course": "suburb_practice",
        "introText": "Wet residential street with parked cars. Tap when you see a developing hazard.",
        "durationS": 44,
        "speedMps": 9.0,
        "conditions": {"timeOfDay": "day", "weather": "rain"},
        "actorKind": "car",
        "actorType": "door_open",
        "hazards": [
            {
                "id": "h_suburb_rain_door",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the offside doors of parked cars in the rain.",
                "explanation": "Rule 239: leave a full door's width when passing parked cars in rain.",
            }
        ],
    },
    {
        "id": "hz_43_rural_fog_oncoming_van",
        "title": "Oncoming van appears through country lane fog",
        "course": "rural_practice",
        "introText": "Misty rural lane. Tap when you see a hazard start to develop.",
        "durationS": 46,
        "speedMps": 10.5,
        "conditions": {"timeOfDay": "day", "weather": "fog"},
        "actorKind": "van",
        "actorType": "oncoming_narrow",
        "hazards": [
            {
                "id": "h_rural_fog_van",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the narrow road ahead in the fog.",
                "explanation": "Rule 234: reduce speed in fog and give way at narrow pinches.",
            }
        ],
    },
    {
        "id": "hz_44_ring_rain_queue_brake",
        "title": "Traffic ahead brakes sharply on wet ring road",
        "course": "ring_road_practice",
        "introText": "Wet multi-lane ring road. Tap when you see a developing hazard.",
        "durationS": 46,
        "speedMps": 12.0,
        "conditions": {"timeOfDay": "day", "weather": "rain"},
        "actorKind": "car",
        "actorType": "queue_brake",
        "hazards": [
            {
                "id": "h_ring_rain_queue",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the brake lights building ahead in the rain.",
                "explanation": "Rule 126 and 227: leave a four-second gap in rain and brake smoothly early.",
            }
        ],
    },
    {
        "id": "hz_45_m54_night_slow_lorry",
        "title": "Slow lorry climbs M54 gradient at night",
        "course": "m54-j2",
        "introText": "Motorway at night. Tap when you see a hazard start to develop.",
        "durationS": 48,
        "speedMps": 15.0,
        "conditions": {"timeOfDay": "night", "weather": "dry"},
        "actorKind": "lorry",
        "actorType": "slow_ahead",
        "hazards": [
            {
                "id": "h_m54_night_lorry",
                "windowStartS": 23.0,
                "windowEndS": 30.0,
                "hint": "Watch the rear lights of the heavy lorry ahead.",
                "explanation": "Rule 264: spot slow lorries early at night and plan a smooth lane change.",
            }
        ],
    },
    {
        "id": "hz_46_queslett_dusk_entry_merge",
        "title": "Car merges late on Queslett approach at dusk",
        "course": "queslett_roundabout",
        "introText": "Dusk approach to Queslett roundabout. Tap when you see a developing hazard.",
        "durationS": 46,
        "speedMps": 11.0,
        "conditions": {"timeOfDay": "dusk", "weather": "dry"},
        "actorKind": "car",
        "actorType": "lane_cut",
        "hazards": [
            {
                "id": "h_queslett_dusk_merge",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the lane beside you before the roundabout.",
                "explanation": "Rule 184: anticipate late lane changes on roundabout approaches.",
            }
        ],
    },
    {
        "id": "hz_47_rural_dusk_blind_cyclist",
        "title": "Cyclist rounds a blind rural bend at dusk",
        "course": "rural_practice",
        "introText": "Dusk country lane. Tap when you see a hazard start to develop.",
        "durationS": 48,
        "speedMps": 10.5,
        "conditions": {"timeOfDay": "dusk", "weather": "dry"},
        "actorKind": "cyclist",
        "actorType": "blind_bend_cyclist",
        "hazards": [
            {
                "id": "h_rural_dusk_cyc",
                "windowStartS": 23.0,
                "windowEndS": 30.0,
                "hint": "Watch the left verge as you enter the dusk bend.",
                "explanation": "Rule 154 and 163: keep speed low round blind bends for cyclists ahead.",
            }
        ],
    },
    {
        "id": "hz_48_coventry_night_ped_step",
        "title": "Pedestrian steps off kerb near shops at night",
        "course": "coventry",
        "introText": "Busy city street at night. Tap when you see a developing hazard.",
        "durationS": 46,
        "speedMps": 9.5,
        "conditions": {"timeOfDay": "night", "weather": "dry"},
        "actorKind": "pedestrian",
        "actorType": "cross_from_left",
        "parkedKind": "car",
        "hazards": [
            {
                "id": "h_cov_night_ped",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the pavement edge by parked cars at night.",
                "explanation": "Rule 206: pedestrians at night may misjudge your speed; slow early.",
            }
        ],
    },
    {
        "id": "hz_49_m54_rain_slip_merge",
        "title": "Car joins from wet M54 slip road",
        "course": "m54-j2",
        "introText": "Motorway in rain near junction 2. Tap when you see a developing hazard.",
        "durationS": 48,
        "speedMps": 15.0,
        "conditions": {"timeOfDay": "day", "weather": "rain"},
        "actorKind": "car",
        "actorType": "lane_cut",
        "hazards": [
            {
                "id": "h_m54_rain_merge",
                "windowStartS": 23.0,
                "windowEndS": 30.0,
                "hint": "Watch the slip road joining on your left in the rain.",
                "explanation": "Rule 259: ease off or move right safely when traffic joins from a slip road.",
            }
        ],
    },
    {
        "id": "hz_50_suburb_fog_ball_child",
        "title": "Ball bounces into misty residential street",
        "course": "suburb_practice",
        "introText": "Misty residential street. Tap when you see a hazard start to develop.",
        "durationS": 44,
        "speedMps": 9.0,
        "conditions": {"timeOfDay": "day", "weather": "fog"},
        "actorKind": "pedestrian",
        "actorType": "cross_from_left",
        "parkedKind": "car",
        "hazards": [
            {
                "id": "h_suburb_fog_child",
                "windowStartS": 22.0,
                "windowEndS": 29.0,
                "hint": "Watch the parked cars ahead in the mist.",
                "explanation": "Rule 206 and 234: slow right down in mist where children may step out.",
            }
        ],
    },
]


def _link_dir(lk: dict[str, Any], at_end: bool) -> tuple[float, float]:
    g = lk["geometry"]
    a, b = (g[-2], g[-1]) if at_end else (g[0], g[1])
    dx, dz = b[0] - a[0], b[1] - a[1]
    n = max(1e-6, math.hypot(dx, dz))
    return dx / n, dz / n


def _sample_course_path(course: str, duration_s: int, speed_mps: float) -> list[dict[str, Any]]:
    """Build a continuous 1-second-step non-looping player path along a real roadpack.json path."""
    rp = json.loads((CITIES_DIR / course / "roadpack.json").read_text(encoding="utf-8"))
    links = [lk for lk in rp["links"] if lk.get("inMainNetwork") is not False]
    by_from: dict[str, list[dict[str, Any]]] = {}
    for lk in links:
        by_from.setdefault(lk["from"], []).append(lk)

    def link_len(lk: dict[str, Any]) -> float:
        g = lk["geometry"]
        return sum(math.hypot(b[0] - a[0], b[1] - a[1]) for a, b in zip(g, g[1:]))

    def chain_net_ratio(chain: list[dict[str, Any]], total: float) -> float:
        p0 = chain[0]["geometry"][0]
        p1 = chain[-1]["geometry"][-1]
        return math.hypot(p1[0] - p0[0], p1[1] - p0[1]) / max(1e-6, total)

    best_chain: list[dict[str, Any]] = []
    best_score = -1.0
    target_dist = duration_s * speed_mps + 20.0
    for start_lk in sorted(links, key=link_len, reverse=True)[:40]:
        chain = [start_lk]
        total = link_len(start_lk)
        cur = start_lk
        visited_nodes = {start_lk["from"], start_lk["to"]}
        used_links = {start_lk["id"]}
        for _ in range(16):
            c_dx, c_dz = _link_dir(cur, at_end=True)
            cands = []
            for o in by_from.get(cur["to"], []):
                if o["id"] in used_links or o["to"] in visited_nodes:
                    continue
                n_dx, n_dz = _link_dir(o, at_end=False)
                if c_dx * n_dx + c_dz * n_dz > 0.7:
                    cands.append(o)
            if not cands:
                break
            nxt = max(cands, key=link_len)
            chain.append(nxt)
            total += link_len(nxt)
            visited_nodes.add(nxt["to"])
            used_links.add(nxt["id"])
            cur = nxt
            if total >= target_dist:
                break
        ratio = chain_net_ratio(chain, total)
        if ratio < 0.72 and best_chain:
            continue
        score = total * min(1.0, ratio / 0.75)
        if score > best_score:
            best_score = score
            best_chain = chain
        if total >= target_dist and ratio >= 0.6:
            break

    # Concatenate polyline
    raw_pts: list[list[float]] = []
    for lk in best_chain:
        for p in lk["geometry"]:
            if not raw_pts or math.hypot(p[0] - raw_pts[-1][0], p[1] - raw_pts[-1][1]) > 0.2:
                raw_pts.append(p)

    # Resample at speed_mps * t, offset 1.6 m left of centreline
    cum: list[float] = [0.0]
    for a, b in zip(raw_pts, raw_pts[1:]):
        cum.append(cum[-1] + math.hypot(b[0] - a[0], b[1] - a[1]))
    max_dist = cum[-1]
    actual_speed = min(speed_mps, max(5.0, (max_dist - 4.0) / max(1, duration_s)))

    keyframes: list[dict[str, Any]] = []
    for t in range(duration_s + 1):
        d = min(max_dist - 1.0, t * actual_speed)
        idx = 0
        while idx + 1 < len(cum) - 1 and cum[idx + 1] < d:
            idx += 1
        a, b = raw_pts[idx], raw_pts[min(idx + 1, len(raw_pts) - 1)]
        seg = max(1e-6, math.hypot(b[0] - a[0], b[1] - a[1]))
        frac = max(0.0, min(1.0, (d - cum[idx]) / seg))
        cx = a[0] + frac * (b[0] - a[0])
        cz = a[1] + frac * (b[1] - a[1])
        hdg_rad = math.atan2(b[0] - a[0], b[1] - a[1])
        # Drive on left: left normal of (sin, cos) is (-cos, sin)
        x = round(cx - math.cos(hdg_rad) * 1.6, 3)
        z = round(cz + math.sin(hdg_rad) * 1.6, 3)
        keyframes.append(
            {
                "t": float(t),
                "x": x,
                "z": z,
                "headingDeg": round(math.degrees(hdg_rad), 2),
                "speedMps": round(actual_speed, 2),
                "indicator": "none",
            }
        )
    for i, kf in enumerate(keyframes):
        if i + 1 < len(keyframes):
            dx = keyframes[i + 1]["x"] - kf["x"]
            dz = keyframes[i + 1]["z"] - kf["z"]
        else:
            dx = kf["x"] - keyframes[i - 1]["x"]
            dz = kf["z"] - keyframes[i - 1]["z"]
        if math.hypot(dx, dz) > 0.2:
            kf["headingDeg"] = round(math.degrees(math.atan2(dx, dz)), 2)
    return keyframes


def _sample_ahead(player: list[dict[str, Any]], t_base: float, offset_m: float) -> dict[str, float]:
    """Return pose along (or extrapolated past) player's path at arc(t_base) + offset_m."""
    arc = [0.0]
    for a, b in zip(player, player[1:]):
        arc.append(arc[-1] + math.hypot(float(b["x"]) - float(a["x"]), float(b["z"]) - float(a["z"])))
    # Arc at t_base
    t_clamped = max(float(player[0]["t"]), min(float(player[-1]["t"]), t_base))
    s_base = 0.0
    for i in range(len(player) - 1):
        t0, t1 = float(player[i]["t"]), float(player[i + 1]["t"])
        if t0 <= t_clamped <= t1:
            u = (t_clamped - t0) / max(1e-6, t1 - t0)
            s_base = arc[i] + u * (arc[i + 1] - arc[i])
            break
    else:
        s_base = arc[-1]
    target_s = max(0.0, s_base + offset_m)
    if target_s >= arc[-1]:
        last = player[-1]
        hr = math.radians(float(last["headingDeg"]))
        extra = target_s - arc[-1]
        return {
            "x": float(last["x"]) + math.sin(hr) * extra,
            "z": float(last["z"]) + math.cos(hr) * extra,
            "headingDeg": float(last["headingDeg"]),
            "speedMps": float(last["speedMps"]),
        }
    for i in range(len(arc) - 1):
        if arc[i] <= target_s <= arc[i + 1]:
            u = (target_s - arc[i]) / max(1e-6, arc[i + 1] - arc[i])
            a, b = player[i], player[i + 1]
            dh = ((float(b["headingDeg"]) - float(a["headingDeg"]) + 540.0) % 360.0) - 180.0
            return {
                "x": float(a["x"]) + u * (float(b["x"]) - float(a["x"])),
                "z": float(a["z"]) + u * (float(b["z"]) - float(a["z"])),
                "headingDeg": float(a["headingDeg"]) + u * dh,
                "speedMps": float(a["speedMps"]) + u * (float(b["speedMps"]) - float(a["speedMps"])),
            }
    return dict(player[-1])


def _build_actors(spec: dict[str, Any], player: list[dict[str, Any]]) -> list[dict[str, Any]]:
    actors: list[dict[str, Any]] = []
    h0 = spec["hazards"][0]
    t_start = float(h0["windowStartS"])
    t_end = min(float(len(player) - 1), float(h0["windowEndS"]))
    t_mid = (t_start + t_end) / 2.0
    is_vru = spec["actorKind"] in ("pedestrian", "cyclist")
    offset_m = 20.5 if is_vru else 21.0
    anchor = _sample_ahead(player, t_start, offset_m)
    rad = math.radians(anchor["headingDeg"])
    lx, lz = -math.cos(rad), math.sin(rad)

    if "parkedKind" in spec:
        p_ref = _sample_ahead(player, t_start, max(2.0, offset_m - 5.0))
        prad = math.radians(p_ref["headingDeg"])
        actors.append(
            {
                "id": "parked_1",
                "kind": spec["parkedKind"],
                "keyframes": [
                    {
                        "t": 0.0,
                        "x": round(p_ref["x"] - math.cos(prad) * 2.4, 3),
                        "z": round(p_ref["z"] + math.sin(prad) * 2.4, 3),
                        "headingDeg": round(p_ref["headingDeg"], 2),
                        "speedMps": 0.0,
                    }
                ],
            }
        )

    atype = spec["actorType"]

    if atype in ("cross_from_left", "door_open"):
        dur_idx = float(len(player) - 1)
        is_child = any(w in spec["id"].lower() for w in ("child", "ball"))
        ped_v = 2.6 if is_child else 1.95
        t_cm = round(min(dur_idx - 1.0, t_start + 2.5), 1)
        t_ce = round(min(dur_idx, t_start + 5.5), 1)
        lat_mid = round(-0.8 - ped_v * max(0.5, t_cm - t_start), 3)
        lat_end = round(lat_mid - ped_v * max(0.5, t_ce - t_cm), 3)
        kfs = [
            {"t": t_start, "x": round(anchor["x"] + lx * (-0.8), 3), "z": round(anchor["z"] + lz * (-0.8), 3), "headingDeg": round(anchor["headingDeg"] + 90, 2), "speedMps": ped_v},
            {"t": t_cm, "x": round(anchor["x"] + lx * lat_mid, 3), "z": round(anchor["z"] + lz * lat_mid, 3), "headingDeg": round(anchor["headingDeg"] + 90, 2), "speedMps": ped_v},
            {"t": t_ce, "x": round(anchor["x"] + lx * lat_end, 3), "z": round(anchor["z"] + lz * lat_end, 3), "headingDeg": round(anchor["headingDeg"] + 90, 2), "speedMps": ped_v},
        ]
    elif atype == "cyclist_swerve" or (atype in ("side_pullout", "lane_cut") and spec["actorKind"] == "cyclist"):
        dur_idx = len(player) - 1
        t_c1 = round(t_mid, 1)
        dt1 = max(1.0, t_c1 - t_start)
        dt2 = max(1.0, t_end - t_c1)
        dt3 = max(1.0, float(dur_idx) - t_end)
        d1 = dt1 * 5.2
        d2 = d1 + dt2 * 5.8
        d3 = d2 + dt3 * 6.0
        m1_ref = _sample_ahead(player, t_start, offset_m + d1)
        mid_ref = _sample_ahead(player, t_start, offset_m + d2)
        end_ref = _sample_ahead(player, t_start, offset_m + d3)
        kfs = [
            {"t": t_start, "x": round(anchor["x"] + lx * 2.4, 3), "z": round(anchor["z"] + lz * 2.4, 3), "headingDeg": round(anchor["headingDeg"], 2), "speedMps": 4.5},
            {"t": t_c1, "x": round(m1_ref["x"] + lx * 0.8, 3), "z": round(m1_ref["z"] + lz * 0.8, 3), "headingDeg": round(m1_ref["headingDeg"], 2), "speedMps": 6.0},
            {"t": t_end, "x": round(mid_ref["x"], 3), "z": round(mid_ref["z"], 3), "headingDeg": round(mid_ref["headingDeg"], 2), "speedMps": 6.2},
            {"t": float(dur_idx), "x": round(end_ref["x"], 3), "z": round(end_ref["z"], 3), "headingDeg": round(end_ref["headingDeg"], 2), "speedMps": 6.2},
        ]
    elif atype == "bus_pullout":
        dur_idx = len(player) - 1
        t_b1 = round(min(float(dur_idx) - 2.0, max(t_mid, t_start + 3.0)), 1)
        t_b2 = round(min(float(dur_idx) - 1.0, max(t_end, t_b1 + 2.5)), 1)
        dt1 = max(1.0, t_b1 - t_start)
        dt2 = max(1.0, t_b2 - t_b1)
        dt3 = max(1.0, float(dur_idx) - t_b2)
        v1 = round(min(4.0, 1.35 * dt1), 2)
        d1 = dt1 * (v1 * 0.55)
        d2 = d1 + dt2 * 5.5
        d3 = d2 + dt3 * 8.0
        m1_ref = _sample_ahead(player, t_start, offset_m + d1)
        mid_ref = _sample_ahead(player, t_start, offset_m + d2)
        end_ref = _sample_ahead(player, t_start, offset_m + d3)
        kfs = [
            {"t": t_start, "x": round(anchor["x"] + lx * 3.2, 3), "z": round(anchor["z"] + lz * 3.2, 3), "headingDeg": round(anchor["headingDeg"], 2), "speedMps": 0.0},
            {"t": t_b1, "x": round(m1_ref["x"] + lx * 1.0, 3), "z": round(m1_ref["z"] + lz * 1.0, 3), "headingDeg": round(m1_ref["headingDeg"], 2), "speedMps": v1},
            {"t": t_b2, "x": round(mid_ref["x"], 3), "z": round(mid_ref["z"], 3), "headingDeg": round(mid_ref["headingDeg"], 2), "speedMps": 7.5},
            {"t": float(dur_idx), "x": round(end_ref["x"], 3), "z": round(end_ref["z"], 3), "headingDeg": round(end_ref["headingDeg"], 2), "speedMps": 9.0},
        ]
    elif atype in ("side_pullout", "lane_cut"):
        dur_idx = len(player) - 1
        m1_ref = _sample_ahead(player, t_start, offset_m + 14.0)
        mid_ref = _sample_ahead(player, t_start, offset_m + 32.0)
        end_ref = _sample_ahead(player, t_start, offset_m + 75.0)
        kfs = [
            {"t": t_start, "x": round(anchor["x"] + lx * 3.2, 3), "z": round(anchor["z"] + lz * 3.2, 3), "headingDeg": round(anchor["headingDeg"], 2), "speedMps": 4.5},
            {"t": round(t_mid, 1), "x": round(m1_ref["x"] + lx * 1.0, 3), "z": round(m1_ref["z"] + lz * 1.0, 3), "headingDeg": round(m1_ref["headingDeg"], 2), "speedMps": 8.0},
            {"t": t_end, "x": round(mid_ref["x"], 3), "z": round(mid_ref["z"], 3), "headingDeg": round(mid_ref["headingDeg"], 2), "speedMps": 10.5},
            {"t": float(dur_idx), "x": round(end_ref["x"], 3), "z": round(end_ref["z"], 3), "headingDeg": round(end_ref["headingDeg"], 2), "speedMps": 11.0},
        ]
    elif atype == "oncoming_squeeze":
        s_ref = _sample_ahead(player, t_start, 20.0)
        m_ref = _interp_keys(player, t_mid)
        e_ref = _sample_ahead(player, max(0.0, t_start - 3.0), 0.0)
        m_rad = math.radians(m_ref["headingDeg"])
        mlx, mlz = -math.cos(m_rad), math.sin(m_rad)
        s_rad = math.radians(s_ref["headingDeg"])
        slx, slz = -math.cos(s_rad), math.sin(s_rad)
        e_rad = math.radians(e_ref["headingDeg"])
        elx, elz = -math.cos(e_rad), math.sin(e_rad)
        kfs = [
            {"t": t_start, "x": round(s_ref["x"] - slx * 3.4, 3), "z": round(s_ref["z"] - slz * 3.4, 3), "headingDeg": round(s_ref["headingDeg"] + 180, 2), "speedMps": 9.0},
            {"t": round(t_mid, 1), "x": round(m_ref["x"] - mlx * 3.4, 3), "z": round(m_ref["z"] - mlz * 3.4, 3), "headingDeg": round(m_ref["headingDeg"] + 180, 2), "speedMps": 8.5},
            {"t": t_end, "x": round(e_ref["x"] - elx * 3.4, 3), "z": round(e_ref["z"] - elz * 3.4, 3), "headingDeg": round(e_ref["headingDeg"] + 180, 2), "speedMps": 9.0},
        ]
    else:  # slow_ahead or double_hazard
        ti0 = int(round(t_start))
        dur_idx = len(player) - 1
        slow_spd = min(6.0 if spec["actorKind"] == "cyclist" else 8.0, float(spec.get("speedMps", 10.0)) * 0.7)
        kfs = []
        for t in range(ti0, dur_idx + 1, 2):
            pos = _sample_ahead(player, t_start, 18.0 + (t - ti0) * slow_spd)
            kfs.append({"t": float(t), "x": round(pos["x"], 3), "z": round(pos["z"], 3), "headingDeg": round(pos["headingDeg"], 2), "speedMps": round(slow_spd, 2)})
        if kfs[-1]["t"] < float(dur_idx):
            pos = _sample_ahead(player, t_start, 18.0 + (dur_idx - ti0) * slow_spd)
            kfs.append({"t": float(dur_idx), "x": round(pos["x"], 3), "z": round(pos["z"], 3), "headingDeg": round(pos["headingDeg"], 2), "speedMps": round(slow_spd, 2)})

    actors.append({"id": "hazard_actor_1", "kind": spec["actorKind"], "keyframes": kfs})

    if atype == "double_hazard" and len(spec["hazards"]) > 1:
        h1 = spec["hazards"][1]
        t2s = float(h1["windowStartS"])
        a2 = _sample_ahead(player, t2s, 20.5)
        r2 = math.radians(a2["headingDeg"])
        lx2, lz2 = -math.cos(r2), math.sin(r2)
        t2ce = round(min(float(len(player) - 1), t2s + 5.5), 1)
        lat_end2 = round(-0.8 - 1.95 * max(0.5, t2ce - t2s), 3)
        actors.append(
            {
                "id": "hazard_actor_2",
                "kind": "pedestrian",
                "keyframes": [
                    {"t": t2s, "x": round(a2["x"] + lx2 * (-0.8), 3), "z": round(a2["z"] + lz2 * (-0.8), 3), "headingDeg": round(a2["headingDeg"] + 90, 2), "speedMps": 1.95},
                    {"t": t2ce, "x": round(a2["x"] + lx2 * lat_end2, 3), "z": round(a2["z"] + lz2 * lat_end2, 3), "headingDeg": round(a2["headingDeg"] + 90, 2), "speedMps": 1.95},
                ],
            }
        )
    return actors


def _interp_keys(keys: list[dict[str, Any]], t: float) -> dict[str, float]:
    if t <= keys[0]["t"]:
        return {"x": keys[0]["x"], "z": keys[0]["z"], "headingDeg": keys[0]["headingDeg"], "speedMps": keys[0]["speedMps"]}
    if t >= keys[-1]["t"]:
        return {"x": keys[-1]["x"], "z": keys[-1]["z"], "headingDeg": keys[-1]["headingDeg"], "speedMps": keys[-1]["speedMps"]}
    lo, hi = 0, len(keys) - 1
    while hi - lo > 1:
        mid = (lo + hi) // 2
        if keys[mid]["t"] <= t:
            lo = mid
        else:
            hi = mid
    a, b = keys[lo], keys[hi]
    span = max(1e-6, b["t"] - a["t"])
    u = (t - a["t"]) / span
    dh = ((b["headingDeg"] - a["headingDeg"] + 540.0) % 360.0) - 180.0
    return {
        "x": a["x"] + u * (b["x"] - a["x"]),
        "z": a["z"] + u * (b["z"] - a["z"]),
        "headingDeg": a["headingDeg"] + u * dh,
        "speedMps": a["speedMps"] + u * (b["speedMps"] - a["speedMps"]),
    }


def _apply_careful_driver(
    player: list[dict[str, Any]],
    actors: list[dict[str, Any]],
    duration_s: int,
) -> list[dict[str, Any]]:
    """Re-time the player along the same line so closest approach to every actor is > 2.5 m."""
    if len(player) < 2 or not actors:
        return player
    dt = 0.1
    n = int(math.ceil(duration_s / dt)) + 1
    path = [_interp_keys(player, i * dt) for i in range(n)]
    arc = [0.0]
    for i in range(1, n):
        arc.append(arc[-1] + math.hypot(path[i]["x"] - path[i - 1]["x"], path[i]["z"] - path[i - 1]["z"]))
    total = arc[-1]

    def sample_at_arc(s: float) -> dict[str, float]:
        s = max(0.0, min(total, s))
        lo, hi = 0, n - 1
        while hi - lo > 1:
            mid = (lo + hi) // 2
            if arc[mid] <= s:
                lo = mid
            else:
                hi = mid
        seg = max(1e-6, arc[hi] - arc[lo])
        u = (s - arc[lo]) / seg
        a, b = path[lo], path[hi]
        dh = ((b["headingDeg"] - a["headingDeg"] + 540.0) % 360.0) - 180.0
        return {
            "x": a["x"] + u * (b["x"] - a["x"]),
            "z": a["z"] + u * (b["z"] - a["z"]),
            "headingDeg": a["headingDeg"] + u * dh,
            "speedMps": a["speedMps"] + u * (b["speedMps"] - a["speedMps"]),
        }

    s = 0.0
    v = path[0]["speedMps"]
    out: list[dict[str, Any]] = []
    for i in range(n):
        t = i * dt
        p = sample_at_arc(s)
        if i % 10 == 0:
            out.append(
                {
                    "t": float(int(round(t))),
                    "x": round(p["x"], 3),
                    "z": round(p["z"], 3),
                    "headingDeg": round(p["headingDeg"], 2),
                    "speedMps": round(v, 2),
                    "indicator": "none",
                }
            )
        target_v = p["speedMps"]
        hr = math.radians(p["headingDeg"])
        fx, fz = math.sin(hr), math.cos(hr)
        for la in (0.0, 0.8, 1.6, 2.4, 3.2, 4.0):
            p_la = sample_at_arc(s + v * la)
            for actor in actors:
                if actor["id"].startswith("parked"):
                    continue
                q = _interp_keys(actor["keyframes"], t + la)
                dx, dz = q["x"] - p_la["x"], q["z"] - p_la["z"]
                dist = math.hypot(dx, dz)
                fwd = (q["x"] - p["x"]) * fx + (q["z"] - p["z"]) * fz
                is_vru = actor.get("kind") in ("pedestrian", "cyclist")
                trig_dist = 12.0 if is_vru else 6.5
                if dist < trig_dist and -1.0 < fwd < (20.0 if is_vru else 25.0):
                    min_req = 15.0 if is_vru else 7.0
                    min_v = 5.0
                    if fwd < min_req + 5.0:
                        target_v = min(target_v, max(min_v, min(q["speedMps"] * 0.6, max(0.0, fwd - min_req) * 0.7)))
                    else:
                        target_v = min(target_v, max(min_v, q["speedMps"] * 0.85))
        if target_v < v:
            v = max(target_v, v - 6.0 * dt)
        else:
            v = min(target_v, v + 2.0 * dt)
        s = min(total, s + v * dt)
    return out


DEFAULT_HINTS = {
    "cross_from_left": "Watch the kerb and parked vehicles on your left.",
    "door_open": "Check beside the parked cars on your left.",
    "side_pullout": "Scan side roads ahead for emerging vehicles.",
    "bus_pullout": "Watch the bus stop ahead on your left.",
    "lane_cut": "Keep an eye on traffic alongside your lane.",
    "cyclist_swerve": "Watch cyclists ahead near the kerb.",
    "oncoming_squeeze": "Check ahead for oncoming vehicles on narrow stretches.",
    "slow_ahead": "Look well ahead for slower moving traffic.",
    "double_hazard": "Scan ahead for developing hazards near stops and crossings.",
}


def _normalized_spec(spec: dict[str, Any]) -> dict[str, Any]:
    """Ensure 40-60 s duration, hazard starting 20-30 s in, <= 8 s tail, actorId & hint."""
    hazards = [dict(h) for h in spec["hazards"]]
    shift = max(20.0 - hazards[0]["windowStartS"], 32.0 - hazards[-1]["windowEndS"], 0.0)
    for idx, h in enumerate(hazards):
        h["windowStartS"] = round(h["windowStartS"] + shift, 1)
        h["windowEndS"] = round(h["windowEndS"] + shift, 1)
        h.setdefault("actorId", "hazard_actor_1" if idx == 0 else "hazard_actor_2")
        h.setdefault("hint", DEFAULT_HINTS.get(spec["actorType"], "Scan the road ahead for developing hazards."))
    dur = max(40, int(math.ceil(hazards[-1]["windowEndS"] + 7.0)))
    return {**spec, "durationS": dur, "hazards": hazards}


def build_clip_actors_and_player(spec: dict[str, Any]) -> tuple[list[dict[str, Any]], list[dict[str, Any]]]:
    """Build player path and hazard actors with careful braking and 2-pass double-hazard anchoring."""
    raw_player = _sample_course_path(spec["course"], spec["durationS"], spec["speedMps"])
    actors = _build_actors(spec, raw_player)
    player = _apply_careful_driver(raw_player, actors, spec["durationS"])
    if spec["actorType"] == "double_hazard" and len(spec["hazards"]) > 1:
        p1 = _apply_careful_driver(
            raw_player, [a for a in actors if a["id"] != "hazard_actor_2"], spec["durationS"]
        )
        h1 = spec["hazards"][1]
        t2s = float(h1["windowStartS"])
        a2 = _sample_ahead(p1, t2s, 20.5)
        r2 = math.radians(a2["headingDeg"])
        lx2, lz2 = -math.cos(r2), math.sin(r2)
        t2ce = round(min(float(len(p1) - 1), t2s + 5.5), 1)
        lat_end2 = round(-0.8 - 1.95 * max(0.5, t2ce - t2s), 3)
        for a in actors:
            if a["id"] == "hazard_actor_2":
                a["keyframes"] = [
                    {"t": t2s, "x": round(a2["x"] + lx2 * (-0.8), 3), "z": round(a2["z"] + lz2 * (-0.8), 3), "headingDeg": round(a2["headingDeg"] + 90, 2), "speedMps": 1.95},
                    {"t": t2ce, "x": round(a2["x"] + lx2 * lat_end2, 3), "z": round(a2["z"] + lz2 * lat_end2, 3), "headingDeg": round(a2["headingDeg"] + 90, 2), "speedMps": 1.95},
                ]
        player = _apply_careful_driver(raw_player, actors, spec["durationS"])
    return player, actors


def build_all_clips() -> list[Path]:
    """Generate all hazard awareness clips and remove stale sample/legacy clips."""
    HAZARD_DIR.mkdir(parents=True, exist_ok=True)
    for stale_name in (
        "hz_sample_suburb.json",
        "hz_15_leeds_zebra_ped.json",
        "hz_16_birmingham_bus_pullout.json",
        "hz_23_leeds_double_rain.json",
        "hz_24_birmingham_double_peak.json",
    ):
        stale = HAZARD_DIR / stale_name
        if stale.is_file():
            stale.unlink()

    written: list[Path] = []
    for raw_spec in CLIP_SPECS:
        spec = _normalized_spec(raw_spec)
        player, actors = build_clip_actors_and_player(spec)
        clip = {
            "hazardClipFormatVersion": "0.1",
            "id": spec["id"],
            "title": spec["title"],
            "course": spec["course"],
            "introText": spec["introText"],
            "durationS": spec["durationS"],
            "player": player,
            "actors": actors,
            "hazards": spec["hazards"],
        }
        if "conditions" in spec:
            clip["conditions"] = spec["conditions"]
        out_path = HAZARD_DIR / f"{spec['id']}.json"
        out_path.write_text(json.dumps(clip, indent=2) + "\n", encoding="utf-8")
        written.append(out_path)
    sync_hazard_voice()
    return written


def _short_voice_line(text: str) -> str:
    """Shorten a hazard explanation to <= 10 words for coach voice.json (<= 6s audio)."""
    head = text.split(";")[0].strip().rstrip(".")
    words = head.split()
    if len(words) > 10:
        words = words[:10]
    return " ".join(words) + "."


def sync_hazard_voice() -> None:
    """Sync voice.hazard.<clipId>.<hazardId> entries into en and en-XA voice.json."""
    all_clips = sorted(HAZARD_DIR.glob("hz_*.json"))
    for vp, is_xa in ((VOICE_EN_PATH, False), (VOICE_XA_PATH, True)):
        if not vp.is_file():
            continue
        data = json.loads(vp.read_text(encoding="utf-8"))
        entries = data.get("entries", {})
        for k in [
            k for k in entries
            if k.startswith("voice.hazard.")
            and not k.startswith("voice.hazard.tut_")
            and "leeds" not in k
            and "birmingham" not in k
        ]:
            del entries[k]
        for cp in all_clips:
            cdoc = json.loads(cp.read_text(encoding="utf-8"))
            cid = cdoc["id"]
            for h in cdoc.get("hazards", []):
                key = f"voice.hazard.{cid}.{h['id']}"
                text = _short_voice_line(h["explanation"])
                entries[key] = pseudolocalise(text) if is_xa else text
        data["entries"] = entries
        vp.write_text(json.dumps(data, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")


def lint_hazard_clips() -> list[str]:
    """Validate all clips in content/hazard/*.json against schema and timing rules."""
    schema = json.loads(HAZARD_SCHEMA.read_text(encoding="utf-8"))
    errors: list[str] = []
    for path in sorted(HAZARD_DIR.glob("hz_*.json")):
        doc = json.loads(path.read_text(encoding="utf-8"))
        try:
            jsonschema.validate(instance=doc, schema=schema)
        except jsonschema.ValidationError as exc:
            errors.append(f"{path.name}: schema error: {exc.message}")
            continue
        dur = doc["durationS"]
        for h in doc["hazards"]:
            if not (0 < h["windowStartS"] < h["windowEndS"] <= dur):
                errors.append(f"{path.name}.{h['id']}: invalid window {h['windowStartS']}..{h['windowEndS']} for duration {dur}")
    return errors


if __name__ == "__main__":
    paths = build_all_clips()
    errs = lint_hazard_clips()
    assert not errs, f"Hazard clip lint errors: {errs}"
    print(f"Generated and validated {len(paths)} hazard clips.")
