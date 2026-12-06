"""Tests for all hazard perception clips (R86.4)."""

from __future__ import annotations

import json
import math
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
HAZARD_DIR = ROOT / "content" / "hazard"
CITIES_DIR = ROOT / "content" / "cities"


def _pt_seg_dist(px: float, pz: float, ax: float, az: float, bx: float, bz: float) -> float:
    vx, vz = bx - ax, bz - az
    wx, wz = px - ax, pz - az
    l2 = vx * vx + vz * vz
    if l2 <= 1e-9:
        return math.hypot(wx, wz)
    t = max(0.0, min(1.0, (wx * vx + wz * vz) / l2))
    return math.hypot(px - (ax + t * vx), pz - (az + t * vz))


def test_all_hazard_clips_valid() -> None:
    clips = sorted(HAZARD_DIR.glob("hz_*.json"))
    assert len(clips) >= 14

    rp_segs: dict[str, list[tuple[list[float], list[float]]]] = {}
    for fp in clips:
        data = json.loads(fp.read_text(encoding="utf-8"))
        dur = float(data["durationS"])
        assert 20.0 <= dur <= 60.0, f"{fp.name} duration {dur}"

        course = data["course"]
        if course not in rp_segs:
            rp = json.loads((CITIES_DIR / course / "roadpack.json").read_text(encoding="utf-8"))
            segs = []
            for lk in rp["links"]:
                g = lk.get("geometry", [])
                for a, b in zip(g, g[1:]):
                    segs.append((a, b))
            rp_segs[course] = segs

        if course != "m54-j2":
            bldgs = json.loads((CITIES_DIR / course / "buildings.json").read_text(encoding="utf-8"))
            count = len(bldgs) if isinstance(bldgs, list) else len(bldgs.get("buildings", []))
            assert count > 0, f"{course} has no buildings"

        for p in data["player"]:
            sp = float(p["speedMps"])
            assert 5.0 <= sp <= 32.0, f"{fp.name} unrealistic speed {sp}"
            px, pz = float(p["x"]), float(p["z"])
            md = min(_pt_seg_dist(px, pz, a[0], a[1], b[0], b[1]) for a, b in rp_segs[course])
            assert md <= 2.5, f"{fp.name} off-road by {md:.2f}m"

        assert data["hazards"], f"{fp.name} missing hazards"
        for hz in data["hazards"]:
            ws = float(hz["windowStartS"])
            we = float(hz["windowEndS"])
            assert 0.0 <= ws < we <= dur, f"{fp.name} invalid window {ws}..{we}"
