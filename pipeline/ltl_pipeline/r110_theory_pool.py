"""R110: Tag quiz sets/bank with 14 DVSA categories, build practice pool + hints + 20 mock tests."""

from __future__ import annotations

import json
import random
import re
from collections import Counter, defaultdict
from pathlib import Path
from typing import Any

from ltl_pipeline.pseudolocale import pseudolocalise as pseudo_transform
from ltl_pipeline.r112_pool_depth import (
    EXTRA_R112_QUESTIONS,
    apply_whynot_top_200,
    write_mock_tests_qa_report,
)
from ltl_pipeline.r112_real_hints import FORBIDDEN_HINT_PHRASES, generate_real_hint
from ltl_pipeline.schema import REPO_ROOT

QUIZZES_DIR = REPO_ROOT / "content" / "quizzes" / "gb"
TESTS_DIR = QUIZZES_DIR / "tests"
TESTS_XA_DIR = TESTS_DIR / "en-XA"
BANK_DIR = QUIZZES_DIR / "bank"
POOL_PATH = QUIZZES_DIR / "pool.json"
POOL_XA_PATH = QUIZZES_DIR / "pool.en-XA.json"
BLUEPRINT_PATH = QUIZZES_DIR / "mock_blueprint.json"
MOCK_DIR = QUIZZES_DIR / "mock"
MOCK_XA_DIR = MOCK_DIR / "en-XA"
REPORT_PATH = REPO_ROOT / "docs" / "specs" / "theory-pool-report.md"

CATEGORIES: tuple[str, ...] = (
    "alertness",
    "attitude",
    "documents",
    "hazard_awareness",
    "road_and_traffic_signs",
    "incidents_and_emergencies",
    "other_types_of_vehicle",
    "vehicle_handling",
    "motorway_rules",
    "rules_of_the_road",
    "safety_margins",
    "safety_and_your_vehicle",
    "vulnerable_road_users",
    "vehicle_loading",
)

CATEGORY_DISPLAY_NAMES: dict[str, str] = {
    "alertness": "Alertness",
    "attitude": "Attitude",
    "documents": "Documents",
    "hazard_awareness": "Hazard awareness",
    "road_and_traffic_signs": "Road and traffic signs",
    "incidents_and_emergencies": "Incidents, accidents and emergencies",
    "other_types_of_vehicle": "Other types of vehicle",
    "vehicle_handling": "Vehicle handling",
    "motorway_rules": "Motorway rules",
    "rules_of_the_road": "Rules of the road",
    "safety_margins": "Safety margins",
    "safety_and_your_vehicle": "Safety and your vehicle",
    "vulnerable_road_users": "Vulnerable road users",
    "vehicle_loading": "Vehicle loading",
}

BANK_RULE_CATEGORY: dict[str, str] = {
    "GB.TL.AMBER": "road_and_traffic_signs",
    "GB.TL.ASL": "road_and_traffic_signs",
    "GB.TL.RED": "road_and_traffic_signs",
    "GB.TL.RED_AMBER": "road_and_traffic_signs",
    "GB.GAP.TWO_SECOND": "safety_margins",
    "GB.SPD.OVER_LIMIT": "safety_margins",
    "GB.SPD.ZONE_CHANGE": "safety_margins",
    "GB.TEST.EMERGENCY_STOP": "safety_margins",
    "GB.WX.WET_GAP": "safety_margins",
    "GB.JCT.H2_PEDESTRIANS": "vulnerable_road_users",
    "GB.SCH.SLOW": "vulnerable_road_users",
    "GB.VRU.CYCLE_LANE_BROKEN": "vulnerable_road_users",
    "GB.VRU.CYCLE_LANE_SOLID": "vulnerable_road_users",
    "GB.VRU.PASS_CYCLIST": "vulnerable_road_users",
    "GB.VRU.PASS_HORSE": "vulnerable_road_users",
    "GB.VRU.PASS_PEDESTRIAN": "vulnerable_road_users",
    "GB.XNG.LIGHT_CROSSINGS": "vulnerable_road_users",
    "GB.XNG.ZEBRA": "vulnerable_road_users",
    "GB.XNG.ZIGZAG_OVERTAKE": "vulnerable_road_users",
    "GB.OBS.LANE_CHANGE": "alertness",
    "GB.SIG.MISLEADING": "alertness",
    "GB.SIG.TIMELY": "alertness",
}

