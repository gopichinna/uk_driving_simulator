# ruff: noqa: E501
"""R119: Full sign picture audit, mutual confusedWith + notes, and needs-owner list."""

from __future__ import annotations

import json
from typing import Any

from ltl_pipeline.schema import REPO_ROOT

SIGNS_PATH = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
AUDIT_PATH = REPO_ROOT / "docs" / "specs" / "sign-picture-audit.md"
NEEDS_OWNER_PATH = REPO_ROOT / "docs" / "specs" / "needs-owner.md"

FIXED_VERDICTS: dict[str, tuple[str, str, str]] = {
    "GB.SIGN.TOUCAN_CROSSING_SIGN": (
        "fixed (swapped)",
        "Pedestrian and bicycle symbols in red and green above WAIT box",
        "Pedestrian and bicycle symbols (Two-can cross)",
    ),
    "GB.SIGN.PEGASUS_CROSSING_SIGN": (
        "fixed (swapped)",
        "Horse and rider symbols in red and green above WAIT box",
        "Horse and rider symbols",
    ),
    "GB.SIGN.SPEED_10": (
        "fixed (redrawn)",
        "10 in black inside red circle",
        "10 inside red circle",
    ),
    "GB.SIGN.ROAD_CLOSED_AHEAD": (
        "fixed (redrawn)",
        "Red plate with white ROAD CLOSED text",
        "ROAD CLOSED red warning plate",
    ),
    "GB.SIGN.TEMP_UNEVEN_SURFACE": (
        "fixed (redrawn)",
        "Red plate with white UNEVEN ROAD text",
        "UNEVEN ROAD temporary warning plate",
    ),
    "GB.SIGN.EV_CHARGING_SIGN": (
        "fixed (redrawn)",
        "Blue parking rectangle with P and EV text",
        "Blue parking sign with EV charging symbol",
    ),
    "GB.SIGN.HOSPITAL_AHEAD": (
        "fixed (name/meaning)",
        "Blue H rectangle with No A & E text",
        "Hospital ahead (no A&E) matching TSRGD 827.1",
    ),
    "GB.SIGN.PLATE_DISTANCE_200YDS": (
        "fixed (name/meaning)",
        "White plate with 400 yds text",
        "Distance to hazard: 400 yds matching TSRGD 572",
    ),
}

NEEDS_OWNER: dict[str, tuple[str, str, str]] = {
    "GB.SIGN.NO_CARS_MOTORCYCLES": (
        "wrong picture (looks like different sign)",
        "Black motorcycle in red circle (same as No motorcycles)",
        "Car only in red circle (TSRGD 619.1, No motor vehicles except solo motorcycles)",
    ),
    "GB.SIGN.END_NO_OVERTAKING": (
        "wrong picture",
        "STOP POLICE red ring",
        "No official UK TSRGD sign exists for end of no-overtaking; confirm removal or replacement",
    ),
    "GB.SIGN.TRAMS_ONLY": (
        "wrong picture (extra vehicle)",
        "Tram above bus in blue circle (TSRGD 953.1)",
        "Tram only or Buses and trams only (TSRGD 953.1)",
    ),
    "GB.SIGN.NO_STOPPING_CLEARWAY": (
        "wrong picture",
        "Yellow No stopping except in emergency plate",
        "Red cross on blue circle (TSRGD 642 Clearway)",
    ),
    "GB.SIGN.RESTRICTED_PARKING_ZONE": (
        "wrong picture (duplicate)",
        "Voucher parking ZONE sign (same as CPZ_ENTRY)",
        "Restricted parking ZONE sign (TSRGD 663.2)",
    ),
    "GB.SIGN.UNSUITABLE_FOR_HGV": (
        "text mismatch in picture",
        "Blue plate reading Unsuitable for motor vehicles",
        "Blue plate reading Unsuitable for heavy goods vehicles (TSRGD 818.4)",
    ),
    "GB.SIGN.NO_THROUGH_FOR_HGV": (
        "wrong picture",
        "Blue Escape lane ahead sign",
        "No through route for goods vehicles (TSRGD 816.1 / 818.3)",
    ),
    "GB.SIGN.NO_MOTORCYCLES_BUS_LANE": (
        "wrong picture",
        "Mandatory cycle lane sign",
        "With-flow bus lane without motorcycle symbol (TSRGD 958)",
    ),
    "GB.SIGN.MOTORWAY_ADVANCE_BLUE": (
        "low detail (identical to exit)",
        "Blue rectangle J2 M54 (W) Telford without map diagram",
        "Blue motorway advance map-type direction sign (TSRGD 2904)",
    ),
    "GB.SIGN.PRIMARY_ADVANCE_MAP": (
        "low detail (identical to direction)",
        "Green rectangle Wolverhampton A449 (M54) without map diagram",
        "Green primary route map-type advance sign (TSRGD 2001)",
    ),
}


