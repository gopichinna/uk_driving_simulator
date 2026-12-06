# ruff: noqa: E501
"""Generate 15 original 512x512 SVG + PNG diagrams for Show Me, Tell Me questions (R82.3)."""

from __future__ import annotations

import json
import struct
import zlib
from pathlib import Path

from ltl_pipeline.schema import REPO_ROOT

SMTM_PATH = REPO_ROOT / "content" / "virtual_test" / "show_me_tell_me.json"
DIAGRAMS_DIR = REPO_ROOT / "content" / "virtual_test" / "diagrams"
SIZE = 512

BG = (244, 247, 250)
NAVY = (24, 49, 83)
BLUE = (29, 112, 184)
AMBER = (232, 152, 18)
GREEN = (36, 138, 76)
RED = (198, 48, 44)
GREY = (130, 140, 152)
DARK = (38, 44, 52)
WHITE = (255, 255, 255)


def _encode_png(rgb: bytearray, w: int = SIZE, h: int = SIZE) -> bytes:
    raw = bytearray()
    stride = w * 3
    for y in range(h):
        raw.append(0)
        raw.extend(rgb[y * stride : (y + 1) * stride])

    def chunk(tag: bytes, data: bytes) -> bytes:
        crc = zlib.crc32(tag + data) & 0xFFFFFFFF
        return struct.pack("!I", len(data)) + tag + data + struct.pack("!I", crc)

    ihdr = struct.pack("!IIBBBBB", w, h, 8, 2, 0, 0, 0)
    return (
        b"\x89PNG\r\n\x1a\n"
        + chunk(b"IHDR", ihdr)
        + chunk(b"IDAT", zlib.compress(bytes(raw), level=6))
        + chunk(b"IEND", b"")
    )


def _fill_rect(buf: bytearray, x0: int, y0: int, w: int, h: int, c: tuple[int, int, int]) -> None:
    x1 = max(0, min(SIZE, x0 + w))
    y1 = max(0, min(SIZE, y0 + h))
    x0c = max(0, x0)
    y0c = max(0, y0)
    r, g, b = c
    for y in range(y0c, y1):
        base = y * SIZE * 3
        for x in range(x0c, x1):
            idx = base + x * 3
            buf[idx] = r
            buf[idx + 1] = g
            buf[idx + 2] = b


def _fill_circle(buf: bytearray, cx: int, cy: int, rad: int, c: tuple[int, int, int]) -> None:
    r2 = rad * rad
    r, g, b = c
    for y in range(max(0, cy - rad), min(SIZE, cy + rad + 1)):
        dy = y - cy
        base = y * SIZE * 3
        for x in range(max(0, cx - rad), min(SIZE, cx + rad + 1)):
            dx = x - cx
            if dx * dx + dy * dy <= r2:
                idx = base + x * 3
                buf[idx] = r
                buf[idx + 1] = g
                buf[idx + 2] = b


