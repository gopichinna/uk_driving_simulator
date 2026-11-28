"""Generate street_lights.json, trees.json, crossing_furniture.json, and small_furniture.json."""

from __future__ import annotations

import json
import math
from pathlib import Path
from typing import Any

import osmium
import yaml
from shapely.geometry import LineString, Point, Polygon
from shapely.strtree import STRtree

from ltl_pipeline.geo import LocalProjection
from ltl_pipeline.roundabout_furniture import _game_lane_half_width
from ltl_pipeline.schema import (
    REPO_ROOT,
    validate_crossingfurniture_file,
    validate_smallfurniture_file,
    validate_streetlights_file,
    validate_trees_file,
)

CITIES_DIR = REPO_ROOT / "content" / "cities"
PBF_PATH = REPO_ROOT / "pipeline" / "cache" / "west-midlands-latest.osm.pbf"

SMALL_CAPS = {
    "bollard": 300,
    "bench": 100,
    "shelter": 100,
    "post_box": 60,
    "bin": 100,
}


def _heading_deg(dx: float, dz: float) -> float:
    return round(math.degrees(math.atan2(dx, dz)) % 360.0, 2)


def _parse_float(raw: str | None) -> float | None:
    if not raw:
        return None
    txt = raw.strip().split()[0].replace("m", "").strip()
    try:
        return float(txt)
    except ValueError:
        return None


def _tree_size(tags: dict[str, str]) -> str:
    h = _parse_float(tags.get("height"))
    c = _parse_float(tags.get("circumference"))
    if (h is not None and h < 6.0) or (c is not None and c < 0.8):
        return "small"
    if (h is not None and h >= 12.0) or (c is not None and c >= 2.0):
        return "large"
    return "medium"


class _OsmPropsCollector(osmium.SimpleHandler):
    def __init__(self, bbox: tuple[float, float, float, float]) -> None:
        super().__init__()
        self.min_lon, self.min_lat, self.max_lon, self.max_lat = bbox
        self.lamps: list[tuple[int, float, float]] = []
        self.trees: list[tuple[int, float, float, str]] = []
        self.tree_rows: list[tuple[int, list[tuple[float, float]], str]] = []
        self.small: list[tuple[int, str, float, float]] = []
        self.lit_ways: set[int] = set()

    def _in_box(self, lat: float, lon: float) -> bool:
        return self.min_lon <= lon <= self.max_lon and self.min_lat <= lat <= self.max_lat

    def node(self, n: Any) -> None:
        if not n.location.valid():
            return
        lat, lon = n.location.lat, n.location.lon
        if not self._in_box(lat, lon):
            return
        tags = dict(n.tags)
        hw = tags.get("highway", "")
        if hw == "street_lamp":
            self.lamps.append((n.id, lat, lon))
        elif tags.get("natural") == "tree":
            self.trees.append((n.id, lat, lon, _tree_size(tags)))

        if tags.get("barrier") == "bollard":
            self.small.append((n.id, "bollard", lat, lon))
        elif tags.get("amenity") == "bench":
            self.small.append((n.id, "bench", lat, lon))
        elif tags.get("amenity") == "shelter" or (
            hw == "bus_stop" and tags.get("shelter") == "yes"
        ):
            self.small.append((n.id, "shelter", lat, lon))
        elif tags.get("amenity") == "post_box":
            self.small.append((n.id, "post_box", lat, lon))
        elif tags.get("amenity") == "waste_basket":
            self.small.append((n.id, "bin", lat, lon))

    def way(self, w: Any) -> None:
        tags = dict(w.tags)
        if tags.get("lit") == "yes":
            self.lit_ways.add(w.id)
        if tags.get("natural") == "tree_row":
            pts = [
                (nd.lat, nd.lon)
                for nd in w.nodes
                if nd.location.valid() and self._in_box(nd.lat, nd.lon)
            ]
            if len(pts) >= 2:
                self.tree_rows.append((w.id, pts, _tree_size(tags)))


