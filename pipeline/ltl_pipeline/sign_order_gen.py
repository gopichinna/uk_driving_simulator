# ruff: noqa: E501
"""Generate content/countries/gb/sign_order.json ordering all 307 signs by test importance (R85.3)."""

from __future__ import annotations

import json
from pathlib import Path
from typing import Any

from ltl_pipeline.schema import REPO_ROOT

SIGNS_PATH = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
SIGN_GROUPS_PATH = REPO_ROOT / "content" / "countries" / "gb" / "sign_groups.json"
OUT_PATH = REPO_ROOT / "content" / "countries" / "gb" / "sign_order.json"

# Group IDs in priority order (most tested in GB theory & practical driving test -> specialist/rare)
GROUP_PRIORITY: list[tuple[str, str]] = [
    (
        "stop_and_give_way",
        "Critical priority rules tested on almost every theory and practical drive.",
    ),
    ("speed_limits", "Mandatory speed limits and zones checked constantly in-game and on tests."),
    (
        "traffic_light_signals",
        "Essential light sequences (red, amber, green arrows, level crossings).",
    ),
    (
        "no_entry_and_bans",
        "High-stakes prohibition signs (no entry, no motor vehicles, no U-turn).",
    ),
    ("turns_and_direction_orders", "Compulsory turn arrows and roundabout keep-left blue circles."),
    (
        "roundabout_and_junction_signs",
        "Warning triangles for roundabouts, side roads, and crossroads.",
    ),
    (
        "warning_pedestrians_and_schools",
        "Vulnerable road users: zebra crossings, schools, and pedestrians.",
    ),
    ("warning_cyclists_animals_hazards", "Cyclists, horses, cattle, and everyday hazard warnings."),
    ("road_markings_across", "Stop lines, give-way triangles, and box junctions."),
    ("road_markings_along", "Centre lines, double white lines, and hatched markings."),
    ("road_markings_lanes_and_arrows", "Lane arrows, bus lanes, and cycle-box road markings."),
    ("motorway_and_lane_signals", "Red X, variable limits, and motorway gantry signals."),
    (
        "pedestrian_and_cycle_zones",
        "Shared zones, pedestrianised streets, and contra-flow cycle lanes.",
    ),
    ("priority_and_narrow_roads", "Priority over oncoming vehicles and narrow bridge signs."),
    ("warning_bends_and_junctions", "Sharp bends, double bends, and staggered junctions."),
    ("warning_road_layout", "Dual carriageway ends, two-way traffic, and road narrows."),
    ("warning_bridges_tunnels_water", "Low bridges, hump bridges, level crossings, and quaysides."),
    ("level_crossings", "Controlled, open, and barrier railway crossing warnings."),
    ("road_works_and_temporary", "Temporary road works, lane closures, and loose chippings."),
    ("parking_waiting_prohibitions", "Yellow lines, clearways, and no-waiting / no-loading signs."),
    ("parking_lines_and_bays", "Controlled parking zones, permit bays, and Blue Badge bays."),
    ("compulsory_lanes_and_routes", "Bus-only, cycle-only, and tram-only route signs."),
    ("vehicle_and_size_bans", "Height, width, weight, and HGV restrictions."),
    ("direction_motorway_signs", "Blue motorway exit and route confirmation signs."),
    ("direction_primary_and_local", "Green primary-route and white local direction signs."),
    ("information_urban_and_zones", "One-way, no-through-road, and Home Zone information."),
    ("information_facilities_and_routes", "Hospital, services, passing places, and tourist signs."),
    ("officer_and_patrol_signals", "Police, traffic officer, and school crossing patrol signals."),
    ("supplementary_plates", "Distance, time, and vehicle-class plates under main signs."),
    ("vehicle_markings", "L-plates, hazardous goods orange plates, and long-vehicle markers."),
]


def build_sign_order() -> dict[str, Any]:
    """Build ordered sign introduction list covering all 307 signs."""
    signs_doc = json.loads(SIGNS_PATH.read_text(encoding="utf-8"))
    signs_by_id = {s["id"]: s for s in signs_doc["signs"]}
    sg_doc = json.loads(SIGN_GROUPS_PATH.read_text(encoding="utf-8"))
    groups_by_id = {g["id"]: g for g in sg_doc["groups"]}

    ordered_signs: list[dict[str, Any]] = []
    seen_ids: set[str] = set()
    rank = 1

    group_justifications: list[dict[str, Any]] = []
    for gid, reason in GROUP_PRIORITY:
        grp = groups_by_id.get(gid)
        if grp is None:
            continue
        group_justifications.append(
            {
                "groupId": gid,
                "title": grp["title"],
                "priorityRank": len(group_justifications) + 1,
                "justification": reason,
            }
        )
        # Within group, sort by difficulty ascending then id
        sids = sorted(
            grp["signs"],
            key=lambda sid: (int(signs_by_id[sid].get("difficulty", 2)), sid),
        )
        for sid in sids:
            if sid in seen_ids or sid not in signs_by_id:
                continue
            seen_ids.add(sid)
            ordered_signs.append(
                {
                    "rank": rank,
                    "signId": sid,
                    "groupId": gid,
                    "difficulty": int(signs_by_id[sid].get("difficulty", 2)),
                }
            )
            rank += 1

    # Append any remaining signs just in case
    for sid in sorted(signs_by_id):
        if sid not in seen_ids:
            seen_ids.add(sid)
            ordered_signs.append(
                {
                    "rank": rank,
                    "signId": sid,
                    "groupId": "other",
                    "difficulty": int(signs_by_id[sid].get("difficulty", 2)),
                }
            )
            rank += 1

    return {
        "signOrderFormatVersion": "0.1",
        "country": "GB",
        "totalSigns": len(ordered_signs),
        "groups": group_justifications,
        "order": ordered_signs,
    }


def write_sign_order(path: Path = OUT_PATH) -> dict[str, Any]:
    data = build_sign_order()
    path.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
    return data


def main() -> None:
    data = write_sign_order()
    print(f"Wrote {OUT_PATH}: {data['totalSigns']} signs across {len(data['groups'])} groups.")


if __name__ == "__main__":
    main()
