"""Tests for R110 theory practice categories, pool, hints, blueprint, and 20 mock tests."""

from __future__ import annotations

import json
import re
from collections import Counter

import jsonschema

from ltl_pipeline.r110_theory_pool import (
    BANK_DIR,
    BLUEPRINT_PATH,
    CATEGORIES,
    MOCK_DIR,
    MOCK_XA_DIR,
    POOL_PATH,
    POOL_XA_PATH,
    TESTS_DIR,
    TESTS_XA_DIR,
)
from ltl_pipeline.schema import REPO_ROOT

POOL_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "theorypool.v0.schema.json"
UI_EN_PATH = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "ui.json"
UI_XA_PATH = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "ui.json"


def _norm(text: str) -> str:
    return re.sub(r"\s+", " ", text.strip().lower())


def test_every_set_and_bank_question_has_valid_category_and_topic() -> None:
    allowed = set(CATEGORIES)
    for directory in (TESTS_DIR, TESTS_XA_DIR):
        files = sorted(directory.glob("set-*.json"))
        assert files, f"No set files in {directory}"
        for path in files:
            doc = json.loads(path.read_text(encoding="utf-8"))
            for q in doc["questions"]:
                assert q.get("category") in allowed, f"{path.name} {q['id']} bad category"
                assert q.get("topic"), f"{path.name} {q['id']} missing topic"

    bank_files = sorted(BANK_DIR.glob("*.json"))
    assert len(bank_files) >= 39
    for path in bank_files:
        for q in json.loads(path.read_text(encoding="utf-8")):
            assert q.get("category") in allowed, f"{path.name} {q['id']} bad category"
            assert q.get("topic"), f"{path.name} {q['id']} missing topic"


def test_practice_pool_schema_dedup_categories_and_hints() -> None:
    schema = json.loads(POOL_SCHEMA_PATH.read_text(encoding="utf-8"))
    pool = json.loads(POOL_PATH.read_text(encoding="utf-8"))
    pool_xa = json.loads(POOL_XA_PATH.read_text(encoding="utf-8"))

    jsonschema.validate(instance=pool, schema=schema)
    jsonschema.validate(instance=pool_xa, schema=schema)
    assert len(pool["questions"]) == len(pool_xa["questions"])

    seen: set[tuple[str, tuple[str, ...]]] = set()
    cat_counts: Counter[str] = Counter()
    for q in pool["questions"]:
        key = (_norm(q["question"]), tuple(_norm(o) for o in q["options"]))
        assert key not in seen, f"Duplicate stem+options in pool: {q['id']}"
        seen.add(key)
        cat_counts[q["category"]] += 1
        words = q["hint"].split()
        assert 2 <= len(words) <= 15, f"{q['id']} hint length {len(words)} out of range"

    for cat in CATEGORIES:
        assert cat_counts[cat] >= 20, f"Category {cat} has only {cat_counts[cat]} (< 20)"


def test_mock_blueprint_and_twenty_mock_tests() -> None:
    bp = json.loads(BLUEPRINT_PATH.read_text(encoding="utf-8"))
    assert bp["questionCount"] == 50
    assert bp["passMark"] == 43
    assert bp["timeLimitMinutes"] == 57
    assert bp["status"] == "UNVERIFIED"
    counts = bp["countsByCategory"]
    assert set(counts.keys()) == set(CATEGORIES)
    assert all(v >= 2 for v in counts.values())
    assert sum(counts.values()) == 50

    pool = json.loads(POOL_PATH.read_text(encoding="utf-8"))
    pool_ids = {q["id"] for q in pool["questions"]}

    mock_id_sets: list[set[str]] = []
    for i in range(1, 21):
        p = MOCK_DIR / f"mock-{i:02d}.json"
        px = MOCK_XA_DIR / f"mock-{i:02d}.json"
        assert p.is_file(), f"Missing {p}"
        assert px.is_file(), f"Missing {px}"
        doc = json.loads(p.read_text(encoding="utf-8"))
        doc_xa = json.loads(px.read_text(encoding="utf-8"))
        assert doc["passMark"] == 43
        assert doc["timeLimitMinutes"] == 57
        qs = doc["questions"]
        assert len(qs) == 50
        assert len(doc_xa["questions"]) == 50

        ids = [q["id"] for q in qs]
        assert len(set(ids)) == 50, f"{p.name}: duplicate question"
        assert set(ids) <= pool_ids, f"{p.name}: question missing from pool.json"
        assert Counter(q["category"] for q in qs) == counts, f"{p.name}: category mismatch"

        pics = sum(1 for q in qs if q.get("image") or q.get("signId"))
        assert 12 <= pics <= 18, f"{p.name}: picture count {pics} not ~30%"

        ans_counts = Counter(q["answer"] for q in qs)
        assert set(ans_counts.keys()) == {0, 1, 2, 3}
        assert all(
            v >= 10 for v in ans_counts.values()
        ), f"{p.name}: unbalanced answers {ans_counts}"

        diffs = {q["difficulty"] for q in qs}
        assert diffs == {1, 2, 3}, f"{p.name}: missing difficulty levels {diffs}"
        mock_id_sets.append(set(ids))

    for i in range(len(mock_id_sets)):
        for j in range(i + 1, len(mock_id_sets)):
            overlap = len(mock_id_sets[i] & mock_id_sets[j])
            assert overlap <= 10, f"mock-{i+1:02d} & mock-{j+1:02d} overlap {overlap} > 10 (20%)"


def test_r110_ui_keys_present_in_en_and_xa() -> None:
    ui_en = json.loads(UI_EN_PATH.read_text(encoding="utf-8"))["entries"]
    ui_xa = json.loads(UI_XA_PATH.read_text(encoding="utf-8"))["entries"]
    required = [f"theory.category.{c}" for c in CATEGORIES] + [
        "theory.practice.title",
        "theory.practice.subtitle",
        "theory.practice.all_categories",
        "theory.practice.category_progress",
        "theory.practice.continue",
        "theory.practice.question_counter",
        "theory.practice.select_one",
        "theory.practice.hint",
        "theory.practice.flag",
        "theory.practice.flagged",
        "theory.practice.previous",
        "theory.practice.next",
        "theory.filter.all",
        "theory.filter.smart",
        "theory.filter.wrong",
        "theory.filter.unseen",
        "theory.filter.flagged",
        "theory.popup.categories.title",
        "theory.popup.categories.body",
        "theory.popup.dont_show_again",
        "theory.popup.revision.title",
        "theory.popup.revision.body",
        "theory.popup.i_understand",
        "theory.practice.summary.title",
        "theory.practice.summary.score",
        "theory.practice.summary.continue",
        "theory.mock.title",
        "theory.mock.subtitle",
        "theory.mock.item_title",
        "theory.mock.pass.title",
        "theory.mock.pass.body",
        "theory.mock.fail.title",
        "theory.mock.fail.body",
    ]
    for key in required:
        assert key in ui_en, f"Missing {key} in en/ui.json"
        assert key in ui_xa, f"Missing {key} in en-XA/ui.json"
