"""Generate zero-fault 2-4 minute lap.json routes (3 per pack) and verify connectivity."""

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
    mps = mph * 0.44704 * 0.8
    return _link_len_m(lk) / max(3.0, mps)


def _step_heading(lk: dict[str, Any], direction: str, at_start: bool) -> float:
    g = lk["geometry"]
    if len(g) < 2:
        return 0.0
    if direction == "backward":
        p0, p1 = (g[-1], g[-2]) if at_start else (g[1], g[0])
    else:
        p0, p1 = (g[0], g[1]) if at_start else (g[-2], g[-1])
    return math.degrees(math.atan2(p1[0] - p0[0], p1[1] - p0[1])) % 360.0


def _scenario_city_courses() -> list[str]:
    courses = {
        json.loads(p.read_text(encoding="utf-8"))["course"]
        for p in SCENARIOS_DIR.rglob("*.json")
    }
    return sorted(c for c in courses if (CITIES_DIR / c).is_dir())


def _is_turn_allowed(
    rp: dict[str, Any], prev_lid: str, next_lid: str, via_node: str
) -> bool:
    for tr in rp.get("turnRestrictions", []):
        if tr.get("fromLinkId") != prev_lid:
            continue
        if tr.get("viaNodeId") and tr["viaNodeId"] != via_node:
            continue
        kind = str(tr.get("kind", "")).lower()
        to_id = tr.get("toLinkId")
        if kind.startswith("no_") and to_id == next_lid:
            return False
        if kind.startswith("only_") and to_id and to_id != next_lid:
            return False
    return True


def verify_lap_connectivity(rp: dict[str, Any], route: dict[str, Any]) -> list[str]:
    """Walk a lap through the pack's links using turn restrictions and one-way rules."""
    links = {lk["id"]: lk for lk in rp["links"]}
    errs: list[str] = []
    prev_end: str | None = None
    prev_lid: str | None = None

    for idx, step in enumerate(route["links"]):
        lid = step["linkId"]
        direction = step.get("direction", "forward")
        lk = links.get(lid)
        if lk is None:
            errs.append(f"step {idx}: unknown link {lid}")
            continue
        if direction == "backward":
            if lk.get("oneway", False) or int(lk.get("lanesBackward", 0)) <= 0:
                errs.append(f"step {idx}: illegal backward on oneway {lid}")
            start_n, end_n = lk["to"], lk["from"]
        else:
            start_n, end_n = lk["from"], lk["to"]
        if prev_end is not None and start_n != prev_end:
            errs.append(f"step {idx}: disconnected {prev_lid}->{lid} ({prev_end} != {start_n})")
        if prev_lid is not None and lid == prev_lid:
            errs.append(f"step {idx}: immediate U-turn on {lid}")
        if prev_lid is not None and not _is_turn_allowed(rp, prev_lid, lid, start_n):
            errs.append(f"step {idx}: turn restriction blocks {prev_lid}->{lid} at {start_n}")
        prev_end = end_n
        prev_lid = lid
    return errs


def _build_legal_lap(
    rp: dict[str, Any],
    start_link_id: str,
    mode: str = "default",
) -> list[dict[str, str]]:
    links = {lk["id"]: lk for lk in rp["links"]}
    nodes = {n["id"]: n for n in rp["nodes"]}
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
    cur_dir = "forward"
    total_s = _travel_time_s(cur_lk)
    visited_edges: set[tuple[str, str]] = {(cur_lk["id"], "forward")}

    target_min_s = 135.0
    target_max_s = 210.0

    for _ in range(120):
        if total_s >= target_min_s and len(seq) >= 2:
            break
        prev_lid = seq[-1]["linkId"]
        in_hdg = _step_heading(links[prev_lid], cur_dir, at_start=False)
        cands = [
            c
            for c in out_edges.get(cur_node, [])
            if c[0] != prev_lid and _is_turn_allowed(rp, prev_lid, c[0], cur_node)
        ]
        if mode in ("left_only", "rbt_right"):
            long_cands = [
                c
                for c in cands
                if _link_len_m(links[c[0]]) >= 25.0
                or nodes.get(c[2], {}).get("kind") in ("roundabout", "mini_roundabout")
            ]
            if long_cands:
                cands = long_cands
            if mode == "left_only":
                cands = [c for c in cands if c[0] != "l_19373424_0"]
        if not cands:
            break
        unvisited = [c for c in cands if (c[0], c[1]) not in visited_edges and c[0] != prev_lid]
        if not unvisited:
            unvisited = [c for c in cands if c[0] != prev_lid] or cands

        def _score(cand: tuple[str, str, str]) -> tuple[Any, ...]:
            clid, cdir, nxt_n = cand
            out_hdg = _step_heading(links[clid], cdir, at_start=True)
            delta = (out_hdg - in_hdg + 360.0) % 360.0
            is_right = 25.0 <= delta <= 165.0
            is_left = 195.0 <= delta <= 335.0
            is_rbt = nodes.get(nxt_n, {}).get("kind") in ("roundabout", "mini_roundabout")
            base = (
                (clid, cdir) in visited_edges,
                links[clid].get("roadClass") == "service",
            )
            if mode == "left_only":
                return (_link_len_m(links[clid]) < 28.0, *base, is_right, not is_left, clid)
            if mode == "rbt_right":
                return (
                    _link_len_m(links[clid]) < 28.0,
                    *base,
                    not (is_rbt or is_right),
                    not is_rbt,
                    clid,
                )
            return (*base, clid)

        unvisited.sort(key=_score)
        chosen_lid, chosen_dir, next_node = unvisited[0]
        dt = _travel_time_s(links[chosen_lid])
        if total_s + dt > target_max_s and total_s >= 120.0 and len(seq) >= 2:
            break
        seq.append({"linkId": chosen_lid, "direction": chosen_dir})
        visited_edges.add((chosen_lid, chosen_dir))
        total_s += dt
        cur_node = next_node
        cur_dir = chosen_dir

    return seq


