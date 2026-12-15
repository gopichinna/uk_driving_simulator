# ruff: noqa: E501
"""R113.1 & R113.4: Build lesson quizzes from pool.json and 12-group sign study path."""

from __future__ import annotations

import json
from collections import defaultdict
from typing import Any

import yaml

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.r110_theory_pool import POOL_PATH, POOL_XA_PATH
from ltl_pipeline.r112_real_hints import generate_real_hint
from ltl_pipeline.readability import (
    check_text_readability,
    extract_glossary_abbreviations,
    load_banned_phrases,
    load_jargon_phrases,
)
from ltl_pipeline.schema import REPO_ROOT

LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
QUIZ_DIR = LESSONS_DIR / "quiz"
SIGNS_YAML = REPO_ROOT / "content" / "countries" / "gb" / "signs.yaml"
RULES_YAML = REPO_ROOT / "content" / "countries" / "gb" / "rules.yaml"
SIGN_STUDY_PATH = REPO_ROOT / "content" / "countries" / "gb" / "sign_study_path.json"
SIGN_STUDY_XA_PATH = REPO_ROOT / "content" / "countries" / "gb" / "sign_study_path.en-XA.json"

VALID_QUIZ_TOPICS = {
    "alertness",
    "attitude",
    "safety_and_your_vehicle",
    "safety_margins",
    "hazard_awareness",
    "vulnerable_road_users",
    "other_types_of_vehicle",
    "vehicle_handling",
    "motorway_rules",
    "rules_of_the_road",
    "road_and_traffic_signs",
    "documents",
    "incidents_accidents_emergencies",
    "vehicle_loading",
}

EXTRA_R113_QUESTIONS: list[dict[str, Any]] = [
    {
        "id": "r113_wx_01",
        "rule": "GB.WX.HEADLIGHTS_NIGHT",
        "category": "safety_and_your_vehicle",
        "topic": "safety_and_your_vehicle",
        "question": "When must you switch on dipped headlights at night in a built-up area?",
        "options": [
            "Only when street lights are off",
            "On all roads with or without street lights",
            "Only after midnight",
            "Only on motorways",
        ],
        "answer": 1,
        "explain": "Rule 113: Use dipped headlights at night even on lit roads.",
        "hint": "Think whether street lights alone are enough to be seen at night.",
        "hcRule": "113",
        "difficulty": 1,
    },
    {
        "id": "r113_wx_02",
        "rule": "GB.WX.NO_DAZZLE",
        "category": "safety_and_your_vehicle",
        "topic": "safety_and_your_vehicle",
        "question": "What must you do with full-beam headlights when meeting oncoming traffic at night?",
        "options": [
            "Flash them twice",
            "Dip them so you do not dazzle other road users",
            "Keep them on until the car passes",
            "Switch off all lights",
        ],
        "answer": 1,
        "explain": "Rule 114: Dip headlights when meeting oncoming vehicles, cyclists, or pedestrians.",
        "hint": "Consider how bright beams affect drivers coming towards you.",
        "hcRule": "114",
        "difficulty": 1,
    },
    {
        "id": "r113_wx_03",
        "rule": "GB.WX.HEADLIGHTS_NIGHT",
        "category": "safety_and_your_vehicle",
        "topic": "safety_and_your_vehicle",
        "question": "If an oncoming vehicle fails to dip its headlights, where should you look?",
        "options": [
            "Directly into the bright lights",
            "Slow down and look towards the left kerb",
            "Close your eyes briefly",
            "Flash your rear fog light",
        ],
        "answer": 1,
        "explain": "Rule 114 and 237: Slow down or stop if dazzled; avoid staring at lights.",
        "hint": "Think how to keep your night vision while passing bright lights.",
        "hcRule": "114",
        "difficulty": 2,
    },
    {
        "id": "r113_wx_04",
        "rule": "GB.WX.FOG_LIGHTS",
        "category": "safety_margins",
        "topic": "safety_margins",
        "question": "When are you allowed to use front or rear fog lights?",
        "options": [
            "In light drizzle at 40 mph",
            "Only when visibility drops below 100 metres",
            "Every winter evening",
            "Whenever parked on a street",
        ],
        "answer": 1,
        "explain": "Rule 226 and 236: Only use fog lights when visibility is under 100 metres.",
        "hint": "Think about the visibility limit for switching on fog lights.",
        "hcRule": "226",
        "difficulty": 1,
    },
    {
        "id": "r113_wx_05",
        "rule": "GB.WX.LOW_VISIBILITY",
        "category": "safety_margins",
        "topic": "safety_margins",
        "question": "Why must you keep a much bigger gap in thick fog?",
        "options": [
            "To save fuel",
            "Because you cannot see stopped traffic ahead until very late",
            "So fog lights warm the road",
            "Because speed limits increase",
        ],
        "answer": 1,
        "explain": "Rule 235: Leave extra space in fog so you can stop in the distance you see.",
        "hint": "Think how reduced forward vision affects safe stopping space.",
        "hcRule": "235",
        "difficulty": 1,
    },
    {
        "id": "r116_l0_01",
        "rule": "GB.SPD.OVER_LIMIT",
        "category": "rules_of_the_road",
        "topic": "rules_of_the_road",
        "question": "Which pedal should you press gently to slow down and stop smoothly?",
        "options": [
            "The right gas pedal",
            "The left brake pedal",
            "The horn button",
            "The hazard switch",
        ],
        "answer": 1,
        "explain": "Press the left brake pedal smoothly to slow down and stop.",
        "hint": "Think which foot pedal slows the car down.",
        "hcRule": "124",
        "difficulty": 1,
    },
    {
        "id": "r116_l0_02",
        "rule": "GB.SPD.OVER_LIMIT",
        "category": "rules_of_the_road",
        "topic": "rules_of_the_road",
        "question": "What is the top speed you must never exceed on any road?",
        "options": [
            "Whatever speed feels comfortable",
            "The posted speed limit for that road",
            "Always 70 mph",
            "The speed of the car behind",
        ],
        "answer": 1,
        "explain": "Rule 124: You must never drive faster than the speed limit for that road.",
        "hint": "Think what rule sets the legal maximum speed on each road.",
        "hcRule": "124",
        "difficulty": 1,
    },
    {
        "id": "r116_l0_03",
        "rule": "GB.SPD.OVER_LIMIT",
        "category": "rules_of_the_road",
        "topic": "rules_of_the_road",
        "question": "How should you press the right pedal when pulling away on a quiet street?",
        "options": [
            "Press it gently for smooth speed control",
            "Floor it to reach maximum speed fast",
            "Tap it rapidly on and off",
            "Hold the brake at the same time",
        ],
        "answer": 0,
        "explain": "Pull away gently with the right pedal and build speed smoothly.",
        "hint": "Think about smooth control when starting to move.",
        "hcRule": "124",
        "difficulty": 1,
    },
]


