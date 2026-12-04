"""Tests for Round 52 zero-fault lap.json routes across scenario city packs."""

from __future__ import annotations

import json

import pytest

from ltl_pipeline.lap_routes import _scenario_city_courses
from ltl_pipeline.schema import REPO_ROOT, validate_routes_file

CITIES_DIR = REPO_ROOT / "content" / "cities"


@pytest.mark.parametrize("course", _scenario_city_courses())
def test_city_pack_zero_fault_lap(course: str) -> None:
    cdir = CITIES_DIR / course
    lap_path = cdir / "lap.json"
    assert lap_path.is_file(), f"Missing {lap_path}"
    doc = validate_routes_file(lap_path)
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
    links = {lk["id"]: lk for lk in rp["links"]}

    assert len(doc["routes"]) == 1
    route = doc["routes"][0]
    assert 2.0 <= route["estimatedMinutes"] <= 4.0
    assert route.get("expectedResult") == {"faults": 0}

    prev_end: str | None = None
    for step in route["links"]:
        lk = links[step["linkId"]]
        if step["direction"] == "backward":
            assert not lk.get("oneway", False), f"{course}: backward on oneway {lk['id']}"
            assert int(lk.get("lanesBackward", 0)) > 0
            start_n, end_n = lk["to"], lk["from"]
        else:
            start_n, end_n = lk["from"], lk["to"]
        if prev_end is not None:
            assert start_n == prev_end, f"{course}: disconnected lap at {lk['id']}"
        prev_end = end_n
