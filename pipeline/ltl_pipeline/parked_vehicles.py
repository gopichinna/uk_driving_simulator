"""Generate parked_vehicles.json per city pack clear of double yellows, crossings, and junctions."""

from __future__ import annotations

import json
import math
from pathlib import Path
from typing import Any

from ltl_pipeline.schema import REPO_ROOT

CITIES_DIR = REPO_ROOT / "content" / "cities"
ALLOWED_CLASSES = {"residential", "unclassified", "tertiary"}


def _link_length_and_pos(
    geom: list[list[float]], offset_m: float
) -> tuple[float, float, float, float]:
    segs: list[tuple[float, float, float, float, float]] = []
    total = 0.0
    for i in range(len(geom) - 1):
        x0, z0 = float(geom[i][0]), float(geom[i][1])
        x1, z1 = float(geom[i + 1][0]), float(geom[i + 1][1])
        seg_len = math.hypot(x1 - x0, z1 - z0)
        if seg_len > 0.01:
            segs.append((x0, z0, x1, z1, seg_len))
            total += seg_len
    if total <= 0.01:
        return 0.0, 0.0, 0.0, 0.0
    d = max(0.0, min(total, offset_m))
    acc = 0.0
    for x0, z0, x1, z1, seg_len in segs:
        if acc + seg_len >= d or seg_len == segs[-1][4]:
            t = (d - acc) / seg_len
            px = x0 + t * (x1 - x0)
            pz = z0 + t * (z1 - z0)
            hdg = (math.degrees(math.atan2(x1 - x0, z1 - z0)) + 360.0) % 360.0
            return total, px, pz, hdg
        acc += seg_len
    return total, float(geom[-1][0]), float(geom[-1][1]), 0.0


def build_parked_vehicles_for_pack(city_dir: Path) -> dict[str, Any]:
    """Infer realistic parked cars/vans along eligible residential kerbside links."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    nodes = {n["id"]: (float(n["x"]), float(n["z"])) for n in rp.get("nodes", [])}

    # Junction nodes (degree >= 3) and crossings for 10m / 15m clearance
    deg: dict[str, int] = {}
    for lk in rp.get("links", []):
        deg[lk["from"]] = deg.get(lk["from"], 0) + 1
        deg[lk["to"]] = deg.get(lk["to"], 0) + 1
    junction_pts = [nodes[nid] for nid, c in deg.items() if c >= 3 and nid in nodes]
    crossing_pts = [(float(c["x"]), float(c["z"])) for c in rp.get("crossings", [])]

    dy_links: set[str] = set()
    pr_path = city_dir / "parking_restrictions.json"
    if pr_path.is_file():
        pr_doc = json.loads(pr_path.read_text(encoding="utf-8"))
        dy_links = {r["linkId"] for r in pr_doc.get("restrictions", [])}

    vehicles: list[dict[str, Any]] = []
    idx = 0
    for lk in rp.get("links", []):
        if lk.get("roadClass") not in ALLOWED_CLASSES:
            continue
        if lk["id"] in dy_links or lk.get("speedLimitMph", 30) > 30:
            continue
        geom = lk.get("geometry", [])
        if len(geom) < 2:
            continue
        total_len, _, _, _ = _link_length_and_pos(geom, 0.0)
        if total_len < 28.0:
            continue

        width_m = float(lk.get("widthM", 6.5))
        kerb_offset = max(1.8, width_m * 0.5 - 1.0)
        pos_m = 14.0
        while pos_m <= total_len - 14.0:
            _, cx, cz, hdg = _link_length_and_pos(geom, pos_m)
            rad = math.radians(hdg)
            # Left normal (nearside in GB left-hand traffic)
            nx, nz = -math.cos(rad), math.sin(rad)
            px, pz = cx + nx * kerb_offset, cz + nz * kerb_offset

            too_close_jct = any(math.hypot(px - jx, pz - jz) < 10.5 for jx, jz in junction_pts)
            too_close_xng = any(math.hypot(px - xx, pz - xz) < 12.0 for xx, xz in crossing_pts)
            if not too_close_jct and not too_close_xng:
                idx += 1
                vehicles.append(
                    {
                        "id": f"pv_{idx:04d}",
                        "linkId": lk["id"],
                        "x": round(px, 3),
                        "z": round(pz, 3),
                        "headingDeg": round(hdg, 1),
                        "side": "nearside",
                        "kind": "van" if idx % 6 == 0 else "car",
                    }
                )
            pos_m += 6.0 if idx % 3 != 0 else 12.0  # 6 m bays with periodic passing gaps

    doc = {
        "parkedVehiclesFormatVersion": "0.1",
        "packId": rp["packId"],
        "vehicles": vehicles,
    }
    (city_dir / "parked_vehicles.json").write_text(
        json.dumps(doc, indent=2) + "\n", encoding="utf-8"
    )

    qa_path = city_dir / "QA.md"
    if qa_path.is_file():
        qa = qa_path.read_text(encoding="utf-8")
        marker = "## Parked Vehicles (R74.5)"
        section = f"{marker}\n- Vehicles placed: **{len(vehicles)}**\n"
        if marker in qa:
            qa = qa.split(marker)[0].rstrip() + "\n\n" + section
        else:
            qa = qa.rstrip() + "\n\n" + section
        qa_path.write_text(qa, encoding="utf-8")
    return doc


def main() -> None:
    for cdir in sorted(p for p in CITIES_DIR.iterdir() if p.is_dir()):
        doc = build_parked_vehicles_for_pack(cdir)
        print(f"{cdir.name}: {len(doc['vehicles'])} parked vehicles")


if __name__ == "__main__":
    main()