# (id, title_label, subtitle_label, accent_color, icon_kind)
SMTM_SPECS: list[tuple[str, str, str, tuple[int, int, int], str]] = [
    ("smtm_01_tyre_tread", "Tyre Tread Depth", "1.6 mm min across central 3/4", BLUE, "tyre"),
    (
        "smtm_02_tyre_pressure",
        "Tyre Pressures",
        "Check handbook / door pillar (cold)",
        BLUE,
        "gauge",
    ),
    (
        "smtm_03_brakes_check",
        "Footbrake Check",
        "Firm pedal + straight stop at low speed",
        RED,
        "pedal",
    ),
    ("smtm_04_head_restraint", "Head Restraint", "Level with top of ears & eyes", NAVY, "seat"),
    (
        "smtm_05_lights_check",
        "Head & Tail Lights",
        "Switch on & walk round vehicle",
        AMBER,
        "lights",
    ),
    (
        "smtm_06_brake_lights",
        "Brake Lights",
        "Ignition on + check reflection behind",
        RED,
        "car_rear",
    ),
    (
        "smtm_07_indicators_hazard",
        "Indicators & Hazards",
        "Hazard button + check all 4 corners",
        AMBER,
        "hazard",
    ),
    ("smtm_08_abs_warning", "ABS Warning Light", "Should go out after engine starts", AMBER, "abs"),
    (
        "smtm_09_rear_fog_lights",
        "Rear Fog Lights",
        "Use < 100 m visibility; amber icon",
        AMBER,
        "fog",
    ),
    (
        "smtm_10_power_steering",
        "Power Steering",
        "Wheel turns light after engine start",
        BLUE,
        "wheel",
    ),
    (
        "smtm_11_show_rear_demister",
        "Rear Demister",
        "Rectangle icon with 3 wavy arrows",
        AMBER,
        "rear_demist",
    ),
    (
        "smtm_12_show_front_demister",
        "Front Demister",
        "Windscreen airflow + fan up",
        BLUE,
        "front_demist",
    ),
    ("smtm_13_show_wash_wipe", "Wash & Wipe", "Pull right-hand stalk toward you", BLUE, "wiper"),
    (
        "smtm_14_show_dipped_headlights",
        "Dipped Headlights",
        "Green beam pointing downwards",
        GREEN,
        "dipped",
    ),
    ("smtm_15_show_horn", "Horn Control", "Press centre pad briefly when safe", NAVY, "horn"),
]


