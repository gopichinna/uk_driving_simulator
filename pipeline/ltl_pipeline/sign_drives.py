# ruff: noqa: E501
"""Generate short 60-120s sign-focused drives for sign_groups.json (R87.3)."""

from __future__ import annotations

import json
import math
from typing import Any

from ltl_pipeline.schema import REPO_ROOT
from ltl_pipeline.virtual_routes import _is_turn_allowed, _step_heading, _travel_time_s

CITIES_DIR = REPO_ROOT / "content" / "cities"
SIGN_GROUPS_PATH = REPO_ROOT / "content" / "countries" / "gb" / "sign_groups.json"
OUT_PATH = REPO_ROOT / "content" / "countries" / "gb" / "sign_drives.json"

PACKS = [
    "wolverhampton",
    "coventry",
    "ring_road_practice",
    "suburb_practice",
    "rural_practice",
    "m54-j2",
    "queslett_roundabout",
    "wolverhampton-test-area",
]


def _speed_sign_id(spd: dict[str, Any]) -> str:
    mph = spd.get("mph") or spd.get("speedMph") or spd.get("speedLimitMph")
    if mph in (20, 30, 40, 50, 60, 70):
        return f"GB.SIGN.SPEED_{mph}"
    return "GB.SIGN.NATIONAL_SPEED_LIMIT"


def _load_pack_signs(pack: str) -> list[dict[str, Any]]:
    cdir = CITIES_DIR / pack
    out: list[dict[str, Any]] = []
    ws_path = cdir / "warning_signs.json"
    if ws_path.is_file():
        for w in json.loads(ws_path.read_text(encoding="utf-8")).get("warningSigns", []):
            if w.get("signId"):
                out.append(
                    {
                        "signId": w["signId"],
                        "worldSignId": w["id"],
                        "x": float(w["x"]),
                        "z": float(w["z"]),
                        "heading": float(w["heading"]),
                        "linkId": w.get("linkId", ""),
                    }
                )
    sp_path = cdir / "speed_signs.json"
    if sp_path.is_file():
        for sp in json.loads(sp_path.read_text(encoding="utf-8")).get("speedSigns", []):
            out.append(
                {
                    "signId": _speed_sign_id(sp),
                    "worldSignId": sp["id"],
                    "x": float(sp["x"]),
                    "z": float(sp["z"]),
                    "heading": float(sp["heading"]),
                    "linkId": sp.get("linkId") or sp.get("approachLinkId", ""),
                }
            )
    mw_path = cdir / "motorway_signs.json"
    if mw_path.is_file():
        for ms in json.loads(mw_path.read_text(encoding="utf-8")).get("motorwaySigns", []):
            mk = ms.get("kind", "")
            sid = "GB.SIGN.MOTORWAY_EXIT_BLUE" if mk == "final_exit" else "GB.SIGN.MOTORWAY_ADVANCE_BLUE"
            out.append(
                {
                    "signId": sid,
                    "worldSignId": ms["id"],
                    "x": float(ms["x"]),
                    "z": float(ms["z"]),
                    "heading": float(ms["heading"]),
                    "linkId": ms.get("linkId") or ms.get("approachLinkId", ""),
                }
            )
    ds_path = cdir / "direction_signs.json"
    if ds_path.is_file():
        ds = json.loads(ds_path.read_text(encoding="utf-8"))
        for sp in ds.get("speedSigns", []):
            out.append(
                {
                    "signId": _speed_sign_id(sp),
                    "worldSignId": sp["id"],
                    "x": float(sp["x"]),
                    "z": float(sp["z"]),
                    "heading": float(sp["heading"]),
                    "linkId": sp.get("linkId") or sp.get("approachLinkId", ""),
                }
            )
        for s in ds.get("signs", []):
            style = s.get("style", "")
            kind = s.get("kind", "")
            if kind == "roundabout_map":
                sid = "GB.SIGN.ROUNDABOUT_MAP_GREEN" if style == "primary" else "GB.SIGN.ROUNDABOUT_MAP_WHITE"
            elif style == "primary":
                sid = "GB.SIGN.PRIMARY_ROUTE_GREEN"
            elif style == "local":
                sid = "GB.SIGN.LOCAL_DIRECTION_BLUE_BORDER"
            else:
                sid = "GB.SIGN.NON_PRIMARY_WHITE"
            out.append(
                {
                    "signId": sid,
                    "worldSignId": s["id"],
                    "x": float(s["x"]),
                    "z": float(s["z"]),
                    "heading": float(s["heading"]),
                    "linkId": s.get("linkId") or s.get("approachLinkId", ""),
                }
            )
        for ms in ds.get("motorwaySigns", []):
            mk = ms.get("kind", "")
            if mk in ("advance_1m", "advance_half_m"):
                sid = "GB.SIGN.MOTORWAY_ADVANCE_BLUE"
            elif mk == "final_exit":
                sid = "GB.SIGN.MOTORWAY_EXIT_BLUE"
            else:
                sid = "GB.SIGN.MOTORWAY_ADVANCE_BLUE"
            out.append(
                {
                    "signId": sid,
                    "worldSignId": ms["id"],
                    "x": float(ms["x"]),
                    "z": float(ms["z"]),
                    "heading": float(ms["heading"]),
                    "linkId": ms.get("linkId") or ms.get("approachLinkId", ""),
                }
            )
    rp_path = cdir / "roadpack.json"
    if rp_path.is_file():
        rp = json.loads(rp_path.read_text(encoding="utf-8"))
        link_map = {lk["id"]: lk for lk in rp.get("links", [])}
        for cr in rp.get("crossings", []):
            lid = cr.get("linkId", "")
            lk = link_map.get(lid)
            if not lk or len(lk.get("geometry", [])) < 2:
                continue
            hdg = _step_heading(lk, "forward", at_start=False)
            ctype = cr.get("type", "")
            if ctype == "zebra":
                sid = "GB.SIGN.ZEBRA_STRIPES"
            elif ctype in ("puffin", "pelican", "toucan"):
                sid = "GB.SIGN.LIGHT_RED"
            else:
                continue
            out.append(
                {
                    "signId": sid,
                    "worldSignId": cr["id"],
                    "x": float(cr["x"]),
                    "z": float(cr["z"]),
                    "heading": hdg,
                    "linkId": lid,
                }
            )
        for lk in rp.get("links", []):
            if lk.get("busLane") or lk.get("cycleLane"):
                geom = lk.get("geometry", [])
                if len(geom) >= 2:
                    hdg = _step_heading(lk, "forward", at_start=False)
                    sid = "GB.SIGN.BUS_LANE" if lk.get("busLane") else "GB.SIGN.CYCLE_LANE"
                    out.append(
                        {
                            "signId": sid,
                            "worldSignId": f"lane_{lk['id']}",
                            "x": float(geom[0][0]),
                            "z": float(geom[0][1]),
                            "heading": hdg,
                            "linkId": lk["id"],
                        }
                    )
        mr_path = cdir / "mini_roundabouts.json"
        if mr_path.is_file():
            mr_doc = json.loads(mr_path.read_text(encoding="utf-8"))
            for mr in mr_doc.get("miniRoundabouts", []):
                lid = mr.get("approachLinkId") or mr.get("linkId", "")
                lk = link_map.get(lid)
                if not lk or len(lk.get("geometry", [])) < 2:
                    continue
                hdg = _step_heading(lk, "forward", at_start=False)
                out.append(
                    {
                        "signId": "GB.SIGN.MINI_ROUNDABOUT_MARKING",
                        "worldSignId": mr.get("id", f"mr_{lid}"),
                        "x": float(mr["x"]),
                        "z": float(mr["z"]),
                        "heading": hdg,
                        "linkId": lid,
                    }
                )
    return out


