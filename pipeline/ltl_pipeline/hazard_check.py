"""Clip quality checker for content/hazard/ clips (R93.1)."""

from __future__ import annotations

import json
import math
from pathlib import Path
from typing import Any

from ltl_pipeline.schema import REPO_ROOT

HAZARD_DIR = REPO_ROOT / "content" / "hazard"
CITIES_DIR = REPO_ROOT / "content" / "cities"
REPORT_PATH = REPO_ROOT / "docs" / "specs" / "hazard-clip-check.md"
VALID_KINDS = {"car", "van", "bus", "lorry", "cyclist", "pedestrian"}
APP_COURSES = {
    "wolverhampton",
    "coventry",
    "ring_road_practice",
    "suburb_practice",
    "rural_practice",
    "m54-j2",
    "queslett_roundabout",
    "wolverhampton-test-area",
}


def _angle_diff_deg(a: float, b: float) -> float:
    return ((b - a + 540.0) % 360.0) - 180.0


def _interp(keys: list[dict[str, Any]], t: float) -> dict[str, float]:
    if t <= keys[0]["t"]:
        return {
            "x": float(keys[0]["x"]),
            "z": float(keys[0]["z"]),
            "headingDeg": float(keys[0]["headingDeg"]),
            "speedMps": float(keys[0]["speedMps"]),
        }
    if t >= keys[-1]["t"]:
        return {
            "x": float(keys[-1]["x"]),
            "z": float(keys[-1]["z"]),
            "headingDeg": float(keys[-1]["headingDeg"]),
            "speedMps": float(keys[-1]["speedMps"]),
        }
    lo, hi = 0, len(keys) - 1
    while hi - lo > 1:
        mid = (lo + hi) // 2
        if keys[mid]["t"] <= t:
            lo = mid
        else:
            hi = mid
    a, b = keys[lo], keys[hi]
    span = max(1e-6, float(b["t"]) - float(a["t"]))
    u = (t - float(a["t"])) / span
    dh = _angle_diff_deg(float(a["headingDeg"]), float(b["headingDeg"]))
    return {
        "x": float(a["x"]) + u * (float(b["x"]) - float(a["x"])),
        "z": float(a["z"]) + u * (float(b["z"]) - float(a["z"])),
        "headingDeg": float(a["headingDeg"]) + u * dh,
        "speedMps": float(a["speedMps"]) + u * (float(b["speedMps"]) - float(a["speedMps"])),
    }


def _point_to_seg_dist_and_dir(
    px: float, pz: float, ax: float, az: float, bx: float, bz: float
) -> tuple[float, float, float]:
    dx, dz = bx - ax, bz - az
    len_sq = dx * dx + dz * dz
    if len_sq < 1e-9:
        return math.hypot(px - ax, pz - az), 0.0, 1.0
    t = max(0.0, min(1.0, ((px - ax) * dx + (pz - az) * dz) / len_sq))
    cx, cz = ax + t * dx, az + t * dz
    seg_len = math.sqrt(len_sq)
    return math.hypot(px - cx, pz - cz), dx / seg_len, dz / seg_len


def _load_main_segments(course: str) -> list[tuple[float, float, float, float, float]]:
    rp_path = CITIES_DIR / course / "roadpack.json"
    if not rp_path.is_file():
        return []
    rp = json.loads(rp_path.read_text(encoding="utf-8"))
    segs: list[tuple[float, float, float, float, float]] = []
    for lk in rp.get("links", []):
        if lk.get("inMainNetwork") is False:
            continue
        limit_mps = float(lk.get("speedLimitMph", 30)) * 0.44704
        geom = lk.get("geometry", [])
        for a, b in zip(geom, geom[1:]):
            segs.append((float(a[0]), float(a[1]), float(b[0]), float(b[1]), limit_mps))
    return segs


