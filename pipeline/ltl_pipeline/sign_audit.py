"""Audit and clean all sign files across city packs and write docs/specs/sign-audit.md."""

from __future__ import annotations

import json
import math
from pathlib import Path
from typing import Any

from shapely.geometry import LineString, Point, Polygon
from shapely.strtree import STRtree

from ltl_pipeline.schema import (
    REPO_ROOT,
    validate_roundabout_furniture_file,
    validate_signs_placed_file,
)

CITIES_DIR = REPO_ROOT / "content" / "cities"
AUDIT_MD = REPO_ROOT / "docs" / "specs" / "sign-audit.md"

SIGN_FILES = (
    ("direction_signs.json", "signs"),
    ("speed_signs.json", "speedSigns"),
    ("street_names.json", "plates"),
    ("warning_signs.json", "warningSigns"),
    ("bus_stops.json", "busStops"),
)


def angle_diff_deg(a: float, b: float) -> float:
    d = abs(a - b) % 360.0
    return min(d, 360.0 - d)


def local_link_heading_deg(geom: list[list[float]], x: float, z: float) -> float:
    """Return forward tangent heading (deg) of geom nearest to (x, z)."""
    line = LineString(geom)
    s = line.project(Point(x, z))
    s0 = max(0.0, s - 0.5)
    s1 = min(line.length, s + 0.5)
    if s1 - s0 < 1e-4:
        dx = geom[-1][0] - geom[0][0]
        dz = geom[-1][1] - geom[0][1]
    else:
        p0 = line.interpolate(s0)
        p1 = line.interpolate(s1)
        dx, dz = p1.x - p0.x, p1.y - p0.y
    return round(math.degrees(math.atan2(dx, dz)) % 360.0, 2)


def _align_heading(hdg: float, link_hdg: float) -> tuple[float, bool]:
    rev_hdg = (link_hdg + 180.0) % 360.0
    d_fwd = angle_diff_deg(hdg, link_hdg)
    d_rev = angle_diff_deg(hdg, rev_hdg)
    if min(d_fwd, d_rev) <= 30.0:
        return hdg, False
    return (link_hdg if d_fwd <= d_rev else rev_hdg), True


def _load_building_tree(city_dir: Path) -> tuple[list[Polygon], STRtree | None]:
    b_polys: list[Polygon] = []
    b_path = city_dir / "buildings.json"
    if b_path.is_file():
        for b in json.loads(b_path.read_text(encoding="utf-8")).get("buildings", []):
            fp = b.get("footprint") or b.get("polygon") or []
            if len(fp) >= 3:
                poly = Polygon(fp)
                if poly.is_valid and not poly.is_empty:
                    b_polys.append(poly)
    return b_polys, (STRtree(b_polys) if b_polys else None)


def _inside_building(x: float, z: float, b_polys: list[Polygon], b_tree: STRtree | None) -> bool:
    if b_tree is None:
        return False
    pt = Point(x, z)
    return any(b_polys[int(i)].covers(pt) for i in b_tree.query(pt))


def audit_pack(city_dir: Path) -> dict[str, int]:
    """Fix heading mismatches and remove building-overlapping / <3m duplicate signs."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    links = {lk["id"]: lk for lk in rp["links"]}
    b_polys, b_tree = _load_building_tree(city_dir)

    stats = {"checked": 0, "removed_building": 0, "removed_dup": 0, "fixed_heading": 0}

    for fname, list_key in SIGN_FILES:
        fpath = city_dir / fname
        if not fpath.is_file():
            continue
        doc = json.loads(fpath.read_text(encoding="utf-8"))
        rows = doc.get(list_key, [])
        kept: list[dict[str, Any]] = []
        for r in rows:
            stats["checked"] += 1
            if _inside_building(r["x"], r["z"], b_polys, b_tree):
                stats["removed_building"] += 1
                continue
            if any(math.hypot(r["x"] - k["x"], r["z"] - k["z"]) < 3.0 for k in kept):
                stats["removed_dup"] += 1
                continue
            lid = r.get("linkId") or r.get("approachLinkId")
            if lid and lid in links:
                l_hdg = local_link_heading_deg(links[lid]["geometry"], r["x"], r["z"])
                new_hdg, fixed = _align_heading(r["heading"], l_hdg)
                if fixed:
                    r["heading"] = new_hdg
                    stats["fixed_heading"] += 1
            kept.append(r)

        doc[list_key] = kept
        fpath.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")
        validate_signs_placed_file(fpath)

    rf_path = city_dir / "roundabout_furniture.json"
    if rf_path.is_file():
        rf_doc = json.loads(rf_path.read_text(encoding="utf-8"))
        for rbt in rf_doc.get("roundabouts", []):
            for arr_key in ("roundaboutSigns", "chevronBoards"):
                kept_rf: list[dict[str, Any]] = []
                for r in rbt.get(arr_key, []):
                    stats["checked"] += 1
                    if _inside_building(r["x"], r["z"], b_polys, b_tree):
                        stats["removed_building"] += 1
                        continue
                    if any(math.hypot(r["x"] - k["x"], r["z"] - k["z"]) < 3.0 for k in kept_rf):
                        stats["removed_dup"] += 1
                        continue
                    lid = r.get("approachLinkId")
                    if lid and lid in links:
                        l_hdg = local_link_heading_deg(links[lid]["geometry"], r["x"], r["z"])
                        new_hdg, fixed = _align_heading(r["heading"], l_hdg)
                        if fixed:
                            r["heading"] = new_hdg
                            stats["fixed_heading"] += 1
                    kept_rf.append(r)
                rbt[arr_key] = kept_rf
        rf_path.write_text(json.dumps(rf_doc, indent=2) + "\n", encoding="utf-8")
        validate_roundabout_furniture_file(rf_path)

    return stats


def main() -> None:
    lines = [
        "# Sign Audit Report (All Packs)",
        "",
        "Generated by `python -m ltl_pipeline.sign_audit` (`2026-11-28`).",
        "",
        (
            "| Pack | Signs Checked | Removed (In Building)"
            " | Removed (< 3 m Duplicate) | Fixed Heading (> 30 deg) |"
        ),
        "|---|---:|---:|---:|---:|",
    ]
    totals = {"checked": 0, "removed_building": 0, "removed_dup": 0, "fixed_heading": 0}
    for cdir in sorted(p for p in CITIES_DIR.iterdir() if p.is_dir()):
        st = audit_pack(cdir)
        for k in totals:
            totals[k] += st[k]
        lines.append(
            f"| `{cdir.name}` | {st['checked']} | {st['removed_building']} "
            f"| {st['removed_dup']} | {st['fixed_heading']} |"
        )
    lines.append(
        f"| **Total** | **{totals['checked']}** | **{totals['removed_building']}** "
        f"| **{totals['removed_dup']}** | **{totals['fixed_heading']}** |"
    )
    lines.append("")
    AUDIT_MD.write_text("\n".join(lines), encoding="utf-8")
    print(f"Wrote {AUDIT_MD}: {totals}")


if __name__ == "__main__":
    main()
