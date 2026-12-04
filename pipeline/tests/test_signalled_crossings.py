"""Tests for Round 58 signalled_crossings.json across every city pack."""

from __future__ import annotations

import json

import pytest

from ltl_pipeline.schema import REPO_ROOT, validate_signalledcrossings_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
PACK_NAMES = sorted(p.name for p in CITIES_DIR.iterdir() if p.is_dir())


@pytest.mark.parametrize("pack_name", PACK_NAMES)
def test_city_pack_signalled_crossings(pack_name: str) -> None:
    cdir = CITIES_DIR / pack_name
    sc_path = cdir / "signalled_crossings.json"
    assert sc_path.is_file(), f"Missing {sc_path}"
    doc = validate_signalledcrossings_file(sc_path)
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
    assert doc["packId"] == rp["packId"]
    link_ids = {lk["id"] for lk in rp["links"]}
    for item in doc["crossings"]:
        assert item["linkId"] in link_ids
        assert len(item["stopLine"]) >= 1
        assert len(item["pedestrianSignals"]) == 2
        if item["kind"] == "pelican":
            assert item["cycle"]["flashingAmberS"] > 0
        else:
            assert item["cycle"]["flashingAmberS"] == 0
