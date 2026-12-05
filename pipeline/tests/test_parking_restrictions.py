"""Tests for Round 64 parking_restrictions.json across every city pack."""

from __future__ import annotations

import json

import pytest

from ltl_pipeline.schema import REPO_ROOT, validate_parkingrestrictions_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
PACK_NAMES = sorted(p.name for p in CITIES_DIR.iterdir() if p.is_dir())


@pytest.mark.parametrize("pack_name", PACK_NAMES)
def test_city_pack_parking_restrictions(pack_name: str) -> None:
    cdir = CITIES_DIR / pack_name
    pr_path = cdir / "parking_restrictions.json"
    assert pr_path.is_file(), f"Missing {pr_path}"
    doc = validate_parkingrestrictions_file(pr_path)
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
    assert doc["packId"] == rp["packId"]
    assert doc["coverage"]["totalLinks"] == len(rp["links"])
    link_ids = {lk["id"] for lk in rp["links"]}
    for item in doc["restrictions"]:
        assert item["linkId"] in link_ids

    qa_path = cdir / "QA.md"
    if qa_path.is_file():
        qa_text = qa_path.read_text(encoding="utf-8")
        assert "## Parking Restrictions (R64.4)" in qa_text
