"""Generate speed_zones.json and ensure lap limit transitions have speed signs within 30 m."""

from __future__ import annotations

import json
import math
from collections import defaultdict, deque
from pathlib import Path
from typing import Any

from ltl_pipeline.direction_signs import RoadGraph
from ltl_pipeline.schema import REPO_ROOT, validate_speedzones_file

CITIES_DIR = REPO_ROOT / "content" / "cities"


def _place_clear_sign(
    lk: dict[str, Any],
    direction: str,
    cur_lk: dict[str, Any],
    cur_dir: str,
    nx: float,
    nz: float,
    graph: RoadGraph,
    existing_signs: list[dict[str, Any]],
) -> tuple[float, float, float, str]:
    candidates: list[tuple[dict[str, Any], str, bool]] = [
        (lk, direction, True),
        (cur_lk, cur_dir, False),
    ]
    for cand_lk, cand_dir, at_end in candidates:
        g = cand_lk["geometry"]
        if (cand_dir == "backward") == at_end:
            p_end, p_prev = g[0], g[1]
        else:
            p_end, p_prev = g[-1], g[-2]
        dx = p_end[0] - p_prev[0] if at_end else p_prev[0] - p_end[0]
        dz = p_end[1] - p_prev[1] if at_end else p_prev[1] - p_end[1]
        seg_len = max(0.01, math.hypot(dx, dz))
        ux, uz = dx / seg_len, dz / seg_len
        hdg = math.degrees(math.atan2(dx, dz)) % 360.0
        rad = math.radians(hdg)
        half_w = float(cand_lk.get("widthM", 7.0)) * 0.5
        for dist_m in (4.0, 8.0, 12.0, 16.0, 20.0, 24.0):
            b = min(dist_m, max(1.0, seg_len * 0.85))
            sign_step = -1.0 if at_end else 1.0
            for lat_sign in (-1.0, 1.0):
                for extra in (1.4, 2.2, 3.0, 4.0):
                    off = half_w + extra
                    sx = p_end[0] + sign_step * ux * b + lat_sign * math.cos(rad) * off
                    sz = p_end[1] + sign_step * uz * b - lat_sign * math.sin(rad) * off
                    if math.hypot(sx - nx, sz - nz) > 28.0:
                        continue
                    if graph.on_carriageway(sx, sz, min_clearance_m=0.6):
                        continue
                    if any(math.hypot(sx - s["x"], sz - s["z"]) < 3.5 for s in existing_signs):
                        continue
                    return sx, sz, hdg, cand_lk["id"]
    off = float(lk.get("widthM", 7.0)) * 0.5 + 2.0
    return nx - off, nz, 0.0, lk["id"]


def build_speed_zones_for_pack(city_dir: Path) -> dict[str, Any]:
    """Build speed_zones.json and add any missing lap speed-limit transition signs."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    links = {lk["id"]: lk for lk in rp["links"]}
    nodes = {n["id"]: n for n in rp["nodes"]}

    ss_path = city_dir / "speed_signs.json"
    ss_doc = (
        json.loads(ss_path.read_text(encoding="utf-8"))
        if ss_path.is_file()
        else {"speedSigns": []}
    )
    signs: list[dict[str, Any]] = ss_doc.get("speedSigns", [])

    # Ensure every speed change along lap.json has a speed sign within 30 m before it
    lap_path = city_dir / "lap.json"
    added = 0
    if lap_path.is_file():
        graph = RoadGraph(rp)
        lap_doc = json.loads(lap_path.read_text(encoding="utf-8"))
        next_idx = len(signs) + 1
        for rt in lap_doc.get("routes", []):
            steps = rt.get("links", [])
            for prev_s, cur_s in zip(steps, steps[1:]):
                prev_lk = links[prev_s["linkId"]]
                cur_lk = links[cur_s["linkId"]]
                new_mph = int(cur_lk.get("speedLimitMph", 30))
                if int(prev_lk.get("speedLimitMph", 30)) == new_mph:
                    continue
                tx_node_id = (
                    prev_lk["from"]
                    if prev_s.get("direction", "forward") == "backward"
                    else prev_lk["to"]
                )
                nx, nz = nodes[tx_node_id]["x"], nodes[tx_node_id]["z"]
                has_sign = any(
                    int(sg.get("mph", 0)) == new_mph
                    and math.hypot(sg["x"] - nx, sg["z"] - nz) <= 30.0
                    for sg in signs
                )
                if not has_sign:
                    sx, sz, hdg, sign_lid = _place_clear_sign(
                        prev_lk,
                        prev_s.get("direction", "forward"),
                        cur_lk,
                        cur_s.get("direction", "forward"),
                        nx,
                        nz,
                        graph,
                        signs,
                    )
                    signs.append(
                        {
                            "id": f"sp_{next_idx:03d}",
                            "x": round(sx, 3),
                            "z": round(sz, 3),
                            "heading": round(hdg, 2),
                            "mph": new_mph,
                            "kind": "start",
                            "linkId": sign_lid,
                        }
                    )
                    next_idx += 1
                    added += 1
        if added > 0:
            ss_doc["speedSigns"] = signs
            ss_path.write_text(json.dumps(ss_doc, indent=2) + "\n", encoding="utf-8")

    # School 20 linkIds
    school20_links: set[str] = set()
    ws_path = city_dir / "warning_signs.json"
    if ws_path.is_file():
        for w in json.loads(ws_path.read_text(encoding="utf-8")).get("warningSigns", []):
            if w.get("kind") == "school" and w.get("schoolZone20"):
                school20_links.add(w["linkId"])

    sign_by_link_mph = {(sg["linkId"], int(sg["mph"])) for sg in signs}

    # Group connected links of the same mph into zones
    node_to_links: dict[str, list[str]] = defaultdict(list)
    for lk in rp["links"]:
        node_to_links[lk["from"]].append(lk["id"])
        node_to_links[lk["to"]].append(lk["id"])

    visited: set[str] = set()
    zones: list[dict[str, Any]] = []
    z_idx = 0
    for lk in sorted(rp["links"], key=lambda x: x["id"]):
        lid = lk["id"]
        if lid in visited:
            continue
        mph = int(lk.get("speedLimitMph", 30))
        comp: list[str] = []
        q = deque([lid])
        visited.add(lid)
        while q:
            cur_id = q.popleft()
            comp.append(cur_id)
            cur_obj = links[cur_id]
            for nid in (cur_obj["from"], cur_obj["to"]):
                for nb_id in node_to_links[nid]:
                    if nb_id not in visited and int(links[nb_id].get("speedLimitMph", 30)) == mph:
                        visited.add(nb_id)
                        q.append(nb_id)
        z_idx += 1
        comp_sorted = sorted(comp)
        zones.append(
            {
                "zoneId": f"sz_{z_idx:03d}",
                "linkIds": comp_sorted,
                "mph": mph,
                "signed": any((cid, mph) in sign_by_link_mph for cid in comp_sorted),
                "school20": mph == 20 and any(cid in school20_links for cid in comp_sorted),
                "temporary": False,
            }
        )

    doc = {
        "speedZonesFormatVersion": "0.1",
        "packId": rp["packId"],
        "zones": zones,
    }
    out_path = city_dir / "speed_zones.json"
    out_path.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")
    validate_speedzones_file(out_path)
    return doc


def main() -> None:
    for cdir in sorted(p for p in CITIES_DIR.iterdir() if p.is_dir()):
        doc = build_speed_zones_for_pack(cdir)
        print(f"{cdir.name}: {len(doc['zones'])} speed zones")


if __name__ == "__main__":
    main()
