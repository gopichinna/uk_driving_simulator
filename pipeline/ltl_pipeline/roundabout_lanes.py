"""Generate roundabout_lanes.json for every city pack with roundabouts."""

from __future__ import annotations

import json
import math
from collections import defaultdict, deque
from pathlib import Path
from typing import Any

from ltl_pipeline.lane_changes import load_osm_way_tags
from ltl_pipeline.schema import REPO_ROOT, validate_roundaboutlanes_file

CITIES_DIR = REPO_ROOT / "content" / "cities"


def _clockwise_angle_deg(x: float, z: float, cx: float, cz: float) -> float:
    return math.degrees(math.atan2(x - cx, z - cz)) % 360.0


def _map_turn_tokens_to_exits(tokens: list[str], exit_count: int) -> list[int]:
    exits: set[int] = set()
    for tok in tokens:
        if tok in ("left", "slight_left"):
            exits.add(1)
        elif tok == "through":
            if exit_count <= 2:
                exits.add(1)
            elif exit_count <= 4:
                exits.add(2)
            else:
                exits.update((2, 3))
        elif tok in ("right", "slight_right", "reverse"):
            if exit_count >= 3:
                exits.update(range(3, exit_count + 1))
            else:
                exits.add(exit_count)
    return sorted(e for e in exits if 1 <= e <= exit_count)


def _default_serves_exits(lane_idx: int, num_lanes: int, exit_count: int) -> list[int]:
    if exit_count <= 0:
        return []
    if num_lanes == 1:
        return list(range(1, exit_count + 1))
    if lane_idx == 0:
        return [e for e in (1, 2) if e <= exit_count]
    if lane_idx == num_lanes - 1:
        return list(range(3, exit_count + 1)) if exit_count >= 3 else [exit_count]
    return [2] if exit_count >= 3 else [1]


def _extract_turn_lanes_str(tags: dict[str, str], forward: bool) -> str | None:
    if forward:
        val = tags.get("turn:lanes:forward") or tags.get("turn:lanes")
    else:
        val = tags.get("turn:lanes:backward")
    if not val or "|" not in val and val.strip() in ("", "none"):
        return None
    parts = [p.strip() for p in val.split("|")]
    if all(p in ("", "none") for p in parts):
        return None
    return val


