"""Tests for Round 51 world props across every city pack."""

from __future__ import annotations

import json

import pytest
from shapely.geometry import LineString, Point, Polygon
from shapely.strtree import STRtree

from ltl_pipeline.roundabout_furniture import _game_lane_half_width
from ltl_pipeline.schema import (
    REPO_ROOT,
    validate_crossingfurniture_file,
    validate_smallfurniture_file,
    validate_streetlights_file,
    validate_trees_file,
)

CITIES_DIR = REPO_ROOT / "content" / "cities"
PACK_NAMES = sorted(p.name for p in CITIES_DIR.iterdir() if p.is_dir())


@pytest.mark.parametrize("pack_name", PACK_NAMES)
def test_city_pack_world_props(pack_name: str) -> None:
    cdir = CITIES_DIR / pack_name
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))

    sl = validate_streetlights_file(cdir / "street_lights.json")
    tr = validate_trees_file(cdir / "trees.json")
    cf = validate_crossingfurniture_file(cdir / "crossing_furniture.json")
    sf = validate_smallfurniture_file(cdir / "small_furniture.json")

    for doc in (sl, tr, cf, sf):
        assert doc["packId"] == rp["packId"]

    for fname in (
        "street_lights.json",
        "trees.json",
        "crossing_furniture.json",
        "small_furniture.json",
    ):
        assert (cdir / fname).stat().st_size < 5 * 1024 * 1024

    link_lines = [LineString(lk["geometry"]) for lk in rp["links"]]
    link_half_w = [_game_lane_half_width(lk) for lk in rp["links"]]
    link_tree = STRtree(link_lines)

    b_polys: list[Polygon] = []
    b_path = cdir / "buildings.json"
    if b_path.is_file():
        for b in json.loads(b_path.read_text(encoding="utf-8")).get("buildings", []):
            fp = b.get("footprint") or b.get("polygon") or []
            if len(fp) >= 3:
                poly = Polygon(fp)
                if poly.is_valid and not poly.is_empty:
                    b_polys.append(poly)
    b_tree = STRtree(b_polys) if b_polys else None

    pts = [(it["x"], it["z"]) for it in sl["lamps"]]
    pts += [(it["x"], it["z"]) for it in tr["trees"]]
    pts += [(it["x"], it["z"]) for cr in cf["crossings"] for it in cr["items"]]
    pts += [(it["x"], it["z"]) for it in sf["items"]]

    for x, z in pts:
        pt = Point(x, z)
        if b_tree is not None:
            for idx in b_tree.query(pt):
                assert not b_polys[int(idx)].covers(pt), (
                    f"{pack_name}: prop inside building at {x},{z}"
                )
        for idx in link_tree.query(pt.buffer(16.0)):
            i = int(idx)
            assert link_lines[i].distance(pt) >= link_half_w[i] + 0.99, (
                f"{pack_name}: prop too close to carriageway at {x},{z}"
            )
