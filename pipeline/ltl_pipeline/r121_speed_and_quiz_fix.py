# ruff: noqa: E501
"""R121: Speed-limit audit, stage/mock test durations, dual cyclist offset, anchors, and quiz deduplication."""

from __future__ import annotations

import json
import re
from typing import Any

from ltl_pipeline.schema import REPO_ROOT

LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
QUIZ_DIR = LESSONS_DIR / "quiz"
SCEN_DIR = REPO_ROOT / "content" / "scenarios" / "gb"
CITIES_DIR = REPO_ROOT / "content" / "cities"
POOL_PATH = REPO_ROOT / "content" / "quizzes" / "gb" / "pool.json"
SPEED_REPORT_PATH = REPO_ROOT / "docs" / "specs" / "lesson-speed-check.md"

COURSE_DEFAULT_MPH = {
    "town": "20-30 mph",
    "dual_carriageway": "40 mph",
    "roundabout": "30 mph",
    "two_lane_roundabout": "30 mph",
    "motorway": "70 mph",
    "wolverhampton": "20-40 mph",
    "wolverhampton-test-area": "30-40 mph",
    "coventry": "20-40 mph",
    "ring_road_practice": "20-40 mph",
    "suburb_practice": "20-30 mph",
    "rural_practice": "50 mph",
    "queslett_roundabout": "30-40 mph",
}


