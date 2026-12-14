# ruff: noqa: E501
"""R112.0: Generate real, non-spoiler, <=15-word B1 hints for every quiz question."""

from __future__ import annotations

import json
import re
from pathlib import Path
from typing import Any

import yaml

from ltl_pipeline.schema import REPO_ROOT

SIGNS_YAML = REPO_ROOT / "content" / "countries" / "gb" / "signs.yaml"
HC_RULES_JSON = REPO_ROOT / "content" / "countries" / "gb" / "hc_rules.json"

FORBIDDEN_HINT_PHRASES: tuple[str, ...] = (
    "apply highway code",
    "to this situation",
    "think about highway code",
    "recall highway code",
    "check highway code",
)

# Specific nudges keyed by rule ID (when rule ID is specific, not generic GB.POS.KEEP_LEFT)
RULE_HINTS: dict[str, str] = {
    "GB.JCT.BOX": "Think about what the yellow box markings are there to keep clear.",
    "GB.JCT.GIVE_WAY": "Think who already has priority on the main road you are joining.",
    "GB.JCT.STOP_SIGN": "Consider what a red octagonal STOP sign requires before you move on.",
    "GB.JCT.TURN_NEAR": "Think about your road position and signals before turning left.",
    "GB.JCT.TURN_FAR_GAP": "Judge whether oncoming traffic can pass without slowing down for your turn.",
    "GB.JCT.H2_PEDESTRIANS": "Think who has priority when someone is waiting to cross the side road.",
    "GB.TL.RED": "Think where you must wait when the traffic light shows red.",
    "GB.TL.RED_AMBER": "Think whether red and amber together mean go or stay stopped.",
    "GB.TL.AMBER": "Consider if you can stop safely before the white line on amber.",
    "GB.TL.ASL": "Think who the painted cycle box ahead of the stop line is for.",
    "GB.BUS.LANE_HOURS": "Check the times on the blue sign to see when the lane applies.",
    "GB.OBS.LANE_CHANGE": "Think what checks you need before moving into another lane.",
    "GB.SIG.TIMELY": "Consider when to signal so others have time to react without confusion.",
    "GB.SIG.MISLEADING": "Think how a late or leftover signal could mislead waiting traffic.",
    "GB.GAP.TWO_SECOND": "Think about the safe time gap in dry weather at normal speed.",
    "GB.WX.WET_GAP": "Think how wet tarmac changes your stopping distance and safe gap.",
    "GB.SPD.OVER_LIMIT": "Remember that speed limits are upper limits, not targets to reach.",
    "GB.SPD.ZONE_CHANGE": "Check where a new speed limit begins and adjust smoothly beforehand.",
    "GB.TEST.EMERGENCY_STOP": "Think how to stop quickly while keeping full control and checking around.",
    "GB.POS.DUAL_KEEP_LEFT": "Think which lane you should normally return to on a dual road.",
    "GB.RBT.APPROACH_LANE": "Check the road arrows and signs to pick your lane before the roundabout.",
    "GB.RBT.GIVE_WAY_RIGHT": "Think which direction circulating traffic comes from on a UK roundabout.",
    "GB.RBT.MINI": "Treat a painted mini-roundabout like a normal one without driving over it.",
    "GB.RBT.SIGNAL_APPROACH": "Think what signal helps others know which exit you plan to take.",
    "GB.RBT.SIGNAL_EXIT": "Consider when to signal left so waiting drivers know you are leaving.",
    "GB.RBT.STAY_IN_LANE": "Think about holding your lane and checking mirrors before moving across.",
    "GB.RBT.WRONG_WAY": "Remember UK roundabouts flow clockwise around the central island.",
    "GB.SCH.SLOW": "Think why extra care and lower speed matter outside a school.",
    "GB.VRU.CYCLE_LANE_BROKEN": "Think when you may cross a dashed cycle lane line safely.",
    "GB.VRU.CYCLE_LANE_SOLID": "Consider what a solid white line means during the lane's operating hours.",
    "GB.VRU.PASS_CYCLIST": "Think how much side room keeps a cyclist safe from wobble or wind.",
    "GB.VRU.PASS_HORSE": "Think what speed and space keep a horse calm when passing.",
    "GB.VRU.PASS_PEDESTRIAN": "Give people walking near or in the road plenty of space and time.",
    "GB.XNG.ZEBRA": "Think when a pedestrian at a zebra crossing has right of way.",
    "GB.XNG.LIGHT_CROSSINGS": "Think what each light stage means at a signalled pedestrian crossing.",
    "GB.XNG.ZIGZAG_OVERTAKE": "Consider why overtaking near crossing zigzags blocks your view of people crossing.",
    "GB.PARK.ZIGZAG": "Think why crossing zigzags must stay clear of parked or stopped cars.",
    "GB.CALM.SPEED_HUMPS": "Think how slowing gently over speed humps protects control and comfort.",
    "GB.MWY.RED_X": "Think what an overhead red cross means for that motorway lane.",
    "GB.BRK.NO_TRIANGLE_MWY": "Consider why walking out on a motorway with a triangle is unsafe.",
}

