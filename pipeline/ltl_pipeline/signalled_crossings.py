"""Generate signalled_crossings.json (pelican, puffin, toucan) for every city pack."""

from __future__ import annotations

import json
import math
from pathlib import Path
from typing import Any

from ltl_pipeline.schema import REPO_ROOT, validate_signalledcrossings_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
SIGNALLED_KINDS = {"pelican", "puffin", "toucan"}


def _nearest_segment_heading(geom: list[list[float]], cx: float, cz: float) -> float:
    if len(geom) < 2:
        return 0.0
    best_d2 = float("inf")
    best_hdg = 0.0
    for (x0, z0), (x1, z1) in zip(geom, geom[1:]):
        mx, mz = (x0 + x1) * 0.5, (z0 + z1) * 0.5
        d2 = (mx - cx) ** 2 + (mz - cz) ** 2
        if d2 < best_d2:
            best_d2 = d2
            best_hdg = math.degrees(math.atan2(x1 - x0, z1 - z0)) % 360.0
    return best_hdg


def build_signalled_crossings_for_pack(city_dir: Path) -> dict[str, Any]:
    """Build and write signalled_crossings.json for a city pack."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    links = {lk["id"]: lk for lk in rp["links"]}
    out: list[dict[str, Any]] = []

    for cr in sorted(rp.get("crossings", []), key=lambda c: c["id"]):
        kind = cr.get("type")
        if kind not in SIGNALLED_KINDS:
            continue
        lid = cr["linkId"]
        lk = links.get(lid)
        if lk is None:
            continue
        cx, cz = float(cr["x"]), float(cr["z"])
        hdg = _nearest_segment_heading(lk.get("geometry", []), cx, cz)
        rad = math.radians(hdg)
        fx, fz = math.sin(rad), math.cos(rad)
        rx, rz = math.cos(rad), -math.sin(rad)
        half_w = float(lk.get("widthM", 7.0)) * 0.5 + 0.6

        stop_lines: list[dict[str, Any]] = [
            {
                "direction": "forward",
                "x": round(cx - fx * 2.0, 3),
                "z": round(cz - fz * 2.0, 3),
                "headingDeg": round(hdg, 2),
            }
        ]
        if not lk.get("oneway", False) and int(lk.get("lanesBackward", 0)) > 0:
            stop_lines.append(
                {
                    "direction": "backward",
                    "x": round(cx + fx * 2.0, 3),
                    "z": round(cz + fz * 2.0, 3),
                    "headingDeg": round((hdg + 180.0) % 360.0, 2),
                }
            )

        ped_signals = [
            {"x": round(cx - rx * half_w, 3), "z": round(cz - rz * half_w, 3)},
            {"x": round(cx + rx * half_w, 3), "z": round(cz + rz * half_w, 3)},
        ]
        cycle = {
            "vehicleGreenS": 24,
            "amberS": 3,
            "redS": 10,
            "flashingAmberS": 6 if kind == "pelican" else 0,
            "pedestrianGreenS": 6,
            "source": "default",
        }
        out.append(
            {
                "crossingId": cr["id"],
                "kind": kind,
                "linkId": lid,
                "stopLine": stop_lines,
                "pedestrianSignals": ped_signals,
                "cycle": cycle,
            }
        )

    doc = {
        "signalledCrossingsFormatVersion": "0.1",
        "packId": rp["packId"],
        "crossings": out,
    }
    out_path = city_dir / "signalled_crossings.json"
    out_path.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")
    validate_signalledcrossings_file(out_path)
    return doc


def main() -> None:
    for cdir in sorted(p for p in CITIES_DIR.iterdir() if p.is_dir()):
        doc = build_signalled_crossings_for_pack(cdir)
        print(f"{cdir.name}: {len(doc['crossings'])} signalled crossings")


if __name__ == "__main__":
    main()
