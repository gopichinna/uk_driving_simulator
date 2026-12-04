"""Tests for Round 58 bus_lanes.json and cycle_lanes.json across every city pack."""

from __future__ import annotations

import json

import pytest

from ltl_pipeline.schema import REPO_ROOT, validate_buslanes_file, validate_cyclelanes_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
PACK_NAMES = sorted(p.name for p in CITIES_DIR.iterdir() if p.is_dir())


@pytest.mark.parametrize("pack_name", PACK_NAMES)
def test_city_pack_bus_and_cycle_lanes(pack_name: str) -> None:
    cdir = CITIES_DIR / pack_name
    bpath = cdir / "bus_lanes.json"
    cpath = cdir / "cycle_lanes.json"
    assert bpath.is_file() and cpath.is_file()
    bdoc = validate_buslanes_file(bpath)
    cdoc = validate_cyclelanes_file(cpath)
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
    link_ids = {lk["id"] for lk in rp["links"]}
    assert bdoc["packId"] == rp["packId"]
    assert cdoc["packId"] == rp["packId"]
    for item in bdoc["lanes"]:
        assert item["linkId"] in link_ids
    for item in cdoc["lanes"]:
        assert item["linkId"] in link_ids