BLUEPRINT_COUNTS: dict[str, int] = {
    "road_and_traffic_signs": 12,
    "rules_of_the_road": 7,
    "vulnerable_road_users": 6,
    "safety_margins": 4,
    "motorway_rules": 3,
    "alertness": 2,
    "attitude": 2,
    "documents": 2,
    "hazard_awareness": 2,
    "incidents_and_emergencies": 2,
    "other_types_of_vehicle": 2,
    "safety_and_your_vehicle": 2,
    "vehicle_handling": 2,
    "vehicle_loading": 2,
}

CATEGORY_HINTS: dict[str, str] = {
    "alertness": "Think about what helps you stay aware and clear to others.",
    "attitude": "Think about calm, polite driving that reduces risk for everyone.",
    "documents": "Check what legal documents and fitness checks you need before driving.",
    "hazard_awareness": "Look for the earliest developing danger and how to react safely.",
    "road_and_traffic_signs": "Check the sign shape, colour, or marking meaning.",
    "incidents_and_emergencies": "Focus on keeping everyone safe first when something goes wrong.",
    "other_types_of_vehicle": "Think about the size, speed, or blind spots of larger vehicles.",
    "vehicle_handling": "Think about how weather, road surface, or speed affects control.",
    "motorway_rules": "Apply high-speed motorway lane, sign, and safety rules here.",
    "rules_of_the_road": "Follow the standard UK priority and road positioning rule.",
    "safety_margins": "Leave enough stopping space and time for the conditions.",
    "safety_and_your_vehicle": "Check how basic car parts and safety checks keep you legal.",
    "vulnerable_road_users": "Give extra space, time, and priority to people outside cars.",
    "vehicle_loading": "Keep any load or trailer secure and within legal weight limits.",
}

