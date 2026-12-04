"""Tests for Round 52 pedestrian_routes.json audit and pavement clearance."""

from __future__ import annotations

import json

import pytest
from shapely.geometry import LineString
from shapely.strtree import STRtree

from ltl_pipeline.pedestrian_audit import _ped_file_for_pack, _point_clearance
from ltl_pipeline.roundabout_furniture import _game_lane_half_width
from ltl_pipeline.schema import REPO_ROOT, validate_pedroutes_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
PED_PACKS = sorted(
    p.name for p in CITIES_DIR.iterdir() if p.is_dir() and _ped_file_for_pack(p) is not None
)


@pytest.mark.parametrize("pack_name", PED_PACKS)
def test_pedestrian_routes_classified_and_pavement_clear(pack_name: str) -> None:
    cdir = CITIES_DIR / pack_name
    pr_path = _ped_file_for_pack(cdir)
    assert pr_path is not None
    doc = validate_pedroutes_file(pr_path)
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))

    link_lines = [LineString(lk["geometry"]) for lk in rp["links"]]
    link_half_w = [_game_lane_half_width(lk) for lk in rp["links"]]
    link_tree = STRtree(link_lines)

    for r in doc["routes"]:
        assert r.get("kind") in ("crossing", "along_pavement", "along_road")
        if r["kind"] == "along_pavement":
            for x, z in r["points"]:
                clr, _ = _point_clearance(x, z, link_lines, link_half_w, link_tree)
                assert clr >= 0.0, f"{pack_name}/{r['id']}: along_pavement point inside carriageway"
