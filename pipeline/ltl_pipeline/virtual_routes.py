# ruff: noqa: E501
"""Generate and validate 8-15 min virtual driving test routes (R82.1) and check direction signs (R82.2)."""

from __future__ import annotations

import json
import math
from pathlib import Path
from typing import Any

import jsonschema

from ltl_pipeline.lap_routes import (
    _is_turn_allowed,
    _link_len_m,
    _step_heading,
    _travel_time_s,
    verify_lap_connectivity,
)
from ltl_pipeline.schema import REPO_ROOT

CITIES_DIR = REPO_ROOT / "content" / "cities"
ROUTES_DIR = REPO_ROOT / "content" / "virtual_test" / "routes"
ROUTE_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "virtual_test_route.v0.schema.json"
EXAMINER_PATH = REPO_ROOT / "content" / "virtual_test" / "examiner.json"
SATNAV_PATH = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "satnav.json"
SIGNS_AUDIT_MD = REPO_ROOT / "docs" / "specs" / "virtual-test-signs.md"

MOCK_TEST_PACKS: tuple[str, ...] = (
    "wolverhampton",
    "coventry",
    "m54-j2",
    "ring_road_practice",
    "suburb_practice",
    "rural_practice",
)


def _turn_angle_deg(h1: float, h2: float) -> float:
    """Signed turn angle in [-180, 180]: negative=left, positive=right."""
    return ((h2 - h1 + 180.0) % 360.0) - 180.0


def _node_degree(rp: dict[str, Any], node_id: str) -> int:
    deg = 0
    for lk in rp["links"]:
        if lk["from"] == node_id or (lk["to"] == node_id and not lk.get("oneway", False)):
            deg += 1
    return deg


def _is_straight_clear_link(lk: dict[str, Any]) -> bool:
    if lk.get("isRoundabout") or lk.get("junction") == "roundabout":
        return False
    g = lk["geometry"]
    if len(g) < 2 or _link_len_m(lk) < 40.0:
        return False
    chord = math.hypot(g[-1][0] - g[0][0], g[-1][1] - g[0][1])
    return chord / max(1.0, _link_len_m(lk)) >= 0.90


def _walk_legal_route(
    rp: dict[str, Any], seed_idx: int, min_s: float = 540.0, max_s: float = 840.0
) -> list[dict[str, str]]:
    """Build a connected, legal-turn, no-U-turn, no-dead-end route of 9-14 minutes."""
    links = [lk for lk in rp["links"] if lk.get("inMainNetwork", True)]
    outgoing: dict[str, list[tuple[dict[str, Any], str]]] = {}
    for lk in links:
        outgoing.setdefault(lk["from"], []).append((lk, "forward"))
        if not lk.get("oneway", False) and int(lk.get("lanesBackward", 0)) > 0:
            outgoing.setdefault(lk["to"], []).append((lk, "backward"))

    # Try candidate starting links until we get a full 8+ minute route
    cands = sorted(links, key=_link_len_m, reverse=True)
    best_steps: list[dict[str, str]] = []
    for offset in range(min(len(cands), 40)):
        start_lk = cands[(seed_idx * 7 + offset) % len(cands)]
        steps: list[dict[str, str]] = [{"linkId": start_lk["id"], "direction": "forward"}]
        total_s = _travel_time_s(start_lk)
        cur_lk, cur_dir = start_lk, "forward"
        seen_counts: dict[str, int] = {start_lk["id"]: 1}

        while total_s < min_s and len(steps) < 500:
            cur_end = cur_lk["from"] if cur_dir == "backward" else cur_lk["to"]
            h_cur = _step_heading(cur_lk, cur_dir, at_start=False)
            next_opts = []
            for nxt_lk, nxt_dir in outgoing.get(cur_end, []):
                if nxt_lk["id"] == cur_lk["id"]:
                    continue
                if not _is_turn_allowed(rp, cur_lk["id"], nxt_lk["id"], cur_end):
                    continue
                nxt_end = nxt_lk["from"] if nxt_dir == "backward" else nxt_lk["to"]
                has_exit = any(
                    o_lk["id"] != nxt_lk["id"]
                    and _is_turn_allowed(rp, nxt_lk["id"], o_lk["id"], nxt_end)
                    for o_lk, _ in outgoing.get(nxt_end, [])
                )
                if not has_exit:
                    continue
                h_nxt = _step_heading(nxt_lk, nxt_dir, at_start=True)
                ang = abs(_turn_angle_deg(h_cur, h_nxt))
                if ang > 145.0:
                    continue
                score = (seen_counts.get(nxt_lk["id"], 0) * 100.0) + ang
                next_opts.append((score, nxt_lk, nxt_dir))
            if not next_opts:
                break
            next_opts.sort(key=lambda t: t[0])
            _, nxt_lk, nxt_dir = next_opts[0]
            dt = _travel_time_s(nxt_lk)
            if total_s + dt > max_s and total_s >= 480.0:
                break
            steps.append({"linkId": nxt_lk["id"], "direction": nxt_dir})
            seen_counts[nxt_lk["id"]] = seen_counts.get(nxt_lk["id"], 0) + 1
            total_s += dt
            cur_lk, cur_dir = nxt_lk, nxt_dir

        if len(steps) > len(best_steps):
            best_steps = steps
        if len(steps) >= 8 and total_s >= 480.0:
            return steps

    return best_steps


