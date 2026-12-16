"""R120 Get Started schema, icon, and readability tests."""

from __future__ import annotations

import json
import re
from pathlib import Path

import jsonschema

REPO_ROOT = Path(__file__).resolve().parents[2]
SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "get_started.v0.schema.json"
EN_PATH = REPO_ROOT / "content" / "countries" / "gb" / "get_started.json"
XA_PATH = REPO_ROOT / "content" / "countries" / "gb" / "get_started.en-XA.json"
UI_ART_PATH = REPO_ROOT / "unity" / "Assets" / "Scripts" / "UiArt.cs"


def test_get_started_schema_and_limits() -> None:
    schema = json.loads(SCHEMA_PATH.read_text(encoding="utf-8"))
    en = json.loads(EN_PATH.read_text(encoding="utf-8"))
    xa = json.loads(XA_PATH.read_text(encoding="utf-8"))
    jsonschema.validate(instance=en, schema=schema, format_checker=jsonschema.FormatChecker())
    jsonschema.validate(instance=xa, schema=schema, format_checker=jsonschema.FormatChecker())

    ui_art = UI_ART_PATH.read_text(encoding="utf-8")
    icon_switch = ui_art.split("Icon(string name")[1].split("AppIcon(")[0]
    ui_icons = set(re.findall(r'case "([a-z0-9_]+)":', icon_switch))
    schema_icons = set(schema["$defs"]["iconName"]["enum"])
    assert schema_icons <= ui_icons, f"Unknown icons in schema: {schema_icons - ui_icons}"

    for cat_id, cat in en["categories"].items():
        xa_cat = xa["categories"][cat_id]
        assert len(cat["tabs"]) == len(xa_cat["tabs"])
        for tab, xa_tab in zip(cat["tabs"], xa_cat["tabs"]):
            assert len(tab["title"].split()) <= 3, f"{cat_id}.{tab['id']} title > 3w"
            assert len(tab["sections"]) == len(xa_tab["sections"])
            for sec in tab["sections"]:
                assert len(sec["heading"].split()) <= 6, f"{sec['heading']} > 6w"
                assert len(sec["body"].split()) <= 40, f"{sec['heading']} body > 40w"
                sents = [s.strip() for s in re.split(r"[.!?]+", sec["body"]) if s.strip()]
                for sent in sents:
                    assert len(sent.split()) <= 15, f"{sec['heading']} sent > 15w: {sent}"
