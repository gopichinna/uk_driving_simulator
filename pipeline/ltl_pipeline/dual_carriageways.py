"""Generate dual_carriageways.json for every city pack (R54.2)."""

from __future__ import annotations

import heapq
import json
import math
from collections import defaultdict
from pathlib import Path
from typing import Any

from ltl_pipeline.lane_changes import load_osm_way_tags
from ltl_pipeline.schema import REPO_ROOT, validate_dualcarriageways_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
MAX_JUNC_SEARCH_M = 2000.0


def _link_length_m(geom: list[list[float]]) -> float:
    total = 0.0
    for i in range(1, len(geom)):
        dx = geom[i][0] - geom[i - 1][0]
        dz = geom[i][1] - geom[i - 1][1]
        total += math.hypot(dx, dz)
    return round(total, 2)


def _bearing_deg(p0: list[float], p1: list[float]) -> float:
    return math.degrees(math.atan2(p1[0] - p0[0], p1[1] - p0[1])) % 360.0


def _is_climbing_lane(tags: dict[str, str]) -> bool:
    for key in (
        "climbing_lane",
        "lanes:forward:description",
        "overtaking:lanes:forward",
        "lane_markings",
    ):
        val = tags.get(key, "").lower()
        if (
            "climbing" in val
            or "crawler" in val
            or (key == "climbing_lane" and val in ("yes", "forward"))
        ):
            return True
    lanes_fwd = tags.get("lanes:forward", "").lower()
    return "climbing" in lanes_fwd or "overtaking" in lanes_fwd


def _next_right_turn_ahead_m(
    start_link: dict[str, Any],
    out_adj: dict[str, list[dict[str, Any]]],
    link_lengths: dict[str, float],
) -> float | None:
    """Return distance in metres from the end of start_link to the next right-turn junction."""
    geom = start_link.get("geometry", [])
    if len(geom) < 2:
        return None
    start_heading = _bearing_deg(geom[-2], geom[-1])
    pq: list[tuple[float, str, float]] = [(0.0, start_link["to"], start_heading)]
    best: dict[str, float] = {start_link["to"]: 0.0}

    while pq:
        dist, nid, in_hdg = heapq.heappop(pq)
        if dist > MAX_JUNC_SEARCH_M or dist > best.get(nid, float("inf")):
            continue
        outgoing = out_adj.get(nid, [])
        if len(outgoing) >= 2:
            for cand in outgoing:
                cgeom = cand.get("geometry", [])
                if len(cgeom) < 2:
                    continue
                out_hdg = _bearing_deg(cgeom[0], cgeom[1])
                delta = (out_hdg - in_hdg + 360.0) % 360.0
                if 25.0 <= delta <= 165.0:
                    return round(dist, 1)
        for nxt in outgoing:
            if nxt["id"] == start_link["id"]:
                continue
            ndist = dist + link_lengths.get(nxt["id"], 0.0)
            if ndist <= MAX_JUNC_SEARCH_M and ndist < best.get(nxt["to"], float("inf")):
                ngeom = nxt.get("geometry", [])
                nhdg = _bearing_deg(ngeom[-2], ngeom[-1]) if len(ngeom) >= 2 else in_hdg
                best[nxt["to"]] = ndist
                heapq.heappush(pq, (ndist, nxt["to"], nhdg))
    return None


def build_dual_carriageways_for_pack(
    city_dir: Path, way_tags: dict[int, dict[str, str]]
) -> dict[str, Any]:
    """Build and write dual_carriageways.json for a city pack."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    out_adj: dict[str, list[dict[str, Any]]] = defaultdict(list)
    link_lengths: dict[str, float] = {}
    for lk in rp["links"]:
        out_adj[lk["from"]].append(lk)
        link_lengths[lk["id"]] = _link_length_m(lk.get("geometry", []))

    dual_links: list[dict[str, Any]] = []
    for lk in sorted(rp["links"], key=lambda x: x["id"]):
        if not lk.get("oneway", False):
            continue
        lanes = int(lk.get("lanesForward", 1))
        if lanes < 2:
            continue
        tags = way_tags.get(int(lk.get("osmWayId", 0)), {})
        if tags.get("junction") == "roundabout":
            continue
        dual_links.append(
            {
                "linkId": lk["id"],
                "lanes": lanes,
                "speedLimitMph": int(lk.get("speedLimitMph", 30)),
                "climbingLane": _is_climbing_lane(tags),
                "juncAhead": _next_right_turn_ahead_m(lk, out_adj, link_lengths),
                "lengthM": link_lengths[lk["id"]],
            }
        )

    doc = {
        "dualCarriagewaysFormatVersion": "0.1",
        "packId": rp["packId"],
        "links": dual_links,
    }
    out_path = city_dir / "dual_carriageways.json"
    out_path.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")
    validate_dualcarriageways_file(out_path)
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
        doc = build_dual_carriageways_for_pack(cdir, way_tags)
        print(f"{cdir.name}: {len(doc['links'])} dual carriageway links")


if __name__ == "__main__":
    main()
