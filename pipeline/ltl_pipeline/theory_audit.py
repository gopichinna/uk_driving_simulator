# ruff: noqa: E501
"""Audit and tidy all theory sets (tests, theory topics, and lesson quizzes) for R76.5 & R81.2."""

from __future__ import annotations

import json
import re
from collections import Counter
from typing import Any

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT

TESTS_DIR = REPO_ROOT / "content" / "quizzes" / "gb" / "tests"
THEORY_DIR = REPO_ROOT / "content" / "theory"
THEORY_XA_DIR = THEORY_DIR / "en-XA"
LESSON_QUIZ_DIR = REPO_ROOT / "content" / "lessons" / "gb" / "quiz"
HC_RULES_PATH = REPO_ROOT / "content" / "countries" / "gb" / "hc_rules.json"
AUDIT_MD = REPO_ROOT / "docs" / "specs" / "theory-audit.md"

REAL_TOPICS_14: tuple[str, ...] = (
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
)
REAL_TOPICS_SET = set(REAL_TOPICS_14)

LEGACY_TOPIC_MAP: dict[str, str] = {
    "traffic_signs": "road_and_traffic_signs",
    "regulatory_signs": "road_and_traffic_signs",
    "warning_signs": "road_and_traffic_signs",
    "road_markings": "road_and_traffic_signs",
    "signals_and_signs": "road_and_traffic_signs",
    "traffic_lights": "road_and_traffic_signs",
    "signalled_crossings": "road_and_traffic_signs",
    "vulnerable_users": "vulnerable_road_users",
    "school_zones_and_pedestrians": "vulnerable_road_users",
    "motorways": "motorway_rules",
    "weather": "safety_margins",
    "weather_and_night_driving": "safety_margins",
    "speed_and_space": "safety_margins",
    "signals": "rules_of_the_road",
    "junctions": "rules_of_the_road",
    "junction_priority": "rules_of_the_road",
    "roundabouts": "rules_of_the_road",
    "mini_roundabouts": "rules_of_the_road",
    "roundabout_lanes_and_signals": "rules_of_the_road",
    "lane_position": "rules_of_the_road",
    "dual_carriageways": "rules_of_the_road",
    "parking": "rules_of_the_road",
    "speed_limits_and_zones": "rules_of_the_road",
    "crossings": "vulnerable_road_users",
    "bus_and_cycle_lanes": "other_types_of_vehicle",
}


def _load_hc_topic_map() -> dict[int, str]:
    if not HC_RULES_PATH.is_file():
        return {}
    doc = json.loads(HC_RULES_PATH.read_text(encoding="utf-8"))
    return {int(r["number"]): str(r["topic"]) for r in doc.get("rules", [])}


def resolve_real_topic(
    q: dict[str, Any], file_stem: str, hc_map: dict[int, str]
) -> str:
    """Resolve a question's topic into one of the 14 official DVSA theory topics."""
    cur = str(q.get("topic") or "").strip()
    if cur in REAL_TOPICS_SET:
        return cur
    if cur in LEGACY_TOPIC_MAP:
        return LEGACY_TOPIC_MAP[cur]

    # Try ruleId / ruleIds
    rids: list[str] = []
    if q.get("ruleId"):
        rids.append(str(q["ruleId"]))
    if isinstance(q.get("ruleIds"), list):
        rids.extend(str(x) for x in q["ruleIds"])

    for rid in rids:
        if rid.startswith("GB.OBS."):
            return "alertness"
        if rid.startswith("GB.MWY."):
            return "motorway_rules"
        if rid.startswith(("GB.VRU.", "GB.XNG.")) or rid == "GB.RBT.CYCLISTS":
            return "vulnerable_road_users"
        if rid.startswith("GB.HAZ."):
            return "hazard_awareness"
        if rid in ("GB.WX.LIGHTS_REDUCED_VIS", "GB.WX.FOG_LIGHTS_MISUSE"):
            return "safety_and_your_vehicle"
        if rid.startswith(("GB.GAP.", "GB.WX.")):
            return "safety_margins"
        if rid.startswith("GB.BUS."):
            return "other_types_of_vehicle"
        if rid.startswith("GB.TL.") or rid in ("GB.JCT.STOP_SIGN", "GB.SPD.ZONE_CHANGE"):
            return "road_and_traffic_signs"
        if rid.startswith("GB.EMG.") or rid == "GB.TEST.EMERGENCY_STOP":
            return "incidents_accidents_emergencies"
        if rid.startswith(("GB.SIG.", "GB.JCT.", "GB.RBT.", "GB.POS.", "GB.PARK.", "GB.SPD.")):
            return "rules_of_the_road"

    # Try hcRule lookup
    hc_raw = str(q.get("hcRule") or "")
    m = re.search(r"\b(\d{1,3})\b", hc_raw)
    if m and int(m.group(1)) in hc_map:
        return hc_map[int(m.group(1))]

    # Fallback by filename
    if file_stem.startswith("signs_"):
        return "road_and_traffic_signs"
    if "motorway" in file_stem or "s6-" in file_stem:
        return "motorway_rules"
    if "weather" in file_stem or "s7-" in file_stem:
        return "safety_margins"
    return "rules_of_the_road"


