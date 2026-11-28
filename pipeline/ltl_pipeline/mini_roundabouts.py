"""Generate mini_roundabouts.json for every city pack."""

from __future__ import annotations

import json
from pathlib import Path
from typing import Any

from ltl_pipeline.schema import REPO_ROOT

CITIES_DIR = REPO_ROOT / "content" / "cities"
DEFAULT_MINI_DIAMETER_M = 3.0


def build_mini_roundabouts_for_pack(city_dir: Path) -> dict[str, Any]:
    """Extract mini_roundabout nodes and their arm link IDs into mini_roundabouts.json."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    minis = [n for n in rp["nodes"] if n.get("kind") == "mini_roundabout"]

    arms_by_node: dict[str, list[str]] = {}
    for lk in rp["links"]:
        arms_by_node.setdefault(lk["from"], []).append(lk["id"])
        arms_by_node.setdefault(lk["to"], []).append(lk["id"])

    items: list[dict[str, Any]] = []
    for n in sorted(minis, key=lambda x: x["id"]):
        arm_ids = sorted(set(arms_by_node.get(n["id"], [])))
        items.append(
            {
                "nodeId": n["id"],
                "x": n["x"],
                "z": n["z"],
                "armLinkIds": arm_ids,
                "diameterM": DEFAULT_MINI_DIAMETER_M,
            }
        )

    doc = {
        "miniRoundaboutsFormatVersion": "0.1",
        "packId": rp["packId"],
        "miniRoundabouts": items,
    }
    out_path = city_dir / "mini_roundabouts.json"
    out_path.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")
    return doc


def main() -> None:
    for cdir in sorted(p for p in CITIES_DIR.iterdir() if p.is_dir()):
        doc = build_mini_roundabouts_for_pack(cdir)
        print(f"{cdir.name}: {len(doc['miniRoundabouts'])} mini-roundabouts")


if __name__ == "__main__":
    main()
