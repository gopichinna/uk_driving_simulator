"""Tests for Round 73 leeds-centre OSM city pack."""

from __future__ import annotations

import json

from ltl_pipeline.lap_routes import verify_lap_connectivity
from ltl_pipeline.schema import REPO_ROOT, validate_roadpack_file

LEEDS_DIR = REPO_ROOT / "content" / "cities" / "leeds-centre"


def test_leeds_centre_pack_files_and_laps() -> None:
    rp_path = LEEDS_DIR / "roadpack.json"
    assert rp_path.is_file()
    assert rp_path.stat().st_size < 5 * 1024 * 1024, "leeds-centre roadpack.json >= 5 MB"
    rp = validate_roadpack_file(rp_path)
    assert len(rp["links"]) > 500

    for fname in (
        "buildings.json",
        "pois.json",
        "anchors.json",
        "direction_signs.json",
        "street_names.json",
        "speed_signs.json",
        "bus_stops.json",
        "warning_signs.json",
        "dual_carriageways.json",
        "signalled_crossings.json",
        "zebra_crossings.json",
        "speed_zones.json",
        "lap.json",
        "SOURCE.md",
        "QA.md",
    ):
        assert (LEEDS_DIR / fname).is_file(), f"Missing {fname} in leeds-centre"

    src_text = (LEEDS_DIR / "SOURCE.md").read_text(encoding="utf-8")
    assert "© OpenStreetMap contributors" in src_text

    lap_doc = json.loads((LEEDS_DIR / "lap.json").read_text(encoding="utf-8"))
    assert len(lap_doc["routes"]) == 3
    for rt in lap_doc["routes"]:
        assert verify_lap_connectivity(rp, rt) == []