def _tell_apart(a: dict[str, Any], b: dict[str, Any]) -> str:
    if a["shape"] != b["shape"] or a["colour"] != b["colour"]:
        return (
            f"{a['name']} is {a['colour']} ({a['shape']}), while "
            f"{b['name']} is {b['colour']} ({b['shape']})."
        )
    return f"{a['name']} means {a['meaning'].rstrip('.')}; {b['name']} means {b['meaning'].rstrip('.')}."


def symmetrise_confused_with(data: dict[str, Any]) -> dict[str, Any]:
    signs = data["signs"]
    by_id = {s["id"]: s for s in signs}
    links: dict[str, set[str]] = {s["id"]: set(s.get("confusedWith", [])) for s in signs}
    for sid, others in list(links.items()):
        for oid in list(others):
            if oid in links and oid != sid:
                links[oid].add(sid)
    for s in signs:
        sid = s["id"]
        ordered = sorted(links[sid])
        s["confusedWith"] = ordered
        s["confusedWithNotes"] = {oid: _tell_apart(s, by_id[oid]) for oid in ordered}
    return data


def build_audit_docs(signs: list[dict[str, Any]]) -> tuple[str, str]:
    by_id = {s["id"]: s for s in signs}
    priority = ["GB.SIGN.TOUCAN_CROSSING_SIGN", "GB.SIGN.PEGASUS_CROSSING_SIGN"]
    ordered = [by_id[p] for p in priority if p in by_id] + [
        s for s in signs if s["id"] not in priority
    ]

    rows: list[str] = []
    counts = {"correct": 0, "fixed": 0, "needs_owner": 0}
    for s in ordered:
        sid = s["id"]
        img = (s.get("image") or "").split("/")[-1]
        src = f"TSRGD {s.get('tsrgdDiagram', '')} ({s.get('sourceUrl', '')})"
        if sid in FIXED_VERDICTS:
            verdict, shows, should = FIXED_VERDICTS[sid]
            counts["fixed"] += 1
        elif sid in NEEDS_OWNER:
            verdict, shows, should = NEEDS_OWNER[sid]
            counts["needs_owner"] += 1
        else:
            verdict = "correct"
            shows = f"{s['name']} ({s['shape']}, {s['colour']})"
            should = s["name"]
            counts["correct"] += 1
        rows.append(f"| `{sid}` | `{img}` | {verdict} | {shows} | {should} | {src} |")

    audit_md = (
        "# Sign Picture Audit (R119.1–R119.3)\n\n"
        f"Visually inspected all **{len(signs)}** signs across 16 contact sheets: "
        f"**{counts['correct']}** correct, **{counts['fixed']}** fixed in R119.3, "
        f"**{counts['needs_owner']}** listed in `docs/specs/needs-owner.md`.\n\n"
        "| Sign ID | Picture file | Verdict | What the picture shows | What it should show | Official source |\n"
        "|---|---|---|---|---|---|\n"
        + "\n".join(rows)
        + "\n"
    )

    owner_rows = []
    for sid, (verdict, shows, should) in NEEDS_OWNER.items():
        s = by_id[sid]
        img = (s.get("image") or "").split("/")[-1]
        owner_rows.append(
            f"| `{sid}` | `{img}` | {s.get('tsrgdDiagram', '')} | {verdict} | {shows} | {should} |"
        )
    owner_md = (
        "# Sign Pictures Needing Official DfT Assets (R119.3)\n\n"
        "These signs could not be replaced from official DfT JPGs because `/tmp/dft_signs/extracted` is not present in the workspace:\n\n"
        "| Sign ID | Picture file | TSRGD diagram | Issue | Current picture | Needed picture |\n"
        "|---|---|---|---|---|---|\n"
        + "\n".join(owner_rows)
        + "\n"
    )
    return audit_md, owner_md


def main() -> None:
    data = json.loads(SIGNS_PATH.read_text(encoding="utf-8"))
    symmetrise_confused_with(data)
    SIGNS_PATH.write_text(json.dumps(data, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    audit_md, owner_md = build_audit_docs(data["signs"])
    AUDIT_PATH.write_text(audit_md, encoding="utf-8")
    NEEDS_OWNER_PATH.write_text(owner_md, encoding="utf-8")
    print(f"Updated {SIGNS_PATH}, wrote {AUDIT_PATH} and {NEEDS_OWNER_PATH}")


if __name__ == "__main__":
    main()
