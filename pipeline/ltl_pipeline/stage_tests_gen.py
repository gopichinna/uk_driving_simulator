# ruff: noqa: E501
"""Generate 8 stage tests (stages 0-7) with 5-min scenarios, 10-question quizzes, badges, and progression rules (R88.3)."""

from __future__ import annotations

import json
import shutil
from typing import Any

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.readability import (
    DEFAULT_GLOSSARY,
    check_text_readability,
    extract_glossary_abbreviations,
    load_banned_phrases,
    load_jargon_phrases,
)
from ltl_pipeline.schema import (
    REPO_ROOT,
    validate_lesson_file,
    validate_quiz_file,
    validate_scenario_file,
)

LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
SCENARIOS_DIR = REPO_ROOT / "content" / "scenarios" / "gb"
BADGES_DIR = LESSONS_DIR / "badges"
DIAGRAMS_DIR = LESSONS_DIR / "diagrams"
QUIZ_DIR = LESSONS_DIR / "quiz"
STAGE_QUIZ_DIR = LESSONS_DIR / "stage_tests"
PROGRESSION_PATH = LESSONS_DIR / "progression.json"
LESSONS_STR_EN = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "lessons.json"
LESSONS_STR_XA = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "lessons.json"
THEORY_DIR = REPO_ROOT / "content" / "theory"

STAGE_SPECS: list[dict[str, Any]] = [
    {"stage": 0, "title": "Stage 0 test: First steps", "course": "suburb_practice", "anchor": "start", "topic": "speed_limits_and_zones", "quizTopic": "rules_of_the_road", "summary": "Drive five minutes using stage 0 skills and answer ten stage questions."},
    {"stage": 1, "title": "Stage 1 test: Junctions and turns", "course": "wolverhampton", "anchor": "start", "topic": "junction_priority", "quizTopic": "rules_of_the_road", "summary": "Drive five minutes through junctions and answer ten stage questions."},
    {"stage": 2, "title": "Stage 2 test: Traffic lights and crossings", "course": "wolverhampton", "anchor": "start", "topic": "signalled_crossings", "quizTopic": "road_and_traffic_signs", "summary": "Drive five minutes past lights and crossings plus ten stage questions."},
    {"stage": 3, "title": "Stage 3 test: Roundabouts", "course": "queslett_roundabout", "anchor": "start", "topic": "roundabout_lanes_and_signals", "quizTopic": "rules_of_the_road", "summary": "Drive five minutes through roundabouts and answer ten stage questions."},
    {"stage": 4, "title": "Stage 4 test: Busy town", "course": "coventry", "anchor": "start", "topic": "vulnerable_road_users", "quizTopic": "vulnerable_road_users", "summary": "Drive five minutes in busy town traffic plus ten stage questions."},
    {"stage": 5, "title": "Stage 5 test: Faster roads", "course": "ring_road_practice", "anchor": "start", "topic": "dual_carriageways", "quizTopic": "rules_of_the_road", "summary": "Drive five minutes on faster roads and answer ten stage questions."},
    {"stage": 6, "title": "Stage 6 test: Motorways", "course": "motorway", "anchor": "start", "topic": "motorways", "quizTopic": "motorway_rules", "summary": "Drive five minutes on motorways and answer ten stage questions."},
    {"stage": 7, "title": "Stage 7 test: Conditions", "course": "rural_practice", "anchor": "start", "topic": "weather_and_night_driving", "quizTopic": "safety_margins", "summary": "Drive five minutes in changing conditions plus ten stage questions."},
]


def _stage_rules(stage: int, prog: dict[str, Any], lesson_by_id: dict[str, dict[str, Any]]) -> list[str]:
    rules: list[str] = []
    seen: set[str] = set()
    for st in prog["stages"]:
        if st["stage"] == stage:
            for lid in st["lessonIds"]:
                ld = lesson_by_id.get(lid)
                if not ld:
                    continue
                for r in ld.get("learnCard", {}).get("ruleIds", []):
                    if r not in seen:
                        seen.add(r)
                        rules.append(r)
    return rules[:6] or ["GB.POS.KEEP_LEFT", "GB.SPD.OVER_LIMIT"]


