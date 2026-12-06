"""Tests for R84.1-R84.5: car controls, feedback, fault-to-study, and test starts."""

from __future__ import annotations

import json

import yaml

from ltl_pipeline.car_icons import CAR_CONTROLS, MANIFEST_PATH
from ltl_pipeline.fault_to_study import (
    LESSONS_DIR,
    SCENARIOS_DIR,
    SIGN_GROUPS_PATH,
    STRINGS_EN,
)
from ltl_pipeline.fault_to_study import (
    OUT_PATH as FTS_PATH,
)
from ltl_pipeline.rule_status import scan_implemented_rules
from ltl_pipeline.schema import REPO_ROOT
from ltl_pipeline.test_centre_starts import EXAMINER_PATH
from ltl_pipeline.test_centre_starts import OUT_PATH as TCS_PATH
from ltl_pipeline.virtual_routes import MOCK_TEST_PACKS, ROUTES_DIR


def test_car_controls_spec_and_icons() -> None:
    spec = REPO_ROOT / "docs" / "specs" / "car-controls-panel.md"
    assert spec.is_file()
    spec_txt = spec.read_text(encoding="utf-8")

    manifest = json.loads(MANIFEST_PATH.read_text(encoding="utf-8"))
    assert manifest["sizePx"] == 128
    by_id = {c["id"]: c for c in manifest["controls"]}
    for cid, _, _ in CAR_CONTROLS:
        assert cid in spec_txt
        assert cid in by_id
        assert (REPO_ROOT / by_id[cid]["svg"]).is_file()
        assert (REPO_ROOT / by_id[cid]["png"]).is_file()


def test_examiner_feedback_templates_all_categories() -> None:
    tm = yaml.safe_load(
        (REPO_ROOT / "content" / "countries" / "gb" / "test_marking.yaml").read_text(
            encoding="utf-8"
        )
    )
    ft = json.loads(
        (REPO_ROOT / "content" / "virtual_test" / "feedback_templates.json").read_text(
            encoding="utf-8"
        )
    )
    ft_xa = json.loads(
        (REPO_ROOT / "content" / "virtual_test" / "en-XA" / "feedback_templates.json").read_text(
            encoding="utf-8"
        )
    )
    cats = ft["categories"]
    for rid, entry in tm["rules"].items():
        cat = entry["category"]
        assert cat in cats, f"{rid} category {cat} missing from feedback_templates.json"
        assert cat in ft_xa["categories"]
        assert cats[cat]["label"] == entry["label"]
        for sev in ("driving", "serious"):
            lines = cats[cat][sev]
            assert len(lines) == 2
            for line in lines:
                assert len(line.split()) <= 25


def test_fault_to_study_covers_every_judged_rule_and_valid_refs() -> None:
    fts = json.loads(FTS_PATH.read_text(encoding="utf-8"))["rules"]
    judged = set(scan_implemented_rules().keys())
    for rid in judged:
        assert rid in fts, f"Implemented rule {rid} missing from fault_to_study.json"

    valid_lessons = {
        str(json.loads(p.read_text(encoding="utf-8")).get("lessonId") or p.stem)
        for p in LESSONS_DIR.glob("*.json")
        if p.name != "progression.json"
    }
    valid_scenarios = {
        str(json.loads(p.read_text(encoding="utf-8")).get("scenarioId") or p.stem)
        for p in SCENARIOS_DIR.glob("*.json")
    }
    valid_sg = {g["id"] for g in json.loads(SIGN_GROUPS_PATH.read_text(encoding="utf-8"))["groups"]}
    valid_fc = {
        c["id"]
        for c in json.loads((STRINGS_EN / "flashcards.json").read_text(encoding="utf-8"))["cards"]
    }
    valid_kc = {
        c["id"]
        for c in json.loads((STRINGS_EN / "knowledge_cards.json").read_text(encoding="utf-8"))[
            "cards"
        ]
    }

    for rid, entry in fts.items():
        for lid in entry["lessonIds"]:
            assert lid in valid_lessons, f"{rid} unknown lessonId {lid}"
        for sid in entry["scenarioIds"]:
            assert sid in valid_scenarios, f"{rid} unknown scenarioId {sid}"
        for tf in entry["theorySetFiles"]:
            assert (REPO_ROOT / tf).is_file(), f"{rid} missing {tf}"
        for gid in entry["signGroupIds"]:
            assert gid in valid_sg, f"{rid} unknown signGroupId {gid}"
        for fid in entry["flashcardIds"]:
            assert fid in valid_fc, f"{rid} unknown flashcardId {fid}"
        assert (REPO_ROOT / entry["revisionSheet"]).is_file(), f"{rid} missing revisionSheet"
        for kcid in entry["knowledgeCardIds"]:
            assert kcid in valid_kc, f"{rid} unknown knowledgeCardId {kcid}"


def test_test_centre_starts_tied_to_routes_and_voice() -> None:
    tcs = json.loads(TCS_PATH.read_text(encoding="utf-8"))["routes"]
    ex_entries = json.loads(EXAMINER_PATH.read_text(encoding="utf-8"))["entries"]
    voice_dir = REPO_ROOT / "content" / "audio" / "voice" / "en"

    for pack in MOCK_TEST_PACKS:
        for n in (1, 2, 3):
            rid = f"{pack}_{n}"
            assert rid in tcs
            vr = json.loads((ROUTES_DIR / f"{rid}.json").read_text(encoding="utf-8"))
            assert tcs[rid]["startLinkId"] == vr["links"][0]["linkId"]
            assert 1 <= len(tcs[rid]["sequence"]) <= 3
            for item in tcs[rid]["sequence"]:
                lid = item["lineId"]
                assert lid in ex_entries
                assert len(ex_entries[lid].split()) <= 14
                assert (voice_dir / f"{lid}.wav").is_file()
