"""Tests for Round 74 parked_vehicles.json across all city packs."""

from __future__ import annotations

import json
import math

import jsonschema
import pytest

from ltl_pipeline.schema import REPO_ROOT

CITIES_DIR = REPO_ROOT / "content" / "cities"
SCHEMA = json.loads(
    (REPO_ROOT / "content" / "schemas" / "parkedvehicles.v0.schema.json").read_text(
        encoding="utf-8"
    )
)
PACK_NAMES = sorted(p.name for p in CITIES_DIR.iterdir() if p.is_dir())


@pytest.mark.parametrize("pack_name", PACK_NAMES)
def test_parked_vehicles_valid_and_clear_of_junctions(pack_name: str) -> None:
    cdir = CITIES_DIR / pack_name
    pv_path = cdir / "parked_vehicles.json"
    assert pv_path.is_file(), f"Missing {pv_path}"
    doc = json.loads(pv_path.read_text(encoding="utf-8"))
    jsonschema.validate(instance=doc, schema=SCHEMA)

    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
    nodes = {n["id"]: (float(n["x"]), float(n["z"])) for n in rp.get("nodes", [])}
    deg: dict[str, int] = {}
    for lk in rp.get("links", []):
        deg[lk["from"]] = deg.get(lk["from"], 0) + 1
        deg[lk["to"]] = deg.get(lk["to"], 0) + 1
    jcts = [nodes[nid] for nid, c in deg.items() if c >= 3 and nid in nodes]

    for v in doc["vehicles"][:200]:
        for jx, jz in jcts:
            assert math.hypot(v["x"] - jx, v["z"] - jz) >= 10.0

    qa_path = cdir / "QA.md"
    if qa_path.is_file():
        assert "## Parked Vehicles (R74.5)" in qa_path.read_text(encoding="utf-8")
