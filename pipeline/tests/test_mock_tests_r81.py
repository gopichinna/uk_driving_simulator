"""Tests for R81.3 mock theory tests set-11 to set-15."""

from __future__ import annotations

import json
from collections import Counter

from ltl_pipeline.mock_tests_gen import REPO_ROOT, TESTS_DIR, TESTS_XA_DIR
from ltl_pipeline.theory_audit import LESSON_QUIZ_DIR, THEORY_DIR

EXPECTED_TOPIC_SPREAD = {
    "alertness": 4,
    "attitude": 3,
    "safety_and_your_vehicle": 4,
    "safety_margins": 4,
    "hazard_awareness": 5,
    "vulnerable_road_users": 5,
    "other_types_of_vehicle": 3,
    "vehicle_handling": 3,
    "motorway_rules": 4,
    "rules_of_the_road": 5,
    "road_and_traffic_signs": 5,
    "documents": 2,
    "incidents_accidents_emergencies": 2,
    "vehicle_loading": 1,
}


def test_mock_tests_11_to_15_layout_spread_and_uniqueness() -> None:
    existing_stems: set[str] = set()
    for n in range(1, 11):
        doc = json.loads((TESTS_DIR / f"set-{n:02d}.json").read_text(encoding="utf-8"))
        for q in doc["questions"]:
            existing_stems.add(" ".join(q["question"].lower().split()))
    for folder in (THEORY_DIR, LESSON_QUIZ_DIR):
        for p in sorted(folder.glob("*.json")):
            for q in json.loads(p.read_text(encoding="utf-8"))["questions"]:
                existing_stems.add(" ".join(q["question"].lower().split()))

    new_stems: set[str] = set()
    for n in range(11, 16):
        p = TESTS_DIR / f"set-{n}.json"
        xa_p = TESTS_XA_DIR / f"set-{n}.json"
        assert p.is_file(), f"Missing {p}"
        assert xa_p.is_file(), f"Missing {xa_p}"
        doc = json.loads(p.read_text(encoding="utf-8"))
        xa_doc = json.loads(xa_p.read_text(encoding="utf-8"))
        assert doc["theoryTestFormatVersion"] == "0.1"
        assert doc["setNumber"] == n
        assert doc["passMark"] == 43
        assert doc["questionCount"] == 50
        assert doc["timeLimitMinutes"] == 57
        qs = doc["questions"]
        assert len(qs) == 50
        assert len(xa_doc["questions"]) == 50

        assert dict(Counter(q["topic"] for q in qs)) == EXPECTED_TOPIC_SPREAD
        assert dict(Counter(q["difficulty"] for q in qs)) == {1: 20, 2: 20, 3: 10}
        ans_counts = Counter(q["answer"] for q in qs)
        assert max(ans_counts.values()) <= 20  # <= 40%

        pics = [q for q in qs if "image" in q]
        assert len(pics) >= 12
        for q in qs:
            stem = " ".join(q["question"].lower().split())
            assert stem not in existing_stems, f"Repeats existing question: {p.name}/{q['id']}"
            assert stem not in new_stems, f"Repeats new question: {p.name}/{q['id']}"
            new_stems.add(stem)
            if "image" in q:
                assert (REPO_ROOT / q["image"]).is_file(), f"Missing image {q['image']}"
            if "optionImages" in q:
                for img in q["optionImages"]:
                    assert (REPO_ROOT / "content" / "countries" / "gb" / "signs" / img).is_file()
