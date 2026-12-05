"""Tests for Round 66 content/conditions.json covering every lesson variant label."""

from __future__ import annotations

import json

from ltl_pipeline.schema import REPO_ROOT, validate_conditions_file

LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
CONDITIONS_PATH = REPO_ROOT / "content" / "conditions.json"


def test_every_variant_label_has_condition_entry() -> None:
    assert CONDITIONS_PATH.is_file()
    doc = validate_conditions_file(CONDITIONS_PATH)
    variants = doc["variants"]

    used_labels: set[str] = set()
    for lf in sorted(LESSONS_DIR.glob("[0-9][0-9]-*.json")):
        data = json.loads(lf.read_text(encoding="utf-8"))
        for v in data.get("variants", []):
            if v.get("label"):
                used_labels.add(v["label"])

    missing = sorted(used_labels - set(variants.keys()))
    assert not missing, f"Variant labels missing from content/conditions.json: {missing}"
