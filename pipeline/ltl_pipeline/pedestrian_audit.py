"""Audit and fix pedestrian_routes.json across city packs into docs/specs/pedestrian-audit.md."""

from __future__ import annotations

import json
import math
from pathlib import Path
from typing import Any

from shapely.geometry import LineString, Point
from shapely.strtree import STRtree

from ltl_pipeline.roundabout_furniture import _game_lane_half_width
from ltl_pipeline.schema import REPO_ROOT, validate_pedroutes_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
AUDIT_MD = REPO_ROOT / "docs" / "specs" / "pedestrian-audit.md"


def _point_clearance(
    x: float,
    z: float,
    link_lines: list[LineString],
    link_half_w: list[float],
    link_tree: STRtree,
) -> tuple[float, int]:
    pt = Point(x, z)
    best_clear = 1e9
    best_idx = 0
    for idx in link_tree.query(pt.buffer(25.0)):
        i = int(idx)
        c = link_lines[i].distance(pt) - link_half_w[i]
        if c < best_clear:
            best_clear = c
            best_idx = i
    if best_clear == 1e9:
        i = int(link_tree.nearest(pt))
        best_clear = link_lines[i].distance(pt) - link_half_w[i]
        best_idx = i
    return best_clear, best_idx


def _classify_route(
    pts: list[list[float]],
    crossings: list[dict[str, Any]],
    mouth_crossings: list[dict[str, Any]],
    link_lines: list[LineString],
    link_half_w: list[float],
    link_tree: STRtree,
) -> tuple[str, int, int]:
    inside = 0
    near_edge = 0
    for x, z in pts:
        clr, _ = _point_clearance(x, z, link_lines, link_half_w, link_tree)
        if clr < 0.0:
            inside += 1
        elif clr < 1.0:
            near_edge += 1

    if crossings or mouth_crossings:
        return "crossing", inside, near_edge
    if inside == 0 and near_edge == 0:
        return "along_pavement", inside, near_edge
    return "along_road", inside, near_edge


def _push_point_off_carriageway(
    x: float,
    z: float,
    link_lines: list[LineString],
    link_half_w: list[float],
    link_tree: STRtree,
    target_clear: float = 1.65,
) -> list[float]:
    pt = Point(x, z)
    clr, idx = _point_clearance(x, z, link_lines, link_half_w, link_tree)
    if clr >= target_clear:
        return [round(x, 3), round(z, 3)]
    line = link_lines[idx]
    proj_pt = line.interpolate(line.project(pt))
    dx, dz = x - proj_pt.x, z - proj_pt.y
    d = math.hypot(dx, dz)
    if d < 1e-4:
        # Pick normal from nearest tangent
        s = line.project(pt)
        p0 = line.interpolate(max(0.0, s - 0.5))
        p1 = line.interpolate(min(line.length, s + 0.5))
        tx, tz = p1.x - p0.x, p1.y - p0.y
        tlen = math.hypot(tx, tz) or 1.0
        dx, dz, d = -tz / tlen, tx / tlen, 1.0
    dist_needed = link_half_w[idx] + target_clear
    nx = proj_pt.x + (dx / d) * dist_needed
    nz = proj_pt.y + (dz / d) * dist_needed
    return [round(nx, 3), round(nz, 3)]


def _ped_file_for_pack(city_dir: Path) -> Path | None:
    for name in ("pedestrian_routes.json", "pedestrians.json"):
        p = city_dir / name
        if p.is_file():
            return p
    return None


