"""Tests for Round 59 docs/CHANGELOG.md and ltl_pipeline.changelog."""

from __future__ import annotations

import re

from ltl_pipeline.changelog import CHANGELOG_MD, draft_changelog_since, latest_changelog_date


def test_changelog_exists_and_follows_format() -> None:
    assert CHANGELOG_MD.is_file(), f"Missing {CHANGELOG_MD}"
    text = CHANGELOG_MD.read_text(encoding="utf-8")
    assert latest_changelog_date() is not None
    sections = re.split(r"^##\s+\d{4}-\d{2}-\d{2}\b", text, flags=re.M)[1:]
    assert len(sections) >= 1
    for sec in sections:
        bullets = [ln for ln in sec.strip().splitlines() if ln.strip().startswith("- ")]
        assert 1 <= len(bullets) <= 12
        assert any("What to try:" in ln for ln in bullets)


def test_draft_changelog_runs() -> None:
    draft = draft_changelog_since("2026-12-04")
    assert "## Draft Changes" in draft
    assert "What to try:" in draft
