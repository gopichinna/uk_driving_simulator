"""Annotate lane_changes.json entries with taper, side, and lengthM using OSM tags."""

from __future__ import annotations

import json
import math
from pathlib import Path
from typing import Any

import osmium

from ltl_pipeline.schema import REPO_ROOT, validate_lanechanges_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
PBF_PATH = REPO_ROOT / "pipeline" / "cache" / "west-midlands-latest.osm.pbf"


class _WayTagCollector(osmium.SimpleHandler):
    def __init__(self, target_ids: set[int]) -> None:
        super().__init__()
        self._target_ids = target_ids
        self.tags: dict[int, dict[str, str]] = {}

    def way(self, w: Any) -> None:
        if w.id in self._target_ids:
            self.tags[w.id] = dict(w.tags)


def load_osm_way_tags(way_ids: set[int], pbf_path: Path = PBF_PATH) -> dict[int, dict[str, str]]:
    """Load OSM tags for the given way IDs from the local PBF cache."""
    collector = _WayTagCollector(way_ids)
    collector.apply_file(str(pbf_path))
    return collector.tags


def _is_oneway_slip(link: dict[str, Any] | None, way_tags: dict[int, dict[str, str]]) -> bool:
    if not link or not link.get("oneway"):
        return False
    osm_id = link.get("osmWayId")
    if not osm_id:
        return False
    tags = way_tags.get(int(osm_id), {})
    hw = tags.get("highway", "")
    junc = tags.get("junction", "")
    return hw.endswith("_link") or "slip" in junc


def _polyline_length(geom: list[list[float]]) -> float:
    return sum(math.hypot(b[0] - a[0], b[1] - a[1]) for a, b in zip(geom, geom[1:]))


def _sample_polyline(
    geom: list[list[float]], step: float = 2.0
) -> list[tuple[float, float, float, float, float]]:
    pts: list[tuple[float, float, float, float, float]] = []
    for a, b in zip(geom, geom[1:]):
        dx, dz = b[0] - a[0], b[1] - a[1]
        d = math.hypot(dx, dz)
        if d < 1e-6:
            continue
        ux, uz = dx / d, dz / d
        n = max(1, int(math.ceil(d / step)))
        ds = d / n
        for i in range(n):
            t = (i + 0.5) / n
            pts.append((a[0] + dx * t, a[1] + dz * t, ux, uz, ds))
    return pts


def parallel_length_and_side(
    main_geom: list[list[float]],
    slip_geom: list[list[float]],
    max_dist_m: float = 18.0,
    max_angle_deg: float = 30.0,
) -> tuple[float, str]:
    """Return (parallel_length_m, 'nearside'|'offside') of slip relative to main."""
    m_pts = _sample_polyline(main_geom, 2.0)
    s_pts = _sample_polyline(slip_geom, 2.0)
    if not m_pts or not s_pts:
        return 0.0, "nearside"

    cos_thresh = math.cos(math.radians(max_angle_deg))
    total = 0.0
    left_sum = 0.0
    for sx, sz, sux, suz, ds in s_pts:
        best_d2 = 1e12
        best_m: tuple[float, float, float, float] | None = None
        for mx, mz, mux, muz, _ in m_pts:
            d2 = (sx - mx) ** 2 + (sz - mz) ** 2
            if d2 < best_d2:
                best_d2 = d2
                best_m = (mx, mz, mux, muz)
        if best_m is not None and math.sqrt(best_d2) <= max_dist_m:
            dot = sux * best_m[2] + suz * best_m[3]
            if dot >= cos_thresh:
                total += ds
                # Left (nearside in GB) of forward (mux, muz) in (x=East, z=North) is (-muz, mux).
                left_sum += (sx - best_m[0]) * (-best_m[3]) + (sz - best_m[1]) * best_m[2]
    side = "nearside" if left_sum >= 0.0 else "offside"
    return round(total, 1), side


