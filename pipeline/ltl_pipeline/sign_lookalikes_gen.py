# ruff: noqa: E501
"""Generate 40 look-alike sign pairs/triples for ach_lookalike_pro (R97.2)."""

from __future__ import annotations

import json
from pathlib import Path
from typing import Any

from ltl_pipeline.schema import REPO_ROOT

SIGNS_PATH = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
OUT_PATH = REPO_ROOT / "content" / "countries" / "gb" / "sign_lookalikes.json"

CURATED_TIPS: dict[tuple[str, str], str] = {
    ("GB.SIGN.STOP", "GB.SIGN.GIVE_WAY"): "Stop is an octagon with STOP; Give Way is an inverted triangle.",
    ("GB.SIGN.GIVE_WAY_ONCOMING", "GB.SIGN.PRIORITY_ONCOMING"): "Circle with red arrow yields; blue rectangle with white arrow gives priority.",
    ("GB.SIGN.STOP_LINE_SOLID", "GB.SIGN.GIVE_WAY_LINE_BROKEN"): "Solid white line means Stop; double broken line means Give Way.",
    ("GB.SIGN.SPEED_20", "GB.SIGN.ZONE_20"): "Plain red circle is one road; ZONE rectangle covers the whole area.",
    ("GB.SIGN.SPEED_30", "GB.SIGN.MIN_SPEED_30"): "Red circle is maximum speed; blue circle is minimum speed.",
    ("GB.SIGN.NATIONAL_SPEED_LIMIT", "GB.SIGN.END_NO_OVERTAKING"): "Black diagonal stripe is national limit; greyed-out cars end no-overtaking.",
    ("GB.SIGN.NO_ENTRY", "GB.SIGN.NO_VEHICLES"): "Red circle with white bar is No Entry; empty white circle bans all vehicles.",
    ("GB.SIGN.ONE_WAY", "GB.SIGN.AHEAD_ONLY"): "Blue rectangle is one-way street; blue circle means you must go ahead.",
    ("GB.SIGN.CLEARWAY", "GB.SIGN.NO_WAITING"): "Red X bans all stopping; single diagonal bar bans waiting only.",
    ("GB.SIGN.NO_WAITING", "GB.SIGN.NO_STOPPING_RED_ROUTE"): "Single bar bans waiting; red X clearway bans any stopping.",
}


def build_lookalikes() -> dict[str, Any]:
    signs = json.loads(SIGNS_PATH.read_text(encoding="utf-8"))["signs"]
    by_id = {s["id"]: s for s in signs}

    groups: list[dict[str, Any]] = []
    seen_pairs: set[frozenset[str]] = set()

    # 1. Curated high-confusion pairs first
    for (a, b), tip in CURATED_TIPS.items():
        if a in by_id and b in by_id:
            pair = frozenset((a, b))
            seen_pairs.add(pair)
            groups.append(
                {
                    "id": f"lookalike_{len(groups) + 1:02d}",
                    "signIds": [a, b],
                    "howToTellApart": tip,
                }
            )

    # 2. Fill remaining up to 40 from signs.json confusedWith
    for s in signs:
        if len(groups) >= 40:
            break
        a = s["id"]
        cands = [c for c in s.get("confusedWith", []) if c in by_id and c != a]
        if not cands:
            continue
        b = cands[0]
        pair = frozenset((a, b))
        if pair in seen_pairs:
            continue
        seen_pairs.add(pair)
        sign_ids = [a, b]
        if len(cands) >= 2 and len(groups) % 4 == 0:
            sign_ids.append(cands[1])
        na = by_id[a]["name"].split("(")[0].strip()
        nb = by_id[b]["name"].split("(")[0].strip()
        tip = f"Compare {na[:28]} with {nb[:28]} by shape and colour."
        if len(tip.split()) > 15:
            tip = "Check border shape, colour, and symbol to tell these signs apart."
        groups.append(
            {
                "id": f"lookalike_{len(groups) + 1:02d}",
                "signIds": sign_ids,
                "howToTellApart": tip,
            }
        )

    return {"lookalikeFormatVersion": "0.1", "country": "GB", "count": len(groups), "groups": groups}


def main() -> Path:
    doc = build_lookalikes()
    OUT_PATH.write_text(json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    print(f"Wrote {doc['count']} look-alike groups to {OUT_PATH}")
    return OUT_PATH


if __name__ == "__main__":
    main()
