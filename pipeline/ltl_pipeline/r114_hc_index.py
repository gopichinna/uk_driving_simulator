# ruff: noqa: E501
"""R114.1: Populate 38 A-Z keyword index topics in hc_hub.json (+ en-XA)."""

from __future__ import annotations

import json
from typing import Any

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT

HC_HUB_PATH = REPO_ROOT / "content" / "countries" / "gb" / "hc_hub.json"
HC_HUB_XA_PATH = REPO_ROOT / "content" / "countries" / "gb" / "hc_hub.en-XA.json"
HC_RULES_PATH = REPO_ROOT / "content" / "countries" / "gb" / "hc_rules.json"
HC_COVERAGE_DOC = REPO_ROOT / "docs" / "specs" / "highway-code-coverage.md"

INDEX_SUB_ENTRIES: list[dict[str, Any]] = [
    {
        "topic": "ABS and emergency braking",
        "filter": "vehicles",
        "entries": [
            {"label": "Anti-lock braking systems (ABS)", "rules": [118, 120]},
            {"label": "Braking distances in dry and wet", "rules": [126]},
        ],
    },
    {
        "topic": "Accidents and breakdowns",
        "filter": "motorway",
        "entries": [
            {"label": "At a crash scene and first aid", "rules": [283, 286]},
            {"label": "Breakdowns on ordinary roads and motorways", "rules": [274, 275, 276]},
        ],
    },
    {
        "topic": "Alcohol and drink-driving",
        "filter": "vehicles",
        "entries": [
            {"label": "Alcohol limits and penalties", "rules": [95]},
            {"label": "Fitness to drive", "rules": [90, 91]},
        ],
    },
    {
        "topic": "Animals",
        "filter": "pedestrians",
        "entries": [
            {"label": "Horses and riders", "rules": [49, 50, 51, 52, 53, 54, 55, 215]},
            {"label": "Dogs and pets in cars", "rules": [56, 57]},
            {"label": "Farm animals on roads", "rules": [58, 214]},
        ],
    },
    {
        "topic": "Box junctions",
        "filter": "crossings",
        "entries": [
            {"label": "Yellow box markings and right turns", "rules": [174]},
        ],
    },
    {
        "topic": "Bus lanes",
        "filter": "signs",
        "entries": [
            {"label": "Bus lane signs and times", "rules": [141]},
            {"label": "Buses pulling out from stops", "rules": [223]},
        ],
    },
    {
        "topic": "Child seats and seat belts",
        "filter": "vehicles",
        "entries": [
            {"label": "Seat belts and driver duty", "rules": [99]},
            {"label": "Child car seats and front airbags", "rules": [100, 101, 102]},
        ],
    },
    {
        "topic": "Contraflow and road works",
        "filter": "motorway",
        "entries": [
            {"label": "Road works lanes and speed limits", "rules": [288, 289]},
        ],
    },
    {
        "topic": "Crossings",
        "filter": "crossings",
        "entries": [
            {"label": "Zebra crossings", "rules": [19, 195]},
            {"label": "Pelican, puffin, and toucan crossings", "rules": [20, 21, 22, 196, 197, 198]},
        ],
    },
    {
        "topic": "Cyclists",
        "filter": "cyclists",
        "entries": [
            {"label": "Cycle lanes and tracks", "rules": [61, 62, 63, 140]},
            {"label": "Overtaking cyclists safely", "rules": [163, 212, 213]},
            {"label": "Turning at junctions with cyclists", "rules": [182, 183, 211]},
        ],
    },
    {
        "topic": "Dazzle and glare",
        "filter": "weather",
        "entries": [
            {"label": "Dipping headlights and sun glare", "rules": [114, 237]},
        ],
    },
    {
        "topic": "Documents and licences",
        "filter": "vehicles",
        "entries": [
            {"label": "Licence, insurance, and roadworthiness", "rules": [89, 97]},
            {"label": "Eyesight and medical checks", "rules": [90, 92]},
        ],
    },
    {
        "topic": "Drugs and medicine",
        "filter": "vehicles",
        "entries": [
            {"label": "Illegal drugs and prescription medicine", "rules": [96]},
        ],
    },
    {
        "topic": "Dual carriageways",
        "filter": "motorway",
        "entries": [
            {"label": "Lane discipline on dual roads", "rules": [137, 138]},
            {"label": "Crossing central reservations", "rules": [173]},
        ],
    },
    {
        "topic": "Emergency vehicles",
        "filter": "pedestrians",
        "entries": [
            {"label": "Blue lights, sirens, and pulling aside", "rules": [219]},
        ],
    },
    {
        "topic": "Fog",
        "filter": "weather",
        "entries": [
            {"label": "Driving in fog and stopping space", "rules": [234, 235]},
            {"label": "Using and switching off fog lights", "rules": [226, 236]},
        ],
    },
    {
        "topic": "Fuel and idling",
        "filter": "vehicles",
        "entries": [
            {"label": "Switching off parked engines", "rules": [123]},
        ],
    },
    {
        "topic": "Horns",
        "filter": "signs",
        "entries": [
            {"label": "When to sound your horn and night rules", "rules": [112]},
        ],
    },
    {
        "topic": "Ice and snow",
        "filter": "weather",
        "entries": [
            {"label": "Clearing windows and lights", "rules": [229]},
            {"label": "Stopping distances and winter grip", "rules": [228, 230, 231]},
        ],
    },
    {
        "topic": "Junctions",
        "filter": "crossings",
        "entries": [
            {"label": "Give way and STOP signs", "rules": [171, 172]},
            {"label": "Turning left and turning right", "rules": [170, 179, 180, 181, 182, 183]},
        ],
    },
    {
        "topic": "Level crossings",
        "filter": "crossings",
        "entries": [
            {"label": "Lights, barriers, and telephones", "rules": [291, 292, 293, 294, 299]},
        ],
    },
    {
        "topic": "Lights and indicators",
        "filter": "signs",
        "entries": [
            {"label": "Dipped, main-beam, and hazard lights", "rules": [113, 114, 115, 116]},
            {"label": "Using indicators clearly", "rules": [103, 104, 105]},
        ],
    },
    {
        "topic": "Loading and roof racks",
        "filter": "vehicles",
        "entries": [
            {"label": "Securing loads and weight limits", "rules": [98]},
        ],
    },
    {
        "topic": "Mirrors and blind spots",
        "filter": "vehicles",
        "entries": [
            {"label": "Observation before moving or turning", "rules": [159, 160, 161]},
        ],
    },
    {
        "topic": "Mobile phones",
        "filter": "vehicles",
        "entries": [
            {"label": "Hand-held phone ban and distractions", "rules": [148, 149, 150]},
        ],
    },
    {
        "topic": "Motorcyclists",
        "filter": "cyclists",
        "entries": [
            {"label": "Watching for filtering motorcycles", "rules": [88, 211]},
        ],
    },
    {
        "topic": "Motorways",
        "filter": "motorway",
        "entries": [
            {"label": "Joining and lane discipline", "rules": [259, 260, 261, 262, 263, 264]},
            {"label": "Red X signals and smart motorways", "rules": [258, 269, 270]},
            {"label": "Breakdowns and emergency areas", "rules": [275, 276, 277, 278]},
        ],
    },
    {
        "topic": "Overtaking",
        "filter": "crossings",
        "entries": [
            {"label": "When and where not to overtake", "rules": [162, 163, 164, 166, 167]},
            {"label": "Double white lines", "rules": [129]},
        ],
    },
    {
        "topic": "Parking and waiting",
        "filter": "parking",
        "entries": [
            {"label": "Where you must not park", "rules": [240, 241, 242, 243, 244]},
            {"label": "Yellow lines and clearways", "rules": [238, 239]},
            {"label": "Parking at night and on hills", "rules": [248, 249, 250, 251, 252]},
        ],
    },
    {
        "topic": "Pedestrians",
        "filter": "pedestrians",
        "entries": [
            {"label": "Walking in the road and crossings", "rules": [1, 2, 7, 8, 18, 170, 206]},
            {"label": "School crossing patrols", "rules": [210]},
        ],
    },
    {
        "topic": "Reversing",
        "filter": "parking",
        "entries": [
            {"label": "Reversing safely from side roads or drives", "rules": [200, 201, 202, 203]},
        ],
    },
    {
        "topic": "Roundabouts",
        "filter": "crossings",
        "entries": [
            {"label": "Approach lanes, priority, and exits", "rules": [184, 185, 186, 187]},
            {"label": "Mini-roundabouts", "rules": [188]},
        ],
    },
    {
        "topic": "Signals and traffic lights",
        "filter": "signs",
        "entries": [
            {"label": "Traffic lights and filter arrows", "rules": [109, 175, 176, 177]},
        ],
    },
    {
        "topic": "Skids and steep hills",
        "filter": "weather",
        "entries": [
            {"label": "Handling skids and no coasting", "rules": [122, 231]},
        ],
    },
    {
        "topic": "Speed limits",
        "filter": "signs",
        "entries": [
            {"label": "National speed limits and street lights", "rules": [124, 125]},
        ],
    },
    {
        "topic": "Stopping distances",
        "filter": "weather",
        "entries": [
            {"label": "Two-second rule and thinking/braking distance", "rules": [126]},
        ],
    },
    {
        "topic": "Tiredness",
        "filter": "vehicles",
        "entries": [
            {"label": "Driver fatigue and rest breaks", "rules": [91]},
        ],
    },
    {
        "topic": "Tow bars and trailers",
        "filter": "vehicles",
        "entries": [
            {"label": "Towing weights, speeds, and motorway lanes", "rules": [98, 124, 265]},
        ],
    },
    {
        "topic": "Trams",
        "filter": "crossings",
        "entries": [
            {"label": "Tramways, rails, and tram priority", "rules": [300, 301, 302, 303]},
        ],
    },
    {
        "topic": "Tyres",
        "filter": "vehicles",
        "entries": [
            {"label": "Tread depth, pressure, and condition", "rules": [89]},
        ],
    },
    {
        "topic": "Wet weather and floods",
        "filter": "weather",
        "entries": [
            {"label": "Rain, spray, and aquaplaning", "rules": [227]},
            {"label": "Strong side winds", "rules": [232]},
        ],
    },
    {
        "topic": "Windscreens and vision",
        "filter": "vehicles",
        "entries": [
            {"label": "Keeping glass and mirrors clear", "rules": [89, 97, 229]},
        ],
    },
]