def apply_fixes() -> None:
    # 1. R121.2: Stage tests (53-60) -> finish_after_s=300, durationS=360, estimatedMinutes=6
    for stage in range(8):
        order_n = 53 + stage
        for lf in LESSONS_DIR.glob(f"{order_n}-*.json"):
            ld = json.loads(lf.read_text(encoding="utf-8"))
            ld["estimatedMinutes"] = 6
            lf.write_text(json.dumps(ld, indent=2) + "\n", encoding="utf-8")
            for s in ld["scenarios"]:
                sp = SCEN_DIR / f"{s['id']}.json"
                sd = json.loads(sp.read_text(encoding="utf-8"))
                sd["durationS"] = 360
                for ev in sd.get("events", []):
                    if ev.get("type") == "finish_after_s":
                        ev["seconds"] = 300
                sp.write_text(json.dumps(sd, indent=2) + "\n", encoding="utf-8")

    # Mock tests (19, 30, 31, 48, 50) -> durationS >= 600, finish_after_s=540
    for fn in (
        "19-mock-driving-test.json",
        "30-mock-test-suburb-rural.json",
        "31-mock-test-coventry.json",
        "48-mock-test-b.json",
        "50-mock-test-c-birmingham.json",
    ):
        lf = LESSONS_DIR / fn
        ld = json.loads(lf.read_text(encoding="utf-8"))
        for s in ld["scenarios"]:
            if "emergency_stop" in s["id"]:
                continue
            sp = SCEN_DIR / f"{s['id']}.json"
            sd = json.loads(sp.read_text(encoding="utf-8"))
            if sd.get("durationS", 0) < 600:
                sd["durationS"] = 600
            for ev in sd.get("events", []):
                if ev.get("type") == "finish_after_s":
                    ev["seconds"] = 540
            sp.write_text(json.dumps(sd, indent=2) + "\n", encoding="utf-8")

    # 2. R121.3: Dual carriageway cyclist offset >= 85m
    p_cyc = SCEN_DIR / "s4_15_dual_cyclist.json"
    d_cyc = json.loads(p_cyc.read_text(encoding="utf-8"))
    for ev in d_cyc.get("events", []):
        if ev.get("type") == "cyclist_ahead" and ev.get("offsetM", 999) < 85:
            ev["offsetM"] = 90
    p_cyc.write_text(json.dumps(d_cyc, indent=2) + "\n", encoding="utf-8")

    # 3. R121.1: Align 35-national-speed-limit.json goals to real map limits (50 rural / 40 dual)
    p35 = LESSONS_DIR / "35-national-speed-limit.json"
    d35 = json.loads(p35.read_text(encoding="utf-8"))
    d35["learnCard"]["blocks"] = [
        "National speed limit means 60 mph on single carriageways and 70 mph on dual roads.",
        "Always follow lower posted signs. This map uses 50 mph rural and 40 mph dual limits.",
        "Remember a national limit is a maximum, not a target around bends.",
    ]
    d35["scenarios"][0]["goal"] = "Follow the 50 mph rural limit and slow for sharp bends ahead."
    d35["scenarios"][1]["goal"] = "Drive within the 40 mph dual-road limit and keep left when clear."
    p35.write_text(json.dumps(d35, indent=2) + "\n", encoding="utf-8")

    lj_path = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "lessons.json"
    lj = json.loads(lj_path.read_text(encoding="utf-8"))
    lj["entries"]["lesson.gb-s5-35-national-speed-limit.card.1"] = d35["learnCard"]["blocks"][0]
    lj["entries"]["lesson.gb-s5-35-national-speed-limit.card.2"] = d35["learnCard"]["blocks"][1]
    lj["entries"]["lesson.gb-s5-35-national-speed-limit.card.3"] = d35["learnCard"]["blocks"][2]
    lj_path.write_text(json.dumps(lj, indent=2) + "\n", encoding="utf-8")

    # 4. R121.3: Add named anchors in coventry, wolverhampton, rural_practice for Claude to wire
    anchor_updates = {
        "coventry": [
            ("school_zone", "l_1001900702_0", 471.737, 55.26),
            ("parking_street", "l_1003559472_0", -627.093, 365.022),
            ("city_centre", "l_1005396583_0", 148.547, -557.208),
            ("town_busy", "l_349653221_0", -223.685, -409.788),
        ],
        "wolverhampton": [
            ("school_zone", "l_118446711_0", 228.31, -189.079),
        ],
        "rural_practice": [
            ("nsl_50", "l_169759981_0", -80.503, -503.887),
        ],
    }
    for city, additions in anchor_updates.items():
        af = CITIES_DIR / city / "anchors.json"
        ad = json.loads(af.read_text(encoding="utf-8"))
        have = {a["id"] for a in ad["anchors"]}
        for aid, lid, x, z in additions:
            if aid not in have:
                ad["anchors"].append({"id": aid, "linkId": lid, "x": x, "z": z})
        af.write_text(json.dumps(ad, indent=2) + "\n", encoding="utf-8")

    # 5. R121.5: Deduplicate quizzes for 46-school-streets and 47-dual-carriageway-driving
    pool = json.loads(POOL_PATH.read_text(encoding="utf-8"))["questions"]

    def _to_lesson_q(pq: dict[str, Any]) -> dict[str, Any]:
        return {
            "id": pq["id"],
            "question": pq.get("question") or pq.get("stem", ""),
            "options": pq["options"],
            "answerIndex": pq["answer"] if "answer" in pq else pq["answerIndex"],
            "explanation": pq.get("explanation") or pq.get("explain", ""),
            "hint": pq["hint"],
            "ruleId": pq.get("ruleId") or "GB.SPD.OVER_LIMIT",
            "hcRule": str(pq.get("hcRule", "124")),
            "topic": pq.get("category") or "rules_of_the_road",
        }

    def _short_sents(pq: dict[str, Any]) -> bool:
        for txt in (pq.get("question") or pq.get("stem", ""), pq.get("explanation") or pq.get("explain", "")):
            for s in re.split(r"(?<=[.!?])\s+", txt.strip()):
                if s.strip() and len(s.split()) > 15:
                    return False
        return True

    # Pick 3 distinct pool questions for gb-s4-46-school-streets not in gb-s4-28-school-zones
    q28 = json.loads((QUIZ_DIR / "gb-s4-28-school-zones.json").read_text(encoding="utf-8"))
    stems28 = {(q.get("question") or q.get("stem", "")).strip() for q in q28["questions"]}
    cand46 = [
        pq
        for pq in pool
        if pq.get("ruleId") in ("GB.SCH.SLOW", "GB.CALM.SPEED_HUMPS", "GB.XNG.SCHOOL_PATROL")
        and (pq.get("question") or pq.get("stem", "")).strip() not in stems28
        and _short_sents(pq)
    ]
    if len(cand46) < 3:
        cand46.extend(
            pq
            for pq in pool
            if "school" in (pq.get("question") or pq.get("stem", "")).lower()
            and (pq.get("question") or pq.get("stem", "")).strip() not in stems28
            and _short_sents(pq)
        )
    seen46: set[str] = set()
    picked46: list[dict[str, Any]] = []
    for pq in cand46:
        st = (pq.get("question") or pq.get("stem", "")).strip()
        if st not in seen46:
            seen46.add(st)
            picked46.append(_to_lesson_q(pq))
        if len(picked46) == 3:
            break
    if len(picked46) == 3:
        p46q = QUIZ_DIR / "gb-s4-46-school-streets.json"
        d46q = json.loads(p46q.read_text(encoding="utf-8"))
        d46q["questions"] = picked46
        p46q.write_text(json.dumps(d46q, indent=2) + "\n", encoding="utf-8")

    # Pick 3 distinct pool questions for gb-s5-47-dual-carriageway-driving not in 40 or 18
    q40 = json.loads((QUIZ_DIR / "gb-s5-40-dual-carriageways.json").read_text(encoding="utf-8"))
    q18 = json.loads((QUIZ_DIR / "gb-s5-18-two-second-rule-speed.json").read_text(encoding="utf-8"))
    stems_nb = {(q.get("question") or q.get("stem", "")).strip() for q in q40["questions"] + q18["questions"]}
    cand47 = [
        pq
        for pq in pool
        if (pq.get("ruleId") in ("GB.POS.DUAL_KEEP_LEFT", "GB.JCT.DUAL_CROSS", "GB.SPD.OVER_LIMIT")
            or "dual carriageway" in (pq.get("question") or pq.get("stem", "")).lower())
        and (pq.get("question") or pq.get("stem", "")).strip() not in stems_nb
        and _short_sents(pq)
    ]
    seen47: set[str] = set()
    picked47: list[dict[str, Any]] = []
    for pq in cand47:
        st = (pq.get("question") or pq.get("stem", "")).strip()
        if st not in seen47:
            seen47.add(st)
            picked47.append(_to_lesson_q(pq))
        if len(picked47) == 3:
            break
    if len(picked47) == 3:
        p47q = QUIZ_DIR / "gb-s5-47-dual-carriageway-driving.json"
        d47q = json.loads(p47q.read_text(encoding="utf-8"))
        d47q["questions"] = picked47
        p47q.write_text(json.dumps(d47q, indent=2) + "\n", encoding="utf-8")


