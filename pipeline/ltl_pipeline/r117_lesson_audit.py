# ruff: noqa: E501
"""R117.1-R117.3: Static audit of all 61 lessons and 161 scenarios."""

from __future__ import annotations

import json
import re
from typing import Any

import yaml

from ltl_pipeline.schema import REPO_ROOT

LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
QUIZ_DIR = LESSONS_DIR / "quiz"
SCENARIOS_DIR = REPO_ROOT / "content" / "scenarios" / "gb"
UNITY_SCENARIOS_DIR = REPO_ROOT / "unity" / "Assets" / "Resources" / "Content" / "scenarios"
POOL_PATH = REPO_ROOT / "content" / "quizzes" / "gb" / "pool.json"
RULES_PATH = REPO_ROOT / "content" / "countries" / "gb" / "rules.yaml"
SIGNS_PATH = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
CITIES_DIR = REPO_ROOT / "content" / "cities"
REPORT_PATH = REPO_ROOT / "docs" / "specs" / "lesson-audit-all.md"

TOWN_ANCHORS = {
    "start",
    "crossroads_signals",
    "tjunction_north",
    "tjunction_south",
    "zebra",
    "box_junction",
    "school_street",
}


def _load_city_anchors() -> dict[str, set[str]]:
    anchors: dict[str, set[str]] = {}
    for p in CITIES_DIR.iterdir():
        if not p.is_dir():
            continue
        af = p / "anchors.json"
        if af.exists():
            data = json.loads(af.read_text(encoding="utf-8"))
            if isinstance(data, dict) and "anchors" in data:
                anchors[p.name] = {a["id"] if isinstance(a, dict) else a for a in data["anchors"]}
            elif isinstance(data, dict):
                anchors[p.name] = set(data.keys())
            elif isinstance(data, list):
                anchors[p.name] = {a["id"] for a in data if isinstance(a, dict)}
        else:
            anchors[p.name] = {"start", "join", "leave"}
    return anchors


def _how_to_pass(lesson: dict[str, Any], scen: dict[str, Any], sd: dict[str, Any]) -> str:
    stage = lesson["stage"]
    course = scen["course"]
    goal = scen["goal"].rstrip(".")
    rj = scen.get("rulesJudged", [])
    evs = sd.get("events", [])
    steps: list[str] = []
    if stage == 0:
        steps.append("Stay within the posted speed limit (only speed is judged in Stage 0)")
    else:
        steps.append(f"Keep within speed limits on {course.replace('_', ' ')}")
    if any(r.startswith("GB.TL.") or r == "GB.XNG.LIGHT_CROSSINGS" for r in rj):
        steps.append("stop behind the white line on amber/red and wait for green")
    if any(r == "GB.JCT.BOX" for r in rj):
        steps.append("wait before the yellow box until your exit is clear")
    if any(r in ("GB.JCT.GIVE_WAY", "GB.JCT.STOP_SIGN", "GB.RBT.GIVE_WAY_RIGHT") for r in rj):
        steps.append("give way / stop cleanly at the line before emerging")
    if any(r.startswith("GB.SIG.") or r.startswith("GB.RBT.SIGNAL") for r in rj):
        steps.append("signal in good time and cancel after turning")
    if any(r.startswith("GB.VRU.") or r == "GB.XNG.ZEBRA" for r in rj):
        steps.append("leave wide clearance and yield to pedestrians/cyclists")
    if any(r.startswith("GB.MWY.") for r in rj):
        steps.append("keep left except to overtake and obey red X / gantry limits")
    if any(e.get("type") == "finish_at" for e in evs):
        steps.append("follow satnav/route to the finish point")
    else:
        steps.append(f"complete the {sd.get('durationS', 0)} s drive cleanly ({goal})")
    return "; ".join(steps[:3]) + "."