def _pick_10_questions(topic: str) -> list[dict[str, Any]]:
    candidates: list[dict[str, Any]] = []
    primary = THEORY_DIR / f"{topic}.json"
    if primary.is_file():
        candidates.extend(json.loads(primary.read_text(encoding="utf-8")).get("questions", []))
    for fp in sorted(THEORY_DIR.glob("*.json")):
        if fp.name in ("knowledge_cards.json", "sign_order.json", "fault_to_study.json"):
            continue
        if len(candidates) >= 60:
            break
        candidates.extend(json.loads(fp.read_text(encoding="utf-8")).get("questions", []))

    banned = load_banned_phrases()
    jargon = load_jargon_phrases()
    allowed = extract_glossary_abbreviations(json.loads(DEFAULT_GLOSSARY.read_text(encoding="utf-8")))

    clean: list[dict[str, Any]] = []
    for q in candidates:
        texts = [q.get("question", ""), q.get("reason", ""), *q.get("options", [])]
        blob = " ".join(texts)
        if "ABS" in blob or "major road" in blob.lower() or "caravan" in blob.lower():
            continue
        if any(check_text_readability(t, topic, banned, allowed, 15, jargon) for t in texts):
            continue
        clean.append(q)
        if len(clean) >= 10:
            break
    return clean[:10]


def _write_badge(lesson_id: str, stage: int, ref_lesson_id: str) -> None:
    BADGES_DIR.mkdir(parents=True, exist_ok=True)
    svg = (
        '<svg xmlns="http://www.w3.org/2000/svg" width="256" height="256" viewBox="0 0 256 256">\n'
        '  <circle cx="128" cy="128" r="116" fill="#0B6E4F" stroke="#F8FAFC" stroke-width="10"/>\n'
        f'  <text x="128" y="142" text-anchor="middle" font-family="sans-serif" font-size="64" font-weight="bold" fill="#FFFFFF">S{stage}</text>\n'
        "</svg>\n"
    )
    (BADGES_DIR / f"{lesson_id}.svg").write_text(svg, encoding="utf-8")
    ref_png = BADGES_DIR / f"{ref_lesson_id}.png"
    dst_png = BADGES_DIR / f"{lesson_id}.png"
    if ref_png.is_file():
        shutil.copy2(ref_png, dst_png)


def _ensure_diagram(lesson_id: str, ref_lesson_id: str) -> None:
    DIAGRAMS_DIR.mkdir(parents=True, exist_ok=True)
    for ext in (".png", ".svg"):
        dst = DIAGRAMS_DIR / f"{lesson_id}{ext}"
        src = DIAGRAMS_DIR / f"{ref_lesson_id}{ext}"
        if not dst.is_file() and src.is_file():
            shutil.copy2(src, dst)


