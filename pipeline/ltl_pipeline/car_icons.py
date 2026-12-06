# ruff: noqa: E501
"""Generate 9 original single-colour transparent-background 128px PNG + SVG car control icons (R84.2)."""

from __future__ import annotations

import json
import struct
import zlib
from pathlib import Path

from ltl_pipeline.schema import REPO_ROOT

CAR_ICONS_DIR = REPO_ROOT / "content" / "ui" / "icons" / "car"
MANIFEST_PATH = CAR_ICONS_DIR / "manifest.json"
SIZE = 128

# Single-colour off-white foreground on transparent background (RGBA) so UI can tint freely
FG = (245, 248, 252, 255)
TRANSPARENT = (0, 0, 0, 0)

CAR_CONTROLS: list[tuple[str, str, str]] = [
    ("wash_wipe", "Wash/Wipe", "Windscreen wiper arc with water spray dots"),
    ("front_demister", "Front Demist", "Curved windscreen with three rising wavy arrows"),
    ("rear_demister", "Rear Demist", "Rectangular rear window with three rising wavy arrows"),
    ("dipped_headlights", "Dipped", "Lamp D-shape with angled downward light rays"),
    ("main_beam", "Main Beam", "Lamp D-shape with horizontal parallel light rays"),
    (
        "rear_fog",
        "Rear Fog",
        "Lamp D-shape with horizontal rays crossed by a vertical wavy fog line",
    ),
    ("hazard_lights", "Hazards", "Double concentric warning triangle"),
    ("horn", "Horn", "Simple bugle/horn silhouette"),
    ("handbrake", "Handbrake", "Circle with P inside curved brake-shoe arcs"),
]


def _encode_rgba_png(buf: bytearray, w: int = SIZE, h: int = SIZE) -> bytes:
    raw = bytearray()
    stride = w * 4
    for y in range(h):
        raw.append(0)
        raw.extend(buf[y * stride : (y + 1) * stride])

    def chunk(tag: bytes, data: bytes) -> bytes:
        crc = zlib.crc32(tag + data) & 0xFFFFFFFF
        return struct.pack("!I", len(data)) + tag + data + struct.pack("!I", crc)

    ihdr = struct.pack("!IIBBBBB", w, h, 8, 6, 0, 0, 0)  # 8-bit RGBA
    return (
        b"\x89PNG\r\n\x1a\n"
        + chunk(b"IHDR", ihdr)
        + chunk(b"IDAT", zlib.compress(bytes(raw), level=6))
        + chunk(b"IEND", b"")
    )


def _set_px(buf: bytearray, x: int, y: int) -> None:
    if 0 <= x < SIZE and 0 <= y < SIZE:
        idx = (y * SIZE + x) * 4
        buf[idx : idx + 4] = bytes(FG)


def _rect(buf: bytearray, x0: int, y0: int, w: int, h: int) -> None:
    for y in range(y0, y0 + h):
        for x in range(x0, x0 + w):
            _set_px(buf, x, y)


def _line(buf: bytearray, x0: int, y0: int, x1: int, y1: int, thickness: int = 5) -> None:
    steps = max(abs(x1 - x0), abs(y1 - y0), 1) * 2
    rad = thickness // 2
    for i in range(steps + 1):
        t = i / steps
        cx = round(x0 + (x1 - x0) * t)
        cy = round(y0 + (y1 - y0) * t)
        for dy in range(-rad, rad + 1):
            for dx in range(-rad, rad + 1):
                if dx * dx + dy * dy <= rad * rad + 1:
                    _set_px(buf, cx + dx, cy + dy)


def _ring(buf: bytearray, cx: int, cy: int, r_outer: int, r_inner: int) -> None:
    ro2, ri2 = r_outer * r_outer, r_inner * r_inner
    for y in range(cy - r_outer, cy + r_outer + 1):
        dy = y - cy
        for x in range(cx - r_outer, cx + r_outer + 1):
            dx = x - cx
            d2 = dx * dx + dy * dy
            if ri2 <= d2 <= ro2:
                _set_px(buf, x, y)