def audit_and_fix_pack(city_dir: Path) -> tuple[dict[str, Any], list[dict[str, Any]]]:
    """Audit pedestrian_routes.json / pedestrians.json in city_dir, classify, fix edge runners."""
    pr_path = _ped_file_for_pack(city_dir)
    assert pr_path is not None
    pr_doc = json.loads(pr_path.read_text(encoding="utf-8"))
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))

    link_lines = [LineString(lk["geometry"]) for lk in rp["links"]]
    link_half_w = [_game_lane_half_width(lk) for lk in rp["links"]]
    link_tree = STRtree(link_lines)

    before_counts = {"total": 0, "crossing": 0, "along_pavement": 0, "along_road": 0}
    after_counts = {"total": 0, "crossing": 0, "along_pavement": 0, "along_road": 0}
    offenders: list[dict[str, Any]] = []

    for r in pr_doc["routes"]:
        before_counts["total"] += 1
        pts = r["points"]
        crossings = r.get("crossings", [])
        mouth_crossings = r.get("mouthCrossings", [])
        kind_before, inside_b, near_b = _classify_route(
            pts, crossings, mouth_crossings, link_lines, link_half_w, link_tree
        )
        before_counts[kind_before] += 1

        if inside_b > 0 or near_b > 0:
            offenders.append(
                {
                    "pack": city_dir.name,
                    "routeId": r["id"],
                    "kindBefore": kind_before,
                    "pointsTotal": len(pts),
                    "insidePts": inside_b,
                    "nearEdgePts": near_b,
                    "insidePct": round(100.0 * inside_b / max(1, len(pts)), 1),
                }
            )

        # Fix routes that wrongly run along the carriageway edge (not intentional crossings)
        if kind_before == "along_road" and not crossings and not mouth_crossings:
            fixed_pts = [
                _push_point_off_carriageway(x, z, link_lines, link_half_w, link_tree)
                for x, z in pts
            ]
            # Verify all points are now >= 1.5m outside carriageway before marking along_pavement
            all_clear = all(
                _point_clearance(px, pz, link_lines, link_half_w, link_tree)[0] >= 1.5
                for px, pz in fixed_pts
            )
            if all_clear:
                r["points"] = fixed_pts

        kind_after, _, _ = _classify_route(
            r["points"], crossings, mouth_crossings, link_lines, link_half_w, link_tree
        )
        r["kind"] = kind_after
        after_counts["total"] += 1
        after_counts[kind_after] += 1

    pr_path.write_text(json.dumps(pr_doc, indent=2) + "\n", encoding="utf-8")
    validate_pedroutes_file(pr_path)
    return {"pack": city_dir.name, "before": before_counts, "after": after_counts}, offenders


def main() -> None:
    summaries: list[dict[str, Any]] = []
    all_offenders: list[dict[str, Any]] = []
    for cdir in sorted(p for p in CITIES_DIR.iterdir() if p.is_dir()):
        if _ped_file_for_pack(cdir) is None:
            continue
        summary, offenders = audit_and_fix_pack(cdir)
        summaries.append(summary)
        all_offenders.extend(offenders)

    all_offenders.sort(key=lambda o: (-o["insidePct"], -o["insidePts"], o["pack"], o["routeId"]))
    top20 = all_offenders[:20]

    lines = [
        "# Pedestrian Route Audit",
        "",
        "Generated by `python -m ltl_pipeline.pedestrian_audit` (`2026-12-04`).",
        "",
        "## Counts per pack (before -> after fix)",
        "",
        (
            "| Pack | Total | Before (crossing / pavement / road)"
            " | After (crossing / pavement / road) |"
        ),
        "|---|---:|---|---|",
    ]
    for s in summaries:
        b, a = s["before"], s["after"]
        lines.append(
            f"| `{s['pack']}` | {b['total']} "
            f"| {b['crossing']} / {b['along_pavement']} / {b['along_road']} "
            f"| {a['crossing']} / {a['along_pavement']} / {a['along_road']} |"
        )

    lines.extend(
        [
            "",
            "## 20 Worst Offenders (before fix)",
            "",
            (
                "| Pack | Route ID | Kind Before | Points"
                " | Inside Carriageway | < 1 m Edge | Inside % |"
            ),
            "|---|---|---|---:|---:|---:|---:|",
        ]
    )
    for o in top20:
        lines.append(
            f"| `{o['pack']}` | `{o['routeId']}` | `{o['kindBefore']}` | {o['pointsTotal']} "
            f"| {o['insidePts']} | {o['nearEdgePts']} | {o['insidePct']}% |"
        )
    lines.append("")
    AUDIT_MD.write_text("\n".join(lines), encoding="utf-8")
    print(f"Wrote {AUDIT_MD} ({len(summaries)} packs, {len(all_offenders)} initial offenders)")


if __name__ == "__main__":
    main()
