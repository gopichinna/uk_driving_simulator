"""Tests for R76.5 & R81.2 theory set audit (14 topics, difficulty, balance, uniqueness)."""

from __future__ import annotations

import json
from collections import Counter

from ltl_pipeline.theory_audit import (
    AUDIT_MD,
    LESSON_QUIZ_DIR,
    REAL_TOPICS_SET,
    TESTS_DIR,
    THEORY_DIR,
)


def test_all_theory_sets_balanced_tagged_and_unique() -> None:
    assert AUDIT_MD.is_file()
    seen_stems: set[str] = set()
    for folder in (TESTS_DIR, THEORY_DIR):
        for p in sorted(folder.glob("*.json")):
            doc = json.loads(p.read_text(encoding="utf-8"))
            qs = doc["questions"]
            assert qs
            counts = Counter(q["answer"] for q in qs)
            assert max(counts.values()) / len(qs) <= 0.40, (
                f"{p.name} answer imbalance: {dict(counts)}"
            )
            for q in qs:
                assert q.get("difficulty") in (1, 2, 3), f"{p.name}/{q['id']} missing difficulty"
                assert q.get("topic") in REAL_TOPICS_SET, (
                    f"{p.name}/{q['id']} invalid topic: {q.get('topic')}"
                )
                if folder == THEORY_DIR:
                    stem = " ".join(q["question"].lower().split())
                    assert stem not in seen_stems, f"Duplicate stem in {p.name}/{q['id']}"
                    seen_stems.add(stem)

    for p in sorted(LESSON_QUIZ_DIR.glob("*.json")):
        doc = json.loads(p.read_text(encoding="utf-8"))
        for q in doc["questions"]:
            assert q.get("topic") in REAL_TOPICS_SET, (
                f"{p.name}/{q['id']} invalid topic: {q.get('topic')}"
            )
