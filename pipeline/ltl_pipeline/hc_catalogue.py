"""Build and validate the GB Highway Code catalogue (R80.1) and coverage stats (R80.2)."""

from __future__ import annotations

import json
import re
from pathlib import Path
from typing import Any

import jsonschema
import yaml

from ltl_pipeline.hc_catalogue_data_part1 import HC_RULES_PART1
from ltl_pipeline.hc_catalogue_data_part2 import HC_ANNEXES, HC_RULES_PART2
from ltl_pipeline.rule_diagrams import RULE_DIAGRAM_BY_NUMBER
from ltl_pipeline.rule_status import scan_implemented_rules

REPO_ROOT = Path(__file__).resolve().parents[2]
HC_RULES_PATH = REPO_ROOT / "content" / "countries" / "gb" / "hc_rules.json"
HC_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "hc_rules.v0.schema.json"
RULES_YAML_PATH = REPO_ROOT / "content" / "countries" / "gb" / "rules.yaml"
SIGNS_JSON_PATH = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
THEORY_DIR = REPO_ROOT / "content" / "theory"
QUIZ_TESTS_DIR = REPO_ROOT / "content" / "quizzes" / "gb" / "tests"
KNOWLEDGE_CARDS_PATH = (
    REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "knowledge_cards.json"
)

# Exact GOV.UK section titles and page slugs verified against gov.uk/guidance/the-highway-code
SECTION_RANGES: list[tuple[int, int, str, str]] = [
    (1, 35, "Rules for pedestrians (1 to 35)", "rules-for-pedestrians-1-to-35"),
    (
        36,
        46,
        "Rules for users of powered wheelchairs and mobility scooters (36 to 46)",
        "rules-for-users-of-powered-wheelchairs-and-mobility-scooters-36-to-46",
    ),
    (47, 58, "Rules about animals (47 to 58)", "rules-about-animals-47-to-58"),
    (59, 82, "Rules for cyclists (59 to 82)", "rules-for-cyclists-59-to-82"),
    (83, 88, "Rules for motorcyclists (83 to 88)", "rules-for-motorcyclists-83-to-88"),
    (
        89,
        102,
        "Rules for drivers and motorcyclists (89 to 102)",
        "rules-for-drivers-and-motorcyclists-89-to-102",
    ),
    (
        103,
        158,
        "General rules, techniques and advice for all drivers and riders (103 to 158)",
        "general-rules-techniques-and-advice-for-all-drivers-and-riders-103-to-158",
    ),
    (159, 203, "Using the road (159 to 203)", "using-the-road-159-to-203"),
    (
        204,
        225,
        "Road users requiring extra care (204 to 225)",
        "road-users-requiring-extra-care-204-to-225",
    ),
    (
        226,
        237,
        "Driving in adverse weather conditions (226 to 237)",
        "driving-in-adverse-weather-conditions-226-to-237",
    ),
    (238, 252, "Waiting and parking (238 to 252)", "waiting-and-parking-238-to-252"),
    (253, 274, "Motorways (253 to 274)", "motorways-253-to-273"),
    (275, 287, "Breakdowns and incidents (275 to 287)", "breakdowns-and-incidents-274-to-287"),
    (
        288,
        307,
        "Road works, level crossings and tramways (288 to 307)",
        "road-works-level-crossings-and-tramways-288-to-307",
    ),
]

# Rules that are purely personal guidance for pedestrians, scooter users, horse riders,
# cyclists, or motorcyclists (except where drivers must know them or they are in theory).
NON_CAR_ONLY_RULES: set[int] = (
    set(range(1, 6))
    | set(range(7, 18))
    | set(range(20, 36))
    | set(range(36, 41))
    | set(range(42, 47))
    | set(range(48, 59))
    | set(range(59, 61))
    | set(range(62, 64))
    | set(range(66, 69))
    | {70, 72, 74, 75, 77, 78, 79, 80, 81, 82}
    | set(range(83, 89))
)


def _section_for_rule(number: int) -> tuple[str, str]:
    for lo, hi, title, slug in SECTION_RANGES:
        if lo <= number <= hi:
            return title, slug
    raise ValueError(f"Rule number out of range: {number}")


