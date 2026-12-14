"""Test R104.2: no two sign IDs share byte-identical PNGs unless sharedImageReason is set."""

from __future__ import annotations

import hashlib
import json

from ltl_pipeline.schema import REPO_ROOT

SIGNS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
SIGNS_DIR = REPO_ROOT / "content" / "countries" / "gb" / "signs"


def test_every_sign_has_unique_image_unless_marked_shared_r104_2() -> None:
    signs = json.loads(SIGNS_JSON.read_text(encoding="utf-8"))["signs"]
    by_hash: dict[str, list[dict]] = {}
    for s in signs:
        png = SIGNS_DIR / s["image"]
        assert png.is_file(), f"Missing PNG {png}"
        h = hashlib.sha256(png.read_bytes()).hexdigest()
        by_hash.setdefault(h, []).append(s)

    bad_groups = []
    for grp in by_hash.values():
        if len(grp) <= 1:
            continue
        if not all(s.get("sharedImageReason") for s in grp):
            bad_groups.append([s["id"] for s in grp])
            continue
        non_excluded = [s["id"] for s in grp if not s.get("quizExclude")]
        if len(non_excluded) > 1:
            bad_groups.append(non_excluded)

    assert not bad_groups, (
        f"Signs sharing identical PNG without sharedImageReason/quizExclude: {bad_groups}"
    )
