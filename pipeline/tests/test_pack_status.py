"""Tests for Round 57 docs/PACK_STATUS.md dashboard."""

from __future__ import annotations

from ltl_pipeline.pack_status import PACK_STATUS_MD, build_pack_status_report


def test_pack_status_matches_disk() -> None:
    expected = build_pack_status_report()
    assert PACK_STATUS_MD.is_file(), f"Missing {PACK_STATUS_MD}"
    assert PACK_STATUS_MD.read_text(encoding="utf-8") == expected
    assert "`coventry`" in expected
    assert "`wolverhampton`" in expected
