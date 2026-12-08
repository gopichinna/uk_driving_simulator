"""Tests for GB traffic-sign catalogue validation (R78.1)."""

from __future__ import annotations

import json
import struct

import yaml

from ltl_pipeline.schema import REPO_ROOT, validate_signs_file

SIGNS_YAML = REPO_ROOT / "content" / "countries" / "gb" / "signs.yaml"
SIGNS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
RULES_YAML = REPO_ROOT / "content" / "countries" / "gb" / "rules.yaml"


def test_signs_yaml_validates_against_schema() -> None:
    data = validate_signs_file(SIGNS_YAML)
    assert data["country"] == "GB"
    assert data["licence"]["status"] == "verified"
    assert len(data["signs"]) >= 300


def test_signs_related_rules_confused_with_and_512px_pngs() -> None:
    signs_data = yaml.safe_load(SIGNS_YAML.read_text(encoding="utf-8"))
    rules_data = yaml.safe_load(RULES_YAML.read_text(encoding="utf-8"))
    rule_ids = {r["id"] for r in rules_data["rules"]}
    sign_ids = {s["id"] for s in signs_data["signs"]}

    for sign in signs_data["signs"]:
        assert len(sign["meaning"].split()) <= 25
        assert len(sign["whatToDo"].split()) <= 20
        for rid in sign["relatedRules"]:
            assert rid in rule_ids, f"{sign['id']} references unknown rule {rid}"
        for cid in sign["confusedWith"]:
            assert cid in sign_ids and cid != sign["id"]
        png_path = REPO_ROOT / sign["image"]
        svg_path = REPO_ROOT / sign["svg"]
        assert png_path.is_file(), f"Missing sign PNG: {png_path}"
        if sign.get("imageSource") != "dft-crown-copyright":
            assert svg_path.is_file(), f"Missing sign SVG: {svg_path}"
        hdr = png_path.read_bytes()[:29]
        assert hdr[:8] == b"\x89PNG\r\n\x1a\n"
        w, h, _bd, color_type = struct.unpack(">IIBB", hdr[16:26])
        assert max(w, h) in (256, 512) and color_type in (2, 3, 6), f"{png_path} bad dims/type"

    json_doc = json.loads(SIGNS_JSON.read_text(encoding="utf-8"))
    assert len(json_doc["signs"]) == len(signs_data["signs"])
    for row in json_doc["signs"]:
        assert "/" not in row["image"]
    signs_dir = REPO_ROOT / "content" / "countries" / "gb" / "signs"
    total_bytes = sum(p.stat().st_size for p in signs_dir.glob("*.png"))
    assert total_bytes < 8 * 1024 * 1024, f"Sign PNGs exceed 8 MB: {total_bytes}"