def _xform_xa(obj: Any) -> Any:
    if isinstance(obj, str):
        return pseudolocalise(obj)
    if isinstance(obj, list):
        return [_xform_xa(x) for x in obj]
    if isinstance(obj, dict):
        out: dict[str, Any] = {}
        for k, v in obj.items():
            if k in {
                "schemaVersion",
                "country",
                "language",
                "verifiedOn",
                "sourceUrl",
                "id",
                "section",
                "ruleRange",
                "filter",
                "rules",
            }:
                out[k] = "en-XA" if k == "language" else v
            else:
                out[k] = _xform_xa(v)
        return out
    return obj


def update_hc_hub_index() -> int:
    """Update hc_hub.json (+ en-XA) with 42 A-Z keyword index topics."""
    hc_rules = json.loads(HC_RULES_PATH.read_text(encoding="utf-8"))
    valid_nums = {r["number"] for r in hc_rules["rules"]}

    hub = json.loads(HC_HUB_PATH.read_text(encoding="utf-8"))
    filter_ids = {f["id"] for f in hub["indexFilters"]}
    for g in INDEX_SUB_ENTRIES:
        assert g["filter"] in filter_ids, f"Unknown filter {g['filter']}"
        for e in g["entries"]:
            for n in e["rules"]:
                assert n in valid_nums, f"Invalid rule {n}"

    hub["indexSubEntries"] = INDEX_SUB_ENTRIES
    HC_HUB_PATH.write_text(json.dumps(hub, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    HC_HUB_XA_PATH.write_text(
        json.dumps(_xform_xa(hub), indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    return len(INDEX_SUB_ENTRIES)


if __name__ == "__main__":
    n = update_hc_hub_index()
    print(f"Updated hc_hub.json with {n} A-Z index topics.")
