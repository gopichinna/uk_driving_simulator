# ruff: noqa: E501
"""Audit world signs and place top 10 warning/regulatory sign kinds into pack warning_signs.json."""

from __future__ import annotations

import json
import math
from collections import Counter, defaultdict
from pathlib import Path
from typing import Any

import yaml
from shapely.geometry import Point, Polygon
from shapely.strtree import STRtree

from ltl_pipeline.direction_signs import RoadGraph
from ltl_pipeline.schema import REPO_ROOT, validate_signs_placed_file
from ltl_pipeline.sign_audit import angle_diff_deg, local_link_heading_deg

CITIES_DIR = REPO_ROOT / "content" / "cities"
SIGNS_YAML = REPO_ROOT / "content" / "countries" / "gb" / "signs.yaml"
SPEC_MD = REPO_ROOT / "docs" / "specs" / "signs-in-world.md"

ROAD_RANK = {
    "motorway": 6,
    "motorway_link": 5,
    "trunk": 5,
    "trunk_link": 4,
    "primary": 4,
    "primary_link": 3,
    "secondary": 3,
    "secondary_link": 2,
    "tertiary": 2,
    "tertiary_link": 1,
    "unclassified": 1,
    "residential": 1,
    "service": 0,
}

DIAGRAM_REFS = {
    "school": "Diagram 545 (Children going to or from school) + Diagram 546 (School plate)",
    "road_humps": "Diagram 557.1 (Road humps)",
    "road_narrows": "Diagram 516 / 517 (Road narrows)",
    "pedestrians_in_road": "Diagram 544.1 (Pedestrians in road ahead)",
    "queues_likely": "Diagram 584 (Traffic queues likely ahead)",
    "bend_ahead": "Diagram 512 (Bend ahead)",
    "give_way": "Diagram 602 (Give way)",
    "roundabout_ahead": "Diagram 510 (Roundabout ahead)",
    "traffic_signals_ahead": "Diagram 543 (Traffic signals ahead)",
    "cycle_route_ahead": "Diagram 950 (Cycle route ahead)",
    "one_way": "Diagram 652 (One-way traffic)",
    "dual_carriageway_ends": "Diagram 520 (Dual carriageway ends ahead)",
    "mini_roundabout": "Diagram 611.1 (Mini-roundabout)",
    "no_entry": "Diagram 616 (No entry)",
    "ahead_only": "Diagram 606 (Ahead only)",
    "keep_left": "Diagram 610 (Keep left)",
    "pedestrian_crossing_ahead": "Diagram 544 (Pedestrian crossing ahead)",
    "crossroads_ahead": "Diagram 504 (Crossroads ahead)",
    "t_junction_ahead": "Diagram 505 (T-junction ahead)",
    "side_road_right": "Diagram 506.1 (Side road on right ahead)",
    "side_road_left": "Diagram 506.1 (Side road on left ahead)",
    "stop": "Diagram 601.1 (Stop and give way)",
}

SIGN_IDS = {
    "school": "GB.SIGN.SCHOOL_CHILDREN",
    "road_humps": "GB.SIGN.ROAD_HUMP",
    "road_narrows": "GB.SIGN.ROAD_NARROWS_BOTH",
    "pedestrians_in_road": "GB.SIGN.PEDESTRIANS_IN_ROAD",
    "queues_likely": "GB.SIGN.QUEUES_LIKELY",
    "give_way": "GB.SIGN.GIVE_WAY",
    "roundabout_ahead": "GB.SIGN.ROUNDABOUT_AHEAD",
    "traffic_signals_ahead": "GB.SIGN.TRAFFIC_SIGNALS_AHEAD",
    "cycle_route_ahead": "GB.SIGN.CYCLE_ROUTE_AHEAD",
    "one_way": "GB.SIGN.ONE_WAY",
    "dual_carriageway_ends": "GB.SIGN.DUAL_CARRIAGEWAY_ENDS",
    "mini_roundabout": "GB.SIGN.MINI_ROUNDABOUT_ORDER",
    "no_entry": "GB.SIGN.NO_ENTRY",
    "ahead_only": "GB.SIGN.AHEAD_ONLY",
    "keep_left": "GB.SIGN.KEEP_LEFT",
    "pedestrian_crossing_ahead": "GB.SIGN.PEDESTRIAN_CROSSING_AHEAD",
    "crossroads_ahead": "GB.SIGN.CROSSROADS_AHEAD",
    "t_junction_ahead": "GB.SIGN.T_JUNCTION_PRIORITY",
    "side_road_right": "GB.SIGN.SIDE_ROAD_RIGHT",
    "side_road_left": "GB.SIGN.SIDE_ROAD_LEFT",
    "stop": "GB.SIGN.STOP",
}


