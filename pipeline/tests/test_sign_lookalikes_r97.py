"""Tests for R97.2 sign look-alikes quiz data."""

from __future__ import annotations

import json

from ltl_pipeline.sign_lookalikes_gen import OUT_PATH, SIGNS_PATH


def test_sign_lookalikes_valid_and_all_ids_exist() -> None:
    signs = {s["id"] for s in json.loads(SIGNS_PATH.read_text(encoding="utf-8"))["signs"]}
    doc = json.loads(OUT_PATH.read_text(encoding="utf-8"))
    groups = doc["groups"]
    assert len(groups) >= 40
    for g in groups:
        assert 2 <= len(g["signIds"]) <= 3
        for sid in g["signIds"]:
            assert sid in signs, f"{g['id']}: unknown signId {sid}"
        tip = g["howToTellApart"].strip()
        assert tip and len(tip.split()) <= 15, f"{g['id']}: tip > 15 words"
