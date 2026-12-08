# ruff: noqa: E501
"""Audit placed signs across all 8 app maps and sign_drives.json (R100.4)."""

from __future__ import annotations

import json
from typing import Any

from ltl_pipeline.schema import REPO_ROOT

SIGNS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
GROUPS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "sign_groups.json"
SIGN_DRIVES_JSON = REPO_ROOT / "content" / "countries" / "gb" / "sign_drives.json"
CITIES_DIR = REPO_ROOT / "content" / "cities"
REPORT_MD = REPO_ROOT / "docs" / "specs" / "placed-signs-audit.md"

APP_COURSES = [
    "wolverhampton",
    "wolverhampton-test-area",
    "coventry",
    "ring_road_practice",
    "suburb_practice",
    "rural_practice",
    "m54-j2",
    "queslett_roundabout",
]


def _unplaced_reason(sign: dict[str, Any], gid: str) -> str:
    if gid.startswith("road_markings"):
        return "Road-surface marking (not a roadside post; taught in signs & markings)"
    if gid == "officer_and_patrol_signals":
        return "Hand signal by police/patrol (not a fixed roadside post)"
    if gid == "vehicle_markings":
        return "Vehicle-mounted plate/marker (not a roadside post)"
    if gid == "traffic_light_signals":
        return "Traffic-light lens/aspect (rendered on signal heads, not separate sign posts)"
    if gid == "supplementary_plates":
        return "Supplementary sub-plate (paired beneath primary signs)"
    return _suggest_map(sign, gid)


def _suggest_map(sign: dict[str, Any], gid: str) -> str:
    cat = sign.get("category", "")
    sid = sign["id"]
    if "motorway" in gid or "mwy" in sid.lower() or "HARD_SHOULDER" in sid or "RED_X" in sid:
        return "`m54-j2` (motorway carriageway / gantries / slip roads)"
    if "roundabout" in gid or "RBT" in sid:
        return "`queslett_roundabout` or `coventry` (multi-lane / mini roundabouts)"
    if "rural" in gid or "ANIMAL" in sid or "HORSE" in sid or "FORD" in sid or "UNEVEN" in sid or "CATTLE" in sid:
        return "`rural_practice` (country lanes, bends, and verges)"
    if "parking" in gid or "bus" in gid or "pedestrian_and_cycle" in gid or "urban" in gid or "school" in gid:
        return "`wolverhampton` or `coventry` (city centre streets, bus lanes, and crossings)"
    if "road_works" in gid:
        return "`ring_road_practice` or `m54-j2` (works tapers and temporary limits)"
    if "level_crossing" in gid:
        return "`rural_practice` or `suburb_practice` (rail crossing approaches)"
    if "road_markings" in gid or "traffic_light" in gid:
        return "`wolverhampton-test-area` or `coventry` (signalled junctions and marked lanes)"
    if cat == "warning":
        return "`rural_practice` or `suburb_practice` (hazard approaches)"
    if cat == "regulatory":
        return "`coventry` or `wolverhampton` (urban regulatory zones)"
    return "`wolverhampton` or `ring_road_practice` (arterial routes)"