class _PackSpatialGuard:
    """Enforce >= 1.0 m carriageway clearance and zero building overlaps."""

    def __init__(self, city_dir: Path, rp: dict[str, Any]) -> None:
        self.links = rp["links"]
        self.link_lines = [LineString(lk["geometry"]) for lk in self.links]
        self.link_half_w = [_game_lane_half_width(lk) for lk in self.links]
        self.link_tree = STRtree(self.link_lines) if self.link_lines else None

        b_path = city_dir / "buildings.json"
        b_polys: list[Polygon] = []
        if b_path.is_file():
            b_doc = json.loads(b_path.read_text(encoding="utf-8"))
            for b in b_doc.get("buildings", []):
                fp = b.get("footprint") or b.get("polygon") or []
                if len(fp) >= 3:
                    poly = Polygon(fp)
                    if poly.is_valid and not poly.is_empty:
                        b_polys.append(poly)
        self.b_polys = b_polys
        self.b_tree = STRtree(b_polys) if b_polys else None

    def inside_building(self, x: float, z: float) -> bool:
        if self.b_tree is None:
            return False
        pt = Point(x, z)
        for idx in self.b_tree.query(pt):
            if self.b_polys[int(idx)].covers(pt):
                return True
        return False

    def clear_of_carriageway(self, x: float, z: float, min_clear: float = 1.05) -> bool:
        if self.link_tree is None:
            return True
        pt = Point(x, z)
        for idx in self.link_tree.query(pt.buffer(16.0)):
            i = int(idx)
            if self.link_lines[i].distance(pt) < self.link_half_w[i] + min_clear:
                return False
        return True

    def place_clear(
        self, x: float, z: float, min_clear: float = 1.05
    ) -> tuple[float, float] | None:
        if self.inside_building(x, z):
            return None
        if self.clear_of_carriageway(x, z, min_clear):
            return round(x, 3), round(z, 3)
        if self.link_tree is None:
            return round(x, 3), round(z, 3)

        pt = Point(x, z)
        nearest_idx = int(self.link_tree.nearest(pt))
        line = self.link_lines[nearest_idx]
        proj_pt = line.interpolate(line.project(pt))
        dx = x - proj_pt.x
        dz = z - proj_pt.y
        d = math.hypot(dx, dz)
        if d < 1e-4:
            return None
        target = self.link_half_w[nearest_idx] + min_clear + 0.15
        nx = proj_pt.x + (dx / d) * target
        nz = proj_pt.y + (dz / d) * target
        if self.inside_building(nx, nz) or not self.clear_of_carriageway(nx, nz, min_clear):
            return None
        return round(nx, 3), round(nz, 3)

    def nearest_link_heading(self, x: float, z: float) -> float:
        if not self.links or self.link_tree is None:
            return 0.0
        pt = Point(x, z)
        idx = int(self.link_tree.nearest(pt))
        geom = self.links[idx]["geometry"]
        dx = geom[-1][0] - geom[0][0]
        dz = geom[-1][1] - geom[0][1]
        return _heading_deg(dx, dz)


