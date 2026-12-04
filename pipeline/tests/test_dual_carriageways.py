"""Tests for Round 54 dual_carriageways.json across every city pack."""

from __future__ import annotations

import json

import pytest

from ltl_pipeline.schema import REPO_ROOT, validate_dualcarriageways_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
PACK_NAMES = sorted(p.name for p in CITIES_DIR.iterdir() if p.is_dir())


@pytest.mark.parametrize("pack_name", PACK_NAMES)
def test_city_pack_dual_carriageways(pack_name: str) -> None:
    cdir = CITIES_DIR / pack_name
    dc_path = cdir / "dual_carriageways.json"
    assert dc_path.is_file(), f"Missing {dc_path}"
    doc = validate_dualcarriageways_file(dc_path)
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
    assert doc["packId"] == rp["packId"]
    link_ids = {lk["id"] for lk in rp["links"]}
    for item in doc["links"]:
        assert item["linkId"] in link_ids
        assert item["lanes"] >= 2
        assert item["speedLimitMph"] >= 5
        assert item["lengthM"] > 0