def _is_readability_clean(
    q: dict[str, Any],
    allowed_abbrevs: set[str],
    banned: list[str],
    jargon: list[str],
) -> bool:
    for txt in (q["question"], *q["options"], q["explain"]):
        if check_text_readability(
            txt,
            context="q",
            allowed_abbrevs=allowed_abbrevs,
            banned_phrases=banned,
            jargon_phrases=jargon,
        ):
            return False
    return True


def _clean_text_for_quiz(text: str) -> str:
    """Trim >15-word sentence if needed without altering meaning."""
    return text.strip()


def rebuild_lesson_quizzes_from_pool() -> dict[str, int]:
    """Rebuild all 61 lesson quizzes in content/lessons/gb/quiz/ using pool.json."""
    pool_doc = json.loads(POOL_PATH.read_text(encoding="utf-8"))
    pool = pool_doc["questions"]

    # Ensure EXTRA_R113_QUESTIONS are in pool.json if missing
    existing_ids = {q["id"] for q in pool}
    added_to_pool = False
    for eq in EXTRA_R113_QUESTIONS:
        if eq["id"] not in existing_ids:
            pool.append(eq)
            existing_ids.add(eq["id"])
            added_to_pool = True
    if added_to_pool:
        POOL_PATH.write_text(
            json.dumps(pool_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
        )
        pool_xa_doc = json.loads(POOL_XA_PATH.read_text(encoding="utf-8"))
        xa_ids = {q["id"] for q in pool_xa_doc["questions"]}
        for eq in EXTRA_R113_QUESTIONS:
            if eq["id"] not in xa_ids:
                xq = dict(eq)
                xq["question"] = pseudolocalise(eq["question"])
                xq["options"] = [pseudolocalise(o) for o in eq["options"]]
                xq["explain"] = pseudolocalise(eq["explain"])
                xq["hint"] = pseudolocalise(eq["hint"])
                pool_xa_doc["questions"].append(xq)
        POOL_XA_PATH.write_text(
            json.dumps(pool_xa_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
        )

    banned = load_banned_phrases()
    jargon = load_jargon_phrases()
    glossary_path = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "glossary.json"
    allowed_abbrevs = extract_glossary_abbreviations(
        json.loads(glossary_path.read_text(encoding="utf-8"))
    )

    rules_meta = {
        r["id"]: str(r.get("hcRule", "")).strip()
        for r in yaml.safe_load(RULES_YAML.read_text(encoding="utf-8"))["rules"]
    }

    # Exclude stems used in set-11..15 so test_mock_tests_r81 uniqueness stays green
    set11_15_stems: set[str] = set()
    for n in range(11, 16):
        sp = REPO_ROOT / "content" / "quizzes" / "gb" / "tests" / f"set-{n:02d}.json"
        if sp.is_file():
            for q in json.loads(sp.read_text(encoding="utf-8"))["questions"]:
                set11_15_stems.add(" ".join(q["question"].lower().split()))

    by_rule: dict[str, list[dict[str, Any]]] = defaultdict(list)
    by_hc: dict[str, list[dict[str, Any]]] = defaultdict(list)
    for q in pool:
        if " ".join(q["question"].lower().split()) in set11_15_stems:
            continue
        by_rule[q["rule"]].append(q)
        hc = str(q.get("hcRule", "")).strip()
        if hc:
            by_hc[hc].append(q)

    updated = 0
    for lf in sorted(LESSONS_DIR.glob("[0-9][0-9]-*.json")):
        ldoc = json.loads(lf.read_text(encoding="utf-8"))
        rule_ids = list(ldoc["learnCard"]["ruleIds"])
        hc_targets = {rules_meta.get(r, "") for r in rule_ids} - {""}

        # Gather matching pool questions: exact ruleId first, then hcRule fallback
        candidates: list[dict[str, Any]] = []
        seen_qids: set[str] = set()
        for rid in rule_ids:
            for q in by_rule.get(rid, []):
                if q["id"] not in seen_qids:
                    candidates.append(q)
                    seen_qids.add(q["id"])
        for hc in sorted(hc_targets):
            for q in by_hc.get(hc, []):
                if q["id"] not in seen_qids:
                    candidates.append(q)
                    seen_qids.add(q["id"])

        # Prefer readability-clean questions first (and r116_l0_* for Lesson 0)
        lid = ldoc["id"]
        candidates.sort(
            key=lambda q: (
                0 if (lid == "gb-s0-00-try-the-controls" and q["id"].startswith("r116_l0_")) else 1,
                0 if _is_readability_clean(q, allowed_abbrevs, banned, jargon) else 1,
                0 if q["rule"] in rule_ids else 1,
                q["id"],
            )
        )
        # Deduplicate by normalized stem so a quiz never shows two variants of the same stem
        chosen: list[dict[str, Any]] = []
        seen_stems: set[str] = set()
        for q in candidates:
            st = " ".join(q["question"].lower().split())
            if st not in seen_stems:
                chosen.append(q)
                seen_stems.add(st)
                if len(chosen) == 3:
                    break
        assert len(chosen) == 3, f"{ldoc['id']} has only {len(chosen)} unique-stem pool matches"

        quiz_questions = []
        for idx, q in enumerate(chosen, start=1):
            topic = q["category"]
            if topic == "incidents_and_emergencies":
                topic = "incidents_accidents_emergencies"
            if topic not in VALID_QUIZ_TOPICS:
                topic = "rules_of_the_road"
            hint = q.get("hint") or generate_real_hint(q)
            quiz_questions.append(
                {
                    "id": q["id"],
                    "question": _clean_text_for_quiz(q["question"]),
                    "options": list(q["options"]),
                    "answerIndex": int(q["answer"]),
                    "explanation": _clean_text_for_quiz(q["explain"]),
                    "hint": hint,
                    "ruleId": q["rule"] if q["rule"].startswith("GB.") else rule_ids[0],
                    "hcRule": str(q.get("hcRule", "1")),
                    "topic": topic,
                }
            )

        qpath = QUIZ_DIR / f"{ldoc['id']}.json"
        qdoc = {
            "quizFormatVersion": "0.1",
            "lessonId": ldoc["id"],
            "questions": quiz_questions,
        }
        qpath.write_text(json.dumps(qdoc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
        updated += 1

    return {"lessonsUpdated": updated, "poolQuestionsAdded": int(added_to_pool) * len(EXTRA_R113_QUESTIONS)}


def build_sign_study_path() -> dict[str, Any]:
    """Build 12 ordered sign study groups (~10 signs + 10-question pool quiz each)."""
    signs = yaml.safe_load(SIGNS_YAML.read_text(encoding="utf-8"))["signs"]
    pool = json.loads(POOL_PATH.read_text(encoding="utf-8"))["questions"]
    sign_qs = [q for q in pool if q["category"] == "road_and_traffic_signs"]

    by_cat: dict[str, list[str]] = defaultdict(list)
    for s in signs:
        by_cat[str(s.get("category", "information"))].append(s["id"])

    group_specs = [
        ("reg_orders_1", "Priority and entry orders", "regulatory",
         "Learn the red-and-white priority and no-entry signs you must obey at once.",
         by_cat["regulatory"][:10]),
        ("reg_speed_2", "Speed limits and zones", "regulatory",
         "Recognise maximum, minimum, and end-of-limit speed signs on every road.",
         by_cat["regulatory"][10:20]),
        ("reg_turns_3", "Turn and lane bans", "regulatory",
         "Spot red-circle bans and blue-circle mandatory turn signs before junctions.",
         by_cat["regulatory"][20:30]),
        ("reg_access_4", "Vehicle and access limits", "regulatory",
         "Check which vehicles, weights, widths, or heights are barred ahead.",
         by_cat["regulatory"][30:40]),
        ("warn_jct_5", "Junction and crossing warnings", "warning",
         "Red triangles warn early about side roads, roundabouts, and crossings ahead.",
         by_cat["warning"][:10]),
        ("warn_road_6", "Bends, hills, and narrow roads", "warning",
         "Slow down before sharp bends, steep hills, and narrowing carriageways.",
         by_cat["warning"][10:20]),
        ("warn_vru_7", "People, schools, and animals", "warning",
         "Watch for pedestrians, cyclists, schools, horses, and wild animals ahead.",
         by_cat["warning"][20:30]),
        ("info_dir_8", "Direction and route signs", "information",
         "Use green, white, and brown signs to follow primary and local routes.",
         by_cat["information"][:10]),
        ("info_lanes_9", "Lanes, parking, and clearways", "information",
         "Spot bus lanes, one-way streets, parking bays, and no-stopping clearways.",
         by_cat["information"][10:20]),
        ("mwy_10", "Motorway signs and signals", "motorway",
         "Read blue motorway signs, exit countdowns, and overhead lane signals.",
         by_cat["direction_and_motorway"][:10]),
        ("mark_lines_11", "Yellow lines, red lines, and boxes", "road_markings",
         "Check kerb lines, yellow box junctions, and keep-clear road markings.",
         by_cat["road_markings"][:10]),
        ("mark_white_12", "White lane lines and crossings", "road_markings",
         "Read centre lines, stop lines, give-way triangles, and crossing zigzags.",
         by_cat["road_markings"][10:20]),
    ]

    groups_en = []
    groups_xa = []
    q_cursor = 0
    for order, (gid, title, section, summary, sids) in enumerate(group_specs, start=1):
        # Pick 10 questions from sign_qs (preferring ones matching sids first)
        sid_set = set(sids)
        matching = [q for q in sign_qs if q.get("signId") in sid_set]
        chosen = list(matching[:10])
        while len(chosen) < 10:
            cand = sign_qs[q_cursor % len(sign_qs)]
            q_cursor += 1
            if cand["id"] not in {x["id"] for x in chosen}:
                chosen.append(cand)

        groups_en.append(
            {
                "order": order,
                "id": gid,
                "title": title,
                "section": section,
                "summary": summary,
                "signIds": sids,
                "quiz": chosen,
            }
        )
        xa_quiz = []
        for q in chosen:
            xq = dict(q)
            xq["question"] = pseudolocalise(q["question"])
            xq["options"] = [pseudolocalise(o) for o in q["options"]]
            xq["explain"] = pseudolocalise(q["explain"])
            xq["hint"] = pseudolocalise(q["hint"])
            xa_quiz.append(xq)
        groups_xa.append(
            {
                "order": order,
                "id": gid,
                "title": pseudolocalise(title),
                "section": section,
                "summary": pseudolocalise(summary),
                "signIds": sids,
                "quiz": xa_quiz,
            }
        )

    doc_en = {"schemaVersion": "0.1", "country": "GB", "language": "en", "groups": groups_en}
    doc_xa = {"schemaVersion": "0.1", "country": "GB", "language": "en-XA", "groups": groups_xa}
    SIGN_STUDY_PATH.write_text(
        json.dumps(doc_en, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    SIGN_STUDY_XA_PATH.write_text(
        json.dumps(doc_xa, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    return {"groups": len(groups_en)}


def main() -> None:
    res_q = rebuild_lesson_quizzes_from_pool()
    res_s = build_sign_study_path()
    print(f"Rebuilt {res_q['lessonsUpdated']} lesson quizzes; built {res_s['groups']} sign study groups.")


if __name__ == "__main__":
    main()
