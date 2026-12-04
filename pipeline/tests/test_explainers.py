"""Tests for plain-English rule explainer cards (en and en-XA)."""

from __future__ import annotations

import json

from ltl_pipeline.readability import (
    check_text_readability,
    extract_glossary_abbreviations,
    load_banned_phrases,
)
from ltl_pipeline.schema import REPO_ROOT, validate_strings_file

EN_EXPLAINERS = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "explainers.json"
XA_EXPLAINERS = (
    REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "explainers.json"
)
GLOSSARY_JSON = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "glossary.json"

IMPLEMENTED_RULE_IDS = {
    "GB.SPD.OVER_LIMIT",
    "GB.VRU.PASS_CYCLIST",
    "GB.OBS.LANE_CHANGE",
    "GB.SIG.TIMELY",
    "GB.SIG.MISLEADING",
    "GB.POS.KEEP_LEFT",
    "GB.POS.DUAL_KEEP_LEFT",
    "GB.RBT.GIVE_WAY_RIGHT",
    "GB.RBT.APPROACH_LANE",
    "GB.RBT.STAY_IN_LANE",
    "GB.RBT.SIGNAL_APPROACH",
    "GB.RBT.SIGNAL_EXIT",
    "GB.RBT.MINI",
    "GB.RBT.WRONG_WAY",
    "GB.GAP.TWO_SECOND",
    "GB.TL.RED",
    "GB.TL.AMBER",
    "GB.TL.RED_AMBER",
    "GB.TL.ASL",
    "GB.JCT.GIVE_WAY",
    "GB.JCT.STOP_SIGN",
    "GB.SCH.SLOW",
    "GB.JCT.TURN_NEAR",
    "GB.JCT.TURN_FAR_GAP",
    "GB.XNG.ZEBRA",
    "GB.JCT.H2_PEDESTRIANS",
    "GB.XNG.ZIGZAG_OVERTAKE",
    "GB.JCT.BOX",
    "GB.VRU.PASS_PEDESTRIAN",
}

EN_TOPICS = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "rule_topics.json"
XA_TOPICS = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "rule_topics.json"


def test_every_implemented_rule_has_valid_explainer_card() -> None:
    en_data = validate_strings_file(EN_EXPLAINERS)
    xa_data = validate_strings_file(XA_EXPLAINERS)

    assert set(en_data["explainers"].keys()) >= IMPLEMENTED_RULE_IDS
    assert set(xa_data["explainers"].keys()) == set(en_data["explainers"].keys())

    glossary = json.loads(GLOSSARY_JSON.read_text(encoding="utf-8"))
    allowed_abbrevs = extract_glossary_abbreviations(glossary)
    banned = load_banned_phrases()

    for rid, card in en_data["explainers"].items():
        words = " ".join((card["rule"], card["why"], card["mistake"])).split()
        assert len(words) <= 60, f"{rid}: explainer has {len(words)} words (> 60)"
        assert "tip" in card and len(card["tip"].split()) <= 20, f"{rid}: tip missing or > 20 words"
        sev = card.get("severityNotes", {})
        assert set(sev.keys()) == {"minor", "serious"}, f"{rid}: severityNotes keys invalid"
        for field in ("rule", "why", "mistake", "tip"):
            errs = check_text_readability(
                card[field],
                context=f"explainers.{rid}.{field}",
                banned_phrases=banned,
                allowed_abbrevs=allowed_abbrevs,
            )
            assert errs == [], f"Readability errors in {rid}.{field}: {errs}"
        for sk in ("minor", "serious"):
            errs = check_text_readability(
                sev[sk],
                context=f"explainers.{rid}.severityNotes.{sk}",
                banned_phrases=banned,
                allowed_abbrevs=allowed_abbrevs,
            )
            assert errs == [], f"Readability errors in {rid}.severityNotes.{sk}: {errs}"


def test_rule_topics_covers_every_implemented_rule_once() -> None:
    en_topics = validate_strings_file(EN_TOPICS)
    xa_topics = validate_strings_file(XA_TOPICS)
    topics = en_topics["topics"]
    assert 8 <= len(topics) <= 10
    assert len(xa_topics["topics"]) == len(topics)

    seen: list[str] = []
    for t in topics:
        assert len(t["title"].split()) <= 3, f"Topic title too long: {t['title']}"
        seen.extend(t["ruleIds"])
    assert len(seen) == len(set(seen)), "Duplicate rule IDs in rule_topics.json"
    assert set(seen) == IMPLEMENTED_RULE_IDS


def test_help_pages_and_store_screenshots() -> None:
    en_help = validate_strings_file(
        REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "help.json"
    )
    xa_help = validate_strings_file(
        REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "help.json"
    )
    assert len(en_help["pages"]) == 5
    assert len(xa_help["pages"]) == 5
    for p in en_help["pages"]:
        assert len(p["body"].split()) <= 60, f"help page {p['id']} > 60 words"

    shots_path = REPO_ROOT / "content" / "store" / "screenshots.json"
    shots = json.loads(shots_path.read_text(encoding="utf-8"))["shots"]
    assert 8 <= len(shots) <= 10
    for s in shots:
        assert len(s["caption"].split()) <= 8, f"shot {s['id']} caption > 8 words"

    en_judging = validate_strings_file(
        REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "judging.json"
    )
    xa_judging = validate_strings_file(
        REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "judging.json"
    )
    assert len(en_judging["cards"]) == 6
    assert len(xa_judging["cards"]) == 6
    for c in en_judging["cards"]:
        assert len(c["body"].split()) <= 50, f"judging card {c['id']} > 50 words"
