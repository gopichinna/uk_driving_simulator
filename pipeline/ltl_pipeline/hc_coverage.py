# ruff: noqa: E501
"""Generate docs/specs/highway-code-coverage.md from hc_rules.json and app content (R80.2)."""

from __future__ import annotations

import json
import re
from pathlib import Path
from typing import Any

REPO_ROOT = Path(__file__).resolve().parents[2]
HC_RULES_PATH = REPO_ROOT / "content" / "countries" / "gb" / "hc_rules.json"
LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
SCENARIOS_DIR = REPO_ROOT / "content" / "scenarios" / "gb"
EXPLAINERS_PATH = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "explainers.json"
KNOWLEDGE_CARDS_PATH = (
    REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "knowledge_cards.json"
)
THEORY_DIR = REPO_ROOT / "content" / "theory"
QUIZ_TESTS_DIR = REPO_ROOT / "content" / "quizzes" / "gb" / "tests"
OUT_MD = REPO_ROOT / "docs" / "specs" / "highway-code-coverage.md"

HIGH_PRIORITY_SECTIONS = {
    "Rules for drivers and motorcyclists (89 to 102)",
    "General rules, techniques and advice for all drivers and riders (103 to 158)",
    "Using the road (159 to 203)",
    "Road users requiring extra care (204 to 225)",
    "Driving in adverse weather conditions (226 to 237)",
    "Motorways (253 to 274)",
    "Breakdowns and incidents (275 to 287)",
    "Road works, level crossings and tramways (288 to 307)",
}


def _scan_lessons_and_scenarios(
    app_to_hc: dict[str, list[int]],
) -> tuple[dict[int, list[str]], dict[int, list[str]]]:
    hc_lessons: dict[int, list[str]] = {}
    for p in sorted(LESSONS_DIR.glob("*.json")):
        if p.name == "progression.json":
            continue
        doc = json.loads(p.read_text(encoding="utf-8"))
        lid = str(doc.get("lessonId") or doc.get("id") or p.stem)
        rids = set(doc.get("rulesTaught", []) or [])
        if doc.get("ruleId"):
            rids.add(doc["ruleId"])
        for rid in rids:
            for n in app_to_hc.get(rid, []):
                if lid not in hc_lessons.get(n, []):
                    hc_lessons.setdefault(n, []).append(lid)

    hc_scenarios: dict[int, list[str]] = {}
    for p in sorted(SCENARIOS_DIR.glob("*.json")):
        doc = json.loads(p.read_text(encoding="utf-8"))
        sid = str(doc.get("scenarioId") or p.stem)
        rids = set(doc.get("ruleIds", []) or [])
        if doc.get("ruleId"):
            rids.add(doc["ruleId"])
        for rid in rids:
            for n in app_to_hc.get(rid, []):
                if sid not in hc_scenarios.get(n, []):
                    hc_scenarios.setdefault(n, []).append(sid)

    return hc_lessons, hc_scenarios


def _scan_cards(app_to_hc: dict[str, list[int]]) -> dict[int, list[str]]:
    hc_cards: dict[int, list[str]] = {}
    if EXPLAINERS_PATH.is_file():
        exp = json.loads(EXPLAINERS_PATH.read_text(encoding="utf-8")).get("explainers", {})
        for rid in exp:
            for n in app_to_hc.get(rid, []):
                if rid not in hc_cards.get(n, []):
                    hc_cards.setdefault(n, []).append(rid)
    if KNOWLEDGE_CARDS_PATH.is_file():
        kcs = json.loads(KNOWLEDGE_CARDS_PATH.read_text(encoding="utf-8")).get("cards", [])
        for c in kcs:
            for m in re.findall(r"(?<!Annex )\b(\d{1,3})\b", str(c.get("hcRule", ""))):
                n = int(m)
                if 1 <= n <= 307 and c["id"] not in hc_cards.get(n, []):
                    hc_cards.setdefault(n, []).append(c["id"])
    return hc_cards


