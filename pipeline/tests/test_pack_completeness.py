"""Tests for Round 50 pack completeness across every city pack used as a scenario course."""

from __future__ import annotations

import json

import pytest
import yaml

from ltl_pipeline.schema import REPO_ROOT

SCENARIOS_DIR = REPO_ROOT / "content" / "scenarios"
CITIES_DIR = REPO_ROOT / "content" / "cities"

STANDARD_FURNITURE_FILES = (
    "direction_signs.json",
    "speed_signs.json",
    "street_names.json",
    "bus_stops.json",
    "warning_signs.json",
    "pois.json",
    "anchors.json",
)


def _scenario_city_courses() -> list[str]:
    courses = {
        json.loads(p.read_text(encoding="utf-8"))["course"]
        for p in SCENARIOS_DIR.rglob("*.json")
    }
    return sorted(c for c in courses if (CITIES_DIR / c).is_dir())


@pytest.mark.parametrize("course", _scenario_city_courses())
def test_scenario_city_pack_has_standard_furniture_or_opt_out(course: str) -> None:
    cdir = CITIES_DIR / course
    cfg = yaml.safe_load((cdir / "config.yaml").read_text(encoding="utf-8"))
    opt_outs = {
        item["file"]: item.get("reason", "")
        for item in cfg.get("furnitureNotApplicable", [])
        if isinstance(item, dict) and "file" in item
    }

    for fname in STANDARD_FURNITURE_FILES:
        if (cdir / fname).is_file():
            continue
        assert fname in opt_outs and str(opt_outs[fname]).strip(), (
            f"{course}: missing {fname} without furnitureNotApplicable reason in config.yaml"
        )
