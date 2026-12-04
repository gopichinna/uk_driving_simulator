"""Tests for Stages 0-2 GB lesson files."""

from __future__ import annotations

import json

import yaml

from ltl_pipeline.readability import (
    check_text_readability,
    extract_glossary_abbreviations,
    load_banned_phrases,
)
from ltl_pipeline.schema import REPO_ROOT, validate_lesson_file

LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
RULES_YAML = REPO_ROOT / "content" / "countries" / "gb" / "rules.yaml"
GLOSSARY_JSON = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "glossary.json"

ALLOWED_COURSE_ANCHORS: dict[str, set[str]] = {
    "town": {
        "crossroads_signals",
        "tjunction_north",
        "tjunction_south",
        "zebra",
        "box_junction",
        "school_street",
        "start",
    },
    "roundabout": {"start"},
    "two_lane_roundabout": {"start"},
    "dual_carriageway": {"start"},
    "wolverhampton": {"start"},
    "wolverhampton-test-area": {"start"},
    "motorway": {"start", "join", "leave"},
    "suburb_practice": {"start", "join"},
    "rural_practice": {"start", "join"},
    "ring_road_practice": {"start"},
    "coventry": {"start"},
    "queslett_roundabout": {"start"},
}


def test_lessons_validate_and_match_constraints() -> None:
    lesson_files = sorted(LESSONS_DIR.glob("[0-9][0-9]-*.json"))
    assert len(lesson_files) == 41

    rules_data = yaml.safe_load(RULES_YAML.read_text(encoding="utf-8"))
    valid_rule_ids = {r["id"] for r in rules_data["rules"]}
    glossary_data = json.loads(GLOSSARY_JSON.read_text(encoding="utf-8"))
    allowed_abbrevs = extract_glossary_abbreviations(glossary_data)
    banned = load_banned_phrases()

    free_orders: list[int] = []
    all_orders: list[int] = []

    for lf in lesson_files:
        lesson = validate_lesson_file(lf)
        all_orders.append(lesson["order"])
        if lesson["freeTier"]:
            free_orders.append(lesson["order"])

        for rid in lesson["learnCard"]["ruleIds"]:
            assert rid in valid_rule_ids, f"{lf.name}: unknown ruleId {rid}"

        diagram_rel = lesson["learnCard"].get("diagram")
        assert diagram_rel, f"{lf.name}: missing learnCard.diagram"
        diagram_png = REPO_ROOT / diagram_rel
        diagram_svg = diagram_png.with_suffix(".svg")
        assert diagram_png.is_file(), f"Missing diagram PNG: {diagram_png}"
        assert diagram_svg.is_file(), f"Missing diagram SVG: {diagram_svg}"

        for idx, block in enumerate(lesson["learnCard"]["blocks"]):
            errs = check_text_readability(
                block,
                context=f"{lf.name}.learnCard[{idx}]",
                banned_phrases=banned,
                allowed_abbrevs=allowed_abbrevs,
            )
            assert errs == [], f"Readability errors in {lf.name}: {errs}"

        for sc in lesson["scenarios"]:
            course = sc["course"]
            anchor = sc["anchor"]
            assert anchor in ALLOWED_COURSE_ANCHORS[course], (
                f"{lf.name}/{sc['id']}: invalid pair ({course}, {anchor})"
            )
            for rid in sc["rulesJudged"]:
                assert rid in valid_rule_ids, f"{lf.name}/{sc['id']}: unknown rule {rid}"

    assert sorted(all_orders) == list(range(1, 42))
    assert sorted(free_orders) == [1, 2, 3]


def test_every_lesson_has_short_learn_card() -> None:
    """R55.5: every lesson learnCard has <= 5 bullets and each bullet <= 22 words."""
    for lf in sorted(LESSONS_DIR.glob("[0-9][0-9]-*.json")):
        lesson = json.loads(lf.read_text(encoding="utf-8"))
        blocks = lesson["learnCard"]["blocks"]
        assert len(blocks) <= 5, f"{lf.name}: learnCard has {len(blocks)} bullets (> 5)"
        for idx, bullet in enumerate(blocks):
            w = len(bullet.split())
            assert w <= 22, f"{lf.name}: bullet {idx} has {w} words (> 22)"


def test_every_lesson_has_menu_metadata_and_variant_labels() -> None:
    """R56.3 & R56.4: lesson difficulty, estimatedMinutes, summary <= 14w; variant label/blurb."""
    for lf in sorted(LESSONS_DIR.glob("[0-9][0-9]-*.json")):
        lesson = json.loads(lf.read_text(encoding="utf-8"))
        assert lesson.get("difficulty") in (1, 2, 3), f"{lf.name}: missing/bad difficulty"
        assert isinstance(lesson.get("estimatedMinutes"), int) and lesson["estimatedMinutes"] >= 1
        summary = lesson.get("summary", "")
        assert summary and len(summary.split()) <= 14, f"{lf.name}: summary > 14 words: {summary}"
        for v in lesson.get("variants", []):
            label = v.get("label", "")
            blurb = v.get("blurb", "")
            assert label and len(label.split()) <= 3, f"{lf.name}/{v['id']}: label > 3 words"
            assert blurb and len(blurb.split()) <= 12, f"{lf.name}/{v['id']}: blurb > 12 words"


def test_lesson_string_keys_and_fallbacks_match() -> None:
    """R57.4: every lesson has titleKey + learnCard.blockKeys matching strings/en/lessons.json."""
    from ltl_pipeline.schema import validate_strings_file

    en_lessons = validate_strings_file(
        REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "lessons.json"
    )["entries"]
    xa_lessons = validate_strings_file(
        REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "lessons.json"
    )["entries"]
    assert set(xa_lessons.keys()) == set(en_lessons.keys())

    for lf in sorted(LESSONS_DIR.glob("[0-9][0-9]-*.json")):
        lesson = json.loads(lf.read_text(encoding="utf-8"))
        tkey = lesson.get("titleKey")
        assert tkey and en_lessons.get(tkey) == lesson["title"], f"{lf.name}: titleKey mismatch"
        bkeys = lesson["learnCard"].get("blockKeys", [])
        blocks = lesson["learnCard"]["blocks"]
        assert len(bkeys) == len(blocks), f"{lf.name}: blockKeys length mismatch"
        for k, txt in zip(bkeys, blocks):
            assert en_lessons.get(k) == txt, f"{lf.name}: blockKey {k} mismatch"