# Keyword-based nudges matched against question stem when no specific rule hint applies
STEM_PATTERNS: tuple[tuple[str, str], ...] = (
    (r"yellow box|box junction", "Think about what the yellow box markings are there to keep clear."),
    (r"two-second|2-second|following distance|tailgat", "Think about the safe time gap behind the vehicle ahead."),
    (r"aquaplan", "Think how to let tyres settle back onto the road without harsh braking."),
    (r"skid", "Consider smooth pedal and steering control to help tyres regain grip."),
    (r"ice|icy|snow|frost", "Think how slippery surfaces multiply your stopping distance."),
    (r"fog", "Think how fog affects your view and when fog lights are legal."),
    (r"rain|wet|spray|flood", "Think how surface water affects tyre grip, brakes, and visibility."),
    (r"wind|gust", "Think how sudden side gusts affect high vehicles and cyclists."),
    (r"sun|dazzle", "Consider what keeps everyone safe when glare blocks your view."),
    (r"number plate|eyesight|glasses|lenses", "Think about the legal daylight eyesight distance and lens requirement."),
    (r"dvla|health|medical|tired|sleepy", "Think about driver fitness and reporting conditions that affect safe driving."),
    (r"mot\b", "Think about what an MOT checks and when cars first need one."),
    (r"insurance|third-party", "Consider the minimum legal cover required before driving on UK roads."),
    (r"provisional|learner|l plate|supervisor", "Think about who can supervise a learner and what plates must show."),
    (r"tyre|tread|pressure|bulge", "Think how legal tyre depth and pressure keep grip and steering safe."),
    (r"seatbelt|seat belt|child seat|airbag|head restraint", "Think how restraints and airbags protect occupants in a crash."),
    (r"mobile phone|phone", "Remember when touching a hand-held phone is banned while in control."),
    (r"horn", "Think when a horn is meant as a safety warning rather than anger."),
    (r"headlight|main beam|dipped|sidelight|parking light", "Consider which lights let you see clearly without dazzling others."),
    (r"brake light|spongy|brake fluid|abs\b", "Think how warning signs or brake feel point to a safety fault."),
    (r"trailer|towing|roof rack|overload|breakaway|animal|pet", "Think about load security, axle balance, and towing limits."),
    (r"hard shoulder|emergency area|sos phone|marker post|break down|breaks down", "Think where to move off the road and wait safely out of traffic."),
    (r"crash|collision|injured|helmet|first aid|airway|fire|tunnel", "Focus on preventing further danger and protecting injured people first."),
    (r"level crossing|railway|train", "Think what lights, barriers, and crossing phones require for rail safety."),
    (r"tram", "Think about tram rails, stopping space, and tram priority."),
    (r"emergency vehicle|ambulance|fire engine|police|blue light|siren", "Think how to clear a path safely without breaking red lights or rules."),
    (r"horse|animal", "Think what speed and clearance keep animals calm on the road."),
    (r"cyclist|cycle|bicycle", "Think about cyclist road position, blind spots, and safe passing space."),
    (r"motorcycl|bike|filter", "Check blind spots carefully for smaller, faster two-wheeled road users."),
    (r"pedestrian|pavement|footway|zebra|pelican|puffin|toucan|school patrol", "Think who has priority and needs extra space near crossings."),
    (r"bus lane|bus stop|bus\b", "Consider who may use bus lanes and what a stopped bus can hide."),
    (r"lorry|truck|long vehicle|articulated|blind spot", "Think about a large vehicle's turning space, spray, and blind spots."),
    (r"roundabout|mini-roundabout", "Think about clockwise flow, lane choice, signals, and giving way right."),
    (r"motorway|slip road|gantry|red x|smart motorway", "Think about high-speed joining, lane discipline, and overhead signals."),
    (r"dual carriageway|central reservation", "Consider lane discipline and crossing gaps on fast two-way roads."),
    (r"overtak|blind bend|brow", "Think whether you can see far enough ahead to pass safely."),
    (r"park|waiting|yellow line|kerb|hill|clearway", "Think where parking blocks sightlines, crossings, or traffic flow."),
    (r"coasting|neutral|downhill|engine braking", "Think how keeping the car in gear helps control speed downhill."),
    (r"fuel|emission|idling|catalytic", "Think how smooth driving and switching off when parked cut waste."),
    (r"mirror|blind spot|reverse|reversing", "Think what checks help you spot hidden hazards before moving."),
    (r"indicator|signal", "Think how clear, timely signals help others predict your next move."),
    (r"speed limit|mph|national speed", "Match your speed to both the legal limit and road conditions."),
    (r"hazard|developing", "Look for early clues that would make you change speed or direction."),
)


def _load_signs_meta() -> dict[str, dict[str, Any]]:
    if not SIGNS_YAML.is_file():
        return {}
    data = yaml.safe_load(SIGNS_YAML.read_text(encoding="utf-8"))
    return {s["id"]: s for s in data.get("signs", [])}


def _load_hc_titles() -> dict[str, str]:
    if not HC_RULES_JSON.is_file():
        return {}
    data = json.loads(HC_RULES_JSON.read_text(encoding="utf-8"))
    return {str(r["number"]): str(r["title"]) for r in data.get("rules", [])}


