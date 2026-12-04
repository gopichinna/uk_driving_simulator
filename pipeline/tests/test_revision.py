"""Tests for Round 59 content/revision/<topic-id>.md sheets."""

from __future__ import annotations

import json
import re

import yaml

from ltl_pipeline.schema import REPO_ROOT

TOPICS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "rule_topics.json"
REVISION_DIR = REPO_ROOT / "content" / "revision"
RULES_YAML = REPO_ROOT / "content" / "countries" / "gb" / "rules.yaml"


def test_revision_sheets_cover_every_implemented_rule_once() -> None:
    rules_data = yaml.safe_load(RULES_YAML.read_text(encoding="utf-8"))
    implemented = {
        r["id"]
        for r in rules_data["rules"]
        if r.get("implementation", {}).get("status") == "implemented"
    }
    topics = json.loads(TOPICS_JSON.read_text(encoding="utf-8"))["topics"]

    seen: list[str] = []
    for t in topics:
        sheet = REVISION_DIR / f"{t['id']}.md"
        assert sheet.is_file(), f"Missing revision sheet: {sheet}"
        text = sheet.read_text(encoding="utf-8")
        assert len(text.split()) <= 200, f"{sheet.name}: > 200 words ({len(text.split())})"
        assert "## 3 common mistakes" in text
        assert "## One thing to remember" in text
        assert "https://www.gov.uk/" in text
        rids = re.findall(r"`(GB\.[A-Z]+\.[A-Z0-9_]+)`", text)
        assert set(rids) == set(t["ruleIds"]), f"{sheet.name}: rule IDs mismatch"
        seen.extend(rids)

    assert len(seen) == len(set(seen)), "Duplicate rule ID across revision sheets"
    assert set(seen) >= implemented
