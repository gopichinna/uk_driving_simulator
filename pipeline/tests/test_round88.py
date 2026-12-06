"""Tests for Round 88: route events, mock test audit, 8 stage tests, tips/hints, and bridges."""

from __future__ import annotations

import json

from ltl_pipeline.schema import REPO_ROOT

LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
SCENARIOS_DIR = REPO_ROOT / "content" / "scenarios" / "gb"
UI_EN = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "ui.json"
UI_XA = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "ui.json"


def test_mock_test_scenarios_have_route_events_r88_1() -> None:
    for sc_id in (
        "s8_19_mock_test",
        "s8_30_suburb_mock",
        "s8_30_rural_mock",
        "s8_31_coventry_mock_satnav",
        "s8_48_mock_b_ring_lap",
        "s8_50_mock_c_bham_city",
    ):
        doc = json.loads((SCENARIOS_DIR / f"{sc_id}.json").read_text(encoding="utf-8"))
        route_evs = [e for e in doc["events"] if e.get("type") == "route"]
        assert len(route_evs) == 1, f"{sc_id} missing route event"
        rid = route_evs[0]["routeId"]
        assert (REPO_ROOT / "content" / "virtual_test" / "routes" / f"{rid}.json").is_file()


def test_mock_test_lessons_match_dvsa_r88_2() -> None:
    for fname in (
        "19-mock-driving-test.json",
        "20-roads-near-test-centre.json",
        "30-mock-test-suburb-rural.json",
        "31-mock-test-coventry.json",
        "48-mock-test-b.json",
        "50-mock-test-c-birmingham.json",
    ):
        ld = json.loads((LESSONS_DIR / fname).read_text(encoding="utf-8"))
        assert 8 <= ld["estimatedMinutes"] <= 15
        assert ld.get("showMeTellMe") is True
        assert ld.get("emergencyStop") is True
        for sc in ld["scenarios"]:
            assert sc["passCriteria"] == {"maxMinor": 15, "maxSerious": 0}


def test_eight_stage_tests_and_quizzes_r88_3() -> None:
    prog = json.loads((LESSONS_DIR / "progression.json").read_text(encoding="utf-8"))
    for s in range(8):
        order = 53 + s
        lf = LESSONS_DIR / f"{order}-stage-{s}-test.json"
        assert lf.is_file()
        qf = LESSONS_DIR / "stage_tests" / f"stage_{s}_quiz.json"
        assert qf.is_file()
        qdoc = json.loads(qf.read_text(encoding="utf-8"))
        assert len(qdoc["questions"]) == 10
        st_entry = next(x for x in prog["stages"] if x["stage"] == s)
        assert st_entry.get("stageTestId") == f"gb-s{s}-{order}-stage-test"


def test_loading_tips_and_hints_r88_4() -> None:
    en = json.loads(UI_EN.read_text(encoding="utf-8"))["entries"]
    xa = json.loads(UI_XA.read_text(encoding="utf-8"))["entries"]
    for i in range(1, 21):
        k = f"loading.tip.{i}"
        assert k in en and k in xa
        assert len(en[k].split()) <= 18, k
    for h in ("signs", "hazard", "flashcards", "highway_code", "review"):
        assert f"hint.{h}" in en and f"hint.{h}" in xa
        assert f"a11y.hint.{h}" in en and f"a11y.hint.{h}" in xa


def test_bridging_scenarios_exist_r88_5() -> None:
    for sc_id in (
        "s2_10_box_bridge_b",
        "s3_11_rbt_bridge_b",
        "s4_16_gap_bridge_b",
        "s6_24_mwy_bridge_b",
    ):
        assert (SCENARIOS_DIR / f"{sc_id}.json").is_file()
