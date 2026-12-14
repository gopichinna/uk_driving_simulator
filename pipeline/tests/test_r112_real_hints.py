"""Tests for R112.0: real, non-filler, non-spoiler <=15-word hints everywhere."""

from __future__ import annotations

import json
import re

from ltl_pipeline.r110_theory_pool import BANK_DIR, MOCK_DIR, POOL_PATH, TESTS_DIR
from ltl_pipeline.r112_real_hints import FORBIDDEN_HINT_PHRASES, _leaks_answer

RULE_ONLY_RE = re.compile(r"^\s*(?:rule\s*)?\d+[a-z]?\s*\.?\s*$", re.IGNORECASE)
RULE_MENTION_RE = re.compile(r"\bhighway code rule\b|\brule\s+\d+", re.IGNORECASE)


def _check_question_hint(q: dict, source: str) -> None:
    hint = str(q.get("hint", "")).strip()
    assert hint, f"{source} {q.get('id')}: missing hint"
    words = hint.split()
    assert 3 <= len(words) <= 15, f"{source} {q.get('id')}: hint {len(words)} words ({hint!r})"

    low = hint.lower()
    for bad in FORBIDDEN_HINT_PHRASES:
        assert bad not in low, f"{source} {q.get('id')}: filler phrase {bad!r} in {hint!r}"
    assert not RULE_ONLY_RE.match(hint), f"{source} {q.get('id')}: rule-only hint {hint!r}"
    assert not RULE_MENTION_RE.search(hint), f"{source} {q.get('id')}: rule number in {hint!r}"

    opts = q.get("options", [])
    ans_idx = int(q.get("answer", 0))
    ans_text = str(opts[ans_idx]) if 0 <= ans_idx < len(opts) else ""
    assert not _leaks_answer(hint, ans_text), (
        f"{source} {q.get('id')}: hint {hint!r} leaks answer {ans_text!r}"
    )


def test_r112_0_real_hints_in_pool_sets_bank_and_mocks() -> None:
    pool = json.loads(POOL_PATH.read_text(encoding="utf-8"))
    for q in pool["questions"]:
        _check_question_hint(q, "pool.json")

    for path in sorted(TESTS_DIR.glob("set-*.json")):
        doc = json.loads(path.read_text(encoding="utf-8"))
        for q in doc["questions"]:
            _check_question_hint(q, path.name)

    for path in sorted(BANK_DIR.glob("*.json")):
        for q in json.loads(path.read_text(encoding="utf-8")):
            _check_question_hint(q, path.name)

    for path in sorted(MOCK_DIR.glob("mock-*.json")):
        doc = json.loads(path.read_text(encoding="utf-8"))
        for q in doc["questions"]:
            _check_question_hint(q, path.name)