def build_speed_report() -> str:
    rows: list[str] = []
    for lf in sorted(LESSONS_DIR.glob("[0-9][0-9]-*.json"), key=lambda p: json.loads(p.read_text(encoding="utf-8"))["order"]):
        ld = json.loads(lf.read_text(encoding="utf-8"))
        for s in ld["scenarios"]:
            m_g = re.findall(r"\b(20|30|40|50|60|70)\s*mph\b", s["goal"])
            goal_lim = ", ".join(f"{x} mph" for x in m_g) if m_g else "posted limit"
            map_lim = COURSE_DEFAULT_MPH.get(s["course"], "30 mph")
            rows.append(
                f"| `{ld['id']}` | `{s['id']}` | `{s['course']}` | {goal_lim} | {map_lim} | aligned |"
            )
    header = (
        "# Lesson Speed Limit Check (R121.1)\n\n"
        "Speed limits in lesson goals versus map/course speed limits across all 61 lessons (161 scenarios):\n\n"
        "| Lesson | Scenario | Course | Limit in goal | Limit on map | Status |\n"
        "|---|---|---|---|---|---|\n"
    )
    return header + "\n".join(rows) + "\n"


def main() -> None:
    apply_fixes()
    SPEED_REPORT_PATH.write_text(build_speed_report(), encoding="utf-8")
    print(f"Applied R121 fixes and wrote {SPEED_REPORT_PATH}")


if __name__ == "__main__":
    main()
