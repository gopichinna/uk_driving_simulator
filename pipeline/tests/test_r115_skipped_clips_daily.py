"""Tests for R115: skipped-fixtures doc, 60 hazard clips, and 30 daily plan cards."""

from __future__ import annotations

import json

from ltl_pipeline.schema import REPO_ROOT

SKIPPED_DOC = REPO_ROOT / "docs" / "specs" / "skipped-fixtures.md"
HAZARD_DIR = REPO_ROOT / "content" / "hazard"
DAILY_CARDS = REPO_ROOT / "content" / "progress" / "daily_plan_cards.json"
DAILY_CARDS_XA = REPO_ROOT / "content" / "progress" / "daily_plan_cards.en-XA.json"


def test_r115_1_skipped_fixtures_doc_lists_145_cases() -> None:
    text = SKIPPED_DOC.read_text(encoding="utf-8")
    assert "Total skipped in `Rules.Core.Tests`: **145**" in text
    rows = [
        ln
        for ln in text.splitlines()
        if ln.startswith("| ") and ln.split("|")[1].strip().isdigit()
    ]
    assert len(rows) == 145


def test_r115_2_sixty_playable_hazard_clips() -> None:
    clips = sorted(HAZARD_DIR.glob("hz_*.json"))
    assert len(clips) == 60
    for p in clips:
        d = json.loads(p.read_text(encoding="utf-8"))
        assert 30 <= d["durationS"] <= 60


def test_r115_3_thirty_daily_plan_cards_with_en_xa() -> None:
    doc = json.loads(DAILY_CARDS.read_text(encoding="utf-8"))
    doc_xa = json.loads(DAILY_CARDS_XA.read_text(encoding="utf-8"))
    cards = doc["cards"]
    assert len(cards) == 30
    assert len(doc_xa["cards"]) == 30
    valid_sections = {"lesson", "theory", "hazard", "signs", "highway_code"}
    for c in cards:
        assert c["title"] and c["description"]
        assert c["targetSection"] in valid_sections
        assert c.get("category") or c.get("ruleId")