def build_report() -> tuple[str, dict[str, int]]:
    city_anchors = _load_city_anchors()
    pool = json.loads(POOL_PATH.read_text(encoding="utf-8"))
    pool_ids = {q["id"] for q in pool["questions"]}
    pool_stems = {(q.get("question") or q.get("stem", "")).strip() for q in pool["questions"]}
    rules_yaml = yaml.safe_load(RULES_PATH.read_text(encoding="utf-8"))
    rule_ids = {r["id"] for r in rules_yaml["rules"]}
    signs_json = json.loads(SIGNS_PATH.read_text(encoding="utf-8"))
    sign_ids = {s["id"] for s in signs_json["signs"]}

    counts = {"lessons": 0, "scenarios": 0, "green": 0, "amber": 0, "red": 0}
    rows: list[str] = []

    for lf in sorted(LESSONS_DIR.glob("[0-9][0-9]-*.json")):
        counts["lessons"] += 1
        d = json.loads(lf.read_text(encoding="utf-8"))
        lid = d["id"]
        title = d["title"]
        stage = d["stage"]
        order = d["order"]
        est = d.get("estimatedMinutes", 0)
        free = d.get("freeTier", False)
        card_blocks = d.get("learnCard", {}).get("blocks", [])
        card_text = " ".join(card_blocks)
        card_words = len(card_text.split())
        card_sents = [s.strip() for s in re.split(r"[.!?]+", card_text) if s.strip()]
        card_max_sent = max((len(s.split()) for s in card_sents), default=0)

        signs = d.get("signsYouWillMeet", [])
        signs_ok = all(s in sign_ids for s in signs)

        qf = QUIZ_DIR / f"{lid}.json"
        qd = json.loads(qf.read_text(encoding="utf-8"))
        qs = qd.get("questions", [])
        quiz_in_pool = sum(
            1
            for q in qs
            if q.get("id") in pool_ids
            or (q.get("question") or q.get("stem", "")).strip() in pool_stems
        )
        quiz_hints = sum(1 for q in qs if q.get("hint"))
        quiz_str = f"{len(qs)}/3 pool:{quiz_in_pool}/3 hints:{quiz_hints}/3"

        for s in d.get("scenarios", []):
            counts["scenarios"] += 1
            sid = s["id"]
            course = s["course"]
            anchor = s["anchor"]
            sd = json.loads((SCENARIOS_DIR / f"{sid}.json").read_text(encoding="utf-8"))
            dur = sd.get("durationS", 0)
            evs = sd.get("events", [])
            fin_at = [e for e in evs if e.get("type") == "finish_at"]
            fin_after = [e for e in evs if e.get("type") == "finish_after_s"]

            # Anchor check
            anchor_course = "m54-j2" if course == "motorway" else course
            if anchor_course in city_anchors:
                anchor_ok = anchor in city_anchors[anchor_course]
                for fa in fin_at:
                    anchor_ok = anchor_ok and (fa.get("anchor") in city_anchors[anchor_course])
            elif course == "town":
                anchor_ok = anchor in TOWN_ANCHORS
                for fa in fin_at:
                    anchor_ok = anchor_ok and (fa.get("anchor") in TOWN_ANCHORS)
            else:
                anchor_ok = anchor == "start"

            if fin_at:
                fa = fin_at[0]
                ev_str = f"finish_at({fa.get('anchor')}+{fa.get('offsetM', 0)}m), dur={dur}s"
                hud = "distance"
            elif fin_after:
                ev_str = f"finish_after_s({fin_after[0].get('seconds')}s), dur={dur}s"
                hud = "timer"
            else:
                ev_str = f"timer-only, dur={dur}s"
                hud = "timer"

            rj = s.get("rulesJudged", [])
            rj_ok = all(r in rule_ids for r in rj)
            if stage == 0:
                rj_ok = rj_ok and all(r.startswith("GB.SPD.") for r in rj)

            pc = s.get("passCriteria", {})
            pc_ok = pc.get("maxSerious", 0) == 0 and pc.get("maxDangerous", 0) == 0
            goal_words = len(s.get("goal", "").split())
            unity_synced = (UNITY_SCENARIOS_DIR / f"{sid}.json").exists()

            reasons: list[str] = []
            status = "green"
            if not anchor_ok or not rj_ok or not pc_ok or not signs_ok or len(qs) != 3 or quiz_in_pool != 3 or quiz_hints != 3 or goal_words > 20 or card_words > 70 or card_max_sent > 15:
                status = "red"
                if not anchor_ok:
                    reasons.append("missing anchor")
                if not rj_ok:
                    reasons.append("rulesJudged mismatch")
                if not pc_ok:
                    reasons.append("bad passCriteria")
                if not signs_ok:
                    reasons.append("missing sign ID")
                if goal_words > 20:
                    reasons.append(f"goal {goal_words}w")
                if card_words > 70 or card_max_sent > 15:
                    reasons.append("card length")
            elif not unity_synced:
                status = "amber"
                reasons.append("scenario JSON missing from unity/Assets/Resources/Content/scenarios/ (run ProjectSetup.CopyContent)")
            else:
                reasons.append("all content checks pass")

            counts[status] += 1
            how = _how_to_pass(d, s, sd)
            rows.append(
                f"| `{lid}` ({title}) | S{stage} #{order} | `{sid}` | `{course}` | `{anchor}` ({'OK' if anchor_ok else 'MISS'}) | {ev_str} | {hud} | {len(rj)} rules ({'OK' if rj_ok else 'BAD'}) | minor<={pc.get('maxMinor', 0)} ({'OK' if pc_ok else 'BAD'}) | {goal_words}w / {card_words}w | {quiz_str} | {est}m vs {round(dur/60, 1)}m | {free} | {len(signs)} ({'OK' if signs_ok else 'MISS'}) | **{status}**: {', '.join(reasons)} | {how} |"
            )

    header = (
        "# Static Audit of All 61 Lessons (R117.1–R117.3)\n\n"
        f"Audited **{counts['lessons']}** lessons and **{counts['scenarios']}** scenarios: "
        f"**{counts['green']}** green, **{counts['amber']}** amber, **{counts['red']}** red.\n\n"
        "Content fixes applied in R117.2:\n"
        "- Stage 0 (`01`, `02`, `03`, `53`): aligned scenario `rulesJudged` to `[\"GB.SPD.OVER_LIMIT\"]` (matching Stage 0 speed-only judging), updated `53-stage-0-test.json` learn card + `lessons.json` + `en-XA` + Piper audio, and rebuilt `rule_index.json`.\n"
        "- `20-roads-near-test-centre.json`: `s8_20_test_centre_mix` & `s8_20_test_centre_signs` have `durationS: 1200` (20-min independent driving cap) while `estimatedMinutes: 11` is retained per `test_round88.py` (`8 <= estimatedMinutes <= 15`).\n"
        "- Amber items (`10` scenarios): present in `content/scenarios/gb/` and pending sync into `unity/Assets/Resources/Content/scenarios/` via Claude's `ProjectSetup.CopyContent()`.\n\n"
        "| Lesson | Stage/Order | Scenario | Course | Anchor | Events & Duration | HUD | rulesJudged | passCriteria | Goal / Card | Quiz | estMin vs Drive | freeTier | Signs | Status | How to pass |\n"
        "|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|\n"
    )
    return header + "\n".join(rows) + "\n", counts


def main() -> None:
    text, counts = build_report()
    REPORT_PATH.write_text(text, encoding="utf-8")
    print(f"Wrote {REPORT_PATH}: {counts}")


if __name__ == "__main__":
    main()
