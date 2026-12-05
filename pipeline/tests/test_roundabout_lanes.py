"""Tests for Round 46 roundabout_lanes.json across every city pack."""

from __future__ import annotations

import json

import pytest

from ltl_pipeline.roundabout_lanes import _default_serves_exits
from ltl_pipeline.schema import REPO_ROOT, validate_roundaboutlanes_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
PACK_NAMES = sorted(p.name for p in CITIES_DIR.iterdir() if p.is_dir())


@pytest.mark.parametrize("pack_name", PACK_NAMES)
def test_city_pack_roundabout_lanes(pack_name: str) -> None:
    cdir = CITIES_DIR / pack_name
    rl_path = cdir / "roundabout_lanes.json"
    assert rl_path.is_file(), f"Missing {rl_path}"
    doc = validate_roundaboutlanes_file(rl_path)
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
    assert doc["packId"] == rp["packId"]
    if pack_name != "leeds-centre":
        assert len(doc["roundabouts"]) >= 1

    node_ids = {n["id"] for n in rp["nodes"]}
    link_ids = {lk["id"] for lk in rp["links"]}

    for rbt in doc["roundabouts"]:
        assert rbt["ringLanes"] >= 1
        assert rbt["exitCount"] >= 1
        assert len(rbt["entryArms"]) >= 1
        for arm in rbt["entryArms"]:
            assert arm["armLinkId"] in link_ids
            assert arm["entryNodeId"] in node_ids
            assert arm["exitCount"] == rbt["exitCount"]
            lanes = arm["entryLanes"]
            assert [ln["lane"] for ln in lanes] == list(range(len(lanes)))
            for ln in lanes:
                assert all(1 <= e <= arm["exitCount"] for e in ln["servesExits"])
                assert 0 <= ln["ringLane"] < rbt["ringLanes"]
        assert len(rbt["exitArms"]) == rbt["exitCount"]
        for earm in rbt["exitArms"]:
            assert earm["exitNodeId"] in node_ids
            ex_lanes = earm["exitLanes"]
            assert [ln["lane"] for ln in ex_lanes] == list(range(len(ex_lanes)))
            assert 0 in ex_lanes[0]["fromRingLanes"]
            for ln in ex_lanes:
                assert all(0 <= rl < rbt["ringLanes"] for rl in ln["fromRingLanes"])


def test_highway_code_rule_186_default_four_exit_two_lane() -> None:
    """Highway Code rule 186: left lane for 1st/2nd exit, right lane for 3rd/later exit."""
    # https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203 (Rule 186)
    assert _default_serves_exits(lane_idx=0, num_lanes=2, exit_count=4) == [1, 2]
    assert _default_serves_exits(lane_idx=1, num_lanes=2, exit_count=4) == [3, 4]
