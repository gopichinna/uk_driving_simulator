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


def test_town_scenarios_have_explicit_finish_at_and_duration_r106_3() -> None:
    lessons_dir = REPO_ROOT / "content" / "lessons" / "gb"
    scenarios_dir = REPO_ROOT / "content" / "scenarios" / "gb"
    for lf in sorted(lessons_dir.glob("[0-9][0-9]-*.json")):
        d = json.loads(lf.read_text(encoding="utf-8"))
        for sc in d.get("scenarios", []):
            if sc.get("course") == "town" or lf.name == "29-turning-left-right.json":
                sdata = json.loads((scenarios_dir / f"{sc['id']}.json").read_text(encoding="utf-8"))
                assert sdata.get("durationS", 0) >= 120, f"{sc['id']} durationS < 120"
                assert any(e.get("type") == "finish_at" for e in sdata.get("events", [])), (
                    f"{sc['id']} missing finish_at"
                )


def test_lesson_card_text_lengths_r106_5() -> None:
    lessons_dir = REPO_ROOT / "content" / "lessons" / "gb"
    for lf in sorted(lessons_dir.glob("[0-9][0-9]-*.json")):
        d = json.loads(lf.read_text(encoding="utf-8"))
        assert len(d.get("title", "")) <= 28, f"{lf.name} title > 28 chars: {d.get('title')}"
        goals = [sc.get("goal", "") for sc in d.get("scenarios", []) if sc.get("goal")]
        if goals:
            assert len(goals[0]) <= 90, f"{lf.name} first goal > 90 chars: {goals[0]}"
