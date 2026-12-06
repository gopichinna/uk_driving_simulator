"""Tests for Round 90 deliverables (R90.1-R90.5)."""

from __future__ import annotations

import json
from pathlib import Path

from ltl_pipeline.schema import REPO_ROOT
from ltl_pipeline.who_goes_first import PUZZLES, _with_diagram_notes, lint_puzzles


def _load(rel: str) -> dict:
    return json.loads((REPO_ROOT / rel).read_text(encoding="utf-8"))


def test_rule_diagrams_and_manifest_r90_1() -> None:
    manifest = _load("content/diagrams/rules/manifest.json")
    diags = manifest["diagrams"]
    assert len(diags) == 40
    for d in diags:
        assert (REPO_ROOT / d["svg"]).is_file()
        assert (REPO_ROOT / d["png"]).is_file()
        assert len(d["caption"].split()) <= 20
        assert len(d["altText"].split()) <= 20

    hc = _load("content/countries/gb/hc_rules.json")
    linked = [r for r in hc["rules"] if r.get("diagram")]
    assert len(linked) >= 35
    for r in linked:
        assert (REPO_ROOT / r["diagram"]).is_file()


def test_stopping_distances_match_hc_rule_126_r90_2() -> None:
    doc = _load("content/countries/gb/stopping_distances.json")
    expected = {
        20: (6, 6, 12, 3),
        30: (9, 14, 23, 6),
        40: (12, 24, 36, 9),
        50: (15, 38, 53, 13),
        60: (18, 55, 73, 18),
        70: (21, 75, 96, 24),
    }
    for row in doc["speeds"]:
        got = (row["thinkingM"], row["brakingM"], row["totalM"], row["carLengths"])
        assert got == expected[row["mph"]]
    assert doc["weatherMultipliers"]["wet"] == 2
    assert doc["weatherMultipliers"]["iceAndSnowMax"] == 10
    assert len(doc["sliderFacts"]) == 8

    qdoc = _load("content/theory/stopping_distances_slider.json")
    assert len(qdoc["questions"]) == 10


def test_who_goes_first_puzzles_r90_3() -> None:
    assert len(PUZZLES) >= 40
    assert lint_puzzles(_with_diagram_notes(PUZZLES)) == []
    en = _load("content/puzzles/who_goes_first.json")
    xa = _load("content/puzzles/en-XA/who_goes_first.json")
    assert len(en["puzzles"]) >= 40
    assert len(xa["puzzles"]) >= 40


def test_sign_groups_captions_r90_4() -> None:
    sg = _load("content/countries/gb/sign_groups.json")
    assert len(sg["groups"]) == 30
    for g in sg["groups"]:
        assert g.get("memoryTip") and len(g["memoryTip"].split()) <= 20
        assert g.get("mixUp") and len(g["mixUp"].split()) <= 20


def test_knowledge_card_diagrams_r90_5() -> None:
    kc = _load("content/countries/gb/strings/en/knowledge_cards.json")
    assert len(kc["cards"]) == 32
    for c in kc["cards"]:
        diag = c.get("diagram")
        assert diag and Path(REPO_ROOT / diag).is_file()
        assert Path(REPO_ROOT / diag).with_suffix(".svg").is_file()