def build_roundabout_lanes_for_pack(
    city_dir: Path, way_tags: dict[int, dict[str, str]]
) -> dict[str, Any]:
    """Build and write roundabout_lanes.json for a city pack."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    nodes = {n["id"]: n for n in rp["nodes"]}

    rbt_links = [
        lk
        for lk in rp["links"]
        if way_tags.get(int(lk.get("osmWayId", 0)), {}).get("junction") == "roundabout"
    ]
    adj: dict[str, set[str]] = defaultdict(set)
    rbt_node_ids: set[str] = set()
    for lk in rbt_links:
        adj[lk["from"]].add(lk["to"])
        adj[lk["to"]].add(lk["from"])
        rbt_node_ids.add(lk["from"])
        rbt_node_ids.add(lk["to"])

    visited: set[str] = set()
    roundabouts: list[dict[str, Any]] = []
    idx = 0
    for nid in sorted(rbt_node_ids):
        if nid in visited:
            continue
        comp: set[str] = set()
        q = deque([nid])
        visited.add(nid)
        while q:
            cur = q.popleft()
            comp.add(cur)
            for nb in adj[cur]:
                if nb not in visited:
                    visited.add(nb)
                    q.append(nb)

        comp_links = [lk for lk in rbt_links if lk["from"] in comp and lk["to"] in comp]
        ring_lanes = max(
            [int(lk.get("lanesForward", 1)) for lk in comp_links] or [1]
        )
        cx = round(sum(nodes[c]["x"] for c in comp) / len(comp), 3)
        cz = round(sum(nodes[c]["z"] for c in comp) / len(comp), 3)

        exit_nodes: list[tuple[dict[str, Any], str, str, bool]] = []
        entry_arms_raw: list[tuple[dict[str, Any], str, bool]] = []
        for lk in rp["links"]:
            u, v = lk["from"], lk["to"]
            if u in comp and v not in comp:
                exit_nodes.append((lk, lk["id"], u, True))
                if not lk.get("oneway", False) and int(lk.get("lanesBackward", 0)) > 0:
                    entry_arms_raw.append((lk, u, False))
            elif v in comp and u not in comp:
                entry_arms_raw.append((lk, v, True))
                if not lk.get("oneway", False) and int(lk.get("lanesBackward", 0)) > 0:
                    exit_nodes.append((lk, lk["id"] + "_rev", v, False))

        if not exit_nodes or not entry_arms_raw:
            continue

        idx += 1
        exit_count = len(exit_nodes)
        entry_arms: list[dict[str, Any]] = []
        for lk, entry_nid, is_forward in sorted(entry_arms_raw, key=lambda x: x[0]["id"]):
            tags = way_tags.get(int(lk.get("osmWayId", 0)), {})
            tl_str = _extract_turn_lanes_str(tags, is_forward)
            num_lanes = max(
                1,
                int(lk.get("lanesForward", 1) if is_forward else lk.get("lanesBackward", 1)),
            )

            entry_lanes: list[dict[str, Any]] = []
            if tl_str is not None:
                parts = [p.strip() for p in tl_str.split("|")]
                for lane_i, part in enumerate(parts):
                    tokens = [t.strip() for t in part.split(";") if t.strip()]
                    mapped = _map_turn_tokens_to_exits(tokens, exit_count)
                    if mapped:
                        entry_lanes.append(
                            {
                                "lane": lane_i,
                                "ringLane": min(lane_i, ring_lanes - 1),
                                "servesExits": mapped,
                                "source": "osm_turn_lanes",
                            }
                        )
                    else:
                        entry_lanes.append(
                            {
                                "lane": lane_i,
                                "ringLane": min(lane_i, ring_lanes - 1),
                                "servesExits": _default_serves_exits(
                                    lane_i, len(parts), exit_count
                                ),
                                "source": "markings_guess",
                            }
                        )
            else:
                for lane_i in range(num_lanes):
                    entry_lanes.append(
                        {
                            "lane": lane_i,
                            "ringLane": min(lane_i, ring_lanes - 1),
                            "servesExits": _default_serves_exits(
                                lane_i, num_lanes, exit_count
                            ),
                            "source": "markings_guess",
                        }
                    )

            entry_arms.append(
                {
                    "armLinkId": lk["id"],
                    "entryNodeId": entry_nid,
                    "exitCount": exit_count,
                    "entryLanes": entry_lanes,
                }
            )

        exit_arms: list[dict[str, Any]] = []
        for lk, arm_id, exit_nid, is_forward in sorted(exit_nodes, key=lambda x: x[1]):
            num_exit_lanes = max(
                1,
                int(lk.get("lanesForward", 1) if is_forward else lk.get("lanesBackward", 1)),
            )
            exit_lanes: list[dict[str, Any]] = []
            for j in range(num_exit_lanes):
                if j == 0:
                    from_ring = [0]
                elif j == num_exit_lanes - 1:
                    from_ring = list(range(min(j, ring_lanes - 1), ring_lanes))
                else:
                    from_ring = [min(j, ring_lanes - 1)]
                exit_lanes.append(
                    {
                        "lane": j,
                        "fromRingLanes": from_ring,
                        "source": "markings_guess",
                    }
                )
            exit_arms.append(
                {
                    "armLinkId": arm_id,
                    "exitNodeId": exit_nid,
                    "exitLanes": exit_lanes,
                }
            )

        roundabouts.append(
            {
                "id": f"rbt_{idx:03d}",
                "centerX": cx,
                "centerZ": cz,
                "ringLanes": ring_lanes,
                "exitCount": exit_count,
                "entryArms": entry_arms,
                "exitArms": exit_arms,
            }
        )

    doc = {
        "roundaboutLanesFormatVersion": "0.1",
        "packId": rp["packId"],
        "roundabouts": roundabouts,
    }
    out_path = city_dir / "roundabout_lanes.json"
    out_path.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")
    validate_roundaboutlanes_file(out_path)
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
        doc = build_roundabout_lanes_for_pack(cdir, way_tags)
        arms = sum(len(r["entryArms"]) for r in doc["roundabouts"])
        osm_lanes = sum(
            1
            for r in doc["roundabouts"]
            for a in r["entryArms"]
            for ln in a["entryLanes"]
            if ln["source"] == "osm_turn_lanes"
        )
        print(
            f"{cdir.name}: {len(doc['roundabouts'])} roundabouts, "
            f"{arms} entry arms, {osm_lanes} osm_turn_lanes"
        )


if __name__ == "__main__":
    main()
