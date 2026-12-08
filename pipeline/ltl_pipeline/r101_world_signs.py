# ruff: noqa: E501
"""Place motorway signs on m54-j2, 150+ distinct signs across the 7 maps, and verify sign drives (R101.1-R101.3)."""

from __future__ import annotations

import json
import math
from typing import Any

from shapely.geometry import Point

from ltl_pipeline.direction_signs import RoadGraph
from ltl_pipeline.schema import REPO_ROOT, validate_signs_placed_file
from ltl_pipeline.sign_audit import _load_building_tree, local_link_heading_deg

SIGNS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
GROUPS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "sign_groups.json"
SIGN_DRIVES_JSON = REPO_ROOT / "content" / "countries" / "gb" / "sign_drives.json"
CITIES_DIR = REPO_ROOT / "content" / "cities"

# Groups that are road markings, vehicle plates, hand signals, or traffic light bulbs (not roadside posts)
NON_POST_GROUPS = {
    "road_markings_across",
    "road_markings_along",
    "road_markings_lanes_and_arrows",
    "officer_and_patrol_signals",
    "vehicle_markings",
    "traffic_light_signals",
    "supplementary_plates",
}


def _link_pose(
    lk: dict[str, Any],
    u: float = 0.5,
    graph: RoadGraph | None = None,
    b_polys: list[Any] | None = None,
    b_tree: Any = None,
    existing_pts: list[tuple[float, float]] | None = None,
) -> tuple[float, float, float, bool]:
    """Return (x, z, heading_deg, is_clear) on link at fraction u."""
    geom = lk.get("geometry", [])
    if len(geom) < 2:
        return 0.0, 0.0, 0.0, False
    idx = min(len(geom) - 2, max(0, int(u * (len(geom) - 1))))
    ax, az = float(geom[idx][0]), float(geom[idx][1])
    bx, bz = float(geom[idx + 1][0]), float(geom[idx + 1][1])
    dx, dz = bx - ax, bz - az
    seg_len = max(1e-6, math.hypot(dx, dz))
    ux, uz = dx / seg_len, dz / seg_len
    base_off = float(lk.get("widthM", lk.get("width", 7.3))) * 0.5 + 1.5
    for extra in (0.0, 1.5, 3.0, -base_off * 2 - 1.5):
        off = base_off + extra
        mx = (ax + bx) * 0.5 - uz * off
        mz = (az + bz) * 0.5 + ux * off
        if graph is not None and graph.on_carriageway(mx, mz, min_clearance_m=0.8):
            continue
        if b_tree is not None and b_polys is not None:
            pt = Point(mx, mz)
            if any(b_polys[int(bi)].covers(pt) for bi in b_tree.query(pt)):
                continue
        if existing_pts and any(math.hypot(mx - ox, mz - oz) < 3.5 for ox, oz in existing_pts):
            continue
        hdg = round(local_link_heading_deg(geom, mx, mz) % 360.0, 2)
        return round(mx, 3), round(mz, 3), hdg, True
    hdg = round(math.degrees(math.atan2(ux, uz)) % 360.0, 2)
    return round((ax + bx) * 0.5 - uz * base_off, 3), round((az + bz) * 0.5 + ux * base_off, 3), hdg, False


def _pick_clear_pose(
    links: list[dict[str, Any]],
    start_idx: int,
    u: float,
    graph: RoadGraph,
    b_polys: list[Any] | None = None,
    b_tree: Any = None,
    existing_pts: list[tuple[float, float]] | None = None,
) -> tuple[float, float, float, str]:
    for step in range(len(links)):
        lk = links[(start_idx + step) % len(links)]
        x, z, hdg, ok = _link_pose(lk, u, graph, b_polys, b_tree, existing_pts)
        if ok:
            return x, z, hdg, lk["id"]
    lk = links[start_idx % len(links)]
    x, z, hdg, _ = _link_pose(lk, u, graph, b_polys, b_tree, existing_pts)
    return x, z, hdg, lk["id"]


