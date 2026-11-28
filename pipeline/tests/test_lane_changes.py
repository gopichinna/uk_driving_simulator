"""Tests for Round 45 lane_changes.json across every city pack."""

from __future__ import annotations

import json

from ltl_pipeline.schema import REPO_ROOT, validate_lanechanges_file

CITIES_DIR = REPO_ROOT / "content" / "cities"


def test_every_city_pack_has_valid_lane_changes() -> None:
    city_dirs = sorted(p for p in CITIES_DIR.iterdir() if p.is_dir())
    assert len(city_dirs) >= 8

    for cdir in city_dirs:
        lc_path = cdir / "lane_changes.json"
        assert lc_path.is_file(), f"Missing {lc_path}"
        doc = validate_lanechanges_file(lc_path)
        rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
        assert doc["packId"] == rp["packId"]

        node_ids = {n["id"] for n in rp["nodes"]}
        links_by_id = {lk["id"]: lk for lk in rp["links"]}

        for ch in doc["changes"]:
            assert ch["nodeId"] in node_ids, f"{cdir.name}: unknown nodeId {ch['nodeId']}"
            assert ch["fromLinkId"] in links_by_id
            assert ch["toLinkId"] in links_by_id
            assert ch["lanesBefore"] == links_by_id[ch["fromLinkId"]].get("lanesForward", 1)
            assert ch["lanesAfter"] == links_by_id[ch["toLinkId"]].get("lanesForward", 1)
            if ch["kind"] == "merge":
                assert ch["joiningLinkId"] in links_by_id
            if ch["kind"] == "lane_drop":
                assert ch["lanesAfter"] < ch["lanesBefore"]
            if ch["kind"] == "lane_gain":
                assert ch["lanesAfter"] > ch["lanesBefore"]
