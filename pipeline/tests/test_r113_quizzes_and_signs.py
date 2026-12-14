"""Tests for R113.1 lesson quizzes from pool and R113.4 sign study path."""

from __future__ import annotations

import json

from ltl_pipeline.r110_theory_pool import POOL_PATH
from ltl_pipeline.r113_quizzes_and_signs import (
    LESSONS_DIR,
    QUIZ_DIR,
    SIGN_STUDY_PATH,
    SIGN_STUDY_XA_PATH,
)


def test_r113_1_all_61_lesson_quizzes_drawn_from_pool_with_hints() -> None:
    pool = json.loads(POOL_PATH.read_text(encoding="utf-8"))["questions"]
    pool_ids = {q["id"] for q in pool}
    lessons = sorted(LESSONS_DIR.glob("[0-9][0-9]-*.json"))
    assert len(lessons) == 61

    for lf in lessons:
        ldoc = json.loads(lf.read_text(encoding="utf-8"))
        qpath = QUIZ_DIR / f"{ldoc['id']}.json"
        assert qpath.is_file(), f"Missing quiz file {qpath}"
        qdoc = json.loads(qpath.read_text(encoding="utf-8"))
        qs = qdoc["questions"]
        assert len(qs) == 3, f"{ldoc['id']} quiz has {len(qs)} questions (!= 3)"
        for q in qs:
            assert q["id"] in pool_ids, f"{ldoc['id']} {q['id']} not in pool.json"
            assert str(q.get("hint", "")).strip(), f"{ldoc['id']} {q['id']} missing hint"


def test_r113_4_sign_study_path_12_groups_and_quizzes() -> None:
    doc = json.loads(SIGN_STUDY_PATH.read_text(encoding="utf-8"))
    doc_xa = json.loads(SIGN_STUDY_XA_PATH.read_text(encoding="utf-8"))
    pool_ids = {q["id"] for q in json.loads(POOL_PATH.read_text(encoding="utf-8"))["questions"]}

    groups = doc["groups"]
    assert len(groups) == 12
    assert len(doc_xa["groups"]) == 12

    sections = [g["section"] for g in groups]
    # Regulatory first, then warning, then information, then motorway, then road_markings
    expected_order = [
        "regulatory",
        "regulatory",
        "regulatory",
        "regulatory",
        "warning",
        "warning",
        "warning",
        "information",
        "information",
        "motorway",
        "road_markings",
        "road_markings",
    ]
    assert sections == expected_order

    for g in groups:
        assert 8 <= len(g["signIds"]) <= 12
        assert len(g["quiz"]) == 10
        assert str(g["summary"]).strip()
        for q in g["quiz"]:
            assert q["id"] in pool_ids
