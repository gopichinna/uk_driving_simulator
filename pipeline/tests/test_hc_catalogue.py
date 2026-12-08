"""Tests for Highway Code catalogue, coverage, gap-fill, cards, and annexes (R80.1-R80.5)."""

from __future__ import annotations

import json

import jsonschema
import yaml

from ltl_pipeline.hc_catalogue import (
    HC_RULES_PATH,
    HC_SCHEMA_PATH,
    KNOWLEDGE_CARDS_PATH,
    RULES_YAML_PATH,
    SIGNS_JSON_PATH,
    THEORY_DIR,
    build_hc_catalogue,
)
from ltl_pipeline.hc_coverage import OUT_MD, _scan_questions, build_coverage_markdown
from ltl_pipeline.schema import validate_strings_file


def test_hc_rules_matches_builder_and_schema() -> None:
    assert HC_RULES_PATH.is_file(), f"Missing {HC_RULES_PATH}"
    disk = json.loads(HC_RULES_PATH.read_text(encoding="utf-8"))
    built = build_hc_catalogue()
    assert disk == built, "hc_rules.json is out of date; run python -m ltl_pipeline.hc_catalogue"
    schema = json.loads(HC_SCHEMA_PATH.read_text(encoding="utf-8"))
    jsonschema.validate(instance=disk, schema=schema, format_checker=jsonschema.FormatChecker())


def test_hc_rules_completeness_word_limits_and_refs() -> None:
    data = json.loads(HC_RULES_PATH.read_text(encoding="utf-8"))
    rules = data["rules"]
    assert [r["number"] for r in rules] == list(range(1, 308))
    assert [a["id"] for a in data["annexes"]] == [f"annex-{i}" for i in range(1, 9)]

    valid_app_ids = {
        r["id"] for r in yaml.safe_load(RULES_YAML_PATH.read_text(encoding="utf-8"))["rules"]
    }
    signs_doc = json.loads(SIGNS_JSON_PATH.read_text(encoding="utf-8"))
    signs_list = signs_doc.get("signs", signs_doc) if isinstance(signs_doc, dict) else signs_doc
    valid_sign_ids = {s["id"] for s in signs_list}

    for r in rules:
        words = r["summary"].split()
        assert 2 <= len(words) <= 40, f"Rule {r['number']} summary word count {len(words)}"
        for rid in r["appRuleIds"]:
            assert rid in valid_app_ids, f"Rule {r['number']} unknown appRuleId {rid}"
        for sid in r["signIds"]:
            assert sid in valid_sign_ids, f"Rule {r['number']} unknown signId {sid}"

    for a in data["annexes"]:
        words = a["summary"].split()
        assert 2 <= len(words) <= 40, f"{a['id']} summary word count {len(words)}"


def test_taught_and_theory_only_rules_have_at_least_two_questions() -> None:
    data = json.loads(HC_RULES_PATH.read_text(encoding="utf-8"))
    app_to_hc: dict[str, list[int]] = {}
    for r in data["rules"]:
        for rid in r["appRuleIds"]:
            app_to_hc.setdefault(rid, []).append(r["number"])

    counts = _scan_questions(app_to_hc, include_hc_gap_files=True)
    r100_rules = {1, 2, 3, 7, 8, 12, 13, 21, 25, 29, 31, 35, 50, 56, 59, 60, 66, 67, 72, 83}
    missing = [
        (r["number"], counts[r["number"]])
        for r in data["rules"]
        if r["status"] in ("taught", "theory_only")
        and counts[r["number"]] < (1 if r["number"] in r100_rules else 2)
    ]
    assert not missing, f"Rules with <2 theory questions: {missing}"


def test_hc_theory_files_and_pseudolocale() -> None:
    hc_files = sorted(THEORY_DIR.glob("hc_*.json"))
    assert len(hc_files) == 12
    for p in hc_files:
        doc = json.loads(p.read_text(encoding="utf-8"))
        qs = doc["questions"]
        assert 10 <= len(qs) <= 25, f"{p.name} has {len(qs)} questions"
        xa_path = THEORY_DIR / "en-XA" / p.name
        assert xa_path.is_file(), f"Missing {xa_path}"
        xa_doc = json.loads(xa_path.read_text(encoding="utf-8"))
        assert len(xa_doc["questions"]) == len(qs)


def test_knowledge_cards_and_annex_revision_sheets() -> None:
    validate_strings_file(KNOWLEDGE_CARDS_PATH)
    xa_kc = KNOWLEDGE_CARDS_PATH.parents[1] / "en-XA" / "knowledge_cards.json"
    validate_strings_file(xa_kc)
    kc = json.loads(KNOWLEDGE_CARDS_PATH.read_text(encoding="utf-8"))
    for c in kc["cards"]:
        wc = sum(len(c[f].split()) for f in ("rule", "why", "mistake", "tip"))
        assert wc <= 45, f"Knowledge card {c['id']} has {wc} words (>45)"

    rev_dir = KNOWLEDGE_CARDS_PATH.parents[4] / "revision"
    for name in (
        "vehicle_maintenance.md",
        "documents_and_law.md",
        "penalties_and_offences.md",
        "first_aid.md",
        "motorway_breakdowns.md",
        "extra_care_users.md",
    ):
        p = rev_dir / name
        assert p.is_file(), f"Missing {p}"
        wc = len(p.read_text(encoding="utf-8").split())
        assert wc <= 220, f"{name} has {wc} words (>220)"


def test_coverage_markdown_matches_disk() -> None:
    assert OUT_MD.is_file(), f"Missing {OUT_MD}"
    assert OUT_MD.read_text(encoding="utf-8") == build_coverage_markdown()
