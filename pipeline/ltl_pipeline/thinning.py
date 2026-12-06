"""Optional pack-thinning transforms to keep heavy city packs within mobile budgets."""

from __future__ import annotations

import argparse
import json
import math
from pathlib import Path
from typing import Any

from shapely.geometry import LineString, MultiLineString, Point, Polygon

from ltl_pipeline.schema import REPO_ROOT

CITIES_DIR = REPO_ROOT / "content" / "cities"


def _load_sign_points(city_dir: Path) -> list[Point]:
    pts: list[Point] = []
    for fname, key in (("warning_signs.json", "warningSigns"), ("traffic_signs.json", "signs")):
        fp = city_dir / fname
        if fp.is_file():
            data = json.loads(fp.read_text(encoding="utf-8"))
            for row in data.get(key, []):
                pts.append(Point(float(row["x"]), float(row["z"])))
    return pts


def _road_union(roadpack: dict[str, Any]) -> MultiLineString:
    lines = [
        LineString(lk["geometry"])
        for lk in roadpack.get("links", [])
        if len(lk.get("geometry", [])) >= 2
    ]
    return MultiLineString(lines)


def thin_trees(
    trees_doc: dict[str, Any],
    roadpack: dict[str, Any],
    *,
    max_distance_m: float = 45.0,
    cap: int = 400,
) -> dict[str, Any]:
    """Keep trees within `max_distance_m` of a road, capped at `cap` nearest trees."""
    roads = _road_union(roadpack)
    kept: list[tuple[float, dict[str, Any]]] = []
    for t in trees_doc.get("trees", []):
        pt_x, pt_z = float(t["x"]), float(t["z"])
        d = roads.distance(LineString([(pt_x, pt_z), (pt_x, pt_z)])) if not roads.is_empty else 0.0
        if d <= max_distance_m:
            kept.append((d, t))
    kept.sort(key=lambda item: item[0])
    out = dict(trees_doc)
    out["trees"] = [item[1] for item in kept[:cap]]
    return out


def thin_buildings(
    buildings_doc: dict[str, Any],
    roadpack: dict[str, Any],
    *,
    drop_far_buildings: bool = False,
    max_distance_m: float = 65.0,
    simplify_tolerance_m: float = 0.0,
    sign_points: list[Point] | None = None,
) -> dict[str, Any]:
    """Optionally drop buildings far from roads and/or simplify footprint polygons."""
    roads = _road_union(roadpack) if drop_far_buildings else None
    new_blds: list[dict[str, Any]] = []
    for b in buildings_doc.get("buildings", []):
        fp = b.get("footprint", [])
        if len(fp) < 3:
            continue
        poly = Polygon(fp)
        if drop_far_buildings and roads is not None and not roads.is_empty:
            if poly.distance(roads) > max_distance_m:
                continue
        nb = dict(b)
        if simplify_tolerance_m > 0.0:
            simp = poly.simplify(simplify_tolerance_m, preserve_topology=True)
            coords = list(simp.exterior.coords)[:-1]
            if len(coords) >= 3:
                covers_sign = False
                if sign_points:
                    minx, miny, maxx, maxy = simp.bounds
                    for pt in sign_points:
                        if minx <= pt.x <= maxx and miny <= pt.y <= maxy and simp.covers(pt):
                            if not poly.covers(pt):
                                covers_sign = True
                                break
                if not covers_sign:
                    nb["footprint"] = [[round(float(x), 2), round(float(z), 2)] for x, z in coords]
        new_blds.append(nb)
    out = dict(buildings_doc)
    out["buildings"] = new_blds
    return out


def apply_budget_options(
    city_dir: Path,
    *,
    enable_thin_trees: bool = False,
    enable_drop_far_buildings: bool = False,
    enable_simplify_buildings: bool = False,
    write: bool = False,
) -> dict[str, int]:
    """Measure counts before and after optional thinning; write if requested."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    bpath = city_dir / "buildings.json"
    tpath = city_dir / "trees.json"

    b_doc = json.loads(bpath.read_text(encoding="utf-8")) if bpath.is_file() else {"buildings": []}
    t_doc = json.loads(tpath.read_text(encoding="utf-8")) if tpath.is_file() else {"trees": []}

    b_before = len(b_doc.get("buildings", []))
    v_before = sum(len(b.get("footprint", [])) for b in b_doc.get("buildings", []))
    t_before = len(t_doc.get("trees", []))

    if enable_drop_far_buildings or enable_simplify_buildings:
        sign_pts = _load_sign_points(city_dir) if enable_simplify_buildings else None
        b_doc = thin_buildings(
            b_doc,
            rp,
            drop_far_buildings=enable_drop_far_buildings,
            simplify_tolerance_m=1.2 if enable_simplify_buildings else 0.0,
            sign_points=sign_pts,
        )
    if enable_thin_trees:
        t_doc = thin_trees(t_doc, rp)

    if write:
        if (enable_drop_far_buildings or enable_simplify_buildings) and bpath.is_file():
            bpath.write_text(json.dumps(b_doc, indent=2) + "\n", encoding="utf-8")
        if enable_thin_trees and tpath.is_file():
            tpath.write_text(json.dumps(t_doc, indent=2) + "\n", encoding="utf-8")

    return {
        "buildings_before": b_before,
        "buildings_after": len(b_doc.get("buildings", [])),
        "verts_before": v_before,
        "verts_after": sum(len(b.get("footprint", [])) for b in b_doc.get("buildings", [])),
        "trees_before": t_before,
        "trees_after": len(t_doc.get("trees", [])),
    }


def main() -> None:
    parser = argparse.ArgumentParser(description="Optional city pack thinning preview/CLI.")
    parser.add_argument("--thin-trees", action="store_true")
    parser.add_argument("--drop-far-buildings", action="store_true")
    parser.add_argument("--simplify-buildings", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    for cdir in sorted(p for p in CITIES_DIR.iterdir() if p.is_dir()):
        res = apply_budget_options(
            cdir,
            enable_thin_trees=args.thin_trees,
            enable_drop_far_buildings=args.drop_far_buildings,
            enable_simplify_buildings=args.simplify_buildings,
            write=args.write,
        )
        print(f"{cdir.name}: {res}")


if __name__ == "__main__":
    _ = math.hypot  # keep math imported if extended
    main()