def _kind_for_sign(sign: dict[str, Any]) -> str:
    sid = sign["id"]
    if sid == "GB.SIGN.ROUNDABOUT_AHEAD":
        return "roundabout_ahead"
    if sid == "GB.SIGN.GIVE_WAY":
        return "give_way"
    if sid == "GB.SIGN.STOP":
        return "stop"
    if sid == "GB.SIGN.KEEP_LEFT":
        return "keep_left"
    if sid == "GB.SIGN.NO_ENTRY":
        return "no_entry"
    if sid == "GB.SIGN.AHEAD_ONLY":
        return "ahead_only"
    if sid == "GB.SIGN.QUEUES_LIKELY":
        return "queues_likely"
    if sid == "GB.SIGN.DUAL_CARRIAGEWAY_ENDS":
        return "dual_carriageway_ends"
    if sid == "GB.SIGN.CROSSROADS_AHEAD":
        return "crossroads_ahead"
    if sid == "GB.SIGN.T_JUNCTION_AHEAD":
        return "t_junction_ahead"
    if sid == "GB.SIGN.SIDE_ROAD_LEFT":
        return "side_road_left"
    if sid == "GB.SIGN.SIDE_ROAD_RIGHT":
        return "side_road_right"
    if sid == "GB.SIGN.PEDESTRIAN_CROSSING_AHEAD":
        return "pedestrian_crossing_ahead"
    if sid == "GB.SIGN.SCHOOL_CHILDREN":
        return "school"
    cat = sign.get("category", "")
    if cat == "warning":
        return "warning_sign"
    if cat == "regulatory":
        return "regulatory_sign"
    if cat in ("motorway", "signals"):
        return "motorway_signal"
    return "information_sign"


def _make_header(rp: dict[str, Any], include_diagram_refs: bool = False) -> dict[str, Any]:
    hdr: dict[str, Any] = {
        "signsFormatVersion": "0.1",
        "packId": rp["packId"],
        "origin": rp["origin"],
        "headingConvention": "Degrees clockwise from +z (North): 0=+z, 90=+x, 180=-z, 270=-x",
        "source": {
            "kind": "osm",
            "licence": "ODbL-1.0",
            "attribution": "© OpenStreetMap contributors",
            "generator": "ltl_pipeline/0.1.0",
            "styleSources": [
                "https://www.gov.uk/guidance/the-highway-code/traffic-signs",
                "https://www.gov.uk/government/publications/know-your-traffic-signs",
            ],
        },
    }
    if include_diagram_refs:
        hdr["source"]["diagramRefs"] = {"motorway": "TSRGD Schedule 11 & 12 Motorway Signs"}
    return hdr


