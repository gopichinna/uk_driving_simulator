"""Tests for Round 49 rule-status generator and docs/specs/rule-status.md."""

from __future__ import annotations

import yaml

from ltl_pipeline.rule_status import OUT_PATH, RULES_YAML, generate_rule_status_markdown


def test_rule_status_markdown_matches_disk_and_covers_all_rules() -> None:
    rules = yaml.safe_load(RULES_YAML.read_text(encoding="utf-8"))["rules"]
    expected = generate_rule_status_markdown()
    assert OUT_PATH.is_file(), f"Missing {OUT_PATH}"
    actual = OUT_PATH.read_text(encoding="utf-8")
    assert actual == expected
    for r in rules:
        assert f"`{r['id']}`" in actual