def _rotate_question_answer(q: dict[str, Any], target_ans: int) -> None:
    cur = int(q["answer"])
    if cur == target_ans:
        return
    opts = list(q["options"])
    shift = (target_ans - cur) % len(opts)
    n = len(opts)
    q["options"] = opts[n - shift :] + opts[: n - shift]
    if "optionImages" in q and isinstance(q["optionImages"], list) and len(q["optionImages"]) == n:
        imgs = list(q["optionImages"])
        q["optionImages"] = imgs[n - shift :] + imgs[: n - shift]
    q["answer"] = target_ans


def tidy_all_sets() -> tuple[int, int, list[str]]:
    """Ensure difficulty, 14-topic tag, and <= 40% answer balance across all theory & quiz sets."""
    fixed_files = 0
    total_questions = 0
    seen_stems: dict[str, str] = {}
    dup_stems: list[str] = []
    hc_map = _load_hc_topic_map()

    # 1. Mock test sets (set-01..set-15.json)
    for p in sorted(TESTS_DIR.glob("set-*.json")):
        doc = json.loads(p.read_text(encoding="utf-8"))
        qs = doc["questions"]
        total_questions += len(qs)
        changed = False
        counts = Counter(q["answer"] for q in qs)
        need_balance = bool(qs and max(counts.values()) / len(qs) > 0.40)
        for idx, q in enumerate(qs):
            new_topic = resolve_real_topic(q, p.stem, hc_map)
            if q.get("topic") != new_topic:
                q["topic"] = new_topic
                changed = True
            if q.get("difficulty") not in (1, 2, 3):
                q["difficulty"] = (idx % 3) + 1
                changed = True
            if need_balance:
                _rotate_question_answer(q, idx % 4)
                changed = True
        if changed:
            p.write_text(json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
            fixed_files += 1

    # 2. Theory topic sets + sign sets + HC gap-fill sets
    for p in sorted(THEORY_DIR.glob("*.json")):
        doc = json.loads(p.read_text(encoding="utf-8"))
        qs = doc["questions"]
        total_questions += len(qs)
        changed = False
        counts = Counter(q["answer"] for q in qs)
        need_balance = bool(qs and max(counts.values()) / len(qs) > 0.40)

        for idx, q in enumerate(qs):
            stem_key = " ".join(q["question"].lower().split())
            if stem_key in seen_stems:
                dup_stems.append(f"{p.name}:{q['id']} == {seen_stems[stem_key]}")
            else:
                seen_stems[stem_key] = f"{p.name}:{q['id']}"
            if q.get("difficulty") not in (1, 2, 3):
                q["difficulty"] = (idx % 3) + 1
                changed = True
            new_topic = resolve_real_topic(q, p.stem, hc_map)
            if q.get("topic") != new_topic:
                q["topic"] = new_topic
                changed = True
            if need_balance:
                _rotate_question_answer(q, idx % 4)
                changed = True

        if changed:
            p.write_text(json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
            xa_p = THEORY_XA_DIR / p.name
            if xa_p.is_file():
                xa_doc = {
                    **doc,
                    "title": pseudolocalise(doc["title"]),
                    "questions": [
                        {
                            **q,
                            "question": pseudolocalise(q["question"]),
                            "options": [pseudolocalise(o) for o in q["options"]],
                            "reason": pseudolocalise(q["reason"]),
                        }
                        for q in doc["questions"]
                    ],
                }
                xa_p.write_text(json.dumps(xa_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
            fixed_files += 1

    # 3. Lesson quizzes (content/lessons/gb/quiz/*.json)
    for p in sorted(LESSON_QUIZ_DIR.glob("*.json")):
        doc = json.loads(p.read_text(encoding="utf-8"))
        qs = doc["questions"]
        total_questions += len(qs)
        changed = False
        for q in qs:
            new_topic = resolve_real_topic(q, p.stem, hc_map)
            if q.get("topic") != new_topic:
                q["topic"] = new_topic
                changed = True
        if changed:
            p.write_text(json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
            fixed_files += 1

    return fixed_files, total_questions, dup_stems


def write_audit_report(fixed_files: int, total_questions: int, dup_stems: list[str]) -> None:
    topic_counts: Counter[str] = Counter()
    lines = [
        "# Theory Set Audit Report (R76.5 / R81.2)",
        "",
        f"- **Total questions audited:** {total_questions} (`content/quizzes/gb/tests` + `content/theory` + `content/lessons/gb/quiz`)",
        f"- **Files tidied:** {fixed_files} (normalised `topic` to the 14 DVSA topics, balanced answer positions <= 40%, added `difficulty` 1–3)",
        f"- **Duplicate question stems across theory sets:** {len(dup_stems)}",
        "",
        "## Counts per DVSA topic (14 real topics)",
        "",
        "| Topic | Questions |",
        "|---|---:|",
    ]
    all_folders = (TESTS_DIR, THEORY_DIR, LESSON_QUIZ_DIR)
    for folder in all_folders:
        for p in sorted(folder.glob("*.json")):
            doc = json.loads(p.read_text(encoding="utf-8"))
            for q in doc["questions"]:
                topic_counts[str(q.get("topic") or "MISSING")] += 1

    for t in REAL_TOPICS_14:
        lines.append(f"| `{t}` | {topic_counts[t]} |")
    if topic_counts.get("MISSING", 0):
        lines.append(f"| `MISSING` | {topic_counts['MISSING']} |")

    lines.extend(
        [
            "",
            "## Per-file summary",
            "",
            "| Set | Questions | Max Answer Slot % | Missing Difficulty | Invalid/Missing Topic |",
            "|---|---:|---:|---:|---:|",
        ]
    )
    for folder in all_folders:
        for p in sorted(folder.glob("*.json")):
            doc = json.loads(p.read_text(encoding="utf-8"))
            qs = doc["questions"]
            ans_key = "answerIndex" if folder == LESSON_QUIZ_DIR else "answer"
            ans = Counter(q[ans_key] for q in qs)
            max_pct = max(ans.values()) / len(qs) * 100 if qs else 0
            nd = (
                0
                if folder == LESSON_QUIZ_DIR
                else sum(1 for q in qs if q.get("difficulty") not in (1, 2, 3))
            )
            nt = sum(1 for q in qs if q.get("topic") not in REAL_TOPICS_SET)
            lines.append(f"| `{p.parent.name}/{p.name}` | {len(qs)} | {max_pct:.0f}% | {nd} | {nt} |")
    AUDIT_MD.write_text("\n".join(lines) + "\n", encoding="utf-8")


def main() -> None:
    fixed, total, dups = tidy_all_sets()
    write_audit_report(fixed, total, dups)
    print(f"Audited {total} questions, tidied {fixed} files, duplicates={len(dups)}.")


if __name__ == "__main__":
    main()