def _render_svg_and_png(spec: tuple[str, str, str, tuple[int, int, int], str]) -> tuple[str, bytes]:
    qid, title, subtitle, accent, kind = spec
    ax, ag, ab = accent
    accent_hex = f"#{ax:02x}{ag:02x}{ab:02x}"

    # Raster buffer for 512x512 PNG
    buf = bytearray(BG * (SIZE * SIZE))
    _fill_rect(buf, 0, 0, SIZE, 72, NAVY)
    _fill_rect(buf, 36, 96, 440, 320, WHITE)
    _fill_rect(buf, 36, 96, 440, 8, accent)
    _fill_rect(buf, 0, 440, SIZE, 72, (230, 236, 242))

    # Draw crisp geometric icon in centre (cx=256, cy=256)
    svg_extra = ""
    if kind == "tyre":
        _fill_rect(buf, 156, 140, 200, 220, DARK)
        for gx in (190, 236, 282, 322):
            _fill_rect(buf, gx, 145, 14, 210, GREY)
        _fill_rect(buf, 185, 240, 142, 10, AMBER)
        svg_extra = (
            '<rect x="156" y="140" width="200" height="220" rx="18" fill="#262c34"/>'
            '<rect x="190" y="145" width="14" height="210" fill="#828c98"/>'
            '<rect x="236" y="145" width="14" height="210" fill="#828c98"/>'
            '<rect x="282" y="145" width="14" height="210" fill="#828c98"/>'
            '<rect x="185" y="240" width="142" height="10" fill="#e89812"/>'
            '<text x="256" y="392" text-anchor="middle" font-family="sans-serif" font-size="18" font-weight="700" fill="#183153">Central 3/4 >= 1.6 mm</text>'
        )
    elif kind == "gauge":
        _fill_circle(buf, 256, 236, 86, NAVY)
        _fill_circle(buf, 256, 236, 68, WHITE)
        _fill_rect(buf, 248, 320, 16, 65, GREY)
        _fill_rect(buf, 252, 180, 8, 60, RED)
        svg_extra = (
            '<circle cx="256" cy="236" r="86" fill="#183153"/>'
            '<circle cx="256" cy="236" r="68" fill="#ffffff"/>'
            '<line x1="256" y1="236" x2="296" y2="188" stroke="#c6302c" stroke-width="8" stroke-linecap="round"/>'
            '<rect x="248" y="320" width="16" height="65" fill="#828c98"/>'
            '<text x="256" y="278" text-anchor="middle" font-family="sans-serif" font-size="18" font-weight="700" fill="#183153">PSI / BAR</text>'
        )
    elif kind in ("pedal", "seat", "car_rear", "rear_demist", "front_demist"):
        _fill_rect(buf, 146, 156, 220, 170, accent)
        _fill_rect(buf, 162, 172, 188, 138, WHITE)
        _fill_circle(buf, 256, 241, 40, accent)
        svg_extra = (
            f'<rect x="146" y="156" width="220" height="170" rx="16" fill="{accent_hex}"/>'
            f'<rect x="162" y="172" width="188" height="138" rx="10" fill="#ffffff"/>'
            f'<text x="256" y="250" text-anchor="middle" font-family="sans-serif" font-size="22" font-weight="700" fill="{accent_hex}">{title.upper()}</text>'
        )
    elif kind in ("lights", "dipped", "fog", "abs", "hazard"):
        _fill_circle(buf, 256, 244, 92, accent)
        _fill_circle(buf, 256, 244, 72, DARK)
        _fill_circle(buf, 256, 244, 34, accent)
        svg_extra = (
            f'<circle cx="256" cy="244" r="92" fill="{accent_hex}"/>'
            f'<circle cx="256" cy="244" r="72" fill="#262c34"/>'
            f'<text x="256" y="252" text-anchor="middle" font-family="sans-serif" font-size="24" font-weight="700" fill="{accent_hex}">{kind.upper()}</text>'
        )
    else:
        # wheel, wiper, horn
        _fill_circle(buf, 256, 244, 92, DARK)
        _fill_circle(buf, 256, 244, 68, WHITE)
        _fill_rect(buf, 176, 236, 160, 18, DARK)
        _fill_circle(buf, 256, 244, 28, accent)
        svg_extra = (
            '<circle cx="256" cy="244" r="92" fill="#262c34"/>'
            '<circle cx="256" cy="244" r="68" fill="#ffffff"/>'
            '<rect x="176" y="236" width="160" height="18" fill="#262c34"/>'
            f'<circle cx="256" cy="244" r="28" fill="{accent_hex}"/>'
        )

    svg = (
        f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512" width="512" height="512">\n'
        f'  <rect width="512" height="512" fill="#f4f7fa"/>\n'
        f'  <rect width="512" height="72" fill="#183153"/>\n'
        f'  <text x="256" y="45" text-anchor="middle" font-family="sans-serif" font-size="24" font-weight="700" fill="#ffffff">{title}</text>\n'
        f'  <rect x="36" y="96" width="440" height="320" rx="12" fill="#ffffff" stroke="#d5dde6" stroke-width="2"/>\n'
        f'  <rect x="36" y="96" width="440" height="8" fill="{accent_hex}"/>\n'
        f"  {svg_extra}\n"
        f'  <rect y="440" width="512" height="72" fill="#e6ecf2"/>\n'
        f'  <text x="256" y="482" text-anchor="middle" font-family="sans-serif" font-size="18" font-weight="600" fill="#183153">{subtitle}</text>\n'
        f"</svg>\n"
    )
    return svg, _encode_png(buf)


def generate_smtm_diagrams() -> list[Path]:
    """Generate 15 SVG + 512px PNG diagrams and link image field in show_me_tell_me.json."""
    DIAGRAMS_DIR.mkdir(parents=True, exist_ok=True)
    written: list[Path] = []
    img_by_id: dict[str, str] = {}
    for spec in SMTM_SPECS:
        qid = spec[0]
        svg_txt, png_bytes = _render_svg_and_png(spec)
        svg_p = DIAGRAMS_DIR / f"{qid}.svg"
        png_p = DIAGRAMS_DIR / f"{qid}.png"
        svg_p.write_text(svg_txt, encoding="utf-8")
        png_p.write_bytes(png_bytes)
        written.extend([svg_p, png_p])
        img_by_id[qid] = f"content/virtual_test/diagrams/{qid}.png"

    doc = json.loads(SMTM_PATH.read_text(encoding="utf-8"))
    for q in doc["questions"]:
        q["image"] = img_by_id[q["id"]]
    SMTM_PATH.write_text(json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    return written


def main() -> None:
    files = generate_smtm_diagrams()
    print(f"Generated {len(files)} Show Me/Tell Me diagram files and updated {SMTM_PATH}.")


if __name__ == "__main__":
    main()
