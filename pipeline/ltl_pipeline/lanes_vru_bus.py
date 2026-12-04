"""Generate bus_lanes.json and cycle_lanes.json for every city pack (R58.2)."""

from __future__ import annotations

import json
from pathlib import Path
from typing import Any

from ltl_pipeline.lane_changes import load_osm_way_tags
from ltl_pipeline.schema import REPO_ROOT, validate_buslanes_file, validate_cyclelanes_file

CITIES_DIR = REPO_ROOT / "content" / "cities"


def _detect_bus_lane(tags: dict[str, str]) -> dict[str, Any] | None:
    fwd = tags.get("bus:lanes:forward", "") or tags.get("psv:lanes:forward", "")
    bwd = tags.get("bus:lanes:backward", "") or tags.get("psv:lanes:backward", "")
    both = tags.get("bus:lanes", "") or tags.get("psv:lanes", "")
    has_fwd = "designated" in fwd or "yes" in fwd or "designated" in both or "yes" in both
    has_bwd = "designated" in bwd or "yes" in bwd
    has_busway = any(
        tags.get(k) in ("lane", "opposite_lane")
        for k in ("busway", "busway:left", "busway:right")
    )
    if not (has_fwd or has_bwd or has_busway):
        return None
    kind = (
        "contra_flow"
        if "opposite_lane" in (tags.get("busway", ""), tags.get("busway:left", ""))
        else "with_flow"
    )
    side = "both" if (has_fwd and has_bwd) else ("right" if tags.get("busway:right") else "left")
    hours = (
        tags.get("bus:lanes:conditional")
        or tags.get("opening_hours")
        or None
    )
    return {"side": side, "hours": hours, "kind": kind, "widthM": 3.2}


def _detect_cycle_lanes(tags: dict[str, str]) -> list[dict[str, Any]]:
    results: list[dict[str, Any]] = []
    for side_key, side_val in (
        ("cycleway:left", "left"),
        ("cycleway:right", "right"),
        ("cycleway:both", "both"),
        ("cycleway", "both"),
    ):
        cw = tags.get(side_key, "").lower()
        if cw not in ("lane", "track", "opposite_lane", "shared_lane"):
            continue
        lane_sub = tags.get(f"{side_key}:lane", "").lower() or tags.get("cycleway:lane", "").lower()
        if cw == "track":
            kind = "cycle_track"
            width = 2.0
        elif "exclusive" in lane_sub or "mandatory" in lane_sub:
            kind = "mandatory_solid"
            width = 1.5
        else:
            kind = "advisory_broken"
            width = 1.5
        results.append({"side": side_val, "kind": kind, "widthM": width})
        if side_key in ("cycleway:both", "cycleway"):
            break
    return results


def build_bus_and_cycle_lanes_for_pack(
    city_dir: Path, way_tags: dict[int, dict[str, str]]
) -> tuple[dict[str, Any], dict[str, Any]]:
    """Build and write bus_lanes.json and cycle_lanes.json for a city pack."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    bus_items: list[dict[str, Any]] = []
    cycle_items: list[dict[str, Any]] = []

    for lk in sorted(rp["links"], key=lambda x: x["id"]):
        tags = way_tags.get(int(lk.get("osmWayId", 0)), {})
        b = _detect_bus_lane(tags)
        if b is not None:
            bus_items.append({"linkId": lk["id"], **b})
        for c in _detect_cycle_lanes(tags):
            cycle_items.append({"linkId": lk["id"], **c})

    bus_doc = {"busLanesFormatVersion": "0.1", "packId": rp["packId"], "lanes": bus_items}
    cycle_doc = {"cycleLanesFormatVersion": "0.1", "packId": rp["packId"], "lanes": cycle_items}

    bus_path = city_dir / "bus_lanes.json"
    cycle_path = city_dir / "cycle_lanes.json"
    bus_path.write_text(json.dumps(bus_doc, indent=2) + "\n", encoding="utf-8")
    cycle_path.write_text(json.dumps(cycle_doc, indent=2) + "\n", encoding="utf-8")
    validate_buslanes_file(bus_path)
    validate_cyclelanes_file(cycle_path)

    qa_path = city_dir / "QA.md"
    if qa_path.is_file():
        qa_text = qa_path.read_text(encoding="utf-8")
        marker = "## Bus & Cycle Lanes (R58.2)"
        section = (
            f"\n{marker}\n"
            f"- Bus lanes: {len(bus_items)}\n"
            f"- Cycle lanes: {len(cycle_items)}\n"
        )
        if marker in qa_text:
            qa_text = qa_text.split(marker)[0].rstrip() + "\n" + section
        else:
            qa_text = qa_text.rstrip() + "\n" + section
        qa_path.write_text(qa_text, encoding="utf-8")

    return bus_doc, cycle_doc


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
        bdoc, cdoc = build_bus_and_cycle_lanes_for_pack(cdir, way_tags)
        print(f"{cdir.name}: {len(bdoc['lanes'])} bus lanes, {len(cdoc['lanes'])} cycle lanes")


if __name__ == "__main__":
    main()