def _heading_deg(p0: list[float], p1: list[float]) -> float:
    dx = p1[0] - p0[0]
    dz = p1[1] - p0[1]
    return round((math.degrees(math.atan2(dx, dz)) + 360.0) % 360.0, 2)


def _point_along(geom: list[list[float]], dist_from_end: float) -> tuple[float, float, float] | None:
    if len(geom) < 2:
        return None
    total = 0.0
    segs: list[tuple[list[float], list[float], float]] = []
    for a, b in zip(geom, geom[1:]):
        seg_len = math.hypot(b[0] - a[0], b[1] - a[1])
        segs.append((a, b, seg_len))
        total += seg_len
    if total < 5.0:
        return None
    target = max(2.0, min(total - 2.0, total - dist_from_end))
    acc = 0.0
    for a, b, seg_len in segs:
        if acc + seg_len >= target and seg_len > 1e-6:
            t = (target - acc) / seg_len
            return round(a[0] + t * (b[0] - a[0]), 3), round(a[1] + t * (b[1] - a[1]), 3), _heading_deg(a, b)
        acc += seg_len
    a, b, _ = segs[-1]
    return round(b[0], 3), round(b[1], 3), _heading_deg(a, b)


def _offset_left(
    x: float, z: float, heading: float, width_m: float
) -> tuple[float, float, float]:
    rad = math.radians(heading)
    # Forward is (sin, cos); left kerb is (-cos, sin)
    offset = max(3.5, width_m * 0.5 + 1.5)
    return round(x - math.cos(rad) * offset, 3), round(z + math.sin(rad) * offset, 3), heading


