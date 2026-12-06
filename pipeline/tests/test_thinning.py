"""Tests for Round 74 optional pack-thinning pipeline flags."""

from __future__ import annotations

import json

import jsonschema

from ltl_pipeline.schema import REPO_ROOT
from ltl_pipeline.thinning import apply_budget_options, thin_buildings

CITIES_DIR = REPO_ROOT / "content" / "cities"


def test_thinning_options_reduce_heavy_packs_and_stay_valid() -> None:
    cov = CITIES_DIR / "coventry"
    res = apply_budget_options(
        cov,
        enable_thin_trees=True,
        enable_drop_far_buildings=True,
        enable_simplify_buildings=True,
    )
    assert res["buildings_after"] <= res["buildings_before"]
    assert res["verts_after"] <= res["verts_before"]

    rp = json.loads((cov / "roadpack.json").read_text(encoding="utf-8"))
    b_doc = json.loads((cov / "buildings.json").read_text(encoding="utf-8"))
    thinned = thin_buildings(
        b_doc, rp, drop_far_buildings=True, max_distance_m=65.0, simplify_tolerance_m=1.2
    )
    schema = json.loads(
        (REPO_ROOT / "content" / "schemas" / "buildings.v0.schema.json").read_text(encoding="utf-8")
    )
    jsonschema.validate(instance=thinned, schema=schema)
