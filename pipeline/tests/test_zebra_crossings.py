"""Tests for Round 61 zebra_crossings.json across every city pack."""

from __future__ import annotations

import json

import pytest

from ltl_pipeline.schema import REPO_ROOT, validate_zebracrossings_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
PACK_NAMES = sorted(p.name for p in CITIES_DIR.iterdir() if p.is_dir())


@pytest.mark.parametrize("pack_name", PACK_NAMES)
def test_city_pack_zebra_crossings(pack_name: str) -> None:
    cdir = CITIES_DIR / pack_name
    zc_path = cdir / "zebra_crossings.json"
    assert zc_path.is_file(), f"Missing {zc_path}"
    doc = validate_zebracrossings_file(zc_path)
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
    assert doc["packId"] == rp["packId"]
    link_ids = {lk["id"] for lk in rp["links"]}
    for item in doc["crossings"]:
        assert item["linkId"] in link_ids
        assert len(item["stopLine"]) >= 1
        assert len(item["beacons"]) == 2
        assert item["zigZagBeforeM"] > 0
        assert item["zigZagAfterM"] > 0

    qa_path = cdir / "QA.md"
    if qa_path.is_file():
        qa_text = qa_path.read_text(encoding="utf-8")
        assert "## Zebra Crossings (R61.2)" in qa_text