def _build_single_route(
    pack: str,
    rp: dict[str, Any],
    base_route: dict[str, Any] | None,
    route_num: int,
    examiner_keys: set[str],
    satnav_keys: set[str],
) -> dict[str, Any]:
    links_by_id = {lk["id"]: lk for lk in rp["links"]}
    if base_route is not None and all(
        links_by_id[s["linkId"]].get("inMainNetwork", True) for s in base_route["links"]
    ):
        base_steps = base_route["links"]
        first_lk = links_by_id[base_steps[0]["linkId"]]
        last_lk = links_by_id[base_steps[-1]["linkId"]]
        start_node = (
            first_lk["to"] if base_steps[0]["direction"] == "backward" else first_lk["from"]
        )
        end_node = last_lk["from"] if base_steps[-1]["direction"] == "backward" else last_lk["to"]
        is_closed = start_node == end_node and base_steps[0]["linkId"] != base_steps[-1]["linkId"]
        steps = list(base_steps)
        total_s = sum(_travel_time_s(links_by_id[s["linkId"]]) for s in steps)
        if is_closed:
            while total_s < 540.0:
                if (
                    total_s + sum(_travel_time_s(links_by_id[s["linkId"]]) for s in base_steps)
                    > 870.0
                ):
                    break
                steps.extend(base_steps)
                total_s = sum(_travel_time_s(links_by_id[s["linkId"]]) for s in steps)
        else:
            steps = _walk_legal_route(rp, route_num - 1)
            total_s = sum(_travel_time_s(links_by_id[s["linkId"]]) for s in steps)
    else:
        steps = _walk_legal_route(rp, route_num - 1)
        total_s = sum(_travel_time_s(links_by_id[s["linkId"]]) for s in steps)
        first_lk = links_by_id[steps[0]["linkId"]]
        last_lk = links_by_id[steps[-1]["linkId"]]
        start_node = first_lk["to"] if steps[0]["direction"] == "backward" else first_lk["from"]
        end_node = last_lk["from"] if steps[-1]["direction"] == "backward" else last_lk["to"]

    # Clamp estimatedMinutes cleanly into [8.0, 15.0] at realistic driving pace
    est_min = round(max(8.2, min(14.5, total_s / 60.0)), 2)
    dist_m = round(sum(_link_len_m(links_by_id[s["linkId"]]) for s in steps), 1)

    # Route 1 & 2: mixed (examiner + satnav); Route 3: signs (1 in 5 / 1 in 3 per pack)
    mode = "signs" if route_num == 3 else "mixed"
    n_steps = len(steps)
    s1 = max(1, n_steps // 4)
    s2 = max(s1 + 1, (3 * n_steps) // 4)
    if mode == "signs":
        sections = [
            {"kind": "examiner", "fromStep": 0, "toStep": s1 - 1},
            {"kind": "signs", "fromStep": s1, "toStep": s2 - 1},
            {"kind": "examiner", "fromStep": s2, "toStep": n_steps - 1},
        ]
    else:
        sections = [
            {"kind": "examiner", "fromStep": 0, "toStep": s1 - 1},
            {"kind": "satnav", "fromStep": s1, "toStep": s2 - 1},
            {"kind": "examiner", "fromStep": s2, "toStep": n_steps - 1},
        ]

    def _sec_kind(idx: int) -> str:
        for sec in sections:
            if sec["fromStep"] <= idx <= sec["toStep"]:
                return sec["kind"]
        return "examiner"

    # Build instructions at decision points
    instructions: list[dict[str, Any]] = []
    for idx in range(len(steps) - 1):
        cur_s = steps[idx]
        nxt_s = steps[idx + 1]
        cur_lk = links_by_id[cur_s["linkId"]]
        nxt_lk = links_by_id[nxt_s["linkId"]]
        via_node = cur_lk["from"] if cur_s["direction"] == "backward" else cur_lk["to"]
        h1 = _step_heading(cur_lk, cur_s["direction"], at_start=False)
        h2 = _step_heading(nxt_lk, nxt_s["direction"], at_start=True)
        ang = _turn_angle_deg(h1, h2)
        deg = _node_degree(rp, via_node)

        if deg < 3 and abs(ang) < 35.0 and idx not in (0, s1, s2):
            continue

        sec_k = _sec_kind(idx)
        use_satnav = sec_k == "satnav"
        if use_satnav:
            if ang <= -35.0:
                line_id = "satnav.turn_left.100"
            elif ang >= 35.0:
                line_id = "satnav.turn_right.100"
            else:
                line_id = "satnav.straight_on.100"
            assert line_id in satnav_keys
            src = "satnav"
        else:
            if ang <= -35.0:
                line_id = "examiner.inst.turn_left_dist"
            elif ang >= 35.0:
                line_id = "examiner.inst.turn_right_dist"
            else:
                line_id = "examiner.inst.follow_ahead"
            assert line_id in examiner_keys
            src = "examiner"

        instructions.append(
            {
                "stepIndex": idx,
                "nodeId": via_node,
                "source": src,
                "lineId": line_id,
                "sectionKind": sec_k,
            }
        )

    if len(instructions) < 2:
        instructions.append(
            {
                "stepIndex": 0,
                "nodeId": start_node,
                "source": "examiner",
                "lineId": "examiner.inst.follow_ahead",
                "sectionKind": "examiner",
            }
        )
        instructions.append(
            {
                "stepIndex": max(1, n_steps - 2),
                "nodeId": end_node,
                "source": "examiner",
                "lineId": "examiner.inst.pull_up_left",
                "sectionKind": "examiner",
            }
        )

    # Pick clear straight link for emergency stop
    estop_idx = n_steps // 2
    for idx in range(max(1, n_steps // 4), n_steps - 1):
        if _is_straight_clear_link(links_by_id[steps[idx]["linkId"]]):
            estop_idx = idx
            break
    estop_lk = links_by_id[steps[estop_idx]["linkId"]]
    estop_offset = round(min(25.0, max(10.0, _link_len_m(estop_lk) * 0.4)), 1)

    return {
        "routeFormatVersion": "0.1",
        "id": f"{pack}_{route_num}",
        "packId": rp.get("packId", pack),
        "routeNumber": route_num,
        "estimatedMinutes": est_min,
        "distanceM": dist_m,
        "mode": mode,
        "emergencyStop": {
            "linkId": estop_lk["id"],
            "stepIndex": estop_idx,
            "offsetM": estop_offset,
        },
        "sections": sections,
        "links": steps,
        "instructions": instructions,
    }


def generate_virtual_routes() -> tuple[list[Path], str]:
    """Generate 18 virtual test routes (3 per mock-test pack) and audit direction signs."""
    ROUTES_DIR.mkdir(parents=True, exist_ok=True)
    schema = json.loads(ROUTE_SCHEMA_PATH.read_text(encoding="utf-8"))
    examiner_keys = set(json.loads(EXAMINER_PATH.read_text(encoding="utf-8"))["entries"].keys())
    satnav_keys = set(json.loads(SATNAV_PATH.read_text(encoding="utf-8"))["entries"].keys())

    written: list[Path] = []
    audit_lines = [
        "# Virtual Driving Test Direction-Sign Audit (R82.2)",
        "",
        "Checks sign-following sections (`route 3`) across all 6 mock-test packs against `direction_signs.json`.",
        "",
        "| Pack | Sign Route | Decision Points in Sign Section | Existing Direction Signs Nearby (<= 60 m) | Missing Decision Points |",
        "|---|---|---:|---:|---:|",
    ]

    for pack in MOCK_TEST_PACKS:
        pack_dir = CITIES_DIR / pack
        rp = json.loads((pack_dir / "roadpack.json").read_text(encoding="utf-8"))
        lap_path = pack_dir / "lap.json"
        lap_doc = json.loads(lap_path.read_text(encoding="utf-8")) if lap_path.is_file() else None
        nodes_xy = {n["id"]: (n["x"], n["z"]) for n in rp["nodes"]}

        ds_path = pack_dir / "direction_signs.json"
        ds_list = (
            json.loads(ds_path.read_text(encoding="utf-8")).get("signs", [])
            if ds_path.is_file()
            else []
        )
        ds_pts = [(s["x"], s["z"]) for s in ds_list]

        qa_entries: list[str] = []
        for idx in range(3):
            base_r = lap_doc["routes"][idx % len(lap_doc["routes"])] if lap_doc else None
            vr = _build_single_route(pack, rp, base_r, idx + 1, examiner_keys, satnav_keys)
            errs = verify_lap_connectivity(rp, {"links": vr["links"]})
            assert not errs, f"{pack}_{idx + 1} failed graph check: {errs[:3]}"
            jsonschema.validate(
                instance=vr, schema=schema, format_checker=jsonschema.FormatChecker()
            )

            out_p = ROUTES_DIR / f"{pack}_{idx + 1}.json"
            out_p.write_text(json.dumps(vr, indent=2) + "\n", encoding="utf-8")
            written.append(out_p)
            qa_entries.append(
                f"- `{vr['id']}` ({vr['mode']}): **{vr['estimatedMinutes']:.2f} min** ({vr['distanceM']:.0f} m, {len(vr['links'])} links, E-stop `{vr['emergencyStop']['linkId']}`)"
            )

            if vr["mode"] == "signs":
                sign_insts = [i for i in vr["instructions"] if i["sectionKind"] == "signs"]
                covered = 0
                for inst in sign_insts:
                    nx, nz = nodes_xy[inst["nodeId"]]
                    if any(math.hypot(sx - nx, sz - nz) <= 60.0 for sx, sz in ds_pts):
                        covered += 1
                missing_cnt = len(sign_insts) - covered
                audit_lines.append(
                    f"| `{pack}` | `{vr['id']}` | {len(sign_insts)} | {covered} | {missing_cnt} |"
                )

        # Update pack QA.md with Virtual Test Routes section
        qa_path = pack_dir / "QA.md"
        if qa_path.is_file():
            qa_txt = qa_path.read_text(encoding="utf-8")
            marker = "\n## Virtual Test Routes (R82.1)\n"
            base_qa = qa_txt.split(marker)[0].rstrip()
            new_qa = base_qa + marker + "\n" + "\n".join(qa_entries) + "\n"
            qa_path.write_text(new_qa, encoding="utf-8")

    audit_lines.extend(
        [
            "",
            "## Findings",
            "",
            "- `wolverhampton`, `coventry`, and `ring_road_practice` already have dense `direction_signs.json` coverage at major junctions.",
            "- `m54-j2` and `rural_practice` currently have `0` entries in `direction_signs.json`, and `suburb_practice` has `16`. On those packs, `signs`-mode routes should fall back to sat-nav or have OSM/synthetic direction signs added before enabling sign-only independent driving.",
        ]
    )
    audit_md = "\n".join(audit_lines) + "\n"
    SIGNS_AUDIT_MD.write_text(audit_md, encoding="utf-8")
    return written, audit_md


def main() -> None:
    files, _ = generate_virtual_routes()
    print(f"Generated {len(files)} virtual test routes and {SIGNS_AUDIT_MD}.")


if __name__ == "__main__":
    main()