def annotate_pack_tapers(
    city_dir: Path, way_tags: dict[int, dict[str, str]]
) -> dict[str, int]:
    """Annotate lane_changes.json in city_dir and append/update taper counts in QA.md."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    lc_path = city_dir / "lane_changes.json"
    lc = json.loads(lc_path.read_text(encoding="utf-8"))

    links = {lk["id"]: lk for lk in rp["links"]}
    by_from: dict[str, list[dict[str, Any]]] = {}
    for lk in rp["links"]:
        by_from.setdefault(lk["from"], []).append(lk)

    counts = {
        "total": 0,
        "tapers": 0,
        "lane_drop": 0,
        "lane_gain": 0,
        "slip_merge": 0,
        "slip_diverge": 0,
    }
    for ch in lc["changes"]:
        counts["total"] += 1
        kind = ch["kind"]
        if kind in ("lane_drop", "lane_gain"):
            ch["taper"] = True
            ch.setdefault("side", "nearside")
            ref_link = links[ch["toLinkId"]] if kind == "lane_gain" else links[ch["fromLinkId"]]
            taper_len = min(round(_polyline_length(ref_link["geometry"]), 1), 60.0)
            ch["lengthM"] = max(10.0, taper_len)
            counts["tapers"] += 1
            counts[kind] += 1
        elif kind == "merge":
            jl = links.get(ch.get("joiningLinkId", ""))
            if _is_oneway_slip(jl, way_tags):
                plen, side = parallel_length_and_side(
                    links[ch["fromLinkId"]]["geometry"], jl["geometry"]
                )
                if plen >= 40.0:
                    ch["taper"] = True
                    ch["side"] = side
                    ch["lengthM"] = plen
                    counts["tapers"] += 1
                    counts["slip_merge"] += 1
                    continue
            ch["taper"] = False
            ch.pop("lengthM", None)
        elif kind == "diverge":
            outs = [lk for lk in by_from.get(ch["nodeId"], []) if lk["id"] != ch["toLinkId"]]
            matched = False
            for jl in outs:
                if _is_oneway_slip(jl, way_tags):
                    plen, side = parallel_length_and_side(
                        links[ch["toLinkId"]]["geometry"], jl["geometry"]
                    )
                    if plen >= 40.0:
                        ch["taper"] = True
                        ch["side"] = side
                        ch["lengthM"] = plen
                        counts["tapers"] += 1
                        counts["slip_diverge"] += 1
                        matched = True
                        break
            if not matched:
                ch["taper"] = False
                ch.pop("lengthM", None)

    lc_path.write_text(json.dumps(lc, indent=2) + "\n", encoding="utf-8")
    validate_lanechanges_file(lc_path)

    qa_path = city_dir / "QA.md"
    if qa_path.is_file():
        qa_lines = [
            ln
            for ln in qa_path.read_text(encoding="utf-8").splitlines()
            if not ln.startswith("- Lane-change tapers:")
        ]
        summary_line = (
            f"- Lane-change tapers: {counts['tapers']} of {counts['total']} entries "
            f"(lane_drop={counts['lane_drop']}, lane_gain={counts['lane_gain']}, "
            f"slip_merge={counts['slip_merge']}, slip_diverge={counts['slip_diverge']})"
        )
        qa_lines.append(summary_line)
        qa_path.write_text("\n".join(qa_lines) + "\n", encoding="utf-8")

    return counts


def main() -> None:
    city_dirs = sorted(p for p in CITIES_DIR.iterdir() if p.is_dir())
    way_ids: set[int] = set()
    for cdir in city_dirs:
        rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
        for lk in rp["links"]:
            if lk.get("osmWayId"):
                way_ids.add(int(lk["osmWayId"]))
    way_tags = load_osm_way_tags(way_ids)
    for cdir in city_dirs:
        counts = annotate_pack_tapers(cdir, way_tags)
        print(f"{cdir.name}: {counts}")


if __name__ == "__main__":
    main()
