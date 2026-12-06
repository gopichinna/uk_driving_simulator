"""Tests for GB themed sign groups (R78.2)."""

from __future__ import annotations

import json

import jsonschema
import yaml

from ltl_pipeline.schema import REPO_ROOT

SIGNS_YAML = REPO_ROOT / "content" / "countries" / "gb" / "signs.yaml"
GROUPS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "sign_groups.json"
GROUPS_SCHEMA = REPO_ROOT / "content" / "schemas" / "signgroups.v0.schema.json"


def test_sign_groups_cover_every_sign_once() -> None:
    schema = json.loads(GROUPS_SCHEMA.read_text(encoding="utf-8"))
    groups_doc = json.loads(GROUPS_JSON.read_text(encoding="utf-8"))
    jsonschema.validate(instance=groups_doc, schema=schema)

    signs_data = yaml.safe_load(SIGNS_YAML.read_text(encoding="utf-8"))
    all_sign_ids = {s["id"] for s in signs_data["signs"]}

    seen: list[str] = []
    for grp in groups_doc["groups"]:
        seen.extend(grp["signs"])

    assert len(seen) == len(set(seen)), "Duplicate sign id across sign groups"
    assert set(seen) == all_sign_ids, "Sign groups do not match signs.yaml 1-to-1"

