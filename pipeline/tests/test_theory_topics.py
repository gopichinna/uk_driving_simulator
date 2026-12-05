"""Tests for Round 60 content/theory/ 10-question topic sets."""

from __future__ import annotations

import json

from ltl_pipeline.readability import (
    check_text_readability,
    extract_glossary_abbreviations,
    load_banned_phrases,
)
from ltl_pipeline.schema import REPO_ROOT

THEORY_DIR = REPO_ROOT / "content" / "theory"
GLOSSARY_JSON = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "glossary.json"

EXPECTED_SETS = {
    "signalled_crossings",
    "bus_and_cycle_lanes",
    "speed_limits_and_zones",
    "dual_carriageways",
    "mini_roundabouts",
    "motorways",
    "roundabout_lanes_and_signals",
    "signals_and_signs",
    "school_zones_and_pedestrians",
    "weather_and_night_driving",
    "warning_signs",
    "regulatory_signs",
    "road_markings",
    "junction_priority",
    "vulnerable_road_users",
}


def test_five_ten_question_theory_sets() -> None:
    glossary = json.loads(GLOSSARY_JSON.read_text(encoding="utf-8"))
    allowed = extract_glossary_abbreviations(glossary)
    banned = load_banned_phrases()

    for slug in EXPECTED_SETS:
        en_path = THEORY_DIR / f"{slug}.json"
        xa_path = THEORY_DIR / "en-XA" / f"{slug}.json"
        assert en_path.is_file() and xa_path.is_file()
        doc = json.loads(en_path.read_text(encoding="utf-8"))
        assert len(doc["questions"]) == 10
        for q in doc["questions"]:
            assert len(q["options"]) == 4
            assert 0 <= q["answer"] <= 3
            assert q["ruleIds"] and q["hcRule"]
            for txt in (q["question"], q["reason"], *q["options"]):
                errs = check_text_readability(
                    txt, context=f"{slug}.{q['id']}", banned_phrases=banned, allowed_abbrevs=allowed
                )
                assert errs == [], f"Readability error in {slug}/{q['id']}: {errs}"
