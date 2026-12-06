# ruff: noqa: E501
"""Generate content/countries/gb/fault_to_study.json for every judged rule (R84.4)."""

from __future__ import annotations

import json
from pathlib import Path
from typing import Any

from ltl_pipeline.rule_status import scan_implemented_rules
from ltl_pipeline.schema import REPO_ROOT

OUT_PATH = REPO_ROOT / "content" / "countries" / "gb" / "fault_to_study.json"
LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
SCENARIOS_DIR = REPO_ROOT / "content" / "scenarios" / "gb"
THEORY_DIR = REPO_ROOT / "content" / "theory"
REVISION_DIR = REPO_ROOT / "content" / "revision"
STRINGS_EN = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en"
SIGNS_PATH = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
SIGN_GROUPS_PATH = REPO_ROOT / "content" / "countries" / "gb" / "sign_groups.json"
HC_RULES_PATH = REPO_ROOT / "content" / "countries" / "gb" / "hc_rules.json"


def build_fault_to_study() -> dict[str, Any]:
    """Build fault-to-study priority links for every rule in Rules.Core + test marking."""
    judged = set(scan_implemented_rules().keys()) | {
        "GB.TEST.EMERGENCY_STOP",
        "GB.TEST.SHOW_ME_TELL_ME",
    }

    # 1. Lessons & scenarios
    rule_lessons: dict[str, list[str]] = {}
    rule_scenarios: dict[str, list[str]] = {}
    for p in sorted(LESSONS_DIR.glob("*.json")):
        if p.name == "progression.json":
            continue
        doc = json.loads(p.read_text(encoding="utf-8"))
        lid = str(doc.get("lessonId") or doc.get("id") or p.stem)
        rids = set(doc.get("rulesTaught", []) or [])
        if doc.get("ruleId"):
            rids.add(doc["ruleId"])
        for rid in rids:
            if lid not in rule_lessons.get(rid, []):
                rule_lessons.setdefault(rid, []).append(lid)
        for scn in doc.get("scenarios", []):
            sid = str(scn.get("scenarioId") or scn.get("id") or "")
            if sid:
                for rid in rids:
                    if sid not in rule_scenarios.get(rid, []):
                        rule_scenarios.setdefault(rid, []).append(sid)

    for p in sorted(SCENARIOS_DIR.glob("*.json")):
        doc = json.loads(p.read_text(encoding="utf-8"))
        sid = str(doc.get("scenarioId") or p.stem)
        rids = set(doc.get("ruleIds", []) or [])
        if doc.get("ruleId"):
            rids.add(doc["ruleId"])
        for rid in rids:
            if sid not in rule_scenarios.get(rid, []):
                rule_scenarios.setdefault(rid, []).append(sid)

    # 2. Rule topics -> revision sheet
    rt_doc = json.loads((STRINGS_EN / "rule_topics.json").read_text(encoding="utf-8"))
    rule_to_rev: dict[str, str] = {}
    for t in rt_doc.get("topics", []):
        rev_file = f"content/revision/{t['id']}.md"
        for rid in t.get("ruleIds", []):
            rule_to_rev[rid] = rev_file

    # 3. Flashcards
    fc_doc = json.loads((STRINGS_EN / "flashcards.json").read_text(encoding="utf-8"))
    rule_to_fc: dict[str, list[str]] = {}
    for c in fc_doc.get("cards", []):
        rule_to_fc.setdefault(c["ruleId"], []).append(c["id"])

    # 4. HC rules -> DVSA topic + signs -> sign groups
    hc_doc = json.loads(HC_RULES_PATH.read_text(encoding="utf-8"))
    rule_to_dvsa: dict[str, str] = {}
    rule_to_signs: dict[str, list[str]] = {}
    for hr in hc_doc.get("rules", []):
        for rid in hr.get("appRuleIds", []):
            rule_to_dvsa.setdefault(rid, hr["topic"])
            for sid in hr.get("signIds", []):
                if sid not in rule_to_signs.get(rid, []):
                    rule_to_signs.setdefault(rid, []).append(sid)

    signs_doc = json.loads(SIGNS_PATH.read_text(encoding="utf-8"))
    for s in signs_doc.get("signs", []):
        for rid in s.get("relatedRules", []):
            if s["id"] not in rule_to_signs.get(rid, []):
                rule_to_signs.setdefault(rid, []).append(s["id"])

    sg_doc = json.loads(SIGN_GROUPS_PATH.read_text(encoding="utf-8"))
    sign_to_group: dict[str, str] = {}
    for grp in sg_doc.get("groups", []):
        for sid in grp.get("signIds", []):
            sign_to_group[sid] = grp["id"]

    # 5. Theory files
    theory_by_file: dict[str, set[str]] = {}
    theory_topic_by_file: dict[str, set[str]] = {}
    for p in sorted(THEORY_DIR.glob("*.json")):
        doc = json.loads(p.read_text(encoding="utf-8"))
        rel = f"content/theory/{p.name}"
        rset: set[str] = set()
        tset: set[str] = set()
        for q in doc.get("questions", []):
            if q.get("topic"):
                tset.add(q["topic"])
            for rid in q.get("ruleIds", []) or []:
                rset.add(rid)
        theory_by_file[rel] = rset
        theory_topic_by_file[rel] = tset

    # 6. Knowledge cards
    kc_doc = json.loads((STRINGS_EN / "knowledge_cards.json").read_text(encoding="utf-8"))
    kc_by_topic: dict[str, list[str]] = {}
    for c in kc_doc.get("cards", []):
        kc_by_topic.setdefault(c["topic"], []).append(c["id"])

    def _fallback_dvsa_topic(rid: str) -> str:
        if rid in rule_to_dvsa:
            return rule_to_dvsa[rid]
        if rid.startswith("GB.OBS."):
            return "alertness"
        if rid.startswith("GB.MWY."):
            return "motorway_rules"
        if rid.startswith(("GB.VRU.", "GB.XNG.")) or rid == "GB.RBT.CYCLISTS":
            return "vulnerable_road_users"
        if rid.startswith("GB.HAZ."):
            return "hazard_awareness"
        if rid in ("GB.WX.LIGHTS_REDUCED_VIS", "GB.WX.FOG_LIGHTS_MISUSE"):
            return "safety_and_your_vehicle"
        if rid.startswith(("GB.GAP.", "GB.WX.")):
            return "safety_margins"
        if rid.startswith("GB.BUS."):
            return "other_types_of_vehicle"
        if rid.startswith("GB.TL.") or rid in ("GB.JCT.STOP_SIGN", "GB.SPD.ZONE_CHANGE"):
            return "road_and_traffic_signs"
        if rid == "GB.TEST.EMERGENCY_STOP":
            return "vehicle_handling"
        if rid == "GB.TEST.SHOW_ME_TELL_ME":
            return "safety_and_your_vehicle"
        return "rules_of_the_road"

    entries: dict[str, Any] = {}
    for rid in sorted(judged):
        dvsa_topic = _fallback_dvsa_topic(rid)
        # Rank theory files: exact ruleId match first, then matching dvsa_topic
        exact_files = [rel for rel, rset in theory_by_file.items() if rid in rset]
        topic_files = [
            rel
            for rel, tset in theory_topic_by_file.items()
            if dvsa_topic in tset and rel not in exact_files
        ]
        theory_sets = (exact_files + topic_files)[:3]

        sign_groups: list[str] = []
        for sid in rule_to_signs.get(rid, []):
            gid = sign_to_group.get(sid)
            if gid and gid not in sign_groups:
                sign_groups.append(gid)

        rev_sheet = rule_to_rev.get(rid, "content/revision/speed_and_space.md")
        if not (REPO_ROOT / rev_sheet).is_file():
            rev_sheet = "content/revision/speed_and_space.md"

        entries[rid] = {
            "lessonIds": rule_lessons.get(rid, [])[:4],
            "scenarioIds": rule_scenarios.get(rid, [])[:4],
            "theoryTopic": dvsa_topic,
            "theorySetFiles": theory_sets,
            "signGroupIds": sign_groups[:4],
            "flashcardIds": rule_to_fc.get(rid, [])[:4],
            "revisionSheet": rev_sheet,
            "knowledgeCardIds": kc_by_topic.get(dvsa_topic, [])[:3],
        }

    return {
        "faultToStudyFormatVersion": "0.1",
        "country": "GB",
        "rules": entries,
    }


def write_fault_to_study(path: Path = OUT_PATH) -> dict[str, Any]:
    data = build_fault_to_study()
    path.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
    return data


def main() -> None:
    data = write_fault_to_study()
    print(f"Wrote {OUT_PATH} for {len(data['rules'])} judged rules.")


if __name__ == "__main__":
    main()
