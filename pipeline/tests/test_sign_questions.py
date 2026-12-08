"""Tests for R78.3 sign question bank (content/theory/signs_*.json)."""

from __future__ import annotations

import json

import yaml

from ltl_pipeline.schema import REPO_ROOT

SIGNS_YAML = REPO_ROOT / "content" / "countries" / "gb" / "signs.yaml"
THEORY_DIR = REPO_ROOT / "content" / "theory"
THEORY_XA_DIR = THEORY_DIR / "en-XA"


def test_every_sign_has_both_question_kinds_and_xa() -> None:
    signs_data = yaml.safe_load(SIGNS_YAML.read_text(encoding="utf-8"))
    sign_ids = {s["id"] for s in signs_data["signs"]}
    sign_names = {s["name"] for s in signs_data["signs"]}

    files = sorted(THEORY_DIR.glob("signs_*.json"))
    assert len(files) >= 25

    total_questions = 0
    seen_p2m: set[str] = set()
    seen_m2p: set[str] = set()
    img_to_id = {s["image"]: s["id"] for s in signs_data["signs"]}

    for path in files:
        xa_path = THEORY_XA_DIR / path.name
        assert xa_path.is_file(), f"Missing en-XA file: {xa_path}"
        doc = json.loads(path.read_text(encoding="utf-8"))
        qs = doc["questions"]
        assert 10 <= len(qs) <= 25, f"{path.name} has {len(qs)} questions (expected 10..25)"
        total_questions += len(qs)

        for q in qs:
            assert len(q["options"]) == 4
            assert 0 <= q["answer"] <= 3
            assert q["hcRule"] and q["reason"]
            assert (REPO_ROOT / q["image"]).is_file()
            sid = img_to_id[q["image"]]
            if q["kind"] == "picture_to_meaning":
                seen_p2m.add(sid)
            elif q["kind"] == "meaning_to_picture":
                seen_m2p.add(sid)
                assert len(q["optionImages"]) == 4
                for opt_name in q["options"]:
                    assert opt_name in sign_names
                for opt_img in q["optionImages"]:
                    img_p = REPO_ROOT / "content" / "countries" / "gb" / "signs" / opt_img
                    assert img_p.is_file()
            elif q["kind"] == "what_to_do":
                assert len(q["options"]) == 4
            else:
                raise AssertionError(f"Unknown question kind: {q['kind']}")

    assert total_questions >= 600
    assert seen_p2m == sign_ids
    assert seen_m2p == sign_ids
