"""Tests for Round 51 sign audit across all city packs."""

from __future__ import annotations

import json
import math

import pytest
from shapely.geometry import Point

from ltl_pipeline.schema import REPO_ROOT
from ltl_pipeline.sign_audit import (
    SIGN_FILES,
    _load_building_tree,
    angle_diff_deg,
    local_link_heading_deg,
)

CITIES_DIR = REPO_ROOT / "content" / "cities"
PACK_NAMES = sorted(p.name for p in CITIES_DIR.iterdir() if p.is_dir())


@pytest.mark.parametrize("pack_name", PACK_NAMES)
def test_city_pack_signs_pass_audit(pack_name: str) -> None:
    cdir = CITIES_DIR / pack_name
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
    links = {lk["id"]: lk for lk in rp["links"]}
    b_polys, b_tree = _load_building_tree(cdir)

    def _check_rows(rows: list[dict], fname: str) -> None:
        for i, r in enumerate(rows):
            if b_tree is not None:
                pt = Point(r["x"], r["z"])
                for bi in b_tree.query(pt):
                    assert not b_polys[int(bi)].covers(pt), (
                        f"{pack_name}/{fname}: sign {r['id']} inside building"
                    )
            for j in range(i + 1, len(rows)):
                o = rows[j]
                assert math.hypot(r["x"] - o["x"], r["z"] - o["z"]) >= 3.0, (
                    f"{pack_name}/{fname}: duplicate signs {r['id']} & {o['id']} < 3 m"
                )
            lid = r.get("linkId") or r.get("approachLinkId")
            if lid and lid in links:
                l_hdg = local_link_heading_deg(links[lid]["geometry"], r["x"], r["z"])
                d = min(
                    angle_diff_deg(r["heading"], l_hdg),
                    angle_diff_deg(r["heading"], (l_hdg + 180.0) % 360.0),
                )
                assert d <= 30.1, f"{pack_name}/{fname}: sign {r['id']} heading off by {d:.1f} deg"

    for fname, list_key in SIGN_FILES:
        fpath = cdir / fname
        if fpath.is_file():
            _check_rows(json.loads(fpath.read_text(encoding="utf-8")).get(list_key, []), fname)

    rf_path = cdir / "roundabout_furniture.json"
    if rf_path.is_file():
        for rbt in json.loads(rf_path.read_text(encoding="utf-8")).get("roundabouts", []):
            _check_rows(rbt.get("roundaboutSigns", []), "roundabout_furniture.json")
            _check_rows(rbt.get("chevronBoards", []), "roundabout_furniture.json")
