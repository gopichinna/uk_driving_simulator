"""Test R107.6: no sign quiz question offers both signs of a look-alike pair as answers."""

from __future__ import annotations

import json

from ltl_pipeline.schema import REPO_ROOT

LOOKALIKES_PATH = REPO_ROOT / "content" / "countries" / "gb" / "sign_lookalikes.json"
SIGNS_PATH = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
THEORY_DIR = REPO_ROOT / "content" / "theory"


def test_no_lookalike_pair_both_in_quiz_options_r107_6() -> None:
    la = json.loads(LOOKALIKES_PATH.read_text(encoding="utf-8"))
    signs = {
        s["id"]: s
        for s in json.loads(SIGNS_PATH.read_text(encoding="utf-8"))["signs"]
    }
    pairs: list[tuple[str, str]] = []
    for grp in la["groups"]:
        sids = grp["signIds"]
        for i in range(len(sids)):
            for j in range(i + 1, len(sids)):
                pairs.append((sids[i], sids[j]))

    def matches(opt: str, s: dict) -> bool:
        o = opt.strip().lower()
        return o in (
            s["name"].strip().lower(),
            s["meaning"].strip().lower(),
            s["whatToDo"].strip().lower(),
        )

    collisions = []
    for qf in sorted(THEORY_DIR.glob("signs_*.json")):
        data = json.loads(qf.read_text(encoding="utf-8"))
        for q in data.get("questions", []):
            qt = q.get("question", "").lower()
            if any(w in qt for w in ("differ", "tell apart", "compare", "contrast")):
                continue
            opts = q.get("options", [])
            for a, b in pairs:
                if any(
                    i != j and matches(opts[i], signs[a]) and matches(opts[j], signs[b])
                    for i in range(len(opts))
                    for j in range(len(opts))
                ):
                    collisions.append((qf.name, q["id"], a, b))

    assert not collisions, f"Look-alike pair collisions in sign quizzes: {collisions[:10]}"