def check_clip(
    clip_path: Path, seg_cache: dict[str, list[tuple[float, float, float, float]]] | None = None
) -> list[str]:
    """Return a list of rule violations for a single hazard clip JSON."""
    data = json.loads(clip_path.read_text(encoding="utf-8"))
    errors: list[str] = []
    course = str(data.get("course", ""))
    if course not in APP_COURSES:
        errors.append(f"course '{course}' is not in the app")

    dur = float(data.get("durationS", 0.0))
    if not (40.0 <= dur <= 60.0):
        errors.append(f"durationS {dur} not in 40..60")

    player = data.get("player", [])
    if len(player) < 2:
        errors.append("player has < 2 keyframes")
        return errors

    # 1. Non-looping path & turning < 400 deg
    path_len = sum(
        math.hypot(float(b["x"]) - float(a["x"]), float(b["z"]) - float(a["z"]))
        for a, b in zip(player, player[1:])
    )
    net_disp = math.hypot(
        float(player[-1]["x"]) - float(player[0]["x"]),
        float(player[-1]["z"]) - float(player[0]["z"]),
    )
    if path_len < 1.0 or (net_disp / path_len) < 0.70:
        ratio = (net_disp / path_len) if path_len > 0 else 0.0
        errors.append(f"path loops: net/len={ratio:.2f} (<0.70)")

    total_turn = sum(
        abs(_angle_diff_deg(float(a["headingDeg"]), float(b["headingDeg"])))
        for a, b in zip(player, player[1:])
    )
    if total_turn >= 400.0:
        errors.append(f"total turning {total_turn:.1f} deg (>=400)")

    # 2. Road network & heading alignment
    if seg_cache is None:
        seg_cache = {}
    if course not in seg_cache:
        seg_cache[course] = _load_main_segments(course)
    segs = seg_cache[course]
    if not segs:
        errors.append(f"no inMainNetwork segments for '{course}'")
    else:
        off_road = 0
        wrong_dir = 0
        bad_hdg = 0
        for i, k in enumerate(player):
            px, pz = float(k["x"]), float(k["z"])
            hr = math.radians(float(k["headingDeg"]))
            hx, hz = math.sin(hr), math.cos(hr)
            best_d = 1e9
            aligned_within_road = False
            for ax, az, bx, bz, _lim in segs:
                d, ux, uz = _point_to_seg_dist_and_dir(px, pz, ax, az, bx, bz)
                if d < best_d:
                    best_d = d
                if d <= 4.5 and (hx * ux + hz * uz) >= 0.25:
                    aligned_within_road = True
            if best_d > 4.5:
                off_road += 1
            if not aligned_within_road:
                wrong_dir += 1
            if i + 1 < len(player):
                nx, nz = float(player[i + 1]["x"]) - px, float(player[i + 1]["z"]) - pz
                step = math.hypot(nx, nz)
                if step > 0.5:
                    travel_hdg = math.degrees(math.atan2(nx, nz))
                    if abs(_angle_diff_deg(travel_hdg, float(k["headingDeg"]))) > 35.0:
                        bad_hdg += 1
        if off_road:
            errors.append(f"{off_road} player keyframes >4.5m off inMainNetwork")
        if wrong_dir:
            errors.append(f"{wrong_dir} player keyframes against link direction")
        if bad_hdg:
            errors.append(f"{bad_hdg} player keyframes heading != travel direction")

    # 3. Actors & closest approach
    actors = data.get("actors", [])
    actor_by_id: dict[str, dict[str, Any]] = {}
    for a in actors:
        aid = str(a.get("id", ""))
        kind = str(a.get("kind", ""))
        actor_by_id[aid] = a
        if kind not in VALID_KINDS:
            errors.append(f"actor '{aid}' invalid kind '{kind}'")
        if kind == "bus":
            story = f"{data.get('title', '')} {data.get('introText', '')}".lower()
            if "bus" not in story and "coach" not in story:
                errors.append(f"actor '{aid}' is bus but story does not mention bus")

    hazards = data.get("hazards", [])
    hazard_actor_ids = {str(h.get("actorId", "")) for h in hazards if h.get("actorId")}

    t = 0.0
    while t <= dur + 1e-6:
        p = _interp(player, t)
        for a in actors:
            kfs = a.get("keyframes", [])
            if not kfs:
                continue
            q = _interp(kfs, t)
            d = math.hypot(p["x"] - q["x"], p["z"] - q["z"])
            is_vru = a["id"] in hazard_actor_ids and a.get("kind") in ("pedestrian", "cyclist")
            min_req = 7.0 if is_vru else 2.0
            if d <= min_req:
                errors.append(
                    f"closest approach to {a['id']} ({a.get('kind')}) "
                    f"is {d:.2f}m <= {min_req}m at t={t:.1f}s"
                )
                break
        else:
            t += 0.2
            continue
        break

    # 4. Oncoming actors in opposite lane (3 to 4 m right)
    for a in actors:
        kfs = a.get("keyframes", [])
        if len(kfs) < 2 or a.get("kind") == "pedestrian":
            continue
        mid = kfs[len(kfs) // 2]
        p_mid = _interp(player, float(mid["t"]))
        if abs(_angle_diff_deg(p_mid["headingDeg"], float(mid["headingDeg"]))) > 120.0:
            hr = math.radians(p_mid["headingDeg"])
            rx, rz = math.cos(hr), -math.sin(hr)
            lat = (float(mid["x"]) - p_mid["x"]) * rx + (float(mid["z"]) - p_mid["z"]) * rz
            if not (3.0 <= lat <= 4.0):
                errors.append(
                    f"oncoming actor '{a['id']}' right offset {lat:.2f}m not in 3.0..4.0m"
                )

    # 5. Hazard windows, actorId, hint, visibility, and development timing
    if len(hazards) > 1:
        ws0 = float(hazards[0].get("windowStartS", 0.0))
        for h in hazards[1:]:
            gap = float(h.get("windowStartS", 0.0)) - ws0
            if gap > 15.0:
                errors.append(
                    f"second hazard '{h.get('id', '')}' starts {gap:.1f}s after first (>15s)"
                )

    for h in hazards:
        hid = str(h.get("id", ""))
        ws = float(h.get("windowStartS", 0.0))
        if ws < 15.0:
            errors.append(f"hazard '{hid}' windowStartS {ws} < 15.0")
        aid = str(h.get("actorId", ""))
        if not aid or aid not in actor_by_id:
            errors.append(f"hazard '{hid}' missing valid actorId")
        else:
            actor = actor_by_id[aid]
            kfs = actor.get("keyframes", [])
            if kfs:
                p_ws = _interp(player, ws)
                q_ws = _interp(kfs, ws)
                hr = math.radians(p_ws["headingDeg"])
                dx, dz = q_ws["x"] - p_ws["x"], q_ws["z"] - p_ws["z"]
                dist = math.hypot(dx, dz)
                fwd = dx * math.sin(hr) + dz * math.cos(hr)
                max_dist = 22.0 if actor.get("kind") in ("pedestrian", "cyclist") else 35.0
                if dist > max_dist or fwd < -6.0:
                    errors.append(
                        f"hazard '{hid}' actor '{aid}' ({actor.get('kind')}) "
                        f"at windowStartS {ws:.1f}s: "
                        f"dist={dist:.1f}m (max {max_dist:.0f}m), fwd={fwd:.1f}m"
                    )
            if len(kfs) >= 2:
                x0, z0 = float(kfs[0]["x"]), float(kfs[0]["z"])
                dev_t = float(kfs[0]["t"])
                for k in kfs[1:]:
                    moved = math.hypot(float(k["x"]) - x0, float(k["z"]) - z0) > 0.3
                    if moved or float(k["speedMps"]) > 0.2:
                        dev_t = float(kfs[0]["t"]) if dev_t > 0.5 else float(k["t"])
                        break
                if abs(dev_t - ws) > 1.0:
                    errors.append(
                        f"hazard '{hid}' develops at {dev_t:.1f}s vs windowStartS {ws:.1f}s (>1s)"
                    )
                for k in kfs:
                    kt = float(k["t"])
                    if ws - 5.0 <= kt <= ws - 0.5:
                        moved_pre = math.hypot(float(k["x"]) - x0, float(k["z"]) - z0) > 0.5
                        if moved_pre:
                            errors.append(
                                f"hazard '{hid}' actor '{aid}' moves {kt:.1f}s inside 5s pre-window"
                            )
                            break
        hint = str(h.get("hint", "")).strip()
        if not hint:
            errors.append(f"hazard '{hid}' missing hint")
        elif len(hint.split()) > 20:
            errors.append(f"hazard '{hid}' hint > 20 words")

    # 6. R104.6 real-world speeds, bus acceleration, and no teleports
    max_road_lim = max((s[4] for s in segs), default=31.3)
    for k in player:
        if float(k["speedMps"]) > max_road_lim + 0.5:
            errors.append(
                f"player speed {k['speedMps']} m/s exceeds max road limit {max_road_lim:.1f} m/s"
            )
            break

    is_child_clip = any(w in clip_path.stem.lower() for w in ("child", "ball"))
    for a in actors:
        kfs = a.get("keyframes", [])
        kind = a.get("kind", "")
        for k0, k1 in zip(kfs, kfs[1:]):
            dt = max(1e-6, float(k1["t"]) - float(k0["t"]))
            dist = math.hypot(float(k1["x"]) - float(k0["x"]), float(k1["z"]) - float(k0["z"]))
            if dt <= 0.25 and dist > 3.0:
                errors.append(f"actor '{a['id']}' teleports {dist:.1f}m in {dt:.2f}s")
                break
            seg_v = dist / dt
            kf_v = max(float(k0["speedMps"]), float(k1["speedMps"]))
            v = max(seg_v, kf_v)
            if kind == "pedestrian":
                lim = 3.5 if is_child_clip else 2.0
                if v > lim:
                    errors.append(
                        f"pedestrian '{a['id']}' speed {v:.2f} m/s > {lim:.1f} m/s"
                    )
                    break
            elif kind == "cyclist":
                if v > 7.0:
                    errors.append(f"cyclist '{a['id']}' speed {v:.2f} m/s > 7.0 m/s")
                    break
            elif kind in ("car", "van", "bus", "lorry"):
                if v > max_road_lim * 1.20:
                    lim_120 = max_road_lim * 1.2
                    errors.append(
                        f"vehicle '{a['id']}' speed {v:.2f} m/s > 120% limit ({lim_120:.1f})"
                    )
                    break
                if kind == "bus" and float(k0["speedMps"]) < 0.5:
                    accel = (float(k1["speedMps"]) - float(k0["speedMps"])) / dt
                    if accel > 1.55:
                        errors.append(
                            f"bus '{a['id']}' accelerates {accel:.2f} m/s^2 > 1.5 m/s^2"
                        )
                        break

    return errors


def check_all_clips(write_report: bool = True) -> dict[str, list[str]]:
    """Check all hazard clips and optionally write docs/specs/hazard-clip-check.md."""
    seg_cache: dict[str, list[tuple[float, float, float, float]]] = {}
    results: dict[str, list[str]] = {}
    for fp in sorted(HAZARD_DIR.glob("hz_*.json")):
        results[fp.name] = check_clip(fp, seg_cache)

    if write_report:
        REPORT_PATH.parent.mkdir(parents=True, exist_ok=True)
        passed = sum(1 for errs in results.values() if not errs)
        lines = [
            "# Hazard Clip Check Report (R93.1)",
            "",
            f"Checked {len(results)} clips: **{passed} passed**, "
            f"**{len(results) - passed} failed**.",
            "",
            "| Clip | Status | Issues |",
            "|---|---|---|",
        ]
        for name, errs in results.items():
            status = "PASS" if not errs else "FAIL"
            issue_str = "none" if not errs else "; ".join(errs)
            lines.append(f"| `{name}` | {status} | {issue_str} |")
        REPORT_PATH.write_text("\n".join(lines) + "\n", encoding="utf-8")
    return results


def main() -> None:
    res = check_all_clips(write_report=True)
    failed = {k: v for k, v in res.items() if v}
    print(f"Checked {len(res)} clips: {len(res) - len(failed)} passed, {len(failed)} failed.")
    for k, v in failed.items():
        print(f"  {k}: {'; '.join(v)}")


if __name__ == "__main__":
    main()
