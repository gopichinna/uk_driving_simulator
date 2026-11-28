"""Tests for Round 48 mini_roundabouts.json across every city pack."""

from __future__ import annotations

import json

import pytest

from ltl_pipeline.schema import REPO_ROOT

CITIES_DIR = REPO_ROOT / "content" / "cities"
PACK_NAMES = sorted(p.name for p in CITIES_DIR.iterdir() if p.is_dir())


@pytest.mark.parametrize("pack_name", PACK_NAMES)
def test_city_pack_mini_roundabouts(pack_name: str) -> None:
    cdir = CITIES_DIR / pack_name
    mr_path = cdir / "mini_roundabouts.json"
    assert mr_path.is_file(), f"Missing {mr_path}"
    doc = json.loads(mr_path.read_text(encoding="utf-8"))
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
    assert doc["packId"] == rp["packId"]

    expected_ids = {n["id"] for n in rp["nodes"] if n.get("kind") == "mini_roundabout"}
    actual_ids = {m["nodeId"] for m in doc["miniRoundabouts"]}
    assert actual_ids == expected_ids

    link_ids = {lk["id"] for lk in rp["links"]}
    for m in doc["miniRoundabouts"]:
        assert isinstance(m["x"], (int, float))
        assert isinstance(m["z"], (int, float))
        assert m["diameterM"] > 0
        assert len(m["armLinkIds"]) >= 1
        for lid in m["armLinkIds"]:
            assert lid in link_ids


def test_mini_roundabout_scenarios_validate() -> None:
    from ltl_pipeline.schema import validate_scenario_file

    for name in ("mini_rbt_approach.json", "mini_rbt_give_way.json"):
        p = REPO_ROOT / "content" / "scenarios" / "gb" / "drafts" / name
        assert p.is_file(), f"Missing {p}"
        data = validate_scenario_file(p)
        assert data["course"] == "coventry"
