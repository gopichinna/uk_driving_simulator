"""R118 playtest content fix regression tests."""

from __future__ import annotations

import json
from pathlib import Path

REPO_ROOT = Path(__file__).resolve().parents[2]
LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
SCENARIOS_DIR = REPO_ROOT / "content" / "scenarios" / "gb"
CITIES_DIR = REPO_ROOT / "content" / "cities"


def test_r118_1_turn_lessons_require_turning_to_finish() -> None:
    for sid in ("s1_06_turn_north", "s1_06_turn_south", "s1_05_h2_north", "s1_05_h2_south"):
        sd = json.loads((SCENARIOS_DIR / f"{sid}.json").read_text(encoding="utf-8"))
        fin = [e for e in sd["events"] if e.get("type") == "finish_at"]
        assert fin, f"{sid} missing finish_at"
        assert fin[0]["anchor"] != sd["anchor"], f"{sid} finish_at must not match start anchor"


def test_r118_3_coventry_and_ring_road_anchors_wired() -> None:
    cov = json.loads((CITIES_DIR / "coventry" / "anchors.json").read_text(encoding="utf-8"))
    cov_ids = {a["id"] for a in cov["anchors"]}
    assert {"zebra_city", "crossings_city", "mini_roundabout"} <= cov_ids

    rr_path = CITIES_DIR / "ring_road_practice" / "anchors.json"
    rr = json.loads(rr_path.read_text(encoding="utf-8"))
    rr_ids = {a["id"] for a in rr["anchors"]}
    assert "mini_roundabout" in rr_ids


def test_r118_4_no_spawn_events_under_40m() -> None:
    for sf in sorted(SCENARIOS_DIR.glob("*.json")):
        sd = json.loads(sf.read_text(encoding="utf-8"))
        for e in sd.get("events", []):
            t = e.get("type")
            if t in ("parked_car", "cyclist_ahead", "slow_vehicle_ahead"):
                assert e.get("offsetM", 999) >= 40, f"{sf.name}: {e}"
            elif t == "car_emerges":
                assert e.get("whenPlayerWithinM", 999) >= 40, f"{sf.name}: {e}"


def test_r118_2_fail_rules_doc_exists() -> None:
    assert (REPO_ROOT / "docs" / "specs" / "lesson-fail-rules.md").is_file()