def _scan_rule_mappings() -> tuple[
    dict[int, list[str]], set[str], dict[int, list[str]], dict[int, int]
]:
    impl_rules = set(scan_implemented_rules().keys())
    rules_doc = yaml.safe_load(RULES_YAML_PATH.read_text(encoding="utf-8"))
    hc_to_app: dict[int, list[str]] = {}
    for entry in rules_doc.get("rules", []):
        rid = entry["id"]
        for raw_num in entry.get("source", {}).get("rules", []):
            m = re.match(r"^(\d+)", str(raw_num).strip())
            if m:
                n = int(m.group(1))
                if 1 <= n <= 307 and rid not in hc_to_app.get(n, []):
                    hc_to_app.setdefault(n, []).append(rid)

    signs_doc = json.loads(SIGNS_JSON_PATH.read_text(encoding="utf-8"))
    signs_list = signs_doc.get("signs", signs_doc) if isinstance(signs_doc, dict) else signs_doc
    hc_to_signs: dict[int, list[str]] = {}
    for s in signs_list:
        sid = s["id"]
        hc_ref = str(s.get("hcRule", "") or "")
        for m in re.findall(r"\b(\d{1,3})\b", hc_ref):
            n = int(m)
            if 1 <= n <= 307 and sid not in hc_to_signs.get(n, []):
                hc_to_signs.setdefault(n, []).append(sid)

    hc_theory_counts: dict[int, int] = {}
    for p in sorted(list(THEORY_DIR.glob("*.json")) + list(QUIZ_TESTS_DIR.glob("*.json"))):
        data = json.loads(p.read_text(encoding="utf-8"))
        qs = data.get("questions", data) if isinstance(data, dict) else data
        for q in qs:
            nums_in_q: set[int] = set()
            for key in ("hcRule", "hcRules", "ruleRef", "sourceRule"):
                val = q.get(key)
                if val:
                    for m in re.findall(r"\b(\d{1,3})\b", str(val)):
                        n = int(m)
                        if 1 <= n <= 307:
                            nums_in_q.add(n)
            for n in nums_in_q:
                hc_theory_counts[n] = hc_theory_counts.get(n, 0) + 1

    return hc_to_app, impl_rules, hc_to_signs, hc_theory_counts


def build_hc_catalogue() -> dict[str, Any]:
    """Assemble the complete 307-rule + 8-annex Highway Code catalogue."""
    hc_to_app, impl_rules, hc_to_signs, hc_theory_counts = _scan_rule_mappings()

    kc_rules: set[int] = set()
    if KNOWLEDGE_CARDS_PATH.is_file():
        kc_doc = json.loads(KNOWLEDGE_CARDS_PATH.read_text(encoding="utf-8"))
        for card in kc_doc.get("cards", []):
            for m in re.findall(r"(?<!Annex )\b(\d{1,3})\b", str(card.get("hcRule", ""))):
                n = int(m)
                if 1 <= n <= 307:
                    kc_rules.add(n)

    raw_rows = HC_RULES_PART1 + HC_RULES_PART2
    rules_out: list[dict[str, Any]] = []
    for number, force, topic, title, summary in raw_rows:
        sec_title, slug = _section_for_rule(number)
        app_ids = sorted(hc_to_app.get(number, []))
        sign_ids = sorted(hc_to_signs.get(number, []))
        if any(rid in impl_rules for rid in app_ids):
            status = "driven"
        elif app_ids or sign_ids or number in kc_rules:
            status = "taught"
        elif hc_theory_counts.get(number, 0) > 0 or number not in NON_CAR_ONLY_RULES:
            status = "theory_only"
        else:
            status = "none"

        entry: dict[str, Any] = {
            "number": number,
            "section": sec_title,
            "title": title,
            "force": force,
            "summary": summary,
            "topic": topic,
            "url": f"https://www.gov.uk/guidance/the-highway-code/{slug}#rule{number}",
            "appRuleIds": app_ids,
            "signIds": sign_ids,
            "status": status,
        }
        if number in RULE_DIAGRAM_BY_NUMBER:
            entry["diagram"] = RULE_DIAGRAM_BY_NUMBER[number]
        rules_out.append(entry)

    annexes_out: list[dict[str, Any]] = []
    for aid, section, topic, url, title, summary in HC_ANNEXES:
        annexes_out.append(
            {
                "id": aid,
                "section": section,
                "title": title,
                "summary": summary,
                "topic": topic,
                "url": url,
                "status": "taught",
            }
        )

    return {
        "schemaVersion": "0.1",
        "country": "GB",
        "sourceUrl": "https://www.gov.uk/guidance/the-highway-code",
        "rules": rules_out,
        "annexes": annexes_out,
    }


def write_hc_catalogue(path: Path = HC_RULES_PATH) -> dict[str, Any]:
    """Generate and validate content/countries/gb/hc_rules.json."""
    data = build_hc_catalogue()
    schema = json.loads(HC_SCHEMA_PATH.read_text(encoding="utf-8"))
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    path.write_text(json.dumps(data, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    return data


def main() -> None:
    data = write_hc_catalogue()
    from collections import Counter

    counts = Counter(r["status"] for r in data["rules"])
    print(f"Wrote {HC_RULES_PATH}: {len(data['rules'])} rules, {len(data['annexes'])} annexes")
    print("Status counts:", dict(sorted(counts.items())))


if __name__ == "__main__":
    main()
