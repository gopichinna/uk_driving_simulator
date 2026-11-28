"""Generate slip_joins.json for taper-worthy merge/diverge entries in each city pack."""

from __future__ import annotations

import json
from pathlib import Path
from typing import Any

from ltl_pipeline.lane_changes import (
    _is_oneway_slip,
    _polyline_length,
    load_osm_way_tags,
    parallel_length_and_side,
)
from ltl_pipeline.schema import REPO_ROOT, validate_slipjoins_file

CITIES_DIR = REPO_ROOT / "content" / "cities"


def _priority_for_slip(
    slip_link: dict[str, Any], way_tags: dict[int, dict[str, str]]
) -> tuple[str, str]:
    tags = way_tags.get(int(slip_link.get("osmWayId", 0)), {})
    if tags.get("give_way") == "yes" or tags.get("highway") == "give_way":
        return "slip_gives_way", "osm_tag"
    return "slip_gives_way", "UNVERIFIED (UK default: slip gives way to main carriageway)"


def build_slip_joins_for_pack(
    city_dir: Path, way_tags: dict[int, dict[str, str]]
) -> dict[str, Any]:
    """Generate slip_joins.json for city_dir and append counts to QA.md."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    lc = json.loads((city_dir / "lane_changes.json").read_text(encoding="utf-8"))

    links = {lk["id"]: lk for lk in rp["links"]}
    by_from: dict[str, list[dict[str, Any]]] = {}
    for lk in rp["links"]:
        by_from.setdefault(lk["from"], []).append(lk)

    joins: list[dict[str, Any]] = []
    idx = 0
    for ch in lc["changes"]:
        if not ch.get("taper") or ch["kind"] not in ("merge", "diverge"):
            continue
        kind = ch["kind"]
        if kind == "merge":
            main_link = links[ch["fromLinkId"]]
            slip_link = links[ch["joiningLinkId"]]
            join_s = round(_polyline_length(main_link["geometry"]), 1)
        else:
            main_link = links[ch["toLinkId"]]
            slip_link = None
            for cand in by_from.get(ch["nodeId"], []):
                if cand["id"] == ch["toLinkId"]:
                    continue
                if _is_oneway_slip(cand, way_tags):
                    plen, _ = parallel_length_and_side(main_link["geometry"], cand["geometry"])
                    if plen >= 40.0:
                        slip_link = cand
                        break
            if slip_link is None:
                continue
            join_s = 0.0

        idx += 1
        priority, note = _priority_for_slip(slip_link, way_tags)
        entry: dict[str, Any] = {
            "id": f"sj_{idx:03d}",
            "laneChangeId": ch["id"],
            "kind": kind,
            "mainLinkId": main_link["id"],
            "slipLinkId": slip_link["id"],
            "mainSideAtJoin": ch["side"],
            "parallelLengthM": ch["lengthM"],
            "joinS": join_s,
            "slipLanes": max(1, int(slip_link.get("lanesForward", 1))),
            "priority": priority,
        }
        if note != "osm_tag":
            entry["priorityNote"] = note
        joins.append(entry)

    doc = {
        "slipJoinsFormatVersion": "0.1",
        "packId": rp["packId"],
        "joins": joins,
    }
    out_path = city_dir / "slip_joins.json"
    out_path.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")
    validate_slipjoins_file(out_path)

    qa_path = city_dir / "QA.md"
    if qa_path.is_file():
        qa_lines = [
            ln
            for ln in qa_path.read_text(encoding="utf-8").splitlines()
            if not ln.startswith("- Slip-road joins:")
        ]
        merges = sum(1 for j in joins if j["kind"] == "merge")
        diverges = sum(1 for j in joins if j["kind"] == "diverge")
        qa_lines.append(
            f"- Slip-road joins: {len(joins)} (merge={merges}, diverge={diverges})"
        )
        qa_path.write_text("\n".join(qa_lines) + "\n", encoding="utf-8")

    return doc


def main() -> None:
    city_dirs = sorted(p for p in CITIES_DIR.iterdir() if p.is_dir())
    way_ids: set[int] = set()
    for cdir in city_dirs:
        rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
        for lk in rp["links"]:
            if lk.get("osmWayId"):
                way_ids.add(int(lk["osmWayId"]))
    way_tags = load_osm_way_tags(way_ids)
    for cdir in city_dirs:
        doc = build_slip_joins_for_pack(cdir, way_tags)
        print(f"{cdir.name}: {len(doc['joins'])} slip joins")


if __name__ == "__main__":
    main()
