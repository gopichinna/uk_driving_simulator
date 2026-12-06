"""Tests for R95.3 14-day daily plan content."""

from __future__ import annotations

import json

from ltl_pipeline.daily_plan_gen import (
    HAZARD_DIR,
    LESSONS_DIR,
    OUT_PATH,
    PUZZLES_PATH,
    SIGN_GROUPS_PATH,
    THEORY_SETS_DIR,
)


def test_daily_plan_days_exist_and_reference_real_ids() -> None:
    doc = json.loads(OUT_PATH.read_text(encoding="utf-8"))
    assert doc["dayCount"] == 14
    assert len(doc["days"]) == 14

    lessons = {
        json.loads(p.read_text(encoding="utf-8"))["id"]
        for p in LESSONS_DIR.glob("[0-9][0-9]-*.json")
    }
    sign_groups = {
        g["id"] for g in json.loads(SIGN_GROUPS_PATH.read_text(encoding="utf-8"))["groups"]
    }
    clips = {json.loads(p.read_text(encoding="utf-8"))["id"] for p in HAZARD_DIR.glob("hz_*.json")}
    theory_sets = {
        (json.loads(p.read_text(encoding="utf-8")).get("setId")
         or json.loads(p.read_text(encoding="utf-8")).get("id")
         or p.stem)
        for p in THEORY_SETS_DIR.glob("set-*.json")
    }
    puzzles = {p["id"] for p in json.loads(PUZZLES_PATH.read_text(encoding="utf-8"))["puzzles"]}

    lookup = {
        "lesson": lessons,
        "signGroup": sign_groups,
        "hazardClip": clips,
        "theorySet": theory_sets,
        "puzzle": puzzles,
    }
    for day in doc["days"]:
        for budget in ("5", "15", "30"):
            items = day["plans"][budget]
            assert items, f"day {day['day']} budget {budget} is empty"
            for item in items:
                assert item["id"] in lookup[item["kind"]], (
                    f"day {day['day']} budget {budget}: unknown {item['kind']} id {item['id']}"
                )