# Verified GOV.UK Highway Code additions for categories under 20 questions.
EXTRA_POOL_QUESTIONS: list[dict[str, Any]] = [
    # --- documents (+8 -> 20 total) ---
    {
        "id": "r110_doc_01",
        "rule": "GB.DOC.LICENCE",
        "category": "documents",
        "topic": "documents",
        "question": "Before setting off, what must you hold for the vehicle you intend to drive?",
        "options": [
            "A valid driving licence and insurance",
            "Only a passport and a bank card",
            "Written permission from your local council",
            "A full tank of fuel",
        ],
        "answer": 0,
        "explain": "Rule 97: You must have a valid licence and insurance before driving.",
        "hint": "Check Highway Code Rule 97 on legal documents before setting off.",
        "hcRule": "97",
        "difficulty": 1,
    },
    {
        "id": "r110_doc_02",
        "rule": "GB.DOC.EYESIGHT",
        "category": "documents",
        "topic": "documents",
        "question": "In good daylight, how far away must you be able to read a number plate?",
        "options": ["10 metres", "15 metres", "20 metres", "35 metres"],
        "answer": 2,
        "explain": "Rule 92: You must read a modern number plate from 20 metres away.",
        "hint": "Recall the Highway Code Rule 92 daylight eyesight test distance.",
        "hcRule": "92",
        "difficulty": 1,
    },
    {
        "id": "r110_doc_03",
        "rule": "GB.DOC.GLASSES",
        "category": "documents",
        "topic": "documents",
        "question": "If you need glasses to meet the eyesight standard, when must you wear them?",
        "options": [
            "Only on motorways and dual roads",
            "Only when driving after dark",
            "At all times while driving",
            "Only during a driving test",
        ],
        "answer": 2,
        "explain": "Rule 92: If you need glasses or lenses to read 20 metres, wear them always.",
        "hint": "Think about Rule 92 on corrective lenses while driving.",
        "hcRule": "92",
        "difficulty": 1,
    },
    {
        "id": "r110_doc_04",
        "rule": "GB.DOC.HEALTH",
        "category": "documents",
        "topic": "documents",
        "question": (
            "Who must you tell if you develop a health condition that affects your driving?"
        ),
        "options": [
            "Your local garage",
            "The DVLA",
            "Your nearest police station",
            "The local council",
        ],
        "answer": 1,
        "explain": "Rule 90: You must report notifiable medical conditions to the DVLA.",
        "hint": "Think which national licensing agency handles driver fitness in Rule 90.",
        "hcRule": "90",
        "difficulty": 1,
    },
    {
        "id": "r110_doc_05",
        "rule": "GB.DOC.MOT_TEST",
        "category": "documents",
        "topic": "documents",
        "question": "What does a valid MOT certificate confirm about a vehicle?",
        "options": [
            "It has full comprehensive insurance cover",
            "It met minimum safety and environmental rules on the test day",
            "It will never break down for a whole year",
            "The driver holds a full GB licence",
        ],
        "answer": 1,
        "explain": "Rule 89 and Annex 3: An MOT checks minimum roadworthiness on the test date.",
        "hint": "Think about what an MOT test checks on the day of inspection.",
        "hcRule": "89",
        "difficulty": 2,
    },
    {
        "id": "r110_doc_06",
        "rule": "GB.DOC.ROADWORTHY",
        "category": "documents",
        "topic": "documents",
        "question": "Who is legally responsible for keeping a car roadworthy before each trip?",
        "options": [
            "The person driving it",
            "The last person who washed it",
            "The car maker",
            "The local traffic officer",
        ],
        "answer": 0,
        "explain": (
            "Rule 89 and Rule 97: The driver must ensure the vehicle is legal and roadworthy."
        ),
        "hint": "Consider who Rule 89 and Rule 97 hold responsible before driving.",
        "hcRule": "89",
        "difficulty": 1,
    },
    {
        "id": "r110_doc_07",
        "rule": "GB.DOC.INSURANCE_MIN",
        "category": "documents",
        "topic": "documents",
        "question": (
            "What is the minimum insurance cover you must have by law to drive on UK roads?"
        ),
        "options": [
            "Comprehensive cover for all drivers",
            "Third-party cover",
            "Fire and theft cover only",
            "Breakdown recovery cover",
        ],
        "answer": 1,
        "explain": "Rule 97 and Annex 3: You must hold at least third-party insurance.",
        "hint": "Think about the legal minimum cover for injury or damage to others.",
        "hcRule": "97",
        "difficulty": 2,
    },
    {
        "id": "r110_doc_08",
        "rule": "GB.DOC.NEW_DRIVER",
        "category": "documents",
        "topic": "documents",
        "question": (
            "What happens if a newly qualified driver gets six penalty points within two years?"
        ),
        "options": [
            "They only pay a small parking fine",
            "Their licence is revoked and they must retake both tests",
            "They must fit green P plates for one month",
            "Nothing happens until twelve points",
        ],
        "answer": 1,
        "explain": "Annex 3: Six or more points in the first two years revokes your licence.",
        "hint": "Recall the New Drivers Act penalty limit in Highway Code Annex 3.",
        "hcRule": "Annex 3",
        "difficulty": 2,
    },
    # --- vehicle_loading (+13 -> 20 total) ---
    {
        "id": "r110_load_01",
        "rule": "GB.LOAD.OVERLOAD",
        "category": "vehicle_loading",
        "topic": "vehicle_loading",
        "question": "What does Highway Code Rule 98 say about overloading your vehicle or trailer?",
        "options": [
            "It is allowed for short local trips",
            "You must not overload your vehicle or trailer",
            "It is fine if you drive under 30 mph",
            "Only commercial vans have weight limits",
        ],
        "answer": 1,
        "explain": "Rule 98: You must not overload your vehicle or trailer.",
        "hint": "Check Highway Code Rule 98 on maximum weight limits.",
        "hcRule": "98",
        "difficulty": 1,
    },
    {
        "id": "r110_load_02",
        "rule": "GB.LOAD.WEIGHT_LIMIT",
        "category": "vehicle_loading",
        "topic": "vehicle_loading",
        "question": (
            "Where should you check the maximum weight your vehicle can safely carry or tow?"
        ),
        "options": [
            "In the manufacturer handbook or weight plate",
            "By guessing from the boot size",
            "On a motorway gantry sign",
            "On your driving licence card",
        ],
        "answer": 0,
        "explain": "Rule 98: Never carry or tow more than the manufacturer recommends.",
        "hint": "Think where the car maker publishes exact weight limits.",
        "hcRule": "98",
        "difficulty": 1,
    },
    {
        "id": "r110_load_03",
        "rule": "GB.LOAD.SECURE",
        "category": "vehicle_loading",
        "topic": "vehicle_loading",
        "question": "Why must heavy or sharp objects inside the car be secured safely?",
        "options": [
            "To reduce fuel tax",
            "So they cannot hit someone in a crash or sudden stop",
            "To keep the boot carpet clean",
            "So the radio works better",
        ],
        "answer": 1,
        "explain": "Rule 98: Unsecured heavy or sharp items can cause serious injury in a crash.",
        "hint": "Think what happens to loose items during heavy braking.",
        "hcRule": "98",
        "difficulty": 1,
    },
    {
        "id": "r110_load_04",
        "rule": "GB.LOAD.STICK_OUT",
        "category": "vehicle_loading",
        "topic": "vehicle_loading",
        "question": "What is the rule if a load extends past the edges of your vehicle?",
        "options": [
            "It must not stick out dangerously",
            "It is allowed if you flash your headlights",
            "Only loads on the left side matter",
            "It is fine on dual roads only",
        ],
        "answer": 0,
        "explain": "Rule 98: You must secure your load and it must not stick out dangerously.",
        "hint": "Recall Rule 98 on overhanging loads and safety.",
        "hcRule": "98",
        "difficulty": 1,
    },
    {
        "id": "r110_load_05",
        "rule": "GB.LOAD.ANIMALS",
        "category": "vehicle_loading",
        "topic": "vehicle_loading",
        "question": "How should you carry an animal in a car under Highway Code Rule 57?",
        "options": [
            "Loose on the front passenger seat",
            "Suitably restrained so it cannot distract you or injure anyone",
            "On your lap while steering slowly",
            "Standing freely in an open boot",
        ],
        "answer": 1,
        "explain": (
            "Rule 57 and Rule 98: Restrain animals so they cannot distract you or cause injury."
        ),
        "hint": "Think about Rule 57 on keeping pets safe and out of your way.",
        "hcRule": "57",
        "difficulty": 1,
    },
    {
        "id": "r110_load_06",
        "rule": "GB.LOAD.ROOF_RACK",
        "category": "vehicle_loading",
        "topic": "vehicle_loading",
        "question": "How does carrying a heavy load on a roof rack affect your car?",
        "options": [
            "It improves steering grip in corners",
            "It raises the centre of gravity and cuts stability",
            "It shortens your stopping distance",
            "It lowers fuel use on motorways",
        ],
        "answer": 1,
        "explain": "Rule 98: Weight high on the roof makes the car less stable in wind and bends.",
        "hint": "Think how extra weight high up changes balance and cornering.",
        "hcRule": "98",
        "difficulty": 2,
    },
    {
        "id": "r110_load_07",
        "rule": "GB.LOAD.ROOF_CHECK",
        "category": "vehicle_loading",
        "topic": "vehicle_loading",
        "question": "When carrying luggage on a roof rack, what should you check?",
        "options": [
            "That it is within the roof weight limit and firmly tied down",
            "That it hangs over the windscreen to block sun glare",
            "That the straps are left loose for airflow",
            "That the rear number plate is covered",
        ],
        "answer": 0,
        "explain": "Rule 98: Secure roof loads tightly and stay within the roof load limit.",
        "hint": "Check Rule 98 on securing external loads safely.",
        "hcRule": "98",
        "difficulty": 1,
    },
    {
        "id": "r110_load_08",
        "rule": "GB.LOAD.TYRES",
        "category": "vehicle_loading",
        "topic": "vehicle_loading",
        "question": (
            "Before driving with a full load of passengers and luggage, what should you check?"
        ),
        "options": [
            "Adjust tyre pressures to the handbook load setting",
            "Let air out of the front tyres",
            "Fold in both door mirrors",
            "Switch off the rear lights",
        ],
        "answer": 0,
        "explain": "Rule 97 and Rule 98: Check tyre pressures match the heavier load.",
        "hint": "Think which tyre check is needed when the car carries extra weight.",
        "hcRule": "98",
        "difficulty": 2,
    },
    {
        "id": "r110_load_09",
        "rule": "GB.LOAD.LIGHTS_AIM",
        "category": "vehicle_loading",
        "topic": "vehicle_loading",
        "question": "If heavy luggage in the boot tilts the car nose up, what should you adjust?",
        "options": [
            "Your headlight aim using the beam adjuster",
            "Your hazard warning lights",
            "Your windscreen wipers",
            "Your rear fog light",
        ],
        "answer": 0,
        "explain": "Rule 114 and Rule 98: Lower the headlight beam so you do not dazzle others.",
        "hint": "Think how a heavy boot affects your dipped headlight beam.",
        "hcRule": "114",
        "difficulty": 2,
    },
    {
        "id": "r110_load_10",
        "rule": "GB.LOAD.TRAILER_SNAKE",
        "category": "vehicle_loading",
        "topic": "vehicle_loading",
        "question": "What should you do if a towed trailer starts to snake or sway side to side?",
        "options": [
            "Accelerate hard to pull it straight",
            "Ease off the gas gently and let speed drop smoothly",
            "Steer sharply from left to right",
            "Stamp hard on the brake pedal",
        ],
        "answer": 1,
        "explain": (
            "Rule 98: Ease off the accelerator calmly; harsh braking or steering worsens snaking."
        ),
        "hint": "Think of the calmest way to settle a swaying trailer.",
        "hcRule": "98",
        "difficulty": 3,
    },
    {
        "id": "r110_load_11",
        "rule": "GB.LOAD.TRAILER_NOSE",
        "category": "vehicle_loading",
        "topic": "vehicle_loading",
        "question": "Where should the heaviest items be placed when loading a single-axle trailer?",
        "options": [
            "Right at the very back edge",
            "Low down and close to the axle, slightly forward",
            "Stacked high at the front tip",
            "All on the left side only",
        ],
        "answer": 1,
        "explain": "Rule 98: Even, low weight over the axle prevents trailer instability.",
        "hint": "Think how weight balance over the axle affects trailer sway.",
        "hcRule": "98",
        "difficulty": 2,
    },
    {
        "id": "r110_load_12",
        "rule": "GB.LOAD.VISIBILITY",
        "category": "vehicle_loading",
        "topic": "vehicle_loading",
        "question": (
            "If luggage fills your boot and blocks the interior rear-view mirror, "
            "what must you have?"
        ),
        "options": [
            "Clear exterior door mirrors on both sides",
            "A louder horn",
            "Rear fog lights switched on",
            "Nothing extra is needed",
        ],
        "answer": 0,
        "explain": (
            "Rule 97 and Construction & Use rules: Keep clear rear views via exterior mirrors."
        ),
        "hint": "Think how you see behind if the inside mirror is blocked.",
        "hcRule": "97",
        "difficulty": 2,
    },
    {
        "id": "r110_load_13",
        "rule": "GB.LOAD.NO_MWY_LANE",
        "category": "vehicle_loading",
        "topic": "vehicle_loading",
        "question": "When towing a trailer on a three-lane motorway, which lane must you not use?",
        "options": [
            "The left lane",
            "The middle lane",
            "The right-hand lane",
            "Any slip road",
        ],
        "answer": 2,
        "explain": (
            "Rule 265: Vehicles towing a trailer must not use the right-hand lane "
            "of a 3+ lane motorway."
        ),
        "hint": "Check Highway Code Rule 265 on towing vehicles and motorway lanes.",
        "hcRule": "265",
        "difficulty": 2,
    },
]


