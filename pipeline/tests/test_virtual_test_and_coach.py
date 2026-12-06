"""Tests for R79.3-R79.5 & R79.7 virtual test, examiner, guided coach, and emergency stop."""

from __future__ import annotations

import json

import yaml

from ltl_pipeline.schema import REPO_ROOT, validate_rulefixture_file, validate_scenario_file

VIRTUAL_DIR = REPO_ROOT / "content" / "virtual_test"
COACH_JSON = REPO_ROOT / "content" / "coach" / "prompts.json"
RULES_YAML = REPO_ROOT / "content" / "countries" / "gb" / "rules.yaml"


def test_show_me_tell_me_fifteen_questions() -> None:
    doc = json.loads((VIRTUAL_DIR / "show_me_tell_me.json").read_text(encoding="utf-8"))
    qs = doc["questions"]
    assert len(qs) == 15
    for q in qs:
        assert q["kind"] in ("tell_me", "show_me")
        assert q["question"] and q["explanation"] and q["howToShow"] and q["commonMistake"]
        assert q["source"]


def test_examiner_script_word_limit_and_xa() -> None:
    en_doc = json.loads((VIRTUAL_DIR / "examiner.json").read_text(encoding="utf-8"))
    xa_doc = json.loads((VIRTUAL_DIR / "en-XA" / "examiner.json").read_text(encoding="utf-8"))
    assert set(en_doc["entries"].keys()) == set(xa_doc["entries"].keys())
    for key, line in en_doc["entries"].items():
        assert len(line.split()) <= 14, f"{key} exceeds 14 words: {line}"


def test_guided_coach_prompts_and_rules() -> None:
    rules_data = yaml.safe_load(RULES_YAML.read_text(encoding="utf-8"))
    valid_rules = {r["id"] for r in rules_data["rules"]}
    doc = json.loads(COACH_JSON.read_text(encoding="utf-8"))
    assert len(doc["prompts"]) == 10
    for p in doc["prompts"]:
        assert len(p["text"].split()) <= 12, f"{p['id']} exceeds 12 words: {p['text']}"
        assert p["distanceM"] > 0 and p["timeS"] > 0
        for rid in p["ruleIds"]:
            assert rid in valid_rules, f"{p['id']} unknown rule {rid}"


def test_emergency_stop_fixture_and_scenarios() -> None:
    fix = validate_rulefixture_file(
        REPO_ROOT / "content" / "fixtures" / "rules" / "GB.TEST.EMERGENCY_STOP.json"
    )
    assert len(fix["drives"]) == 4
    for sc_name in ("s5_est_suburb_20.json", "s5_est_suburb_30.json", "s5_est_rural_30.json"):
        validate_scenario_file(REPO_ROOT / "content" / "scenarios" / "gb" / sc_name)
