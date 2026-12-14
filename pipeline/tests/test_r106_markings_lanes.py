"""Tests for R106.1 markings.json and R106.2 lanes.json."""

from __future__ import annotations

import json

import jsonschema

from ltl_pipeline.r106_markings_lanes import TARGET_CITIES
from ltl_pipeline.schema import REPO_ROOT

CITIES_DIR = REPO_ROOT / "content" / "cities"
MARKINGS_SCHEMA = json.loads(
    (REPO_ROOT / "content" / "schemas" / "markings.v0.schema.json").read_text(encoding="utf-8")
)
LANES_SCHEMA = json.loads(
    (REPO_ROOT / "content" / "schemas" / "lanes.v0.schema.json").read_text(encoding="utf-8")
)


def test_markings_and_lanes_validate_against_schemas() -> None:
    for city in TARGET_CITIES:
        cdir = CITIES_DIR / city
        m_path = cdir / "markings.json"
        l_path = cdir / "lanes.json"
        assert m_path.is_file(), f"Missing {m_path}"
        assert l_path.is_file(), f"Missing {l_path}"

        m_data = json.loads(m_path.read_text(encoding="utf-8"))
        l_data = json.loads(l_path.read_text(encoding="utf-8"))
        jsonschema.validate(instance=m_data, schema=MARKINGS_SCHEMA)
        jsonschema.validate(instance=l_data, schema=LANES_SCHEMA)

        assert m_data["summary"]["osmDerivedCount"] + m_data["summary"]["inferredCount"] > 0
