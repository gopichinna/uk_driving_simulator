"""R119 sign audit, mutual confusedWith, picture quizzes, and Who Goes First tests."""

from __future__ import annotations

import json
from pathlib import Path

from ltl_pipeline.r119_sign_audit import AUDIT_PATH, NEEDS_OWNER_PATH

REPO_ROOT = Path(__file__).resolve().parents[2]
SIGNS_PATH = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
WGF_PATH = REPO_ROOT / "content" / "puzzles" / "who_goes_first.json"
WGF_XA_PATH = REPO_ROOT / "content" / "puzzles" / "en-XA" / "who_goes_first.json"
POOL_PATH = REPO_ROOT / "content" / "quizzes" / "gb" / "pool.json"


def test_r119_sign_audit_docs_exist_and_toucan_first() -> None:
    assert AUDIT_PATH.is_file()
    assert NEEDS_OWNER_PATH.is_file()
    lines = [
        ln
        for ln in AUDIT_PATH.read_text(encoding="utf-8").splitlines()
        if ln.startswith("| `GB.SIGN.")
    ]
    assert len(lines) == 307
    assert lines[0].startswith("| `GB.SIGN.TOUCAN_CROSSING_SIGN`")
    assert lines[1].startswith("| `GB.SIGN.PEGASUS_CROSSING_SIGN`")


def test_r119_confused_with_is_mutual_and_has_notes() -> None:
    signs = json.loads(SIGNS_PATH.read_text(encoding="utf-8"))["signs"]
    by_id = {s["id"]: s for s in signs}
    for s in signs:
        sid = s["id"]
        cw = s.get("confusedWith", [])
        notes = s.get("confusedWithNotes", {})
        assert cw, f"{sid} has empty confusedWith"
        for oid in cw:
            assert oid in by_id and oid != sid, f"{sid} invalid confusedWith {oid}"
            assert sid in by_id[oid]["confusedWith"], f"{sid} <-> {oid} not mutual"
            assert notes.get(oid), f"{sid} missing confusedWithNotes for {oid}"


def test_r119_pool_picture_questions_valid() -> None:
    signs_data = json.loads(SIGNS_PATH.read_text(encoding="utf-8"))["signs"]
    signs = {s["id"] for s in signs_data}
    signs_dir = REPO_ROOT / "unity" / "Assets" / "Resources" / "Content" / "signs"
    pool = json.loads(POOL_PATH.read_text(encoding="utf-8"))
    for q in pool["questions"]:
        sid = q.get("signId")
        if sid:
            assert sid in signs or (signs_dir / f"{sid}.png").is_file(), (
                f"{q['id']} unknown signId {sid}"
            )


def test_r119_who_goes_first_narrow_road_puzzles() -> None:
    en = json.loads(WGF_PATH.read_text(encoding="utf-8"))
    xa = json.loads(WGF_XA_PATH.read_text(encoding="utf-8"))
    assert len(en["puzzles"]) == len(xa["puzzles"]) == 40
    by_id = {p["id"]: p for p in en["puzzles"]}
    prompts = set()
    for pid in ("wgf_06", "wgf_13", "wgf_26", "wgf_34"):
        p = by_id[pid]
        assert len(p["prompt"].split()) <= 25, f"{pid} prompt > 25 words"
        assert p["prompt"] not in prompts, f"{pid} duplicate prompt"
        prompts.add(p["prompt"])
        parked = p.get("parked", [])
        assert parked, f"{pid} missing parked array"
        for item in parked:
            assert item["side"] in ("left", "right")
            assert item["kind"] in ("car", "van", "lorry")
            assert 0.0 <= item["along"] <= 1.0