def _norm(text: str) -> str:
    return re.sub(r"\s+", " ", text.strip().lower())


def _category_from_set_question(q: dict[str, Any]) -> str:
    topic = str(q.get("topic", "rules_of_the_road"))
    if topic == "incidents_accidents_emergencies":
        return "incidents_and_emergencies"
    if topic in CATEGORIES:
        return topic
    return "rules_of_the_road"


def _category_from_bank_question(rule_id: str, q: dict[str, Any]) -> str:
    if rule_id in BANK_RULE_CATEGORY:
        return BANK_RULE_CATEGORY[rule_id]
    topic = str(q.get("topic", ""))
    if topic in CATEGORIES:
        return topic
    return "rules_of_the_road"


def _extract_sign_id(q: dict[str, Any]) -> str | None:
    if q.get("signId"):
        return str(q["signId"])
    img = q.get("image")
    if isinstance(img, str) and "/signs/" in img:
        return Path(img).stem
    return None


def _is_filler_hint(hint: str) -> bool:
    low = hint.lower()
    if any(p in low for p in FORBIDDEN_HINT_PHRASES):
        return True
    if re.search(r"\bhighway code rule\b|\brule\s+\d+", low):
        return True
    return False


def _build_hint(q: dict[str, Any], cat: str) -> str:
    existing = str(q.get("hint") or "").strip()
    if existing and not _is_filler_hint(existing):
        return existing
    q_with_cat = dict(q, category=cat)
    return generate_real_hint(q_with_cat)