def _place_for_pack(city_dir: Path) -> Counter[str]:
    rp_path = city_dir / "roadpack.json"
    ws_path = city_dir / "warning_signs.json"
    if not rp_path.is_file() or not ws_path.is_file():
        return Counter()

    rp = json.loads(rp_path.read_text(encoding="utf-8"))
    graph = RoadGraph(rp)
    ws_doc = json.loads(ws_path.read_text(encoding="utf-8"))
    nodes = {n["id"]: n for n in rp.get("nodes", [])}
    links = rp.get("links", [])
    link_map = {lk["id"]: lk for lk in links}
    link_widths = {lk["id"]: float(lk.get("widthM", 7.0)) for lk in links}

    b_polys: list[Polygon] = []
    b_path = city_dir / "buildings.json"
    if b_path.is_file():
        b_doc = json.loads(b_path.read_text(encoding="utf-8"))
        for b in b_doc.get("buildings", []):
            fp = b.get("footprint") or []
            if len(fp) >= 3:
                poly = Polygon(fp)
                if poly.is_valid and not poly.is_empty:
                    b_polys.append(poly)
    b_tree = STRtree(b_polys) if b_polys else None

    # Preserve existing school signs untouched, ensuring signId is set
    kept = []
    for w in ws_doc.get("warningSigns", []):
        if w.get("kind") == "school":
            nw = dict(w)
            nw.setdefault("signId", SIGN_IDS["school"])
            kept.append(nw)
    placed_keys: set[tuple[str, str]] = {(w["kind"], w.get("linkId", "")) for w in kept}
    placed_pts: list[tuple[float, float]] = [(float(w["x"]), float(w["z"])) for w in kept]
    added: list[dict[str, Any]] = []

    adj_links: dict[str, list[dict[str, Any]]] = defaultdict(list)
    for lk in links:
        adj_links[lk["from"]].append(lk)
        adj_links[lk["to"]].append(lk)

    zebra_links: set[str] = set()
    for cr in rp.get("crossings", []):
        if cr.get("type") == "zebra" and cr.get("linkId"):
            zebra_links.add(cr["linkId"])

    def add_sign(
        kind: str,
        link_id: str,
        pt: tuple[float, float, float] | None,
        extra: dict[str, Any] | None = None,
    ) -> None:
        if pt is None or (kind, link_id) in placed_keys:
            return
        ox, oz, hdg = _offset_left(pt[0], pt[1], pt[2], link_widths.get(link_id, 7.0))
        if graph.on_carriageway(ox, oz, min_clearance_m=0.8):
            return
        if b_tree is not None:
            spt = Point(ox, oz)
            if any(b_polys[int(bi)].covers(spt) for bi in b_tree.query(spt)):
                return
        if any(math.hypot(ox - px, oz - pz) < 4.0 for px, pz in placed_pts):
            return
        l_hdg = local_link_heading_deg(link_map[link_id]["geometry"], ox, oz)
        if min(angle_diff_deg(hdg, l_hdg), angle_diff_deg(hdg, (l_hdg + 180.0) % 360.0)) > 25.0:
            return
        placed_keys.add((kind, link_id))
        placed_pts.append((ox, oz))
        row: dict[str, Any] = {
            "id": f"ws_{len(kept) + len(added) + 1:04d}",
            "kind": kind,
            "x": ox,
            "z": oz,
            "heading": hdg,
            "linkId": link_id,
            "diagramRef": DIAGRAM_REFS[kind],
        }
        if extra:
            row.update(extra)
        if "signId" not in row and kind in SIGN_IDS:
            row["signId"] = SIGN_IDS[kind]
        added.append(row)

    for lk in links:
        lid = lk["id"]
        geom = lk.get("geometry", [])
        if len(geom) < 2:
            continue
        rc = lk.get("roadClass", "unclassified")
        rank = ROAD_RANK.get(rc, 1)
        to_node = nodes.get(lk["to"], {})
        from_node = nodes.get(lk["from"], {})

        # 1. roundabout_ahead & 11. mini_roundabout
        if to_node.get("kind") == "mini_roundabout" and from_node.get("kind") != "mini_roundabout":
            add_sign("mini_roundabout", lid, _point_along(geom, 14.0))
        elif to_node.get("kind") == "roundabout" and from_node.get("kind") != "roundabout":
            add_sign("roundabout_ahead", lid, _point_along(geom, 35.0))

        # 2. traffic_signals_ahead & 3. queues_likely
        if to_node.get("trafficSignals"):
            add_sign("traffic_signals_ahead", lid, _point_along(geom, 45.0))
            if rank >= 4:
                add_sign("queues_likely", lid, _point_along(geom, 75.0))

        # 4. give_way & 12. stop (minor link entering higher-class junction without signals)
        if to_node.get("kind") == "junction" and not to_node.get("trafficSignals"):
            other_ranks = [ROAD_RANK.get(o.get("roadClass", "unclassified"), 1) for o in adj_links[lk["to"]] if o["id"] != lid]
            if other_ranks and max(other_ranks) > rank:
                if max(other_ranks) >= 4 and rank <= 1:
                    add_sign("stop", lid, _point_along(geom, 10.0))
                else:
                    add_sign("give_way", lid, _point_along(geom, 12.0))

        # 5. bend_ahead (sharp angle >= 45 deg inside link, with side + double)
        if len(geom) >= 3:
            for idx, (a, b, c) in enumerate(zip(geom, geom[1:], geom[2:])):
                h1 = _heading_deg(a, b)
                h2 = _heading_deg(b, c)
                sdiff = (h2 - h1 + 180.0) % 360.0 - 180.0
                if abs(sdiff) >= 45.0 and math.hypot(b[0] - a[0], b[1] - a[1]) >= 15.0:
                    side = "right" if sdiff > 0 else "left"
                    is_double = False
                    for a2, b2, c2 in zip(geom[idx + 1 :], geom[idx + 2 :], geom[idx + 3 :]):
                        nh1 = _heading_deg(a2, b2)
                        nh2 = _heading_deg(b2, c2)
                        ndiff = (nh2 - nh1 + 180.0) % 360.0 - 180.0
                        if abs(ndiff) >= 35.0 and ndiff * sdiff < 0:
                            is_double = True
                            break
                    if is_double:
                        bsig = "GB.SIGN.DOUBLE_BEND_RIGHT" if side == "right" else "GB.SIGN.DOUBLE_BEND_LEFT"
                    else:
                        bsig = "GB.SIGN.BEND_RIGHT" if side == "right" else "GB.SIGN.BEND_LEFT"
                    add_sign(
                        "bend_ahead",
                        lid,
                        (round(a[0], 3), round(a[1], 3), h1),
                        {"side": side, "double": is_double, "signId": bsig},
                    )
                    break

        # 6. road_narrows (same class, width drops >= 2.0m at to_node)
        for o in adj_links[lk["to"]]:
            if o["id"] != lid and o.get("roadClass") == rc and (lk.get("widthM", 0) - o.get("widthM", 0)) >= 2.0:
                add_sign("road_narrows", lid, _point_along(geom, 25.0))
                break

        # 7. pedestrians_in_road (no sidewalk on residential/unclassified/tertiary)
        if lk.get("sidewalk") == "none" and rc in ("residential", "unclassified", "tertiary") and lk.get("speedLimitMph", 30) <= 40:
            add_sign("pedestrians_in_road", lid, _point_along(geom, 20.0))

        # 8. cycle_route_ahead
        if lk.get("cycleLane") in ("advisory", "mandatory", "track"):
            add_sign("cycle_route_ahead", lid, _point_along(geom, 15.0))

        # 9. one_way (non-motorway)
        if lk.get("oneway") and rc not in ("motorway", "motorway_link"):
            add_sign("one_way", lid, _point_along(geom, max(5.0, sum(math.hypot(b[0]-a[0], b[1]-a[1]) for a,b in zip(geom, geom[1:])) - 8.0)))

        # 10. dual_carriageway_ends
        if lk.get("oneway") and rc in ("primary", "trunk"):
            for o in adj_links[lk["to"]]:
                if o["id"] != lid and not o.get("oneway") and o.get("roadClass") == rc:
                    add_sign("dual_carriageway_ends", lid, _point_along(geom, 40.0))
                    break

        # 13. no_entry (exit end of a oneway street facing wrong-way entry)
        if lk.get("oneway") and rc not in ("motorway", "motorway_link"):
            end_pt = _point_along(geom, 6.0)
            if end_pt is not None:
                add_sign("no_entry", lid, (end_pt[0], end_pt[1], (end_pt[2] + 180.0) % 360.0))

        # 14. ahead_only (junction with single straight-ahead oneway continuation)
        outgoing = [o for o in adj_links[lk["to"]] if o["id"] != lid and o["from"] == lk["to"]]
        if len(outgoing) == 1 and outgoing[0].get("oneway") and rc not in ("motorway", "motorway_link"):
            add_sign("ahead_only", lid, _point_along(geom, 16.0))

        # 15. keep_left (start of a oneway divided carriageway from two-way link)
        if lk.get("oneway") and rc in ("primary", "trunk", "secondary"):
            if any(not o.get("oneway") for o in adj_links[lk["from"]] if o["id"] != lid):
                total_len = sum(math.hypot(b[0] - a[0], b[1] - a[1]) for a, b in zip(geom, geom[1:]))
                add_sign("keep_left", lid, _point_along(geom, max(5.0, total_len - 5.0)))

        # 16. pedestrian_crossing_ahead (approaching zebra crossing)
        if lid in zebra_links:
            add_sign("pedestrian_crossing_ahead", lid, _point_along(geom, 30.0))

        # 17-20. crossroads_ahead, t_junction_ahead, side_road_left, side_road_right
        if to_node.get("kind") == "junction" and not to_node.get("trafficSignals"):
            others = [o for o in adj_links[lk["to"]] if o["id"] != lid]
            if len(others) >= 3:
                add_sign("crossroads_ahead", lid, _point_along(geom, 28.0))
            elif len(others) == 2:
                app_hdg = _heading_deg(geom[-2], geom[-1])
                other_diffs = []
                for o in others:
                    og = o.get("geometry", [])
                    if len(og) >= 2:
                        oh = _heading_deg(og[0], og[1]) if o["from"] == lk["to"] else _heading_deg(og[-1], og[-2])
                        other_diffs.append((oh - app_hdg + 180.0) % 360.0 - 180.0)
                if rank <= 2 and all(abs(d) > 40.0 for d in other_diffs):
                    add_sign("t_junction_ahead", lid, _point_along(geom, 24.0))
                elif rank >= 2 and any(abs(d) < 30.0 for d in other_diffs):
                    side_diffs = [d for d in other_diffs if abs(d) >= 40.0]
                    if side_diffs:
                        if side_diffs[0] > 0:
                            add_sign("side_road_right", lid, _point_along(geom, 28.0))
                        else:
                            add_sign("side_road_left", lid, _point_along(geom, 28.0))

    all_ws = kept + added
    ws_doc["warningSigns"] = all_ws
    ws_doc.setdefault("source", {}).setdefault("diagramRefs", {}).update(DIAGRAM_REFS)
    ws_path.write_text(json.dumps(ws_doc, indent=2) + "\n", encoding="utf-8")
    validate_signs_placed_file(ws_path)
    return Counter(w["kind"] for w in all_ws)