def _scan_questions(app_to_hc: dict[str, list[int]], include_hc_gap_files: bool) -> dict[int, int]:
    counts: dict[int, int] = {n: 0 for n in range(1, 308)}
    files = sorted(THEORY_DIR.glob("*.json")) + sorted(QUIZ_TESTS_DIR.glob("*.json"))
    for p in files:
        if not include_hc_gap_files and p.name.startswith("hc_"):
            continue
        doc = json.loads(p.read_text(encoding="utf-8"))
        qs = doc.get("questions", doc) if isinstance(doc, dict) else doc
        for q in qs:
            matched: set[int] = set()
            for key in ("hcRule", "hcRules", "ruleRef", "sourceRule"):
                val = q.get(key)
                if val:
                    for m in re.findall(r"\b(\d{1,3})\b", str(val)):
                        n = int(m)
                        if 1 <= n <= 307:
                            matched.add(n)
            for rid in q.get("ruleIds", []) or ([q["ruleId"]] if q.get("ruleId") else []):
                for n in app_to_hc.get(rid, []):
                    matched.add(n)
            for n in matched:
                counts[n] += 1
    return counts


def build_coverage_markdown() -> str:
    """Build the markdown coverage report for docs/specs/highway-code-coverage.md."""
    cat = json.loads(HC_RULES_PATH.read_text(encoding="utf-8"))
    rules: list[dict[str, Any]] = cat["rules"]
    app_to_hc: dict[str, list[int]] = {}
    for r in rules:
        for rid in r["appRuleIds"]:
            app_to_hc.setdefault(rid, []).append(r["number"])

    hc_lessons, hc_scenarios = _scan_lessons_and_scenarios(app_to_hc)
    hc_cards = _scan_cards(app_to_hc)
    q_before = _scan_questions(app_to_hc, include_hc_gap_files=False)
    q_after = _scan_questions(app_to_hc, include_hc_gap_files=True)

    # Group by section preserving order
    sections: dict[str, list[dict[str, Any]]] = {}
    for r in rules:
        sections.setdefault(r["section"], []).append(r)

    lines = [
        "# Highway Code Coverage Map (R80.2)",
        "",
        "Maps all 307 numbered Highway Code rules (`content/countries/gb/hc_rules.json`) and 8 annexes to lessons, scenarios, cards, signs, and theory questions.",
        "",
        "## Summary by section",
        "",
        "| Section | Rules | Driven | Taught | Theory only | None | Cards | Signs | Theory Qs (Before -> After R80.3) | Priority |",
        "|---|---:|---:|---:|---:|---:|---:|---:|---|---|\n",
    ]
    lines[-1] = lines[-1].rstrip("\n")

    tot = {
        k: 0
        for k in ("rules", "driven", "taught", "theory_only", "none", "cards", "signs", "qb", "qa")
    }
    for sec, items in sections.items():
        driven = sum(1 for r in items if r["status"] == "driven")
        taught = sum(1 for r in items if r["status"] == "taught")
        theory_only = sum(1 for r in items if r["status"] == "theory_only")
        none = sum(1 for r in items if r["status"] == "none")
        cards_cnt = sum(1 for r in items if hc_cards.get(r["number"]))
        signs_cnt = sum(1 for r in items if r["signIds"])
        qb = sum(q_before[r["number"]] for r in items)
        qa = sum(q_after[r["number"]] for r in items)
        prio = "high" if sec in HIGH_PRIORITY_SECTIONS else "low"
        lines.append(
            f"| {sec} | {len(items)} | {driven} | {taught} | {theory_only} | {none} | {cards_cnt} | {signs_cnt} | {qb} -> {qa} | {prio} |"
        )
        tot["rules"] += len(items)
        tot["driven"] += driven
        tot["taught"] += taught
        tot["theory_only"] += theory_only
        tot["none"] += none
        tot["cards"] += cards_cnt
        tot["signs"] += signs_cnt
        tot["qb"] += qb
        tot["qa"] += qa

    lines.append(
        f"| **Total** | **{tot['rules']}** | **{tot['driven']}** | **{tot['taught']}** | **{tot['theory_only']}** | **{tot['none']}** | **{tot['cards']}** | **{tot['signs']}** | **{tot['qb']} -> {tot['qa']}** | — |"
    )

    lines.extend(
        [
            "",
            "## Rules that cannot be taught by driving in this game",
            "",
            "The 3D driving simulator judges live road-craft (speed, lane choice, signals, following gaps, junctions, crossings, roundabouts, motorways, parked hazards). The following areas cannot be judged inside a driving scene and must be taught through knowledge cards (`knowledge_cards.json`), revision sheets (`content/revision/`), and theory questions:",
            "",
            "- **Documents, licensing, and penalties** (Rules 97–98, Annexes 2–5 & 8): licence validity, insurance, MOT, learner supervision, penalty points, and new-driver 6-point revocation.",
            "- **Vehicle condition, loading, and towing** (Rules 89–96, 98–102, Annex 6): 1.6 mm tyre tread, 20 m eyesight, medical fitness, alcohol/drugs, child seat airbag rule, towing weights.",
            "- **First aid, collisions, and breakdowns** (Rules 275–287, Annex 7): warning triangles (45 m on ordinary roads, never on motorways), motorway SOS phones, helmet rule, 24-hour police reporting, dangerous-goods orange plates.",
            "- **Level crossings and tramways** (Rules 291–307): railway crossing telephones, user-operated gates, overhead 5.8 m tram wires, wet tram rail slip angles.",
            "- **Animals and severe weather beyond game physics** (Rules 47–58, 214–215, 228–237): restraining pets in cars, passing horses (10 mph / 2 m), snow/ice 10x gap, high-wind lorry turbulence, deep flood water.",
            "- **Detailed parking bays and kerb blips** (Rules 241–252): Blue Badge / EV / loading bays, CPZ hours, kerb loading blips, London pavement parking ban, night parking direction & lights, hill wheel angles.",
            "- **In-cab driver conduct** (Rules 122–123, 148–150): handheld mobile phone ban, setting sat-nav before moving, no coasting, switching off engine when parked.",
            "",
            "## Per-rule coverage",
            "",
            "| # | Status | Topic | App Rules | Lessons | Scenarios | Cards | Signs | Theory Qs (Before -> After) |",
            "|---:|---|---|---|---|---|---|---|---:|",
        ]
    )

    for r in rules:
        n = r["number"]
        app_s = ", ".join(r["appRuleIds"]) or "—"
        les_s = (
            ", ".join(hc_lessons.get(n, [])[:4]) + ("..." if len(hc_lessons.get(n, [])) > 4 else "")
            or "—"
        )
        scn_s = (
            ", ".join(hc_scenarios.get(n, [])[:3])
            + ("..." if len(hc_scenarios.get(n, [])) > 3 else "")
            or "—"
        )
        crd_s = (
            ", ".join(hc_cards.get(n, [])[:3]) + ("..." if len(hc_cards.get(n, [])) > 3 else "")
            or "—"
        )
        sgn_s = ", ".join(r["signIds"][:3]) + ("..." if len(r["signIds"]) > 3 else "") or "—"
        lines.append(
            f"| {n} | {r['status']} | {r['topic']} | {app_s} | {les_s} | {scn_s} | {crd_s} | {sgn_s} | {q_before[n]} -> {q_after[n]} |"
        )

    hub_path = REPO_ROOT / "content" / "countries" / "gb" / "hc_hub.json"
    if hub_path.is_file():
        hub = json.loads(hub_path.read_text(encoding="utf-8"))
        lines.append("")
        lines.append(
            f"- **R114.1 keyword index:** `content/countries/gb/hc_hub.json` (+ `en-XA`) "
            f"`indexSubEntries` covers **{len(hub.get('indexSubEntries', []))}** A–Z topics."
        )

    return "\n".join(lines) + "\n"


def write_coverage_markdown(path: Path = OUT_MD) -> str:
    content = build_coverage_markdown()
    path.write_text(content, encoding="utf-8")
    return content


def main() -> None:
    write_coverage_markdown()
    print(f"Wrote {OUT_MD}")


if __name__ == "__main__":
    main()
