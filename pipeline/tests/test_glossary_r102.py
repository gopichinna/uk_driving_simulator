"""Tests for R102.1 glossary (content/countries/gb/glossary.json + en-XA)."""

from __future__ import annotations

import json
import re

import jsonschema

from ltl_pipeline.readability import (
    check_text_readability,
    extract_glossary_abbreviations,
    load_banned_phrases,
)
from ltl_pipeline.schema import REPO_ROOT

GLOSSARY_EN = REPO_ROOT / "content" / "countries" / "gb" / "glossary.json"
GLOSSARY_XA = REPO_ROOT / "content" / "countries" / "gb" / "glossary.en-XA.json"
SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "glossary.v0.schema.json"
HC_RULES_PATH = REPO_ROOT / "content" / "countries" / "gb" / "hc_rules.json"
SIGNS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
GLOSSARY_STRINGS = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "glossary.json"


def test_glossary_schema_references_and_readability_r102_1() -> None:
    schema = json.loads(SCHEMA_PATH.read_text(encoding="utf-8"))
    en_doc = json.loads(GLOSSARY_EN.read_text(encoding="utf-8"))
    xa_doc = json.loads(GLOSSARY_XA.read_text(encoding="utf-8"))
    jsonschema.validate(instance=en_doc, schema=schema)
    jsonschema.validate(instance=xa_doc, schema=schema)

    entries = en_doc["entries"]
    assert len(entries) >= 145
    assert len(entries) == len(xa_doc["entries"])

    hc_rules = json.loads(HC_RULES_PATH.read_text(encoding="utf-8"))["rules"]
    valid_hc = {str(r["number"]) for r in hc_rules}
    valid_signs = {s["id"] for s in json.loads(SIGNS_JSON.read_text(encoding="utf-8"))["signs"]}
    glossary_doc = json.loads(GLOSSARY_STRINGS.read_text(encoding="utf-8"))
    allowed = extract_glossary_abbreviations(glossary_doc)
    banned = load_banned_phrases()

    seen: set[str] = set()
    for row in entries:
        eid = row["id"]
        assert eid not in seen
        seen.add(eid)
        assert len(row["meaning"].split()) <= 25
        assert len(row["example"].split()) <= 20
        for hr in row.get("hcRules", []):
            m = re.match(r"^Rule (\d{1,3})$", hr)
            assert m and m.group(1) in valid_hc
        for sid in row.get("signIds", []):
            assert sid in valid_signs
        for fld in ("meaning", "example"):
            assert check_text_readability(
                row[fld],
                context=f"glossary.{eid}.{fld}",
                banned_phrases=banned,
                allowed_abbrevs=allowed,
            ) == []
