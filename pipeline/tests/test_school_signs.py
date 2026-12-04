"""Tests for Round 53 school warning sign distances and zone metadata."""

from __future__ import annotations

import math

import pytest

from ltl_pipeline.schema import REPO_ROOT, validate_signs_placed_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
WARN_PACKS = sorted(
    p.name for p in CITIES_DIR.iterdir() if p.is_dir() and (p / "warning_signs.json").is_file()
)


@pytest.mark.parametrize("pack_name", WARN_PACKS)
def test_school_warning_signs_within_150m_and_have_zone_data(pack_name: str) -> None:
    ws_path = CITIES_DIR / pack_name / "warning_signs.json"
    doc = validate_signs_placed_file(ws_path)
    for w in doc.get("warningSigns", []):
        if w.get("kind") != "school":
            continue
        assert w.get("schoolId")
        assert isinstance(w.get("schoolX"), (int, float))
        assert isinstance(w.get("schoolZ"), (int, float))
        assert w.get("zoneStartM") == 90
        assert w.get("zoneEndM") == 30
        assert isinstance(w.get("schoolZone20"), bool)
        assert isinstance(w.get("advanceWarningOnly"), bool)
        dist = math.hypot(w["x"] - w["schoolX"], w["z"] - w["schoolZ"])
        assert dist <= 150.5, f"{pack_name}/{w['id']}: school sign {dist:.1f} m from school"
