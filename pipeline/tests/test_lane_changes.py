"""Tests for Round 45/46 lane_changes.json across every city pack."""

from __future__ import annotations

import json

import pytest

from ltl_pipeline.schema import REPO_ROOT, validate_lanechanges_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
PACK_NAMES = sorted(p.name for p in CITIES_DIR.iterdir() if p.is_dir())


@pytest.mark.parametrize("pack_name", PACK_NAMES)
def test_city_pack_lane_changes_and_tapers(pack_name: str) -> None:
    cdir = CITIES_DIR / pack_name
    lc_path = cdir / "lane_changes.json"
    assert lc_path.is_file(), f"Missing {lc_path}"
    doc = validate_lanechanges_file(lc_path)
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
    assert doc["packId"] == rp["packId"]

    node_ids = {n["id"] for n in rp["nodes"]}
    links_by_id = {lk["id"]: lk for lk in rp["links"]}

    taper_count = 0
    for ch in doc["changes"]:
        assert ch["nodeId"] in node_ids, f"{pack_name}: unknown nodeId {ch['nodeId']}"
        assert ch["fromLinkId"] in links_by_id
        assert ch["toLinkId"] in links_by_id
        assert ch["lanesBefore"] == links_by_id[ch["fromLinkId"]].get("lanesForward", 1)
        assert ch["lanesAfter"] == links_by_id[ch["toLinkId"]].get("lanesForward", 1)
        assert isinstance(ch["taper"], bool)

        if ch["kind"] == "merge":
            assert ch["joiningLinkId"] in links_by_id
        if ch["kind"] == "lane_drop":
            assert ch["lanesAfter"] < ch["lanesBefore"]
            assert ch["taper"] is True
        if ch["kind"] == "lane_gain":
            assert ch["lanesAfter"] > ch["lanesBefore"]
            assert ch["taper"] is True

        if ch["taper"]:
            taper_count += 1
            assert ch.get("side") in ("nearside", "offside")
            assert isinstance(ch.get("lengthM"), (int, float))
            assert ch["lengthM"] > 0
            if ch["kind"] in ("merge", "diverge"):
                assert ch["lengthM"] >= 40.0

    # R46.1: expect tens, not hundreds, of taper-worthy lane changes per pack.
    assert taper_count < 100, f"{pack_name}: unexpected {taper_count} tapers"
