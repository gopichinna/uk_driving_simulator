"""Tests for R85.1-R85.4: achievements, daily plan, sign order, and progress summary."""

from __future__ import annotations

import json

from ltl_pipeline.achievements_gen import OUT_JSON as ACH_JSON
from ltl_pipeline.achievements_gen import OUT_XA_JSON as ACH_XA_JSON
from ltl_pipeline.schema import REPO_ROOT
from ltl_pipeline.sign_order_gen import OUT_PATH as SIGN_ORDER_PATH
from ltl_pipeline.sign_order_gen import SIGNS_PATH


def test_thirty_achievements_and_icons() -> None:
    doc = json.loads(ACH_JSON.read_text(encoding="utf-8"))
    xa_doc = json.loads(ACH_XA_JSON.read_text(encoding="utf-8"))
    items = doc["achievements"]
    assert len(items) == 30
    assert len(xa_doc["achievements"]) == 30

    jobs = {it["job"] for it in items}
    assert jobs == {"signs_and_markings", "theory_and_hazards", "virtual_driving_test"}
    for it in items:
        assert len(it["description"].split()) <= 15
        png = REPO_ROOT / it["icon"]
        svg = png.with_suffix(".svg")
        assert png.is_file(), f"Missing icon {png}"
        assert svg.is_file(), f"Missing svg {svg}"


def test_sign_order_covers_all_307_signs_and_30_groups() -> None:
    doc = json.loads(SIGN_ORDER_PATH.read_text(encoding="utf-8"))
    signs = json.loads(SIGNS_PATH.read_text(encoding="utf-8"))["signs"]
    assert doc["totalSigns"] == 307
    assert len(doc["groups"]) == 30
    ordered_ids = [o["signId"] for o in doc["order"]]
    assert len(ordered_ids) == 307
    assert set(ordered_ids) == {s["id"] for s in signs}


def test_r85_specs_exist() -> None:
    for rel in (
        "docs/specs/daily-plan.md",
        "docs/specs/sign-mastery.md",
        "docs/specs/progress-summary.md",
    ):
        assert (REPO_ROOT / rel).is_file(), f"Missing {rel}"
