"""Generate zebra_crossings.json (zebra, parallel) for every city pack."""

from __future__ import annotations

import json
import math
from pathlib import Path
from typing import Any

from ltl_pipeline.schema import REPO_ROOT, validate_zebracrossings_file
from ltl_pipeline.signalled_crossings import _nearest_segment_heading

CITIES_DIR = REPO_ROOT / "content" / "cities"
ZEBRA_KINDS = {"zebra", "parallel"}
DEFAULT_ZIGZAG_M = 17.0


def _link_length_m(geom: list[list[float]]) -> float:
    total = 0.0
    for (x0, z0), (x1, z1) in zip(geom, geom[1:]):
        total += math.hypot(x1 - x0, z1 - z0)
    return total


def build_zebra_crossings_for_pack(city_dir: Path) -> dict[str, Any]:
    """Build, validate, and write zebra_crossings.json for a city pack, updating QA.md."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    links = {lk["id"]: lk for lk in rp["links"]}
    out: list[dict[str, Any]] = []
    counts = {"zebra": 0, "parallel": 0}

    for cr in sorted(rp.get("crossings", []), key=lambda c: c["id"]):
        kind = cr.get("type")
        if kind not in ZEBRA_KINDS:
            continue
        lid = cr["linkId"]
        lk = links.get(lid)
        if lk is None:
            continue
        counts[kind] += 1
        cx, cz = float(cr["x"]), float(cr["z"])
        geom = lk.get("geometry", [])
        hdg = _nearest_segment_heading(geom, cx, cz)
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

        beacons = [
            {"x": round(cx - rx * half_w, 3), "z": round(cz - rz * half_w, 3)},
            {"x": round(cx + rx * half_w, 3), "z": round(cz + rz * half_w, 3)},
        ]
        link_len = _link_length_m(geom)
        zigzag_m = (
            round(min(DEFAULT_ZIGZAG_M, max(4.0, link_len * 0.45)), 1)
            if link_len > 0
            else DEFAULT_ZIGZAG_M
        )

        out.append(
            {
                "crossingId": cr["id"],
                "kind": kind,
                "linkId": lid,
                "stopLine": stop_lines,
                "beacons": beacons,
                "zigZagBeforeM": zigzag_m,
                "zigZagAfterM": zigzag_m,
            }
        )

    doc = {
        "zebraCrossingsFormatVersion": "0.1",
        "packId": rp["packId"],
        "crossings": out,
    }
    out_path = city_dir / "zebra_crossings.json"
    out_path.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")
    validate_zebracrossings_file(out_path)

    qa_path = city_dir / "QA.md"
    if qa_path.is_file():
        qa_text = qa_path.read_text(encoding="utf-8")
        marker = "## Zebra Crossings (R61.2)"
        section = (
            f"\n{marker}\n"
            f"- Zebra crossings: {counts['zebra']}\n"
            f"- Parallel crossings: {counts['parallel']}\n"
        )
        if marker in qa_text:
            qa_text = qa_text.split(marker)[0].rstrip() + "\n" + section
        else:
            qa_text = qa_text.rstrip() + "\n" + section
        qa_path.write_text(qa_text, encoding="utf-8")

    return doc


def main() -> None:
    for cdir in sorted(p for p in CITIES_DIR.iterdir() if p.is_dir()):
        doc = build_zebra_crossings_for_pack(cdir)
        print(f"{cdir.name}: {len(doc['crossings'])} zebra/parallel crossings")


if __name__ == "__main__":
    main()
