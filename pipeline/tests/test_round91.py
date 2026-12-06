"""Tests for Round 91 deliverables (R91.1-R91.5)."""

from __future__ import annotations

import json

from ltl_pipeline.schema import REPO_ROOT


def test_hazard_guide_and_intro_diagrams_r91_1() -> None:
    doc = json.loads(
        (REPO_ROOT / "content" / "hazard" / "guide" / "hazard_types.json").read_text(
            encoding="utf-8"
        )
    )
    assert len(doc["introCards"]) == 5
    for c in doc["introCards"]:
        assert (REPO_ROOT / c["diagram"]).is_file()
        assert (REPO_ROOT / c["diagram"]).with_suffix(".svg").is_file()
    assert len(doc["hazardTypes"]) == 12
    for ht in doc["hazardTypes"]:
        assert len(ht["earlySigns"]) == 3
        assert len(ht["actions"]) == 3
        assert len(ht["whatItLooksLike"].split()) <= 30


def test_tutorial_clips_and_round3_clips_r91_2_and_r91_4() -> None:
    tuts = sorted((REPO_ROOT / "content" / "hazard" / "guide").glob("tut_*.json"))
    assert len(tuts) == 12
    for tp in tuts:
        d = json.loads(tp.read_text(encoding="utf-8"))
        assert d["kind"] == "tutorial"
        assert 8 <= d["durationS"] <= 12
        assert d["hazards"][0].get("actorId") and d["hazards"][0].get("hint")

    all_hz = sorted((REPO_ROOT / "content" / "hazard").glob("hz_*.json"))
    assert len(all_hz) >= 34
    r3_names = (
        "night_pedestrian_parked", "rain_side_road_van", "dusk_cyclist_puddle",
        "night_bus_and_ped", "fog_oncoming_headlights", "rain_tractor_mud",
        "fog_tailback_slow_build", "night_blind_bend_cyclist", "dusk_horse_rider",
        "night_rain_double_hazard",
    )
    # R91.4 clips: their numbers (15-24) overlap R81's clips, which have other names.
    r3 = [p for p in all_hz if any(p.stem.endswith(n) for n in r3_names)]
    assert len(r3) == 10
    for p in r3:
        d = json.loads(p.read_text(encoding="utf-8"))
        assert "conditions" in d
        assert d["hazards"][0].get("actorId") and d["hazards"][0].get("hint")


def test_hazard_voice_lines_r91_3() -> None:
    v = json.loads(
        (REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "voice.json").read_text(
            encoding="utf-8"
        )
    )["entries"]
    hz_keys = [k for k in v if k.startswith("voice.hazard.")]
    assert len(hz_keys) >= 36


def test_mock_theory_sets_16_to_20_r91_5() -> None:
    tests_dir = REPO_ROOT / "content" / "quizzes" / "gb" / "tests"
    for n in range(16, 21):
        en_p = tests_dir / f"set-{n:02d}.json"
        xa_p = tests_dir / "en-XA" / f"set-{n:02d}.json"
        assert en_p.is_file() and xa_p.is_file()
        doc = json.loads(en_p.read_text(encoding="utf-8"))
        assert len(doc["questions"]) == 50
        assert len(json.loads(xa_p.read_text(encoding="utf-8"))["questions"]) == 50
