"""Tests for R112 pool category depth, picture questions, whyNot top 200, and mock QA."""

from __future__ import annotations

import json
from collections import Counter

import yaml

from ltl_pipeline.r110_theory_pool import POOL_PATH, POOL_XA_PATH
from ltl_pipeline.r112_pool_depth import MOCK_QA_PATH
from ltl_pipeline.schema import REPO_ROOT

UNITY_SIGNS_DIR = REPO_ROOT / "unity" / "Assets" / "Resources" / "Content" / "signs"
SIGNS_YAML = REPO_ROOT / "content" / "countries" / "gb" / "signs.yaml"

R112_TARGETS: dict[str, int] = {
    "road_and_traffic_signs": 130,
    "hazard_awareness": 75,
    "safety_and_your_vehicle": 80,
    "vulnerable_road_users": 70,
    "rules_of_the_road": 65,
    "motorway_rules": 55,
    "incidents_and_emergencies": 55,
    "vehicle_handling": 45,
    "attitude": 35,
    "safety_margins": 35,
    "documents": 25,
    "alertness": 25,
    "other_types_of_vehicle": 22,
    "vehicle_loading": 25,
}


def test_r112_category_depth_targets_met() -> None:
    pool = json.loads(POOL_PATH.read_text(encoding="utf-8"))
    counts = Counter(q["category"] for q in pool["questions"])
    for cat, minimum in R112_TARGETS.items():
        assert counts[cat] >= minimum, f"{cat}: {counts[cat]} < {minimum}"


def test_r112_picture_questions_exist_in_unity_and_no_giveaways() -> None:
    pool = json.loads(POOL_PATH.read_text(encoding="utf-8"))
    signs = {s["id"]: s for s in yaml.safe_load(SIGNS_YAML.read_text(encoding="utf-8"))["signs"]}
    for q in pool["questions"]:
        sid = q.get("signId")
        if not sid:
            continue
        assert (UNITY_SIGNS_DIR / f"{sid}.png").is_file(), f"{q['id']}: missing {sid}.png in Unity"
        name = signs.get(sid, {}).get("name", "").lower()
        if len(name.split()) >= 2:
            assert name not in q["question"].lower(), f"{q['id']}: stem gives away {name}"


def test_r112_whynot_on_top_200_and_mock_qa_report() -> None:
    pool = json.loads(POOL_PATH.read_text(encoding="utf-8"))
    pool_xa = json.loads(POOL_XA_PATH.read_text(encoding="utf-8"))
    wn = [q for q in pool["questions"] if "whyNot" in q]
    wn_xa = [q for q in pool_xa["questions"] if "whyNot" in q]
    assert len(wn) == 200
    assert len(wn_xa) == 200
    for q in wn:
        assert len(q["whyNot"]) == 3
        assert all(isinstance(s, str) and len(s.strip()) > 0 for s in q["whyNot"])

    assert MOCK_QA_PATH.is_file()
    qa_text = MOCK_QA_PATH.read_text(encoding="utf-8")
    assert "FAIL" not in qa_text
