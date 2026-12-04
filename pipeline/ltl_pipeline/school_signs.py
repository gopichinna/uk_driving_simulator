"""Audit school warning signs against OSM amenity=school sites and add zone metadata."""

from __future__ import annotations

import json
import math
from collections import defaultdict
from pathlib import Path
from typing import Any

import osmium
import yaml
from shapely.geometry import Point, Polygon
from shapely.strtree import STRtree

from ltl_pipeline.geo import LocalProjection
from ltl_pipeline.schema import REPO_ROOT, validate_signs_placed_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
PBF_PATH = REPO_ROOT / "pipeline" / "cache" / "west-midlands-latest.osm.pbf"
SCHOOL_MD = REPO_ROOT / "docs" / "specs" / "school-signs.md"


class _SchoolCollector(osmium.SimpleHandler):
    def __init__(self, target_way_ids: set[int]) -> None:
        super().__init__()
        self.target_way_ids = target_way_ids
        self.school_nodes: list[tuple[int, float, float]] = []
        self.school_ways: list[tuple[int, list[tuple[float, float]]]] = []
        self.way_tags: dict[int, dict[str, str]] = {}

    def node(self, n: Any) -> None:
        if n.location.valid() and n.tags.get("amenity") == "school":
            self.school_nodes.append((n.id, n.location.lat, n.location.lon))

    def way(self, w: Any) -> None:
        tags = dict(w.tags)
        if w.id in self.target_way_ids:
            self.way_tags[w.id] = tags
        if tags.get("amenity") == "school":
            pts = [(nd.lat, nd.lon) for nd in w.nodes if nd.location.valid()]
            if pts:
                self.school_ways.append((w.id, pts))


def _has_school_20_tag(tags: dict[str, str]) -> bool:
    cond = tags.get("maxspeed:conditional", "")
    ts = tags.get("traffic_sign", "")
    return "20" in cond or "school" in ts.lower() or "545" in ts