def _pt_seg_dist(px: float, pz: float, ax: float, az: float, bx: float, bz: float) -> float:
    vx, vz = bx - ax, bz - az
    wx, wz = px - ax, pz - az
    l2 = vx * vx + vz * vz
    if l2 <= 1e-9:
        return math.hypot(wx, wz)
    t = max(0.0, min(1.0, (wx * vx + wz * vz) / l2))
    return math.hypot(px - (ax + t * vx), pz - (az + t * vz))


def _angle_diff(a: float, b: float) -> float:
    return abs((a - b + 180.0) % 360.0 - 180.0)


def _signs_on_step(
    lk: dict[str, Any],
    direction: str,
    group_signs: list[dict[str, Any]],
) -> list[dict[str, Any]]:
    geom = lk.get("geometry", [])
    if len(geom) < 2:
        return []
    hdg = _step_heading(lk, direction, at_start=False)
    matched: list[dict[str, Any]] = []
    for s in group_signs:
        if _angle_diff(s["heading"], hdg) > 45.0:
            continue
        md = min(_pt_seg_dist(s["x"], s["z"], a[0], a[1], b[0], b[1]) for a, b in zip(geom, geom[1:]))
        if md <= 25.0:
            matched.append(s)
    return matched


def _build_drive_for_pack(
    rp: dict[str, Any],
    group_signs: list[dict[str, Any]],
    min_s: float = 60.0,
    max_s: float = 120.0,
) -> tuple[list[dict[str, str]], float, list[dict[str, Any]]] | None:
    links = [lk for lk in rp["links"] if lk.get("inMainNetwork", True) and len(lk.get("geometry", [])) >= 2]
    links_by_id = {lk["id"]: lk for lk in links}
    outgoing: dict[str, list[tuple[dict[str, Any], str]]] = {}
    for lk in links:
        outgoing.setdefault(lk["from"], []).append((lk, "forward"))
        if not lk.get("oneway", False) and int(lk.get("lanesBackward", 0)) > 0:
            outgoing.setdefault(lk["to"], []).append((lk, "backward"))

    # Seed from links that already have group signs
    seed_lids = [s["linkId"] for s in group_signs if s["linkId"] in links_by_id]
    if not seed_lids:
        return None
    best_result: tuple[list[dict[str, str]], float, list[dict[str, Any]]] | None = None
    best_score = -1

    seen_seeds: list[str] = []
    for lid in seed_lids:
        if lid not in seen_seeds:
            seen_seeds.append(lid)
        if len(seen_seeds) >= 35:
            break

    for seed_lid in seen_seeds:
        start_lk = links_by_id[seed_lid]
        for start_dir in (("forward", "backward") if not start_lk.get("oneway", False) and int(start_lk.get("lanesBackward", 0)) > 0 else ("forward",)):
            steps: list[dict[str, str]] = [{"linkId": seed_lid, "direction": start_dir}]
            total_s = _travel_time_s(start_lk)
            cur_lk, cur_dir = start_lk, start_dir
            met = {s["worldSignId"]: s for s in _signs_on_step(start_lk, start_dir, group_signs)}
            used_lids = {seed_lid: 1}

            while total_s < min_s and len(steps) < 60:
                cur_end = cur_lk["from"] if cur_dir == "backward" else cur_lk["to"]
                opts = []
                for nxt_lk, nxt_dir in outgoing.get(cur_end, []):
                    if nxt_lk["id"] == cur_lk["id"]:
                        continue
                    if not _is_turn_allowed(rp, cur_lk["id"], nxt_lk["id"], cur_end):
                        continue
                    nt = _travel_time_s(nxt_lk)
                    if total_s + nt > max_s:
                        continue
                    new_hits = [s for s in _signs_on_step(nxt_lk, nxt_dir, group_signs) if s["worldSignId"] not in met]
                    rep_pen = used_lids.get(nxt_lk["id"], 0) * 5.0
                    score = len(new_hits) * 10.0 - rep_pen + min(nt, 12.0) * 0.1
                    opts.append((score, nxt_lk, nxt_dir, new_hits))
                if not opts:
                    break
                opts.sort(key=lambda x: x[0], reverse=True)
                _, nxt_lk, nxt_dir, new_hits = opts[0]
                steps.append({"linkId": nxt_lk["id"], "direction": nxt_dir})
                total_s += _travel_time_s(nxt_lk)
                used_lids[nxt_lk["id"]] = used_lids.get(nxt_lk["id"], 0) + 1
                for s in new_hits:
                    met[s["worldSignId"]] = s
                cur_lk, cur_dir = nxt_lk, nxt_dir

            if min_s <= total_s <= max_s and len(met) > best_score:
                best_score = len(met)
                best_result = (steps, round(total_s, 1), list(met.values()))

    return best_result


