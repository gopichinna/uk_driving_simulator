"""Tests for R76.2 threshold drift checker."""

from __future__ import annotations

from ltl_pipeline.thresholds_check import OUT_MD, build_drift_report


def test_thresholds_check_builds_and_matches_disk() -> None:
    expected = build_drift_report()
    assert OUT_MD.is_file(), f"Missing {OUT_MD}"
    assert OUT_MD.read_text(encoding="utf-8") == expected
    assert "GB.GAP.TWO_SECOND" in expected
