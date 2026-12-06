"""Generate 14 days of 5, 15, and 30 minute Today plans from real content IDs (R95.3)."""

from __future__ import annotations

import json
from pathlib import Path
from typing import Any

from ltl_pipeline.schema import REPO_ROOT

OUT_PATH = REPO_ROOT / "content" / "progress" / "daily_plan_days.json"
LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
SIGN_GROUPS_PATH = REPO_ROOT / "content" / "countries" / "gb" / "sign_groups.json"
HAZARD_DIR = REPO_ROOT / "content" / "hazard"
THEORY_SETS_DIR = REPO_ROOT / "content" / "quizzes" / "gb" / "tests"
PUZZLES_PATH = REPO_ROOT / "content" / "puzzles" / "who_goes_first.json"


def _load_real_ids() -> dict[str, list[str]]:
    lessons = [
        json.loads(fp.read_text(encoding="utf-8"))["id"]
        for fp in sorted(LESSONS_DIR.glob("[0-9][0-9]-*.json"))
    ]
    sign_groups = [
        g["id"] for g in json.loads(SIGN_GROUPS_PATH.read_text(encoding="utf-8"))["groups"]
    ]
    # Use stable app-map clips present across both main and R93
    clips = [
        json.loads(fp.read_text(encoding="utf-8"))["id"]
        for fp in sorted(HAZARD_DIR.glob("hz_*.json"))
        if "leeds" not in fp.name and "birmingham" not in fp.name
    ]
    theory_sets = [
        (lambda d, f: d.get("setId") or d.get("id") or f.stem)(
            json.loads(fp.read_text(encoding="utf-8")), fp
        )
        for fp in sorted(THEORY_SETS_DIR.glob("set-*.json"))
    ]
    puzzles = [
        p["id"] for p in json.loads(PUZZLES_PATH.read_text(encoding="utf-8"))["puzzles"]
    ]
    return {
        "lessons": lessons,
        "sign_groups": sign_groups,
        "clips": clips,
        "theory_sets": theory_sets,
        "puzzles": puzzles,
    }


def build_daily_plan_days() -> dict[str, Any]:
    ids = _load_real_ids()
    days: list[dict[str, Any]] = []
    for i in range(14):
        sg = ids["sign_groups"][i % len(ids["sign_groups"])]
        les = ids["lessons"][i % len(ids["lessons"])]
        les2 = ids["lessons"][(i + 14) % len(ids["lessons"])]
        clip = ids["clips"][i % len(ids["clips"])]
        tset = ids["theory_sets"][i % len(ids["theory_sets"])]
        puz = ids["puzzles"][i % len(ids["puzzles"])]
        days.append(
            {
                "day": i + 1,
                "plans": {
                    "5": [
                        {"kind": "signGroup", "id": sg, "minutes": 3},
                        {"kind": "puzzle", "id": puz, "minutes": 2},
                    ],
                    "15": [
                        {"kind": "signGroup", "id": sg, "minutes": 3},
                        {"kind": "lesson", "id": les, "minutes": 6},
                        {"kind": "hazardClip", "id": clip, "minutes": 3},
                        {"kind": "puzzle", "id": puz, "minutes": 3},
                    ],
                    "30": [
                        {"kind": "signGroup", "id": sg, "minutes": 4},
                        {"kind": "lesson", "id": les, "minutes": 6},
                        {"kind": "lesson", "id": les2, "minutes": 6},
                        {"kind": "hazardClip", "id": clip, "minutes": 4},
                        {"kind": "theorySet", "id": tset, "minutes": 8},
                        {"kind": "puzzle", "id": puz, "minutes": 2},
                    ],
                },
            }
        )
    return {"planFormatVersion": "0.1", "country": "GB", "dayCount": len(days), "days": days}


def main() -> Path:
    doc = build_daily_plan_days()
    OUT_PATH.parent.mkdir(parents=True, exist_ok=True)
    OUT_PATH.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")
    print(f"Wrote {doc['dayCount']} days to {OUT_PATH}")
    return OUT_PATH


if __name__ == "__main__":
    main()
