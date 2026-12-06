"""Tests for R93.1-R93.3 hazard clip checker and 30-clip coverage."""

from __future__ import annotations

import json

from ltl_pipeline.hazard_check import APP_COURSES, HAZARD_DIR, check_all_clips


def test_all_hazard_clips_pass_r93_check() -> None:
    results = check_all_clips(write_report=False)
    assert len(results) >= 20
    failed = {k: v for k, v in results.items() if v}
    assert not failed, f"Hazard clips failed R93.1 checks: {failed}"


def test_hazard_clips_cover_all_eight_app_maps() -> None:
    courses = set()
    for fp in sorted(HAZARD_DIR.glob("hz_*.json")):
        data = json.loads(fp.read_text(encoding="utf-8"))
        courses.add(data["course"])
    assert courses == APP_COURSES
