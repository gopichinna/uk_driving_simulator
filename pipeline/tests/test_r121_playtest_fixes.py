"""R121 playtest 21-41 content fix regression tests."""

from __future__ import annotations

import json
from pathlib import Path

REPO_ROOT = Path(__file__).resolve().parents[2]
LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
QUIZ_DIR = LESSONS_DIR / "quiz"
SCEN_DIR = REPO_ROOT / "content" / "scenarios" / "gb"


def test_r121_stage_tests_are_five_minutes() -> None:
    for stage in range(8):
        order_n = 53 + stage
        lf = next(LESSONS_DIR.glob(f"{order_n}-*.json"))
        ld = json.loads(lf.read_text(encoding="utf-8"))
        assert ld["estimatedMinutes"] >= 5
        for s in ld["scenarios"]:
            sd = json.loads((SCEN_DIR / f"{s['id']}.json").read_text(encoding="utf-8"))
            assert sd["durationS"] >= 360
            fin = [e["seconds"] for e in sd["events"] if e.get("type") == "finish_after_s"]
            assert fin == [300], f"{s['id']} finish_after_s={fin}"


def test_r121_dual_cyclist_offset_safe() -> None:
    sd = json.loads((SCEN_DIR / "s4_15_dual_cyclist.json").read_text(encoding="utf-8"))
    for ev in sd["events"]:
        if ev.get("type") == "cyclist_ahead":
            assert ev["offsetM"] >= 85


def test_r121_quizzes_21_41_no_neighbour_duplicates() -> None:
    lessons = sorted(
        LESSONS_DIR.glob("[0-9][0-9]-*.json"),
        key=lambda p: json.loads(p.read_text(encoding="utf-8"))["order"],
    )
    prev_stems: set[str] = set()
    prev_id = ""
    for lf in lessons:
        ld = json.loads(lf.read_text(encoding="utf-8"))
        if 21 <= ld["order"] <= 41:
            qd = json.loads((QUIZ_DIR / f"{ld['id']}.json").read_text(encoding="utf-8"))
            stems = {(q.get("question") or q.get("stem", "")).strip() for q in qd["questions"]}
            assert len(stems) == 3
            assert not (prev_stems & stems), f"Duplicate between {prev_id} and {ld['id']}"
            prev_stems = stems
            prev_id = ld["id"]


def test_r121_speed_report_exists() -> None:
    assert (REPO_ROOT / "docs" / "specs" / "lesson-speed-check.md").is_file()
