"""Tests for R78.4 world warning sign placement and spec."""

from __future__ import annotations

import yaml

from ltl_pipeline.schema import REPO_ROOT, validate_signs_placed_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
SIGNS_YAML = REPO_ROOT / "content" / "countries" / "gb" / "signs.yaml"
SPEC_MD = REPO_ROOT / "docs" / "specs" / "signs-in-world.md"


def test_world_warning_signs_have_new_kinds_and_valid_schema() -> None:
    all_kinds: set[str] = set()
    packs = ("wolverhampton", "coventry", "suburb_practice", "rural_practice", "ring_road_practice")
    for pack in packs:
        ws_path = CITIES_DIR / pack / "warning_signs.json"
        doc = validate_signs_placed_file(ws_path)
        for row in doc["warningSigns"]:
            all_kinds.add(row["kind"])
            assert "linkId" in row

    expected = {
        "school",
        "roundabout_ahead",
        "traffic_signals_ahead",
        "give_way",
        "bend_ahead",
        "one_way",
    }
    assert expected <= all_kinds


def test_signs_in_world_spec_covers_all_catalogue_signs() -> None:
    text = SPEC_MD.read_text(encoding="utf-8")
    signs = yaml.safe_load(SIGNS_YAML.read_text(encoding="utf-8"))["signs"]
    for s in signs:
        assert s["id"] in text
