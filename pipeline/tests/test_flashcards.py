"""Tests for R76.3 flash-cards."""

from __future__ import annotations

import json

import yaml

from ltl_pipeline.schema import REPO_ROOT

RULES_YAML = REPO_ROOT / "content" / "countries" / "gb" / "rules.yaml"
EN_JSON = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "flashcards.json"
XA_JSON = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "flashcards.json"


def test_flashcards_cover_every_implemented_rule_with_three_cards() -> None:
    rules_data = yaml.safe_load(RULES_YAML.read_text(encoding="utf-8"))
    implemented = {
        r["id"]
        for r in rules_data["rules"]
        if r.get("implementation", {}).get("status") == "implemented"
    }

    en_doc = json.loads(EN_JSON.read_text(encoding="utf-8"))
    xa_doc = json.loads(XA_JSON.read_text(encoding="utf-8"))
    assert len(en_doc["cards"]) == len(xa_doc["cards"])

    counts: dict[str, int] = {}
    for card in en_doc["cards"]:
        assert len(card["front"].split()) <= 15
        assert len(card["back"].split()) <= 15
        assert card["hcRule"]
        counts[card["ruleId"]] = counts.get(card["ruleId"], 0) + 1

    assert set(counts.keys()) >= implemented
    for rid in implemented:
        assert counts[rid] == 3, f"{rid} has {counts.get(rid)} cards (expected 3)"

    assert len(en_doc["cards"]) >= 151
    fronts = [c["front"] for c in en_doc["cards"]]
    assert len(set(fronts)) == len(fronts), "Duplicate flash-card fronts"
    topic_counts: dict[str, int] = {}
    for c in en_doc["cards"]:
        if c.get("topic"):
            topic_counts[c["topic"]] = topic_counts.get(c["topic"], 0) + 1
    assert len(topic_counts) >= 5
    assert all(n >= 8 for n in topic_counts.values())