def _osm_feasibility(sign: dict[str, Any]) -> tuple[str, str]:
    cat = sign["category"]
    sid = sign["id"]
    if sid in ("GB.SIGN.SPEED_20", "GB.SIGN.SPEED_30", "GB.SIGN.SPEED_40", "GB.SIGN.SPEED_50", "GB.SIGN.SPEED_60", "GB.SIGN.SPEED_70", "GB.SIGN.NATIONAL_SPEED_LIMIT", "GB.SIGN.ZONE_20"):
        return "yes", "`maxspeed`, `zone:maxspeed`, `traffic_sign=GB:670/671`"
    if sid in ("GB.SIGN.GIVE_WAY", "GB.SIGN.STOP", "GB.SIGN.ROUNDABOUT_AHEAD", "GB.SIGN.MINI_ROUNDABOUT_ORDER", "GB.SIGN.TRAFFIC_SIGNALS_AHEAD", "GB.SIGN.ONE_WAY", "GB.SIGN.NO_ENTRY", "GB.SIGN.BUS_LANE", "GB.SIGN.CYCLE_LANE", "GB.SIGN.SCHOOL_CHILDREN"):
        return "yes", "`highway=give_way/stop/traffic_signals`, `junction=roundabout`, `oneway=yes`, `busway`, `cycleway`, `amenity=school`"
    if cat == "road_markings":
        return "yes with assumptions", "`crossing=zebra`, `highway=cycleway`, `parking:lane`, `overtaking=no`, inferred junction geometry"
    if cat == "traffic_light_signals":
        return "yes with assumptions", "`highway=traffic_signals`, `crossing=traffic_signals`, `traffic_signals:arrow`, motorway gantry tags"
    if cat == "level_crossings":
        return "yes", "`railway=level_crossing`, `crossing:barrier`, `crossing:light`, `railway=tram_level_crossing`"
    if cat in ("direction_and_motorway",):
        return "yes with assumptions", "`highway=motorway/primary`, `destination`, `destination:ref`, `highway=motorway_junction`"
    if cat in ("warning", "regulatory", "information"):
        return "yes with assumptions" if sign["subcategory"] in ("speed", "orders", "bends_and_junctions", "road_layout", "pedestrians", "parking_and_waiting", "urban") else "no", "`traffic_sign=GB:*`, `traffic_calming`, `hazard`, `maxheight`, `maxweight`, `maxwidth`, `amenity=hospital/parking`"
    return "no", "Temporary, officer hand signal, or vehicle-mounted marking (not mapped in OSM)"