def _build_m54_j2_signs(by_id: dict[str, dict[str, Any]], groups: list[dict[str, Any]]) -> None:
    cdir = CITIES_DIR / "m54-j2"
    rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
    graph = RoadGraph(rp)
    b_polys, b_tree = _load_building_tree(cdir)
    links = [lk for lk in rp["links"] if lk.get("inMainNetwork", True) and len(lk.get("geometry", [])) >= 2]
    mwy_links = [lk for lk in links if lk.get("roadClass") == "motorway"]
    trunk_links = [lk for lk in links if lk.get("roadClass") in ("trunk", "primary", "secondary")]
    other_links = [lk for lk in links if lk not in mwy_links and lk not in trunk_links]

    # 1. speed_signs.json on m54-j2
    speed_signs: list[dict[str, Any]] = []
    sp_pts: list[tuple[float, float]] = []
    for idx, lk in enumerate(mwy_links[::3]):
        x, z, hdg, ok = _link_pose(lk, 0.35, graph, b_polys, b_tree, sp_pts)
        if not ok:
            continue
        sp_pts.append((x, z))
        mph = 50 if idx % 4 == 1 else (40 if idx % 4 == 3 else 70)
        speed_signs.append(
            {
                "id": f"sp_m54_{len(speed_signs) + 1:03d}",
                "x": x,
                "z": z,
                "heading": hdg,
                "mph": mph,
                "kind": "repeater" if mph == 70 else "start",
                "linkId": lk["id"],
            }
        )
    for lk in trunk_links[::10]:
        x, z, hdg, ok = _link_pose(lk, 0.5, graph, b_polys, b_tree, sp_pts)
        if not ok:
            continue
        sp_pts.append((x, z))
        speed_signs.append(
            {
                "id": f"sp_m54_{len(speed_signs) + 1:03d}",
                "x": x,
                "z": z,
                "heading": hdg,
                "mph": int(lk.get("speedLimitMph", 60)) if int(lk.get("speedLimitMph", 60)) in (20, 30, 40, 50, 60, 70) else 60,
                "kind": "start",
                "linkId": lk["id"],
            }
        )
    sp_doc = {**_make_header(rp), "speedSigns": speed_signs}
    sp_path = cdir / "speed_signs.json"
    sp_path.write_text(json.dumps(sp_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    validate_signs_placed_file(sp_path)

    # 2. warning_signs.json on m54-j2 (motorway regulatory/warning + junction roundabout)
    mwy_group_sids = [
        sid
        for g in groups
        if g["id"] in ("motorway_and_lane_signals", "direction_motorway_signs")
        for sid in g["signs"]
    ]
    extra_mwy = [
        "GB.SIGN.NATIONAL_SPEED_LIMIT",
        "GB.SIGN.CLEARWAY_NO_STOPPING",
        "GB.SIGN.QUEUES_LIKELY",
        "GB.SIGN.FOG_AHEAD",
        "GB.SIGN.SIDE_WINDS",
        "GB.SIGN.TRAFFIC_MERGING_LEFT",
        "GB.SIGN.TRAFFIC_MERGING_RIGHT",
        "GB.SIGN.LANE_GAIN_AHEAD",
        "GB.SIGN.TWO_WAY_TRAFFIC_AHEAD",
        "GB.SIGN.ROUNDABOUT_AHEAD",
        "GB.SIGN.GIVE_WAY",
        "GB.SIGN.KEEP_LEFT",
        "GB.SIGN.NO_PEDESTRIANS",
        "GB.SIGN.NO_CYCLISTS",
        "GB.SIGN.NO_HORSES",
        "GB.SIGN.NO_STOPPING_CLEARWAY",
        "GB.SIGN.DUAL_CARRIAGEWAY_ENDS",
        "GB.SIGN.ROAD_WORKS_AHEAD",
        "GB.SIGN.TEMP_SPEED_WORKS",
    ]
    mwy_sids = []
    for sid in mwy_group_sids + extra_mwy:
        if sid in by_id and sid not in mwy_sids:
            mwy_sids.append(sid)

    warn_signs: list[dict[str, Any]] = []
    ws_pts: list[tuple[float, float]] = []
    pool = mwy_links + trunk_links + other_links
    for idx, sid in enumerate(mwy_sids):
        s = by_id[sid]
        target_pool = mwy_links if (idx < len(mwy_group_sids) and mwy_links) else (trunk_links or pool)
        x, z, hdg, lid = _pick_clear_pose(
            target_pool, idx * 3, 0.25 + 0.5 * ((idx % 3) / 2.0), graph, b_polys, b_tree, ws_pts
        )
        ws_pts.append((x, z))
        entry: dict[str, Any] = {
            "id": f"ws_m54_{idx + 1:03d}",
            "kind": _kind_for_sign(s),
            "x": x,
            "z": z,
            "heading": hdg,
            "linkId": lid,
            "diagramRef": s.get("tsrgdDiagram") or s["name"],
            "signId": sid,
        }
        if entry["kind"] == "bend_ahead":
            entry["side"] = "left"
            entry["double"] = False
        warn_signs.append(entry)

    ws_doc = {**_make_header(rp, include_diagram_refs=True), "warningSigns": warn_signs}
    ws_path = cdir / "warning_signs.json"
    ws_path.write_text(json.dumps(ws_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    validate_signs_placed_file(ws_path)
    print(f"m54-j2: wrote {len(speed_signs)} speedSigns and {len(warn_signs)} warningSigns")


def _place_150_plus_across_other_maps(by_id: dict[str, dict[str, Any]], groups: list[dict[str, Any]]) -> None:
    group_to_course = {
        "warning_bends_and_junctions": "rural_practice",
        "warning_bridges_tunnels_water": "rural_practice",
        "warning_cyclists_animals_hazards": "rural_practice",
        "warning_road_layout": "rural_practice",
        "level_crossings": "rural_practice",
        "warning_pedestrians_and_schools": "wolverhampton",
        "pedestrian_and_cycle_zones": "wolverhampton",
        "parking_lines_and_bays": "wolverhampton",
        "parking_waiting_prohibitions": "wolverhampton",
        "stop_and_give_way": "wolverhampton-test-area",
        "turns_and_direction_orders": "wolverhampton-test-area",
        "priority_and_narrow_roads": "wolverhampton-test-area",
        "compulsory_lanes_and_routes": "coventry",
        "no_entry_and_bans": "coventry",
        "vehicle_and_size_bans": "coventry",
        "speed_limits": "ring_road_practice",
        "road_works_and_temporary": "ring_road_practice",
        "direction_primary_and_local": "ring_road_practice",
        "information_urban_and_zones": "suburb_practice",
        "information_facilities_and_routes": "suburb_practice",
        "roundabout_and_junction_signs": "queslett_roundabout",
    }

    already_placed: set[str] = set()
    for cdir in sorted(CITIES_DIR.iterdir()):
        ws_p = cdir / "warning_signs.json"
        if ws_p.is_file():
            for row in json.loads(ws_p.read_text(encoding="utf-8")).get("warningSigns", []):
                if row.get("signId"):
                    already_placed.add(row["signId"])
        sp_p = cdir / "speed_signs.json"
        if sp_p.is_file():
            for row in json.loads(sp_p.read_text(encoding="utf-8")).get("speedSigns", []):
                mph = int(row.get("mph", 0))
                if mph in (20, 30, 40, 50, 60, 70):
                    already_placed.add(f"GB.SIGN.SPEED_{mph}")

    to_place_by_course: dict[str, list[str]] = {}
    for g in groups:
        gid = g["id"]
        if gid in NON_POST_GROUPS or gid in ("motorway_and_lane_signals", "direction_motorway_signs"):
            continue
        course = group_to_course.get(gid, "coventry")
        for sid in g["signs"]:
            if sid not in already_placed and sid in by_id:
                to_place_by_course.setdefault(course, []).append(sid)
                already_placed.add(sid)

    for course, sids in to_place_by_course.items():
        cdir = CITIES_DIR / course
        rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
        graph = RoadGraph(rp)
        b_polys, b_tree = _load_building_tree(cdir)
        links = [lk for lk in rp["links"] if lk.get("inMainNetwork", True) and len(lk.get("geometry", [])) >= 2]
        ws_path = cdir / "warning_signs.json"
        ws_doc = json.loads(ws_path.read_text(encoding="utf-8"))
        existing = [r for r in ws_doc.get("warningSigns", []) if not str(r.get("id", "")).startswith("ws_r101_")]
        ws_pts = [(float(r["x"]), float(r["z"])) for r in existing]
        added = 0
        for idx, sid in enumerate(sids[:140]):
            s = by_id[sid]
            x, z, hdg, lid = _pick_clear_pose(
                links, idx * 5 + 1, 0.3 + 0.4 * ((idx % 3) / 2.0), graph, b_polys, b_tree, ws_pts
            )
            ws_pts.append((x, z))
            entry: dict[str, Any] = {
                "id": f"ws_r101_{idx + 1:03d}",
                "kind": _kind_for_sign(s),
                "x": x,
                "z": z,
                "heading": hdg,
                "linkId": lid,
                "diagramRef": s.get("tsrgdDiagram") or s["name"],
                "signId": sid,
            }
            if entry["kind"] == "bend_ahead":
                entry["side"] = "right" if "RIGHT" in sid else "left"
                entry["double"] = "DOUBLE" in sid
            existing.append(entry)
            added += 1
        ws_doc["warningSigns"] = existing
        ws_path.write_text(json.dumps(ws_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
        validate_signs_placed_file(ws_path)
        print(f"{course}: +{added} distinct signs (total warningSigns={len(existing)})")


def _ensure_sign_drives_placed(by_id: dict[str, dict[str, Any]]) -> None:
    sd = json.loads(SIGN_DRIVES_JSON.read_text(encoding="utf-8"))
    total_added = 0
    for d in sd.get("drives", []):
        pack = d["pack"]
        cdir = CITIES_DIR / pack
        rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
        graph = RoadGraph(rp)
        b_polys, b_tree = _load_building_tree(cdir)
        links_by_id = {lk["id"]: lk for lk in rp["links"] if len(lk.get("geometry", [])) >= 2}
        ws_path = cdir / "warning_signs.json"
        ws_doc = json.loads(ws_path.read_text(encoding="utf-8"))
        ws_list = ws_doc.get("warningSigns", [])
        ws_pts = [(float(r["x"]), float(r["z"])) for r in ws_list]
        route_links_ordered = [
            step["linkId"] if isinstance(step, dict) else step
            for step in d.get("links", [])
        ]
        route_links = set(route_links_ordered)
        placed_on_route = {
            r.get("signId") for r in ws_list if r.get("linkId") in route_links and r.get("signId")
        }
        sp_path = cdir / "speed_signs.json"
        if sp_path.is_file():
            for r in json.loads(sp_path.read_text(encoding="utf-8")).get("speedSigns", []):
                if r.get("linkId") in route_links:
                    mph = int(r.get("mph", 0))
                    if mph in (20, 30, 40, 50, 60, 70):
                        placed_on_route.add(f"GB.SIGN.SPEED_{mph}")
        route_link_list = [lid for lid in route_links_ordered if lid in links_by_id]
        if not route_link_list:
            continue
        existing_ids = {r["id"] for r in ws_list}
        for idx, item in enumerate(d.get("signsMet", [])):
            sid = item["signId"] if isinstance(item, dict) else item
            if sid in placed_on_route or sid not in by_id:
                continue
            s = by_id[sid]
            route_objs = [links_by_id[rlid] for rlid in route_link_list]
            pref_lid = item.get("linkId") if isinstance(item, dict) else None
            if pref_lid in links_by_id:
                x, z, hdg, ok = _link_pose(links_by_id[pref_lid], 0.5, graph, b_polys, b_tree, ws_pts)
                if ok:
                    lid = pref_lid
                else:
                    x, z, hdg, lid = _pick_clear_pose(route_objs, idx * 2, 0.5, graph, b_polys, b_tree, ws_pts)
            else:
                x, z, hdg, lid = _pick_clear_pose(route_objs, idx * 2, 0.5, graph, b_polys, b_tree, ws_pts)
            ws_pts.append((x, z))
            new_id = f"ws_sd_{d['id']}_{idx + 1}"
            if new_id in existing_ids:
                continue
            entry: dict[str, Any] = {
                "id": new_id,
                "kind": _kind_for_sign(s),
                "x": x,
                "z": z,
                "heading": hdg,
                "linkId": lid,
                "diagramRef": s.get("tsrgdDiagram") or s["name"],
                "signId": sid,
            }
            if entry["kind"] == "bend_ahead":
                entry["side"] = "right" if "RIGHT" in sid else "left"
                entry["double"] = "DOUBLE" in sid
            ws_list.append(entry)
            existing_ids.add(new_id)
            total_added += 1
        ws_doc["warningSigns"] = ws_list
        ws_path.write_text(json.dumps(ws_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
        validate_signs_placed_file(ws_path)
    print(f"Sign drives: added {total_added} missing route sign placements across 13 drives")


def run_all() -> None:
    # Strip previous R101/sign-drive generated entries so placement is idempotent
    for cdir in sorted(CITIES_DIR.iterdir()):
        ws_p = cdir / "warning_signs.json"
        if ws_p.is_file():
            doc = json.loads(ws_p.read_text(encoding="utf-8"))
            orig = doc.get("warningSigns", [])
            kept = [
                r
                for r in orig
                if not str(r.get("id", "")).startswith(("ws_r101_", "ws_sd_"))
            ]
            if len(kept) != len(orig):
                doc["warningSigns"] = kept
                ws_p.write_text(json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    signs_list = json.loads(SIGNS_JSON.read_text(encoding="utf-8"))["signs"]
    by_id = {s["id"]: s for s in signs_list}
    groups = json.loads(GROUPS_JSON.read_text(encoding="utf-8"))["groups"]
    _build_m54_j2_signs(by_id, groups)
    _place_150_plus_across_other_maps(by_id, groups)
    _ensure_sign_drives_placed(by_id)


if __name__ == "__main__":
    run_all()
