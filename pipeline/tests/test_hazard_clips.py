"""Tests for R79.1 / R79.1b hazard awareness clips."""

from __future__ import annotations

from ltl_pipeline.hazard_clips import HAZARD_DIR, lint_hazard_clips


def test_fourteen_hazard_clips_exist_and_lint_cleanly() -> None:
    clips = sorted(HAZARD_DIR.glob("*.json"))
    assert len(clips) == 14
    assert not (HAZARD_DIR / "hz_sample_suburb.json").exists()
    assert lint_hazard_clips() == []