def tag_sets_and_bank() -> tuple[int, int]:
    """Add `category` and real `hint` to every question in tests/set-*.json (+ en-XA) & bank."""
    set_count = 0
    en_set_hints: dict[tuple[str, str], str] = {}
    for directory in (TESTS_DIR, TESTS_XA_DIR):
        is_xa = directory == TESTS_XA_DIR
        for path in sorted(directory.glob("set-*.json")):
            doc = json.loads(path.read_text(encoding="utf-8"))
            changed = False
            for q in doc.get("questions", []):
                cat = _category_from_set_question(q)
                if q.get("category") != cat:
                    q["category"] = cat
                    changed = True
                if is_xa:
                    en_hint = en_set_hints.get((path.name, q["id"])) or _build_hint(q, cat)
                    hint = pseudo_transform(en_hint)
                else:
                    hint = generate_real_hint(dict(q, category=cat))
                    en_set_hints[(path.name, q["id"])] = hint
                if q.get("hint") != hint:
                    q["hint"] = hint
                    changed = True
                set_count += 1
            if changed:
                path.write_text(
                    json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
                )

    bank_count = 0
    for path in sorted(BANK_DIR.glob("*.json")):
        rule_id = path.stem
        items = json.loads(path.read_text(encoding="utf-8"))
        changed = False
        for q in items:
            cat = _category_from_bank_question(rule_id, q)
            if q.get("category") != cat:
                q["category"] = cat
                changed = True
            hint = generate_real_hint(dict(q, category=cat))
            if q.get("hint") != hint:
                q["hint"] = hint
                changed = True
            bank_count += 1
        if changed:
            path.write_text(
                json.dumps(items, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
            )
    return set_count, bank_count


def _score_candidate(source: str, q: dict[str, Any]) -> tuple[int, int, int]:
    has_img = 1 if (q.get("image") or q.get("signId")) else 0
    is_set = 1 if source == "set" else 0
    explain_len = len(str(q.get("explain", "")))
    return (has_img, is_set, explain_len)


def build_practice_pool() -> tuple[list[dict[str, Any]], Counter[str], int]:
    """Deduplicate sets + bank, add extra verified questions, and write pool.json + en-XA."""
    dedup: dict[tuple[str, tuple[str, ...]], tuple[tuple[int, int, int], dict[str, Any]]] = {}
    duplicates = 0

    def consider(source: str, q: dict[str, Any], cat: str) -> None:
        nonlocal duplicates
        key = (_norm(q["question"]), tuple(_norm(o) for o in q["options"]))
        score = _score_candidate(source, q)
        sign_id = _extract_sign_id(q)
        entry: dict[str, Any] = {
            "id": str(q["id"]),
            "rule": str(q["rule"]),
            "category": cat,
            "topic": str(q.get("topic") or cat),
            "question": str(q["question"]),
            "options": [str(o) for o in q["options"]],
            "answer": int(q["answer"]),
            "explain": str(q["explain"]),
            "hint": _build_hint(q, cat),
            "hcRule": str(q.get("hc_rule") or q.get("hcRule") or "1"),
            "difficulty": int(q.get("difficulty", 1)),
        }
        if sign_id:
            entry["signId"] = sign_id
        if q.get("image"):
            entry["image"] = str(q["image"])

        if key in dedup:
            duplicates += 1
            if score > dedup[key][0]:
                dedup[key] = (score, entry)
        else:
            dedup[key] = (score, entry)

    for path in sorted(TESTS_DIR.glob("set-*.json")):
        doc = json.loads(path.read_text(encoding="utf-8"))
        for q in doc["questions"]:
            consider("set", q, str(q["category"]))

    for path in sorted(BANK_DIR.glob("*.json")):
        for q in json.loads(path.read_text(encoding="utf-8")):
            consider("bank", q, str(q["category"]))

    base_counts: Counter[str] = Counter(v[1]["category"] for v in dedup.values())

    for q in EXTRA_POOL_QUESTIONS + EXTRA_R112_QUESTIONS:
        consider("extra", q, q["category"])

    # Ensure globally unique IDs across the merged pool
    used_ids: set[str] = set()
    pool_questions: list[dict[str, Any]] = []
    for _, (_, entry) in sorted(
        dedup.items(), key=lambda kv: (kv[1][1]["category"], kv[1][1]["id"])
    ):
        qid = entry["id"]
        if qid in used_ids:
            suffix = 2
            while f"{qid}_{suffix}" in used_ids:
                suffix += 1
            qid = f"{qid}_{suffix}"
            entry["id"] = qid
        used_ids.add(qid)
        pool_questions.append(entry)

    apply_whynot_top_200(pool_questions)

    pool_doc = {
        "poolVersion": "0.1",
        "country": "GB",
        "language": "en",
        "categories": list(CATEGORIES),
        "questions": pool_questions,
    }
    POOL_PATH.write_text(
        json.dumps(pool_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )

    # Build en-XA copy
    xa_questions = []
    for entry in pool_questions:
        xa_entry = dict(entry)
        xa_entry["question"] = pseudo_transform(entry["question"])
        xa_entry["options"] = [pseudo_transform(o) for o in entry["options"]]
        xa_entry["explain"] = pseudo_transform(entry["explain"])
        xa_entry["hint"] = pseudo_transform(entry["hint"])
        if "whyNot" in entry:
            xa_entry["whyNot"] = [pseudo_transform(w) for w in entry["whyNot"]]
        xa_questions.append(xa_entry)

    pool_xa_doc = {
        "poolVersion": "0.1",
        "country": "GB",
        "language": "en-XA",
        "categories": list(CATEGORIES),
        "questions": xa_questions,
    }
    POOL_XA_PATH.write_text(
        json.dumps(pool_xa_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    return pool_questions, base_counts, duplicates


def write_blueprint() -> dict[str, Any]:
    """Write content/quizzes/gb/mock_blueprint.json with UNVERIFIED assumption note."""
    assert sum(BLUEPRINT_COUNTS.values()) == 50
    assert all(v >= 2 for v in BLUEPRINT_COUNTS.values())
    doc = {
        "blueprintVersion": "0.1",
        "questionCount": 50,
        "passMark": 43,
        "timeLimitMinutes": 57,
        "targetPictureShare": 0.30,
        "maxPairwiseOverlap": 10,
        "status": "UNVERIFIED",
        "reasoning": (
            "UNVERIFIED game assumption: the DVSA does not publish exact per-category question "
            "counts for the 50-question GB car theory test. Weights are proportional to the pool "
            "and real topic emphasis, with at least 2 questions in every one of the 14 categories "
            "and 12 in road_and_traffic_signs (plus 3 picture questions from other categories) "
            "so each mock test reaches ~30% picture questions."
        ),
        "countsByCategory": BLUEPRINT_COUNTS,
    }
    BLUEPRINT_PATH.write_text(
        json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    return doc


def _rotate_options(entry: dict[str, Any], target_answer: int) -> dict[str, Any]:
    """Return a copy of entry formatted for mock test with answer placed at target_answer."""
    opts = list(entry["options"])
    old_ans = int(entry["answer"])
    shift = (target_answer - old_ans) % 4
    # Rotate right by `shift` so opts[old_ans] lands at index target_answer
    new_opts = opts[-shift:] + opts[:-shift] if shift else opts
    out = dict(entry)
    out["options"] = new_opts
    out["answer"] = target_answer
    return out


def generate_mock_tests(pool_questions: list[dict[str, Any]]) -> list[dict[str, Any]]:
    """Deterministically generate mock-01..mock-20 (+ en-XA) from pool.json."""
    rng = random.Random(110)
    MOCK_DIR.mkdir(parents=True, exist_ok=True)
    MOCK_XA_DIR.mkdir(parents=True, exist_ok=True)

    by_cat: dict[str, list[dict[str, Any]]] = defaultdict(list)
    for q in pool_questions:
        by_cat[q["category"]].append(q)

    usage: Counter[str] = Counter()
    prior_sets: list[set[str]] = []
    generated: list[dict[str, Any]] = []

    # Picture targets: 12 from road_and_traffic_signs + 3 from other categories with pictures
    pic_other_cats = (
        "hazard_awareness",
        "rules_of_the_road",
        "motorway_rules",
        "vulnerable_road_users",
        "other_types_of_vehicle",
    )

    for test_num in range(1, 21):
        chosen: list[dict[str, Any]] = []
        chosen_ids: set[str] = set()
        # Pick 3 picture categories from the 5 non-sign picture categories for this test
        pic_quota_cats = set(rng.sample(pic_other_cats, 3))

        for cat in CATEGORIES:
            need = BLUEPRINT_COUNTS[cat]
            candidates = list(by_cat[cat])

            # Decide how many picture questions to target in this category
            if cat == "road_and_traffic_signs":
                pic_need = need
            elif cat in pic_quota_cats:
                pic_need = 1
            else:
                pic_need = 0

            def pick_one(require_pic: bool | None) -> dict[str, Any]:
                avail = [
                    q
                    for q in candidates
                    if q["id"] not in chosen_ids
                    and (
                        require_pic is None
                        or bool(q.get("image") or q.get("signId")) == require_pic
                    )
                ]
                if not avail:
                    avail = [q for q in candidates if q["id"] not in chosen_ids]
                # Score by: (max overlap penalty with prior tests, global usage, jitter)
                def score(q: dict[str, Any]) -> tuple[int, int, float]:
                    qid = q["id"]
                    overlap_pen = sum(
                        1
                        for s in prior_sets
                        if qid in s and len(s & chosen_ids) >= 7
                    )
                    return (overlap_pen, usage[qid], rng.random())

                best = min(avail, key=score)
                return best

            for _ in range(pic_need):
                q = pick_one(True)
                chosen.append(q)
                chosen_ids.add(q["id"])
                usage[q["id"]] += 1

            for _ in range(need - pic_need):
                q = pick_one(False if cat != "road_and_traffic_signs" else None)
                chosen.append(q)
                chosen_ids.add(q["id"])
                usage[q["id"]] += 1

        # Shuffle question order and assign balanced answer indices (12, 13, 12, 13)
        rng.shuffle(chosen)
        answer_targets = ([0, 1, 2, 3] * 12) + [0, 2]
        rng.shuffle(answer_targets)
        balanced = [_rotate_options(q, ans) for q, ans in zip(chosen, answer_targets)]

        prior_sets.append(chosen_ids)
        doc = {
            "id": f"mock-{test_num:02d}",
            "setNumber": test_num,
            "passMark": 43,
            "timeLimitMinutes": 57,
            "questions": balanced,
        }
        (MOCK_DIR / f"mock-{test_num:02d}.json").write_text(
            json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
        )

        # en-XA copy
        xa_qs = []
        for q in balanced:
            xq = dict(q)
            xq["question"] = pseudo_transform(q["question"])
            xq["options"] = [pseudo_transform(o) for o in q["options"]]
            xq["explain"] = pseudo_transform(q["explain"])
            xq["hint"] = pseudo_transform(q["hint"])
            if "whyNot" in q:
                xq["whyNot"] = [pseudo_transform(w) for w in q["whyNot"]]
            xa_qs.append(xq)
        xa_doc = dict(doc, questions=xa_qs)
        (MOCK_XA_DIR / f"mock-{test_num:02d}.json").write_text(
            json.dumps(xa_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
        )
        generated.append(doc)

    return generated


def write_report(
    base_counts: Counter[str],
    pool_questions: list[dict[str, Any]],
    duplicates: int,
    mock_docs: list[dict[str, Any]],
) -> None:
    """Write docs/specs/theory-pool-report.md."""
    final_counts = Counter(q["category"] for q in pool_questions)
    pic_total = sum(1 for q in pool_questions if q.get("image") or q.get("signId"))
    under_20 = [c for c in CATEGORIES if base_counts[c] < 20]

    max_overlap = 0
    for i in range(len(mock_docs)):
        si = {q["id"] for q in mock_docs[i]["questions"]}
        for j in range(i + 1, len(mock_docs)):
            sj = {q["id"] for q in mock_docs[j]["questions"]}
            max_overlap = max(max_overlap, len(si & sj))

    lines = [
        "# Theory Practice Pool Report (R110)",
        "",
        f"- **Total unique questions in `pool.json`:** {len(pool_questions)}",
        f"- **Duplicates removed during merge:** {duplicates}",
        f"- **Picture questions in pool:** {pic_total}",
        f"- **Categories under 20 before supplementation:** {', '.join(under_20) or 'None'}",
        f"- **Mock tests generated (`mock-01`..`mock-20`):** {len(mock_docs)} "
        f"(max pairwise overlap: {max_overlap} / 50)",
        "",
        "## Questions per category",
        "",
        "| Category | Display name | Before supplement | Added (verified) | "
        "Final pool | Blueprint / 50 |",
        "|---|---|---:|---:|---:|---:|",
    ]
    for cat in CATEGORIES:
        added = final_counts[cat] - base_counts[cat]
        row = (
            f"| `{cat}` | {CATEGORY_DISPLAY_NAMES[cat]} | {base_counts[cat]} | "
            f"{added} | {final_counts[cat]} | {BLUEPRINT_COUNTS[cat]} |"
        )
        lines.append(row)
    lines.append("")
    REPORT_PATH.write_text("\n".join(lines), encoding="utf-8")


def main() -> None:
    set_n, bank_n = tag_sets_and_bank()
    pool_questions, base_counts, duplicates = build_practice_pool()
    bp = write_blueprint()
    mock_docs = generate_mock_tests(pool_questions)
    write_report(base_counts, pool_questions, duplicates, mock_docs)
    write_mock_tests_qa_report(mock_docs, bp)
    print(
        f"Tagged {set_n} set questions and {bank_n} bank questions; "
        f"built pool ({len(pool_questions)} questions) and {len(mock_docs)} mock tests."
    )


if __name__ == "__main__":
    main()
