"""Tests for Round 58 speed_zones.json and lap speed-limit transition signs."""

from __future__ import annotations

import json
import math

import pytest

from ltl_pipeline.schema import REPO_ROOT, validate_speedzones_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
PACK_NAMES = sorted(p.name for p in CITIES_DIR.iterdir() if p.is_dir())


@pytest.mark.parametrize("pack_name", PACK_NAMES)
def test_city_pack_speed_zones_and_lap_signs(pack_name: str) -> None:
    cdir = CITIES_DIR / pack_name
    sz_path = cdir / "speed_zones.json"
    assert sz_path.is_file()
    doc = validate_speedzones_file(sz_path)
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
    links = {lk["id"]: lk for lk in rp["links"]}
    nodes = {n["id"]: n for n in rp["nodes"]}
    assert doc["packId"] == rp["packId"]
    assert len(doc["zones"]) >= 1

    lap_path = cdir / "lap.json"
    if lap_path.is_file():
        signs = json.loads((cdir / "speed_signs.json").read_text(encoding="utf-8"))["speedSigns"]
        lap_doc = json.loads(lap_path.read_text(encoding="utf-8"))
        for rt in lap_doc.get("routes", []):
            steps = rt.get("links", [])
            for prev_s, cur_s in zip(steps, steps[1:]):
                prev_lk = links[prev_s["linkId"]]
                cur_lk = links[cur_s["linkId"]]
                new_mph = int(cur_lk.get("speedLimitMph", 30))
                if int(prev_lk.get("speedLimitMph", 30)) == new_mph:
                    continue
                tx_nid = (
                    prev_lk["from"]
                    if prev_s.get("direction", "forward") == "backward"
                    else prev_lk["to"]
                )
                nx, nz = nodes[tx_nid]["x"], nodes[tx_nid]["z"]
                assert any(
                    int(sg.get("mph", 0)) == new_mph
                    and math.hypot(sg["x"] - nx, sg["z"] - nz) <= 30.0
                    for sg in signs
                ), f"{pack_name}/{rt['id']}: missing {new_mph} mph sign within 30 m of {tx_nid}"
