"""Tests for R114: richer HC keyword index, UI keys, scoring vectors, and Stage 0 wording."""

from __future__ import annotations

import json

from ltl_pipeline.schema import REPO_ROOT

HC_HUB = REPO_ROOT / "content" / "countries" / "gb" / "hc_hub.json"
HC_HUB_XA = REPO_ROOT / "content" / "countries" / "gb" / "hc_hub.en-XA.json"
HC_RULES = REPO_ROOT / "content" / "countries" / "gb" / "hc_rules.json"
UI_EN = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "ui.json"
UI_XA = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "ui.json"
SCORING_VECTORS = REPO_ROOT / "content" / "hazard" / "vectors" / "scoring_vectors.json"
RHYTHM_VECTORS = REPO_ROOT / "content" / "hazard" / "vectors" / "rhythm_vectors.json"
PED_FIXTURE = REPO_ROOT / "content" / "fixtures" / "rules" / "GB.VRU.PASS_PEDESTRIAN.json"
PED_PENDING = (
    REPO_ROOT / "content" / "fixtures" / "rules" / "pending" / "GB.VRU.PASS_PEDESTRIAN_MAP.json"
)
LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"


def test_r114_1_hc_index_has_at_least_35_topics_and_valid_rules() -> None:
    hub = json.loads(HC_HUB.read_text(encoding="utf-8"))
    hub_xa = json.loads(HC_HUB_XA.read_text(encoding="utf-8"))
    valid_nums = {
        r["number"] for r in json.loads(HC_RULES.read_text(encoding="utf-8"))["rules"]
    }
    filter_ids = {f["id"] for f in hub["indexFilters"]}
    topics = hub["indexSubEntries"]
    assert len(topics) >= 35
    assert len(hub_xa["indexSubEntries"]) == len(topics)
    for g in topics:
        assert g["filter"] in filter_ids
        assert g["entries"]
        for e in g["entries"]:
            assert e["rules"]
            for n in e["rules"]:
                assert n in valid_nums


def test_r114_2_missing_ui_keys_present_and_short_advice() -> None:
    en = json.loads(UI_EN.read_text(encoding="utf-8"))["entries"]
    xa = json.loads(UI_XA.read_text(encoding="utf-8"))["entries"]
    keys = [
        "hazard.hub.coming_soon",
        "hazard.hub.advice_short",
        "hc.hub.get_started",
        "hc.index.filter",
        "result.get_help_text",
        "result.btn.highway_code",
    ]
    for k in keys:
        assert k in en
        assert k in xa
    assert len(en["hazard.hub.advice_short"]) <= 14


def test_r114_3_and_4_scoring_vectors_and_pedestrian_fixtures() -> None:
    sv = json.loads(SCORING_VECTORS.read_text(encoding="utf-8"))["vectors"]
    spam = next(v for v in sv if v["id"] == "spam_too_many_taps_0pts")
    assert len(spam["taps"]) >= 11
    assert spam["expectedPoints"] == 0

    rv = json.loads(RHYTHM_VECTORS.read_text(encoding="utf-8"))["vectors"]
    assert len(rv) >= 2

    pend = json.loads(PED_PENDING.read_text(encoding="utf-8"))["drives"]
    pend_ids = {d["id"] for d in pend}
    assert "pass_crossing_side_road_ahead" in pend_ids
    assert "pass_standing_at_kerb" in pend_ids
    walk = next(d for d in pend if d["id"] == "pass_walking_on_pavement")
    assert walk["environment"]["roadHalfWidthM"] == 3.5


def test_r114_5_stage_0_lessons_speed_only_wording() -> None:
    for fname in (
        "00-try-the-controls.json",
        "01-keep-left-controls.json",
        "02-moving-off-msm.json",
        "03-speed-limits.json",
    ):
        d = json.loads((LESSONS_DIR / fname).read_text(encoding="utf-8"))
        assert any("only your speed" in b.lower() for b in d["learnCard"]["blocks"]), fname
        for sc in d["scenarios"]:
            goal = sc["goal"].lower()
            assert "keep" not in goal and "signal" not in goal, f"{sc['id']}: {sc['goal']}"