def write_spec(pack_counts: dict[str, Counter[str]]) -> None:
    signs = yaml.safe_load(SIGNS_YAML.read_text(encoding="utf-8"))["signs"]
    lines = [
        "# Signs in the World (R78.4)",
        "",
        "## 1. What Unity draws in the 3D world today",
        "Audited `unity/Assets/Editor/ProjectSetup.Wolverhampton.cs`, `ProjectSetup.cs`, and `Scripts/WolverhamptonCourse.cs` (read-only):",
        "- `direction_signs.json` — green/white/blue advance direction boards.",
        "- `speed_signs.json` — circular speed limit signs (`start` and `repeater`, 20–70 mph).",
        "- `warning_signs.json` — currently renders `kind == \"school\"` triangles/plates only; other kinds are safely ignored until Unity adds meshes.",
        "- `bus_stops.json` — bus stop flags along bus routes.",
        "- `motorway_signs.json` — blue motorway advance/exit boards, 300/200/100 yd countdowns, and orange Emergency Refuge Area signs.",
        "- Road markings & signals — zebra crossings, signalled crossings, and traffic light poles from `roadpack.json` + crossing packs.",
        "",
        "## 2. Placed `warning_signs.json` counts after R78.4 pipeline update",
        "",
        "| Pack | school | roundabout_ahead | traffic_signals_ahead | give_way | bend_ahead | road_narrows | pedestrians_in_road | cycle_route_ahead | one_way | dual_carriageway_ends | queues_likely | Total |",
        "|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|",
    ]
    cols = ["school", "roundabout_ahead", "traffic_signals_ahead", "give_way", "bend_ahead", "road_narrows", "pedestrians_in_road", "cycle_route_ahead", "one_way", "dual_carriageway_ends", "queues_likely"]
    for pack in sorted(pack_counts):
        c = pack_counts[pack]
        vals = " | ".join(str(c[k]) for k in cols)
        lines.append(f"| `{pack}` | {vals} | {sum(c.values())} |")

    lines.extend([
        "",
        "## 3. Proposals to teach signs where the learner meets them",
        "1. **Render the 10 new `warning_signs.json` kinds in Unity:** `WolverhamptonCourse` / `ProjectSetup` already loads `warning_signs.json`; mapping `kind` to the corresponding 512px PNG texture from `content/countries/gb/signs/` puts real UK signs at every junction, bend, roundabout, and one-way street.",
        "2. **Trigger sign toast / coach prompt on approach:** When passing a `warning_signs.json` entry within 35 m, Guided Coach (R79.5) can show the sign card and its `whatToDo` line.",
        "3. **Link scenario briefings to nearby signs:** Scenarios on `wolverhampton`, `coventry`, and `suburb_practice` can reference the exact `warning_signs.json` IDs along the route.",
        "",
        "## 4. Full 307-sign catalogue OSM placement feasibility",
        "",
        "| Sign ID | Name | Category | Placeable from OSM? | OSM tags / data needed |",
        "|---|---|---|---|---|",
    ])
    for s in signs:
        feas, osm = _osm_feasibility(s)
        lines.append(f"| `{s['id']}` | {s['name']} | {s['category']} | {feas} | {osm} |")

    SPEC_MD.write_text("\n".join(lines) + "\n", encoding="utf-8")


def main() -> None:
    pack_counts: dict[str, Counter[str]] = {}
    for d in sorted(CITIES_DIR.iterdir()):
        if d.is_dir() and (d / "warning_signs.json").is_file():
            pack_counts[d.name] = _place_for_pack(d)
    write_spec(pack_counts)
    print(f"Updated warning_signs.json in {len(pack_counts)} packs and wrote {SPEC_MD}.")


if __name__ == "__main__":
    main()