_SIGNS_META: dict[str, dict[str, Any]] | None = None
_HC_TITLES: dict[str, str] | None = None


def _get_signs_meta() -> dict[str, dict[str, Any]]:
    global _SIGNS_META
    if _SIGNS_META is None:
        _SIGNS_META = _load_signs_meta()
    return _SIGNS_META


def _get_hc_titles() -> dict[str, str]:
    global _HC_TITLES
    if _HC_TITLES is None:
        _HC_TITLES = _load_hc_titles()
    return _HC_TITLES


def _sign_hint(sign_id: str) -> str:
    meta = _get_signs_meta().get(sign_id, {})
    cat = str(meta.get("category", "")).lower()
    if cat == "warning":
        return "Red triangles warn of a road hazard ahead; look closely at the symbol."
    if cat == "prohibitory":
        return "Red circles give an order you must not break; check the symbol."
    if cat == "mandatory":
        return "Blue circles tell you what you must do ahead."
    if cat in {"motorway", "direction"}:
        return "Check the background colour and arrows to see what route or lane applies."
    if cat == "road_marking":
        return "Look at what this painted road marking controls or keeps clear."
    if cat == "information":
        return "Rectangular signs give helpful guidance about lanes, routes, or facilities ahead."
    return "Look at the sign shape, colour, and symbol to judge its meaning."


def _leaks_answer(hint: str, answer_text: str) -> bool:
    """Return True if hint repeats the answer text meaningfully."""
    low_h = re.sub(r"[^a-z0-9\s]", " ", hint.lower())
    low_a = re.sub(r"[^a-z0-9\s]", " ", answer_text.lower()).strip()
    if not low_a:
        return False
    a_words = [w for w in low_a.split() if len(w) >= 3]
    if len(a_words) >= 2 and low_a in low_h:
        return True
    # Check 3-word consecutive overlap
    if len(a_words) >= 3:
        for i in range(len(a_words) - 2):
            phrase = " ".join(a_words[i : i + 3])
            if phrase in low_h:
                return True
    return False


def generate_real_hint(q: dict[str, Any]) -> str:
    """Generate a real, non-spoiler, <=15-word B1 English hint for one question."""
    opts = q.get("options", [])
    ans_idx = int(q.get("answer", 0))
    ans_text = str(opts[ans_idx]) if 0 <= ans_idx < len(opts) else ""

    # 1. Picture / sign question
    sign_id = q.get("signId")
    if not sign_id and isinstance(q.get("image"), str) and "/signs/" in q["image"]:
        sign_id = Path(q["image"]).stem
    if sign_id:
        candidate = _sign_hint(str(sign_id))
        if not _leaks_answer(candidate, ans_text):
            return candidate

    # 2. Specific rule nudge (skip generic GB.POS.KEEP_LEFT catch-all unless stem is about keep left)
    rule_id = str(q.get("rule", ""))
    stem = str(q.get("question", "")).lower()
    if rule_id in RULE_HINTS and (
        rule_id != "GB.POS.KEEP_LEFT" or "keep left" in stem or "normal driving" in stem
    ):
        candidate = RULE_HINTS[rule_id]
        if not _leaks_answer(candidate, ans_text) and len(candidate.split()) <= 15:
            return candidate

    # 3. Stem keyword pattern match
    for pattern, nudge in STEM_PATTERNS:
        if re.search(pattern, stem):
            if not _leaks_answer(nudge, ans_text) and len(nudge.split()) <= 15:
                return nudge

    # 4. Fallback based on category (always non-spoiler, <= 15 words, never mentions rule number)
    cat_nudges = {
        "alertness": "Think what helps you spot hazards early and keep others informed.",
        "attitude": "Choose the calm, patient option that avoids conflict on the road.",
        "documents": "Think about the legal checks every driver and car must meet.",
        "hazard_awareness": "Look for the earliest clue that could force you to slow or steer.",
        "road_and_traffic_signs": "Look at the sign shape, colour, or road marking meaning.",
        "incidents_and_emergencies": "Put everyone's safety first and prevent further danger at the scene.",
        "other_types_of_vehicle": "Think about the extra space, weight, or blind spots involved.",
        "vehicle_handling": "Think how smooth control keeps your tyres gripping the road.",
        "motorway_rules": "Apply high-speed motorway lane discipline and safety rules.",
        "rules_of_the_road": "Think about who has priority and which road position is safest.",
        "safety_margins": "Leave plenty of stopping space and time for the road conditions.",
        "safety_and_your_vehicle": "Think which check keeps your vehicle legal and safe to drive.",
        "vulnerable_road_users": "Give people outside cars extra time, space, and priority.",
        "vehicle_loading": "Think about secure loads, clear views, and safe weight limits.",
    }
    cat = str(q.get("category") or q.get("topic") or "rules_of_the_road")
    fallback = cat_nudges.get(cat, "Think which choice keeps everyone on the road safest.")
    if _leaks_answer(fallback, ans_text):
        return "Think which choice keeps everyone on the road safest."
    return fallback