def generate_stage_tests() -> int:
    prog = json.loads(PROGRESSION_PATH.read_text(encoding="utf-8"))
    lesson_by_id: dict[str, dict[str, Any]] = {}
    for fp in sorted(LESSONS_DIR.glob("[0-9][0-9]-*.json")):
        ld = json.loads(fp.read_text(encoding="utf-8"))
        lesson_by_id[ld["id"]] = ld

    str_en = json.loads(LESSONS_STR_EN.read_text(encoding="utf-8"))
    str_xa = json.loads(LESSONS_STR_XA.read_text(encoding="utf-8"))
    STAGE_QUIZ_DIR.mkdir(parents=True, exist_ok=True)

    count = 0
    for spec in STAGE_SPECS:
        stage = spec["stage"]
        order = 53 + stage
        lesson_id = f"gb-s{stage}-{order}-stage-test"
        stage_rules = _stage_rules(stage, prog, lesson_by_id)
        ref_id = next(
            (st["lessonIds"][0] for st in prog["stages"] if st["stage"] == stage and st["lessonIds"]),
            "gb-s0-01-keep-left-controls",
        )
        _ensure_diagram(lesson_id, ref_id)
        _write_badge(lesson_id, stage, ref_id)

        sc1_id = f"s{stage}_{order}_stage_test_a"
        sc2_id = f"s{stage}_{order}_stage_test_b"
        for sc_id, td, sdiff in ((sc1_id, 0.35, 1), (sc2_id, 0.55, 2)):
            sc_doc = {
                "scenarioFormatVersion": "0.1",
                "scenarioId": sc_id,
                "course": spec["course"],
                "anchor": spec["anchor"],
                "durationS": 300,
                "difficulty": sdiff,
                "events": [
                    {"type": "traffic_density", "value": td},
                    {"type": "finish_after_s", "seconds": 180},
                ],
            }
            sc_path = SCENARIOS_DIR / f"{sc_id}.json"
            sc_path.write_text(json.dumps(sc_doc, indent=2) + "\n", encoding="utf-8")
            validate_scenario_file(sc_path)

        quiz_qs = _pick_10_questions(spec["topic"])
        quiz_doc = {
            "stage": stage,
            "lessonId": lesson_id,
            "questionCount": len(quiz_qs),
            "questions": quiz_qs,
        }
        (STAGE_QUIZ_DIR / f"stage_{stage}_quiz.json").write_text(
            json.dumps(quiz_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
        )
        QUIZ_DIR.mkdir(parents=True, exist_ok=True)
        lesson_quiz = {
            "quizFormatVersion": "0.1",
            "lessonId": lesson_id,
            "questions": [
                {
                    "id": f"q_st{stage}_{idx + 1}",
                    "question": q["question"],
                    "options": q["options"][:3] if len(q["options"]) > 3 and q["answer"] < 3 else q["options"],
                    "answerIndex": q["answer"],
                    "explanation": q["reason"],
                    "ruleId": stage_rules[0],
                    "topic": spec["quizTopic"],
                }
                for idx, q in enumerate(quiz_qs[:4])
            ],
        }
        qpath = QUIZ_DIR / f"{lesson_id}.json"
        qpath.write_text(json.dumps(lesson_quiz, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
        validate_quiz_file(qpath)

        blocks = [
            f"Drive a five-minute check covering only Stage {stage} rules.",
            "Answer ten theory questions from this stage after your drive.",
            "Pass with at most three minor faults and zero serious faults.",
        ]
        block_keys = [f"lesson.{lesson_id}.card.{i}" for i in (1, 2, 3)]
        title_key = f"lesson.{lesson_id}.title"
        str_en["entries"][title_key] = spec["title"]
        str_xa["entries"][title_key] = pseudolocalise(spec["title"])
        for bk, bt in zip(block_keys, blocks):
            str_en["entries"][bk] = bt
            str_xa["entries"][bk] = pseudolocalise(bt)

        lesson_doc = {
            "lessonFormatVersion": "0.1",
            "id": lesson_id,
            "stage": stage,
            "order": order,
            "title": spec["title"],
            "titleKey": title_key,
            "difficulty": min(3, max(1, (stage // 3) + 1)),
            "estimatedMinutes": 5,
            "summary": spec["summary"],
            "freeTier": False,
            "learnCard": {
                "blocks": blocks,
                "blockKeys": block_keys,
                "ruleIds": stage_rules,
                "govUkUrl": "https://www.gov.uk/guidance/the-highway-code",
                "diagram": f"content/lessons/gb/diagrams/{lesson_id}.png",
            },
            "scenarios": [
                {
                    "id": sc1_id,
                    "course": spec["course"],
                    "anchor": spec["anchor"],
                    "goal": f"Complete the five-minute Stage {stage} check drive smoothly.",
                    "rulesJudged": stage_rules,
                    "variations": {"trafficDensity": [0.25, 0.45], "cyclistShare": 0.1, "pedestrianIntent": "wait", "timeOfDay": "day"},
                    "passCriteria": {"maxMinor": 3, "maxSerious": 0},
                },
                {
                    "id": sc2_id,
                    "course": spec["course"],
                    "anchor": spec["anchor"],
                    "goal": f"Repeat the Stage {stage} check drive in busier traffic.",
                    "rulesJudged": stage_rules,
                    "variations": {"trafficDensity": [0.45, 0.65], "cyclistShare": 0.15, "pedestrianIntent": "random", "timeOfDay": "day"},
                    "passCriteria": {"maxMinor": 3, "maxSerious": 0},
                },
            ],
            "recap": [
                f"You completed the Stage {stage} driving check and ten-question quiz.",
                "Review any faults before moving to the next stage.",
            ],
        }
        lpath = LESSONS_DIR / f"{order}-stage-{stage}-test.json"
        lpath.write_text(json.dumps(lesson_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
        validate_lesson_file(lpath)

        for st in prog["stages"]:
            if st["stage"] == stage:
                if lesson_id not in st["lessonIds"]:
                    st["lessonIds"].append(lesson_id)
                st["stageTestId"] = lesson_id
            if st["stage"] == stage + 1 and isinstance(st.get("unlockAfter"), dict):
                st["unlockAfter"]["stageTestId"] = lesson_id
        count += 1

    PROGRESSION_PATH.write_text(json.dumps(prog, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    LESSONS_STR_EN.write_text(json.dumps(str_en, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    LESSONS_STR_XA.write_text(json.dumps(str_xa, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    return count


def main() -> None:
    n = generate_stage_tests()
    print(f"Generated {n} stage tests (stages 0-7).")


if __name__ == "__main__":
    main()