def _render_icon(cid: str) -> tuple[str, bytes]:
    buf = bytearray(TRANSPARENT * (SIZE * SIZE))
    svg_body = ""
    c = "#f5f8fc"

    if cid == "wash_wipe":
        _line(buf, 22, 82, 64, 34, 6)
        _line(buf, 64, 34, 106, 82, 6)
        _line(buf, 22, 82, 106, 82, 6)
        _line(buf, 64, 88, 92, 42, 6)
        _ring(buf, 64, 24, 6, 0)
        svg_body = (
            f'<path d="M22 82 L64 34 L106 82 Z" fill="none" stroke="{c}" stroke-width="6" stroke-linejoin="round"/>'
            f'<line x1="64" y1="88" x2="92" y2="42" stroke="{c}" stroke-width="6" stroke-linecap="round"/>'
            f'<circle cx="64" cy="24" r="5" fill="{c}"/>'
        )
    elif cid == "front_demister":
        _line(buf, 24, 34, 104, 34, 6)
        _line(buf, 16, 84, 112, 84, 6)
        _line(buf, 24, 34, 16, 84, 6)
        _line(buf, 104, 34, 112, 84, 6)
        for ax in (42, 64, 86):
            _line(buf, ax, 98, ax, 52, 5)
            _line(buf, ax, 52, ax - 7, 60, 4)
            _line(buf, ax, 52, ax + 7, 60, 4)
        svg_body = (
            f'<polygon points="24,34 104,34 112,84 16,84" fill="none" stroke="{c}" stroke-width="6" stroke-linejoin="round"/>'
            f'<path d="M42 98 V52 M64 98 V52 M86 98 V52" stroke="{c}" stroke-width="5" stroke-linecap="round"/>'
        )
    elif cid == "rear_demister":
        _rect(buf, 22, 34, 84, 6)
        _rect(buf, 22, 80, 84, 6)
        _rect(buf, 22, 34, 6, 52)
        _rect(buf, 100, 34, 6, 52)
        for ax in (42, 64, 86):
            _line(buf, ax, 98, ax, 50, 5)
        svg_body = (
            f'<rect x="22" y="34" width="84" height="52" rx="4" fill="none" stroke="{c}" stroke-width="6"/>'
            f'<path d="M42 98 V50 M64 98 V50 M86 98 V50" stroke="{c}" stroke-width="5" stroke-linecap="round"/>'
        )
    elif cid in ("dipped_headlights", "main_beam", "rear_fog"):
        _ring(buf, 48, 64, 28, 21)
        _rect(buf, 48, 36, 30, 56)  # clean D-lamp block
        for ry in (44, 64, 84):
            y_end = ry + 14 if cid == "dipped_headlights" else ry
            _line(buf, 62, ry, 108, y_end, 5)
        if cid == "rear_fog":
            _line(buf, 86, 32, 80, 96, 6)
        svg_body = (
            f'<path d="M48 36 A28 28 0 0 0 48 92 Z" fill="{c}"/>'
            + (
                f'<path d="M62 44 L108 58 M62 64 L108 78 M62 84 L108 98" stroke="{c}" stroke-width="5" stroke-linecap="round"/>'
                if cid == "dipped_headlights"
                else f'<path d="M62 44 H108 M62 64 H108 M62 84 H108" stroke="{c}" stroke-width="5" stroke-linecap="round"/>'
            )
            + (
                f'<line x1="86" y1="32" x2="80" y2="96" stroke="{c}" stroke-width="6" stroke-linecap="round"/>'
                if cid == "rear_fog"
                else ""
            )
        )
    elif cid == "hazard_lights":
        _line(buf, 64, 22, 20, 102, 6)
        _line(buf, 64, 22, 108, 102, 6)
        _line(buf, 20, 102, 108, 102, 6)
        _line(buf, 64, 44, 38, 90, 5)
        _line(buf, 64, 44, 90, 90, 5)
        _line(buf, 38, 90, 90, 90, 5)
        svg_body = (
            f'<polygon points="64,22 20,102 108,102" fill="none" stroke="{c}" stroke-width="6" stroke-linejoin="round"/>'
            f'<polygon points="64,44 38,90 90,90" fill="none" stroke="{c}" stroke-width="5" stroke-linejoin="round"/>'
        )
    elif cid == "horn":
        _line(buf, 24, 68, 78, 52, 8)
        _line(buf, 78, 52, 102, 34, 6)
        _line(buf, 78, 76, 102, 94, 6)
        _line(buf, 102, 34, 102, 94, 6)
        _line(buf, 24, 68, 78, 76, 8)
        svg_body = f'<polygon points="24,68 78,52 102,34 102,94 78,76" fill="{c}"/>'
    else:
        # handbrake: circle + P
        _ring(buf, 64, 64, 40, 33)
        _rect(buf, 52, 44, 7, 40)
        _rect(buf, 52, 44, 20, 7)
        _rect(buf, 52, 60, 20, 7)
        _rect(buf, 68, 44, 7, 23)
        svg_body = (
            f'<circle cx="64" cy="64" r="36" fill="none" stroke="{c}" stroke-width="7"/>'
            f'<text x="64" y="76" text-anchor="middle" font-family="sans-serif" font-size="38" font-weight="700" fill="{c}">P</text>'
        )

    svg = (
        f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 128 128" width="128" height="128">\n'
        f"  {svg_body}\n"
        f"</svg>\n"
    )
    return svg, _encode_rgba_png(buf)


def generate_car_icons() -> list[Path]:
    """Write 9 car control SVG + 128px PNG icons and manifest.json."""
    CAR_ICONS_DIR.mkdir(parents=True, exist_ok=True)
    written: list[Path] = []
    items = []
    for cid, label, desc in CAR_CONTROLS:
        svg_txt, png_bytes = _render_icon(cid)
        svg_p = CAR_ICONS_DIR / f"{cid}.svg"
        png_p = CAR_ICONS_DIR / f"{cid}.png"
        svg_p.write_text(svg_txt, encoding="utf-8")
        png_p.write_bytes(png_bytes)
        written.extend([svg_p, png_p])
        items.append(
            {
                "id": cid,
                "label": label,
                "description": desc,
                "svg": f"content/ui/icons/car/{cid}.svg",
                "png": f"content/ui/icons/car/{cid}.png",
            }
        )
    manifest = {"manifestVersion": "0.1", "sizePx": SIZE, "controls": items}
    MANIFEST_PATH.write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")
    written.append(MANIFEST_PATH)
    return written


def main() -> None:
    files = generate_car_icons()
    print(f"Generated {len(files)} car control icon files and {MANIFEST_PATH}.")


if __name__ == "__main__":
    main()
