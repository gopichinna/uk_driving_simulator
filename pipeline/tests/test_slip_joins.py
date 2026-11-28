"""Tests for Round 48 slip_joins.json across every city pack."""

from __future__ import annotations

import json

import pytest

from ltl_pipeline.schema import REPO_ROOT, validate_slipjoins_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
PACK_NAMES = sorted(p.name for p in CITIES_DIR.iterdir() if p.is_dir())


@pytest.mark.parametrize("pack_name", PACK_NAMES)
def test_city_pack_slip_joins(pack_name: str) -> None:
    cdir = CITIES_DIR / pack_name
    sj_path = cdir / "slip_joins.json"
    assert sj_path.is_file(), f"Missing {sj_path}"
    doc = validate_slipjoins_file(sj_path)

    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
    lc = json.loads((cdir / "lane_changes.json").read_text(encoding="utf-8"))
    assert doc["packId"] == rp["packId"]

    link_ids = {lk["id"] for lk in rp["links"]}
    expected_lc_ids = {
        ch["id"]
        for ch in lc["changes"]
        if ch.get("taper") and ch["kind"] in ("merge", "diverge")
    }
    actual_lc_ids = {j["laneChangeId"] for j in doc["joins"]}
    assert actual_lc_ids == expected_lc_ids

    for j in doc["joins"]:
        assert j["mainLinkId"] in link_ids
        assert j["slipLinkId"] in link_ids
        assert j["parallelLengthM"] >= 40.0
        assert j["slipLanes"] >= 1
