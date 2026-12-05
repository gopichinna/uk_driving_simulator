"""Tests for content/countries/gb/test_marking.yaml coverage of implemented rules."""

from __future__ import annotations

import re

import yaml

from ltl_pipeline.schema import REPO_ROOT

TEST_MARKING_YAML = REPO_ROOT / "content" / "countries" / "gb" / "test_marking.yaml"
RULES_YAML = REPO_ROOT / "content" / "countries" / "gb" / "rules.yaml"


def test_every_implemented_rule_in_test_marking_yaml() -> None:
    raw = TEST_MARKING_YAML.read_text(encoding="utf-8")
    for banned in ("dvsa", "dvla", "official"):
        assert not re.search(rf"\b{banned}\b", raw.lower()), f"Banned word: {banned}"

    marking = yaml.safe_load(raw)
    rule_map = marking.get("rules", {})
    assert isinstance(rule_map, dict)

    rules_data = yaml.safe_load(RULES_YAML.read_text(encoding="utf-8"))
    implemented = {
        r["id"]
        for r in rules_data["rules"]
        if r.get("implementation", {}).get("status") == "implemented"
    }
    missing = sorted(implemented - set(rule_map.keys()))
    assert not missing, f"Implemented rules missing from test_marking.yaml: {missing}"

    for rid, info in rule_map.items():
        assert isinstance(info.get("category"), str) and info["category"], rid
        assert isinstance(info.get("canBeSerious"), bool), rid
        assert isinstance(info.get("canBeDangerous"), bool), rid