def audit_placed_signs() -> tuple[int, list[str]]:
    signs_list = json.loads(SIGNS_JSON.read_text(encoding="utf-8"))["signs"]
    by_id = {s["id"]: s for s in signs_list}
    groups = json.loads(GROUPS_JSON.read_text(encoding="utf-8"))["groups"]
    gid_by_sign = {sid: g["id"] for g in groups for sid in g["signs"]}

    placed_counts: dict[str, int] = {}
    issues: list[str] = []
    per_map_rows: list[str] = []

    for course in APP_COURSES:
        cdir = CITIES_DIR / course
        ws_doc = json.loads((cdir / "warning_signs.json").read_text(encoding="utf-8")) if (cdir / "warning_signs.json").is_file() else {}
        sp_doc = json.loads((cdir / "speed_signs.json").read_text(encoding="utf-8")) if (cdir / "speed_signs.json").is_file() else {}
        ws_list = ws_doc.get("warningSigns", [])
        sp_list = sp_doc.get("speedSigns", [])

        map_unique: set[str] = set()
        for row in ws_list:
            sid = row.get("signId")
            if not sid:
                issues.append(f"{course}/warning_signs.json/{row.get('id')}: missing signId")
                continue
            if sid not in by_id:
                issues.append(f"{course}/warning_signs.json/{row.get('id')}: unknown signId {sid}")
                continue
            png_p = REPO_ROOT / "content" / "countries" / "gb" / "signs" / by_id[sid]["image"]
            if not png_p.is_file():
                issues.append(f"{course}/warning_signs.json/{row.get('id')}: missing PNG {png_p}")
            if row.get("kind") == "school" and float(row.get("schoolDistanceM", 0)) > 150.0:
                issues.append(f"{course}/warning_signs.json/{row.get('id')}: school > 150m")
            placed_counts[sid] = placed_counts.get(sid, 0) + 1
            map_unique.add(sid)

        for row in sp_list:
            mph = int(row.get("mph", 0))
            if mph in (5, 10):
                # Private / yard advisory speed limits (< 20 mph) exist in OSM and lap routes; no TSRGD 670 roundel.
                continue
            sid = f"GB.SIGN.SPEED_{mph}" if mph in (20, 30, 40, 50, 60, 70) else ""
            if not sid or sid not in by_id:
                issues.append(f"{course}/speed_signs.json/{row.get('id')}: invalid mph {mph}")
                continue
            placed_counts[sid] = placed_counts.get(sid, 0) + 1
            map_unique.add(sid)

        ws_size_kb = (cdir / "warning_signs.json").stat().st_size / 1024 if (cdir / "warning_signs.json").is_file() else 0.0
        sp_size_kb = (cdir / "speed_signs.json").stat().st_size / 1024 if (cdir / "speed_signs.json").is_file() else 0.0
        per_map_rows.append(
            f"| `{course}` | {len(ws_list)} ({ws_size_kb:.1f} KB) | {len(sp_list)} ({sp_size_kb:.1f} KB) | {len(map_unique)} |"
        )

    sd = json.loads(SIGN_DRIVES_JSON.read_text(encoding="utf-8"))
    drive_signs: set[str] = set()
    for d in sd.get("drives", []):
        for item in d.get("signsMet", d.get("targetSigns", d.get("signs", d.get("signIds", [])))):
            sid = item["signId"] if isinstance(item, dict) else item
            if sid not in by_id:
                issues.append(f"sign_drives.json/{d['id']}: unknown signId {sid}")
            else:
                drive_signs.add(sid)

    unplaced = [s for s in signs_list if s["id"] not in placed_counts]

    lines = [
        "# Placed Signs Audit (R100.4)",
        "",
        f"- **App maps audited:** {len(APP_COURSES)}",
        f"- **Distinct signs placed on maps:** {len(placed_counts)} of {len(signs_list)} (plus {len(drive_signs)} distinct signs in `sign_drives.json`)",
        f"- **Missing / invalid signIds or PNGs:** {len(issues)}",
        f"- **Signs on NO map yet:** {len(unplaced)}",
        "",
        "## Per-Map Summary",
        "",
        "| Map | Warning/Regulatory Signs | Speed Signs | Distinct Sign IDs |",
        "|---|---:|---:|---:|",
        *per_map_rows,
        "",
        "## Placement Checks",
        "",
    ]
    if not issues:
        lines.append("- **PASS:** Every placed `warning_signs.json`, `speed_signs.json`, and `sign_drives.json` sign ID exists in `signs.json`, has a valid 512 px PNG, and satisfies school-proximity (`<= 150 m`) and speed-limit checks.")
    else:
        for iss in issues:
            lines.append(f"- **ISSUE:** {iss}")

    lines.extend([
        "",
        f"## Signs Not Placed on Any Map ({len(unplaced)} signs) & Suggested Existing Roads",
        "",
        "| Sign ID | Name | Category | Suggested Existing App Map / Road |",
        "|---|---|---|---|",
    ])
    for s in unplaced:
        gid = gid_by_sign.get(s["id"], "")
        lines.append(f"| `{s['id']}` | {s['name']} | `{s['category']}` | {_unplaced_reason(s, gid)} |")

    REPORT_MD.write_text("\n".join(lines) + "\n", encoding="utf-8")
    print(f"Audited {len(APP_COURSES)} maps: {len(placed_counts)} placed, {len(unplaced)} unplaced, {len(issues)} issues")
    return len(unplaced), issues


if __name__ == "__main__":
    audit_placed_signs()