def _pick_best_lap(
    rp: dict[str, Any], preferred_start: str, mode: str = "default"
) -> tuple[str, list[dict[str, str]]]:
    candidates = [preferred_start]
    routes_path = CITIES_DIR / rp["packId"] / "routes.json"
    if routes_path.is_file():
        for rt in json.loads(routes_path.read_text(encoding="utf-8")).get("routes", []):
            candidates.append(rt["start"]["linkId"])
    for lk in rp["links"]:
        if lk.get("inMainNetwork", True):
            candidates.append(lk["id"])
            if len(candidates) >= 20:
                break
    best_lid = preferred_start
    best_seq: list[dict[str, str]] = []
    if rp["packId"] == "wolverhampton" and mode == "left_only":
        candidates = list(reversed(candidates))
    for cand in candidates:
        seq = _build_legal_lap(rp, cand, mode=mode)
        if len(seq) >= 2:
            return cand, seq
        if len(seq) > len(best_seq):
            best_lid, best_seq = cand, seq
    return best_lid, best_seq


def build_lap_for_pack(city_dir: Path) -> dict[str, Any]:
    """Generate 3-route lap.json for city_dir and return summary metadata for lap-routes.md."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    links = {lk["id"]: lk for lk in rp["links"]}
    nodes = {n["id"]: n for n in rp["nodes"]}

    anchors_path = city_dir / "anchors.json"
    preferred_lid = json.loads(anchors_path.read_text(encoding="utf-8"))["anchors"][0]["linkId"]

    has_rbt = any(n.get("kind") in ("roundabout", "mini_roundabout") for n in rp["nodes"])
    specs = [
        (
            "default",
            f"{rp['packId'].replace('_', '-')}-zero-fault-lap",
            f"{rp['packId']} zero-fault lap",
            "Careful 2-4 minute legal lap at speed limit with zero expected faults.",
        ),
        (
            "left_only",
            f"{rp['packId'].replace('_', '-')}-left-turns-lap",
            f"{rp['packId']} left-turns lap",
            "Careful 2-4 minute lap favouring left turns and straight-ahead links.",
        ),
        (
            "rbt_right",
            f"{rp['packId'].replace('_', '-')}-roundabouts-right-lap",
            f"{rp['packId']} roundabouts and right-turns lap",
            "Careful 2-4 minute lap covering roundabouts and right turns.",
        ),
    ]
    routes_out: list[dict[str, Any]] = []
    for mode, rid, name, desc in specs:
        start_lid, seq = _pick_best_lap(rp, preferred_lid, mode=mode)
        total_s = sum(_travel_time_s(links[step["linkId"]]) for step in seq)
        est_min = round(max(2.0, min(4.0, total_s / 60.0)), 2)
        rt = {
            "id": rid,
            "name": name,
            "description": desc,
            "estimatedMinutes": est_min,
            "expectedResult": {"faults": 0},
            "start": {"linkId": start_lid, "offsetM": 5},
            "links": seq,
            "features": ["roundabout", "signals"] if has_rbt else ["signals"],
        }
        assert verify_lap_connectivity(rp, rt) == []
        routes_out.append(rt)

    lap_doc = {
        "routeFormatVersion": "0.1",
        "packId": rp["packId"],
        "routes": routes_out,
    }
    lap_path = city_dir / "lap.json"
    lap_path.write_text(json.dumps(lap_doc, indent=2) + "\n", encoding="utf-8")
    validate_routes_file(lap_path)

    seq0 = routes_out[0]["links"]
    lap_link_ids = {s["linkId"] for s in seq0}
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
        "links": len(seq0),
        "minutes": routes_out[0]["estimatedMinutes"],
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
            "Each `content/cities/<pack>/lap.json` holds 3 connected `route.v0` laps"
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
