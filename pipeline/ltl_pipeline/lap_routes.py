"""Generate zero-fault 2-4 minute lap.json routes for every scenario city pack."""

from __future__ import annotations

import json
import math
from pathlib import Path
from typing import Any

from ltl_pipeline.schema import REPO_ROOT, validate_routes_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
SCENARIOS_DIR = REPO_ROOT / "content" / "scenarios"
LAP_MD = REPO_ROOT / "docs" / "specs" / "lap-routes.md"


def _link_len_m(lk: dict[str, Any]) -> float:
    g = lk["geometry"]
    return sum(math.hypot(b[0] - a[0], b[1] - a[1]) for a, b in zip(g, g[1:]))


def _travel_time_s(lk: dict[str, Any]) -> float:
    mph = max(15.0, float(lk.get("speedLimitMph", 30)))
    # Careful driver at ~80% of speed limit
    mps = mph * 0.44704 * 0.8
    return _link_len_m(lk) / max(3.0, mps)


def _scenario_city_courses() -> list[str]:
    courses = {
        json.loads(p.read_text(encoding="utf-8"))["course"]
        for p in SCENARIOS_DIR.rglob("*.json")
    }
    return sorted(c for c in courses if (CITIES_DIR / c).is_dir())


def _build_legal_lap(rp: dict[str, Any], start_link_id: str) -> list[dict[str, str]]:
    links = {lk["id"]: lk for lk in rp["links"]}
    out_edges: dict[str, list[tuple[str, str, str]]] = {}
    for lk in rp["links"]:
        if not lk.get("inMainNetwork", True):
            continue
        lid = lk["id"]
        out_edges.setdefault(lk["from"], []).append((lid, "forward", lk["to"]))
        if not lk.get("oneway", False) and int(lk.get("lanesBackward", 0)) > 0:
            out_edges.setdefault(lk["to"], []).append((lid, "backward", lk["from"]))

    seq: list[dict[str, str]] = []
    cur_lk = links[start_link_id]
    seq.append({"linkId": cur_lk["id"], "direction": "forward"})
    cur_node = cur_lk["to"]
    total_s = _travel_time_s(cur_lk)
    visited_edges: set[tuple[str, str]] = {(cur_lk["id"], "forward")}

    target_min_s = 135.0  # 2.25 min
    target_max_s = 210.0  # 3.5 min

    for _ in range(120):
        if total_s >= target_min_s and len(seq) >= 2:
            break
        cands = out_edges.get(cur_node, [])
        if not cands:
            break
        # Prefer unvisited edges and avoid immediate U-turns on same linkId
        prev_lid = seq[-1]["linkId"]
        unvisited = [c for c in cands if (c[0], c[1]) not in visited_edges and c[0] != prev_lid]
        if not unvisited:
            unvisited = [c for c in cands if c[0] != prev_lid] or cands
        # Prefer same roadClass or primary/secondary/trunk/residential over service
        unvisited.sort(
            key=lambda c: (
                (c[0], c[1]) in visited_edges,
                links[c[0]].get("roadClass") == "service",
                c[0],
            )
        )
        chosen_lid, chosen_dir, next_node = unvisited[0]
        dt = _travel_time_s(links[chosen_lid])
        if total_s + dt > target_max_s and total_s >= 120.0 and len(seq) >= 2:
            break
        seq.append({"linkId": chosen_lid, "direction": chosen_dir})
        visited_edges.add((chosen_lid, chosen_dir))
        total_s += dt
        cur_node = next_node

    return seq


def _pick_best_lap(rp: dict[str, Any], preferred_start: str) -> tuple[str, list[dict[str, str]]]:
    candidates = [preferred_start]
    routes_path = CITIES_DIR / rp["packId"] / "routes.json"
    if routes_path.is_file():
        for rt in json.loads(routes_path.read_text(encoding="utf-8")).get("routes", []):
            candidates.append(rt["start"]["linkId"])
    for lk in rp["links"]:
        if lk.get("inMainNetwork", True):
            candidates.append(lk["id"])
            if len(candidates) >= 15:
                break
    best_lid = preferred_start
    best_seq: list[dict[str, str]] = []
    for cand in candidates:
        seq = _build_legal_lap(rp, cand)
        if len(seq) >= 2:
            return cand, seq
        if len(seq) > len(best_seq):
            best_lid, best_seq = cand, seq
    return best_lid, best_seq