def process_pack(
    city_dir: Path, collector: _SchoolCollector
) -> dict[str, Any]:
    """Audit and enrich school warning signs in city_dir/warning_signs.json."""
    ws_path = city_dir / "warning_signs.json"
    cfg = yaml.safe_load((city_dir / "config.yaml").read_text(encoding="utf-8"))
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    ws_doc = json.loads(ws_path.read_text(encoding="utf-8"))
    links = {lk["id"]: lk for lk in rp["links"]}

    proj = LocalProjection(float(cfg["origin"]["lat"]), float(cfg["origin"]["lon"]))
    min_lon, min_lat, max_lon, max_lat = [float(v) for v in cfg["bbox"]]
    pad = 0.005

    school_geoms: list[Any] = []
    school_ids: list[str] = []
    for nid, lat, lon in collector.school_nodes:
        if min_lon - pad <= lon <= max_lon + pad and min_lat - pad <= lat <= max_lat + pad:
            x, z = proj.to_local(lat, lon)
            school_geoms.append(Point(x, z))
            school_ids.append(f"school_n_{nid}")
    for wid, pts in collector.school_ways:
        if any(
            min_lon - pad <= lo <= max_lon + pad and min_lat - pad <= la <= max_lat + pad
            for la, lo in pts
        ):
            lpts = [proj.to_local(la, lo) for la, lo in pts]
            geom = Polygon(lpts) if len(lpts) >= 3 and lpts[0] == lpts[-1] else Point(lpts[0])
            if not geom.is_valid or geom.is_empty:
                geom = Point(lpts[0])
            school_geoms.append(geom)
            school_ids.append(f"school_w_{wid}")

    tree = STRtree(school_geoms) if school_geoms else None

    warnings_out: list[dict[str, Any]] = []
    stats = {
        "pack": city_dir.name,
        "initial": 0,
        "kept": 0,
        "removed_far": 0,
        "zone_20": 0,
        "advance_only": 0,
        "max_dist": 0.0,
        "min_next_on_link": None,
    }

    by_link: dict[str, list[dict[str, Any]]] = defaultdict(list)
    for w in ws_doc.get("warningSigns", []):
        if w.get("kind") != "school":
            warnings_out.append(w)
            continue
        stats["initial"] += 1
        if tree is None:
            stats["removed_far"] += 1
            continue
        pt = Point(w["x"], w["z"])
        idx = int(tree.nearest(pt))
        geom = school_geoms[idx]
        dist_m = round(geom.distance(pt), 1)
        if dist_m > 150.0:
            stats["removed_far"] += 1
            continue

        # Nearest point on school site
        if isinstance(geom, Point):
            sx, sz = round(geom.x, 3), round(geom.y, 3)
        else:
            np_pt = geom.exterior.interpolate(geom.exterior.project(pt))
            sx, sz = round(np_pt.x, 3), round(np_pt.y, 3)

        lid = w.get("linkId", "")
        osm_wid = int(links[lid].get("osmWayId", 0)) if lid in links else 0
        tags = collector.way_tags.get(osm_wid, {})
        z20 = _has_school_20_tag(tags)
        adv = dist_m > 100.0 and not z20

        w["schoolId"] = school_ids[idx]
        w["schoolX"] = sx
        w["schoolZ"] = sz
        w["schoolDistanceM"] = dist_m
        w["zoneStartM"] = 90
        w["zoneEndM"] = 30
        w["schoolZone20"] = z20
        w["advanceWarningOnly"] = adv

        stats["kept"] += 1
        stats["max_dist"] = max(stats["max_dist"], dist_m)
        if z20:
            stats["zone_20"] += 1
        if adv:
            stats["advance_only"] += 1
        warnings_out.append(w)
        if lid:
            by_link[lid].append(w)

    for items in by_link.values():
        if len(items) >= 2:
            for a, b in zip(items, items[1:]):
                d = round(math.hypot(b["x"] - a["x"], b["z"] - a["z"]), 1)
                if stats["min_next_on_link"] is None or d < stats["min_next_on_link"]:
                    stats["min_next_on_link"] = d

    ws_doc["warningSigns"] = warnings_out
    ws_path.write_text(json.dumps(ws_doc, indent=2) + "\n", encoding="utf-8")
    validate_signs_placed_file(ws_path)
    return stats


def main() -> None:
    city_dirs = sorted(
        p for p in CITIES_DIR.iterdir() if p.is_dir() and (p / "warning_signs.json").is_file()
    )
    way_ids: set[int] = set()
    for cdir in city_dirs:
        rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
        for lk in rp["links"]:
            if lk.get("osmWayId"):
                way_ids.add(int(lk["osmWayId"]))

    collector = _SchoolCollector(way_ids)
    collector.apply_file(str(PBF_PATH), locations=True)

    rows = [process_pack(cdir, collector) for cdir in city_dirs]
    lines = [
        "# School Warning Signs Audit",
        "",
        "Generated by `python -m ltl_pipeline.school_signs` (`2026-12-04`).",
        "Removes `school` warning signs > 150 m from the nearest `amenity=school` site,"
        " adds `schoolId`/`schoolX`/`schoolZ`, and sets `zoneStartM=90`, `zoneEndM=30`.",
        "",
        (
            "| Pack | Initial | Kept (<= 150 m) | Removed (> 150 m)"
            " | `schoolZone20` | Advance Only | Max Dist (m) | Min Next-on-Link (m) |"
        ),
        "|---|---:|---:|---:|---:|---:|---:|---:|",
    ]
    for r in rows:
        mn = "-" if r["min_next_on_link"] is None else f"{r['min_next_on_link']:.1f}"
        lines.append(
            f"| `{r['pack']}` | {r['initial']} | {r['kept']} | {r['removed_far']} "
            f"| {r['zone_20']} | {r['advance_only']} | {r['max_dist']:.1f} | {mn} |"
        )
    lines.append("")
    SCHOOL_MD.write_text("\n".join(lines), encoding="utf-8")
    print(f"Wrote {SCHOOL_MD}")


if __name__ == "__main__":
    main()