def build_sign_drives() -> dict[str, Any]:
    groups_doc = json.loads(SIGN_GROUPS_PATH.read_text(encoding="utf-8"))
    pack_rps = {p: json.loads((CITIES_DIR / p / "roadpack.json").read_text(encoding="utf-8")) for p in PACKS}
    pack_signs = {p: _load_pack_signs(p) for p in PACKS}

    drives: list[dict[str, Any]] = []
    unsupported: list[dict[str, str]] = []

    for grp in groups_doc["groups"]:
        gid = grp["id"]
        gset = set(grp["signs"])
        # Rank packs by how many signs of this group they have
        ranked_packs = sorted(
            PACKS,
            key=lambda p: sum(1 for s in pack_signs[p] if s["signId"] in gset),
            reverse=True,
        )
        chosen = None
        for p in ranked_packs:
            g_signs = [s for s in pack_signs[p] if s["signId"] in gset]
            if not g_signs:
                break
            res = _build_drive_for_pack(pack_rps[p], g_signs)
            if res is not None and len(res[2]) >= 1:
                chosen = (p, res)
                break
        if chosen is not None:
            p, (steps, dur_s, met_list) = chosen
            drives.append(
                {
                    "id": f"sd_{gid}",
                    "groupId": gid,
                    "title": grp["title"],
                    "pack": p,
                    "durationS": dur_s,
                    "links": steps,
                    "signsMet": [
                        {
                            "signId": s["signId"],
                            "worldSignId": s["worldSignId"],
                            "linkId": s["linkId"],
                            "x": s["x"],
                            "z": s["z"],
                        }
                        for s in met_list
                    ],
                }
            )
        else:
            unsupported.append(
                {
                    "groupId": gid,
                    "title": grp["title"],
                    "reason": "No placed world signs of this group exist in the 8 OSM-derived city packs.",
                }
            )

    return {
        "signDrivesFormatVersion": "0.1",
        "country": "GB",
        "drives": drives,
        "unsupportedGroups": unsupported,
    }


def main() -> None:
    doc = build_sign_drives()
    OUT_PATH.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")
    print(f"Wrote {OUT_PATH}: {len(doc['drives'])} drives, {len(doc['unsupportedGroups'])} unsupported groups")


if __name__ == "__main__":
    main()