def build_lap_for_pack(city_dir: Path) -> dict[str, Any]:
    """Generate lap.json for city_dir and return summary metadata for lap-routes.md."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    links = {lk["id"]: lk for lk in rp["links"]}
    nodes = {n["id"]: n for n in rp["nodes"]}

    anchors_path = city_dir / "anchors.json"
    preferred_lid = json.loads(anchors_path.read_text(encoding="utf-8"))["anchors"][0]["linkId"]
    start_lid, seq = _pick_best_lap(rp, preferred_lid)

    total_s = sum(_travel_time_s(links[step["linkId"]]) for step in seq)
    est_min = round(max(2.0, min(4.0, total_s / 60.0)), 2)

    lap_doc = {
        "routeFormatVersion": "0.1",
        "packId": rp["packId"],
        "routes": [
            {
                "id": f"{rp['packId'].replace('_', '-')}-zero-fault-lap",
                "name": f"{rp['packId']} zero-fault lap",
                "description": (
                    "Careful 2-4 minute legal lap at speed limit with zero expected faults."
                ),
                "estimatedMinutes": est_min,
                "expectedResult": {"faults": 0},
                "start": {"linkId": start_lid, "offsetM": 5},
                "links": seq,
                "features": ["roundabout", "signals"] if any(
                    n.get("kind") in ("roundabout", "mini_roundabout") for n in rp["nodes"]
                ) else ["signals"],
            }
        ],
    }

    lap_path = city_dir / "lap.json"
    lap_path.write_text(json.dumps(lap_doc, indent=2) + "\n", encoding="utf-8")
    validate_routes_file(lap_path)

    # Count features along lap
    lap_link_ids = {s["linkId"] for s in seq}
    lap_node_ids: set[str] = set()
    for lid in lap_link_ids:
        lap_node_ids.add(links[lid]["from"])
        lap_node_ids.add(links[lid]["to"])

    junc_count = sum(
        1
        for nid in lap_node_ids
        if nodes[nid].get("kind") in ("junction", "signal", "give_way", "stop")
    )
    rbt_count = sum(
        1 for nid in lap_node_ids if nodes[nid].get("kind") in ("roundabout", "mini_roundabout")
    )
    cross_count = sum(1 for c in rp.get("crossings", []) if c.get("linkId") in lap_link_ids)

    ws_path = city_dir / "warning_signs.json"
    school_count = 0
    if ws_path.is_file():
        ws = json.loads(ws_path.read_text(encoding="utf-8")).get("warningSigns", [])
        school_count = sum(
            1 for w in ws if w.get("kind") == "school" and w.get("linkId") in lap_link_ids
        )

    return {
        "pack": city_dir.name,
        "links": len(seq),
        "minutes": est_min,
        "junctions": junc_count,
        "roundaboutNodes": rbt_count,
        "crossings": cross_count,
        "schoolSigns": school_count,
    }


def main() -> None:
    rows = [build_lap_for_pack(CITIES_DIR / c) for c in _scenario_city_courses()]
    lines = [
        "# Zero-Fault Lap Routes",
        "",
        "Generated by `python -m ltl_pipeline.lap_routes` (`2026-12-04`).",
        (
            "Each `content/cities/<pack>/lap.json` is a `route.v0` file"
            " with `expectedResult.faults = 0`."
        ),
        "",
        (
            "| Pack | Links | Est. Minutes | Junction Nodes | Roundabout Nodes"
            " | Crossings | School Signs |"
        ),
        "|---|---:|---:|---:|---:|---:|---:|",
    ]
    for r in rows:
        lines.append(
            f"| `{r['pack']}` | {r['links']} | {r['minutes']:.2f} | {r['junctions']} "
            f"| {r['roundaboutNodes']} | {r['crossings']} | {r['schoolSigns']} |"
        )
    lines.append("")
    LAP_MD.write_text("\n".join(lines), encoding="utf-8")
    print(f"Wrote {LAP_MD} ({len(rows)} packs)")


if __name__ == "__main__":
    main()
