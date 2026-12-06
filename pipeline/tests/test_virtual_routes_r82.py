"""Tests for R82.1-R82.5: virtual test routes, SMTM diagrams, DL25 categories, and coach voice."""

from __future__ import annotations

import json

import jsonschema
import yaml

from ltl_pipeline.lap_routes import verify_lap_connectivity
from ltl_pipeline.schema import REPO_ROOT
from ltl_pipeline.smtm_diagrams import DIAGRAMS_DIR, SMTM_PATH
from ltl_pipeline.virtual_routes import (
    CITIES_DIR,
    EXAMINER_PATH,
    MOCK_TEST_PACKS,
    ROUTE_SCHEMA_PATH,
    ROUTES_DIR,
    SATNAV_PATH,
    SIGNS_AUDIT_MD,
)


def test_virtual_routes_valid_connected_and_8_to_15_minutes() -> None:
    schema = json.loads(ROUTE_SCHEMA_PATH.read_text(encoding="utf-8"))
    examiner_keys = set(json.loads(EXAMINER_PATH.read_text(encoding="utf-8"))["entries"].keys())
    satnav_keys = set(json.loads(SATNAV_PATH.read_text(encoding="utf-8"))["entries"].keys())

    assert SIGNS_AUDIT_MD.is_file()
    for pack in MOCK_TEST_PACKS:
        rp = json.loads((CITIES_DIR / pack / "roadpack.json").read_text(encoding="utf-8"))
        links_by_id = {lk["id"]: lk for lk in rp["links"]}
        for n in (1, 2, 3):
            p = ROUTES_DIR / f"{pack}_{n}.json"
            assert p.is_file(), f"Missing {p}"
            vr = json.loads(p.read_text(encoding="utf-8"))
            jsonschema.validate(
                instance=vr, schema=schema, format_checker=jsonschema.FormatChecker()
            )
            assert 8.0 <= vr["estimatedMinutes"] <= 15.0
            assert not verify_lap_connectivity(rp, {"links": vr["links"]})
            for st in vr["links"]:
                assert links_by_id[st["linkId"]].get("inMainNetwork", True), (
                    f"{p.name} uses non-main-network link {st['linkId']}"
                )
            assert vr["emergencyStop"]["linkId"] in links_by_id
            for inst in vr["instructions"]:
                valid_set = examiner_keys if inst["source"] == "examiner" else satnav_keys
                assert inst["lineId"] in valid_set, f"{p.name} bad lineId {inst['lineId']}"


def test_smtm_diagrams_and_images() -> None:
    doc = json.loads(SMTM_PATH.read_text(encoding="utf-8"))
    assert len(doc["questions"]) == 15
    for q in doc["questions"]:
        img = q.get("image", "")
        assert img.startswith("content/virtual_test/diagrams/")
        assert (REPO_ROOT / img).is_file(), f"Missing {img}"
        assert (DIAGRAMS_DIR / f"{q['id']}.svg").is_file()


def test_dl25_labels_explainer_and_coach_voice() -> None:
    tm = yaml.safe_load(
        (REPO_ROOT / "content" / "countries" / "gb" / "test_marking.yaml").read_text(
            encoding="utf-8"
        )
    )
    for rid, entry in tm["rules"].items():
        assert entry.get("label"), f"{rid} missing official DL25 label"

    exp = json.loads(
        (
            REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "explainers.json"
        ).read_text(encoding="utf-8")
    )["explainers"]
    assert "GB.TEST.SHOW_ME_TELL_ME" in exp
    assert (REPO_ROOT / "docs" / "specs" / "dl25-categories.md").is_file()

    prompts = json.loads(
        (REPO_ROOT / "content" / "coach" / "prompts.json").read_text(encoding="utf-8")
    )["prompts"]
    voice_dir = REPO_ROOT / "content" / "audio" / "voice" / "en"
    for pr in prompts:
        wav = voice_dir / f"voice.{pr['id']}.wav"
        assert wav.is_file(), f"Missing coach WAV {wav}"