def _sample_line_points(pts: list[tuple[float, float]], step: float) -> list[tuple[float, float]]:
    out: list[tuple[float, float]] = []
    for a, b in zip(pts, pts[1:]):
        dx, dz = b[0] - a[0], b[1] - a[1]
        d = math.hypot(dx, dz)
        if d < 1e-4:
            continue
        n = max(1, int(d // step))
        for i in range(n + 1):
            t = i / max(1, n)
            out.append((a[0] + dx * t, a[1] + dz * t))
    return out


def build_world_props_for_pack(city_dir: Path, pbf_path: Path = PBF_PATH) -> dict[str, int]:
    """Generate street_lights, trees, crossing_furniture, and small_furniture for city_dir."""
    cfg = yaml.safe_load((city_dir / "config.yaml").read_text(encoding="utf-8"))
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    bbox = tuple(float(v) for v in cfg["bbox"])
    proj = LocalProjection(float(cfg["origin"]["lat"]), float(cfg["origin"]["lon"]))

    collector = _OsmPropsCollector(bbox)  # type: ignore[arg-type]
    collector.apply_file(str(pbf_path), locations=True)
    guard = _PackSpatialGuard(city_dir, rp)

    # 1. Street lights
    lamps: list[dict[str, Any]] = []
    for osm_id, lat, lon in sorted(collector.lamps)[:1200]:
        x, z = proj.to_local(lat, lon)
        placed = guard.place_clear(x, z, min_clear=1.05)
        if placed is None:
            continue
        lamps.append(
            {
                "id": f"lamp_osm_{osm_id}",
                "x": placed[0],
                "z": placed[1],
                "heading": guard.nearest_link_heading(placed[0], placed[1]),
                "side": "nearside",
                "kind": "lamp",
                "source": "osm",
            }
        )

    if not lamps:
        inf_idx = 0
        for lk in rp["links"]:
            if len(lamps) >= 1200:
                break
            rc = lk.get("roadClass", "")
            if rc == "motorway":
                continue
            osm_wid = int(lk.get("osmWayId", 0))
            if osm_wid and osm_wid not in collector.lit_ways:
                continue
            step = 40.0 if rc in ("trunk", "primary") else 35.0
            geom = lk["geometry"]
            line = LineString(geom)
            if line.length < 15.0:
                continue
            half_w = _game_lane_half_width(lk)
            s = step * 0.5
            while s < line.length - 5.0 and len(lamps) < 1200:
                p0 = line.interpolate(s)
                p1 = line.interpolate(min(line.length, s + 1.0))
                dx, dz = p1.x - p0.x, p1.y - p0.y
                seg = math.hypot(dx, dz) or 1.0
                ux, uz = dx / seg, dz / seg
                # Nearside (left) of forward (ux, uz) is (-uz, ux)
                lx = p0.x + (-uz) * (half_w + 1.2)
                lz = p0.y + ux * (half_w + 1.2)
                placed = guard.place_clear(lx, lz, min_clear=1.05)
                if placed is not None:
                    inf_idx += 1
                    lamps.append(
                        {
                            "id": f"lamp_inf_{inf_idx:04d}",
                            "x": placed[0],
                            "z": placed[1],
                            "heading": _heading_deg(ux, uz),
                            "side": "nearside",
                            "kind": "lamp",
                            "source": "inferred",
                        }
                    )
                s += step

    sl_path = city_dir / "street_lights.json"
    sl_doc = {"streetLightsFormatVersion": "0.1", "packId": rp["packId"], "lamps": lamps}
    sl_path.write_text(json.dumps(sl_doc, indent=2) + "\n", encoding="utf-8")
    validate_streetlights_file(sl_path)

    # 2. Trees and hedges
    trees: list[dict[str, Any]] = []
    for osm_id, lat, lon, sz in sorted(collector.trees):
        if len(trees) >= 1200:
            break
        x, z = proj.to_local(lat, lon)
        placed = guard.place_clear(x, z, min_clear=1.2)
        if placed is not None:
            trees.append({"id": f"tree_{osm_id}", "x": placed[0], "z": placed[1], "size": sz})

    for wid, wpts, sz in sorted(collector.tree_rows):
        if len(trees) >= 1200:
            break
        local_pts = [proj.to_local(la, lo) for la, lo in wpts]
        for idx, (px, pz) in enumerate(_sample_line_points(local_pts, 8.0)):
            if len(trees) >= 1200:
                break
            placed = guard.place_clear(px, pz, min_clear=1.2)
            if placed is not None:
                trees.append(
                    {"id": f"trow_{wid}_{idx}", "x": placed[0], "z": placed[1], "size": sz}
                )

    tr_path = city_dir / "trees.json"
    tr_path.write_text(
        json.dumps({"treesFormatVersion": "0.1", "packId": rp["packId"], "trees": trees}, indent=2)
        + "\n",
        encoding="utf-8",
    )
    validate_trees_file(tr_path)

    # 3. Crossing furniture
    links_by_id = {lk["id"]: lk for lk in rp["links"]}
    crossings_out: list[dict[str, Any]] = []
    for cr in rp.get("crossings", []):
        lk = links_by_id.get(cr.get("linkId", ""))
        if lk is None:
            continue
        geom = lk["geometry"]
        dx = geom[-1][0] - geom[0][0]
        dz = geom[-1][1] - geom[0][1]
        seg = math.hypot(dx, dz) or 1.0
        ux, uz = dx / seg, dz / seg
        hdg = _heading_deg(ux, uz)
        half_w = _game_lane_half_width(lk)
        offset = half_w + 1.25
        kind = cr.get("type", "zebra")
        item_type = "belisha" if kind == "zebra" else "signal_pole"

        items: list[dict[str, Any]] = []
        for sign in (-1.0, 1.0):
            px = cr["x"] + sign * (-uz) * offset
            pz = cr["z"] + sign * ux * offset
            placed = guard.place_clear(px, pz, min_clear=1.0)
            if placed is not None:
                items.append({"type": item_type, "x": placed[0], "z": placed[1], "heading": hdg})
                if item_type == "signal_pole":
                    items.append(
                        {"type": "button_box", "x": placed[0], "z": placed[1], "heading": hdg}
                    )
        if items:
            crossings_out.append({"crossingId": cr["id"], "kind": kind, "items": items})

    cf_path = city_dir / "crossing_furniture.json"
    cf_path.write_text(
        json.dumps(
            {
                "crossingFurnitureFormatVersion": "0.1",
                "packId": rp["packId"],
                "crossings": crossings_out,
            },
            indent=2,
        )
        + "\n",
        encoding="utf-8",
    )
    validate_crossingfurniture_file(cf_path)

    # 4. Small furniture
    small_out: list[dict[str, Any]] = []
    kind_counts = {k: 0 for k in SMALL_CAPS}
    for osm_id, kind, lat, lon in sorted(collector.small):
        if kind_counts[kind] >= SMALL_CAPS[kind]:
            continue
        x, z = proj.to_local(lat, lon)
        placed = guard.place_clear(x, z, min_clear=1.05)
        if placed is None:
            continue
        kind_counts[kind] += 1
        small_out.append(
            {
                "id": f"{kind}_{osm_id}",
                "kind": kind,
                "x": placed[0],
                "z": placed[1],
                "heading": guard.nearest_link_heading(placed[0], placed[1]),
            }
        )

    sf_path = city_dir / "small_furniture.json"
    sf_path.write_text(
        json.dumps(
            {
                "smallFurnitureFormatVersion": "0.1",
                "packId": rp["packId"],
                "items": small_out,
            },
            indent=2,
        )
        + "\n",
        encoding="utf-8",
    )
    validate_smallfurniture_file(sf_path)

    qa_path = city_dir / "QA.md"
    if qa_path.is_file():
        qa_lines = [
            ln
            for ln in qa_path.read_text(encoding="utf-8").splitlines()
            if not ln.startswith("- World props:")
        ]
        qa_lines.append(
            f"- World props: street_lights={len(lamps)}, trees={len(trees)}, "
            f"crossing_furniture={len(crossings_out)}, small_furniture={len(small_out)}"
        )
        qa_path.write_text("\n".join(qa_lines) + "\n", encoding="utf-8")

    return {
        "street_lights": len(lamps),
        "trees": len(trees),
        "crossing_furniture": len(crossings_out),
        "small_furniture": len(small_out),
    }


def main() -> None:
    for cdir in sorted(p for p in CITIES_DIR.iterdir() if p.is_dir()):
        counts = build_world_props_for_pack(cdir)
        print(f"{cdir.name}: {counts}")


if __name__ == "__main__":
    main()
