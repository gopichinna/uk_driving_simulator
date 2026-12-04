"""Tests for Round 52 zero-fault lap.json routes across scenario city packs."""

from __future__ import annotations

import json

import pytest

from ltl_pipeline.lap_routes import _scenario_city_courses, verify_lap_connectivity
from ltl_pipeline.schema import REPO_ROOT, validate_routes_file

CITIES_DIR = REPO_ROOT / "content" / "cities"


@pytest.mark.parametrize("course", _scenario_city_courses())
def test_city_pack_zero_fault_lap(course: str) -> None:
    cdir = CITIES_DIR / course
    lap_path = cdir / "lap.json"
    assert lap_path.is_file(), f"Missing {lap_path}"
    doc = validate_routes_file(lap_path)
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))

    assert len(doc["routes"]) == 3
    for route in doc["routes"]:
        assert 2.0 <= route["estimatedMinutes"] <= 4.0
        assert route.get("expectedResult") == {"faults": 0}
        assert verify_lap_connectivity(rp, route) == []
