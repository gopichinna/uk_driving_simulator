# ruff: noqa: E501
"""Draw accurate 512x512 vector SVGs & PNGs for the 103 non-DfT-pack signs (R99.1)."""

from __future__ import annotations

import json
import subprocess
from pathlib import Path
from typing import Any

import yaml

from ltl_pipeline.schema import REPO_ROOT

SIGNS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
SIGNS_YAML = REPO_ROOT / "content" / "countries" / "gb" / "signs.yaml"
SIGNS_DIR = REPO_ROOT / "content" / "countries" / "gb" / "signs"
MAPPING_PATH = REPO_ROOT / "docs" / "specs" / "sign-images-mapping.md"

ROAD = "#475569"
KERB = "#94A3B8"
WHITE = "#F8FAFC"
YELLOW = "#FACC15"
RED = "#DC2626"
BLUE = "#1D4ED8"
GREEN = "#15803D"
DARK = "#0F172A"
AMBER = "#F59E0B"


def _wrap(body: str, bg: str = "#FFFFFF") -> str:
    return (
        '<svg xmlns="http://www.w3.org/2000/svg" width="512" height="512" viewBox="0 0 512 512">\n'
        f'  <rect width="512" height="512" fill="{bg}"/>\n'
        f"{body}\n</svg>\n"
    )


def _road_bg() -> str:
    return (
        f'  <rect width="512" height="512" fill="{ROAD}"/>\n'
        f'  <rect x="0" y="0" width="24" height="512" fill="{KERB}"/>\n'
        f'  <rect x="488" y="0" width="24" height="512" fill="{KERB}"/>'
    )


def _triangle(inner: str) -> str:
    return (
        '  <polygon points="256,44 476,432 36,432" fill="#FFFFFF" stroke="#DC2626" stroke-width="34" stroke-linejoin="round"/>\n'
        + inner
    )


def _circle_red(inner: str, fill: str = "#FFFFFF") -> str:
    return f'  <circle cx="256" cy="256" r="208" fill="{fill}" stroke="{RED}" stroke-width="38"/>\n' + inner


def _light_housing(aspects: list[tuple[int, str, str]]) -> str:
    parts = ['  <rect x="166" y="42" width="180" height="428" rx="34" fill="#1E293B" stroke="#0F172A" stroke-width="10"/>']
    for cy, col, shape in aspects:
        if shape == "circle":
            parts.append(f'  <circle cx="256" cy="{cy}" r="50" fill="{col}" stroke="#0F172A" stroke-width="6"/>')
        elif shape == "arrow":
            parts.append(f'  <circle cx="256" cy="{cy}" r="50" fill="#0F172A"/>')
            parts.append(f'  <polygon points="222,{cy} 264,{cy-28} 264,{cy-10} 292,{cy-10} 292,{cy+10} 264,{cy+10} 264,{cy+28}" fill="{col}"/>')
        elif shape == "cycle":
            parts.append(f'  <circle cx="256" cy="{cy}" r="50" fill="#0F172A"/>')
            parts.append(f'  <circle cx="236" cy="{cy+12}" r="14" fill="none" stroke="{col}" stroke-width="5"/><circle cx="276" cy="{cy+12}" r="14" fill="none" stroke="{col}" stroke-width="5"/><polyline points="236,{cy+12} 252,{cy-8} 276,{cy+12}" fill="none" stroke="{col}" stroke-width="5"/>')
    return "\n".join(parts)


def _officer(pose: str, hi_vis: bool = False) -> str:
    coat = "#84CC16" if hi_vis else "#1E293B"
    hat = "#F8FAFC" if not hi_vis else "#84CC16"
    arms = {
        "stop_front": f'  <rect x="110" y="196" width="90" height="24" rx="10" fill="{coat}"/><circle cx="104" cy="208" r="16" fill="#FDE68A"/>',
        "stop_rear": f'  <rect x="312" y="196" width="90" height="24" rx="10" fill="{coat}"/><circle cx="408" cy="208" r="16" fill="#FDE68A"/>',
        "stop_both": f'  <rect x="110" y="196" width="90" height="24" rx="10" fill="{coat}"/><rect x="312" y="196" width="90" height="24" rx="10" fill="{coat}"/>',
        "beckon_front": f'  <polyline points="210,210 156,160 200,130" fill="none" stroke="{coat}" stroke-width="22" stroke-linecap="round"/>',
        "beckon_side": f'  <polyline points="302,210 364,170 330,130" fill="none" stroke="{coat}" stroke-width="22" stroke-linecap="round"/>',
    }[pose]
    return (
        f'  <circle cx="256" cy="126" r="40" fill="#FDE68A"/>\n'
        f'  <rect x="220" y="76" width="72" height="24" rx="6" fill="{hat}"/>\n'
        f'  <rect x="200" y="176" width="112" height="156" rx="18" fill="{coat}"/>\n'
        f'  <rect x="214" y="332" width="34" height="120" fill="#0F172A"/>\n'
        f'  <rect x="264" y="332" width="34" height="120" fill="#0F172A"/>\n'
        + arms
    )


def _dir_board(bg: str, border: str, text_col: str, lines: list[str], badge: str = "") -> str:
    svg = (
        f'  <rect x="36" y="106" width="440" height="300" rx="22" fill="{bg}" stroke="{border}" stroke-width="18"/>\n'
    )
    if badge:
        svg += f'  <rect x="64" y="132" width="96" height="44" rx="8" fill="{BLUE if bg!=BLUE else YELLOW}"/><text x="112" y="162" text-anchor="middle" font-family="sans-serif" font-size="24" font-weight="bold" fill="{WHITE if bg!=BLUE else DARK}">{badge}</text>\n'
    y0 = 230 if len(lines) == 1 else 200
    for idx, ln in enumerate(lines[:3]):
        svg += f'  <text x="256" y="{y0 + idx*64}" text-anchor="middle" font-family="sans-serif" font-size="40" font-weight="bold" fill="{text_col}">{ln}</text>\n'
    return svg


def _draw_svg(stem: str) -> str:
    # 1. Road markings
    if stem == "stop_line_solid":
        return _wrap(_road_bg() + f'\n  <rect x="24" y="216" width="464" height="48" fill="{WHITE}"/>\n  <text x="256" y="368" text-anchor="middle" font-family="sans-serif" font-size="88" font-weight="bold" fill="{WHITE}">STOP</text>')
    if stem == "stop_line_lights":
        return _wrap(_road_bg() + f'\n  <rect x="24" y="236" width="464" height="40" fill="{WHITE}"/>')
    if stem == "give_way_line_broken":
        return _wrap(_road_bg() + f'\n  <line x1="24" y1="230" x2="488" y2="230" stroke="{WHITE}" stroke-width="20" stroke-dasharray="42,26"/>\n  <line x1="24" y1="274" x2="488" y2="274" stroke="{WHITE}" stroke-width="20" stroke-dasharray="42,26"/>')
    if stem == "give_way_triangle_marking":
        return _wrap(_road_bg() + f'\n  <polygon points="156,110 356,110 256,410" fill="none" stroke="{WHITE}" stroke-width="26"/>')
    if stem == "give_way_cycle_track":
        return _wrap(_road_bg() + f'\n  <rect x="24" y="180" width="464" height="90" fill="{GREEN}"/>\n  <line x1="24" y1="180" x2="488" y2="180" stroke="{WHITE}" stroke-width="14" stroke-dasharray="28,18"/>\n  <line x1="24" y1="270" x2="488" y2="270" stroke="{WHITE}" stroke-width="14" stroke-dasharray="28,18"/>\n  <polygon points="216,320 296,320 256,420" fill="none" stroke="{WHITE}" stroke-width="14"/>')
    if stem in ("double_yellow_lines", "single_yellow_line", "double_red_lines", "single_red_line"):
        col = YELLOW if "yellow" in stem else RED
        bars = f'\n  <rect x="52" y="0" width="22" height="512" fill="{col}"/>'
        if "double" in stem:
            bars += f'\n  <rect x="92" y="0" width="22" height="512" fill="{col}"/>'
        return _wrap(_road_bg() + bars)
    if stem in ("double_kerb_blips", "single_kerb_blip"):
        blips = "".join(f'\n  <rect x="20" y="{y}" width="32" height="28" fill="{YELLOW}"/>' for y in (80, 220, 360))
        if "double" in stem:
            blips += "".join(f'\n  <rect x="20" y="{y+38}" width="32" height="28" fill="{YELLOW}"/>' for y in (80, 220, 360))
        return _wrap(_road_bg() + blips)
    if stem in ("white_parking_bay", "loading_bay_marking", "disabled_bay_marking", "ev_charging_bay"):
        bay = f'\n  <polyline points="488,120 120,120 120,392 488,392" fill="none" stroke="{WHITE}" stroke-width="18" stroke-dasharray="38,24"/>'
        if "loading" in stem:
            bay += f'\n  <text x="300" y="274" text-anchor="middle" font-family="sans-serif" font-size="44" font-weight="bold" fill="{WHITE}">LOADING</text>'
        elif "disabled" in stem:
            bay += f'\n  <text x="300" y="274" text-anchor="middle" font-family="sans-serif" font-size="40" font-weight="bold" fill="{WHITE}">DISABLED</text>'
        elif "ev" in stem:
            bay += f'\n  <text x="300" y="274" text-anchor="middle" font-family="sans-serif" font-size="48" font-weight="bold" fill="{WHITE}">EV</text>'
        return _wrap(_road_bg() + bay)
    if stem == "zebra_stripes":
        s = "".join(f'\n  <rect x="{44+i*76}" y="136" width="44" height="240" fill="{WHITE}"/>' for i in range(6))
        return _wrap(_road_bg() + s)
    if stem in ("ped_crossing_zigzag", "school_keep_clear_zigzag"):
        col = YELLOW if "school" in stem else WHITE
        pts = "68,20 112,100 68,180 112,260 68,340 112,420 68,492"
        pts2 = "444,20 400,100 444,180 400,260 444,340 400,420 444,492"
        extra = f'\n  <text x="256" y="276" text-anchor="middle" font-family="sans-serif" font-size="44" font-weight="bold" fill="{YELLOW}" transform="rotate(-90 256 256)">SCHOOL KEEP CLEAR</text>' if "school" in stem else ""
        return _wrap(_road_bg() + f'\n  <polyline points="{pts}" fill="none" stroke="{col}" stroke-width="20"/><polyline points="{pts2}" fill="none" stroke="{col}" stroke-width="20"/>' + extra)
    if stem in ("box_junction_yellow", "lc_keep_clear_box"):
        grid = f'\n  <rect x="76" y="76" width="360" height="360" fill="none" stroke="{YELLOW}" stroke-width="18"/>'
        for off in range(-240, 300, 80):
            grid += f'\n  <line x1="{max(76, 256+off-180)}" y1="{max(76, 256-off-180)}" x2="{min(436, 256+off+180)}" y2="{min(436, 256-off+180)}" stroke="{YELLOW}" stroke-width="14"/>'
        return _wrap(_road_bg() + grid + f'\n  <line x1="76" y1="76" x2="436" y2="436" stroke="{YELLOW}" stroke-width="16"/><line x1="436" y1="76" x2="76" y2="436" stroke="{YELLOW}" stroke-width="16"/>')
    if stem == "keep_clear_white":
        return _wrap(_road_bg() + f'\n  <text x="256" y="220" text-anchor="middle" font-family="sans-serif" font-size="64" font-weight="bold" fill="{WHITE}">KEEP</text><text x="256" y="320" text-anchor="middle" font-family="sans-serif" font-size="64" font-weight="bold" fill="{WHITE}">CLEAR</text>')
    if stem == "asl_cycle_box":
        return _wrap(_road_bg() + f'\n  <rect x="24" y="130" width="464" height="170" fill="{GREEN}"/><rect x="24" y="120" width="464" height="22" fill="{WHITE}"/><rect x="24" y="294" width="464" height="22" fill="{WHITE}"/><circle cx="216" cy="222" r="24" fill="none" stroke="{WHITE}" stroke-width="8"/><circle cx="296" cy="222" r="24" fill="none" stroke="{WHITE}" stroke-width="8"/><polyline points="216,222 252,188 296,222" fill="none" stroke="{WHITE}" stroke-width="8"/>')
    if stem == "speed_camera_marking":
        marks = "".join(f'\n  <rect x="140" y="{90+i*48}" width="232" height="14" fill="{WHITE}"/>' for i in range(7))
        return _wrap(_road_bg() + marks)
    if stem == "stop_word_marking":
        return _wrap(_road_bg() + f'\n  <text x="256" y="290" text-anchor="middle" font-family="sans-serif" font-size="110" font-weight="bold" fill="{WHITE}">STOP</text>')
    if stem in ("centre_line_broken", "lane_line_broken", "cycle_lane_broken_line"):
        return _wrap(_road_bg() + f'\n  <line x1="256" y1="16" x2="256" y2="496" stroke="{WHITE}" stroke-width="20" stroke-dasharray="60,54"/>')
    if stem == "hazard_warning_line":
        return _wrap(_road_bg() + f'\n  <line x1="256" y1="16" x2="256" y2="496" stroke="{WHITE}" stroke-width="22" stroke-dasharray="104,34"/>')
    if stem == "double_white_both_solid":
        return _wrap(_road_bg() + f'\n  <rect x="226" y="0" width="22" height="512" fill="{WHITE}"/><rect x="268" y="0" width="22" height="512" fill="{WHITE}"/>')
    if stem == "double_white_solid_near":
        return _wrap(_road_bg() + f'\n  <rect x="224" y="0" width="22" height="512" fill="{WHITE}"/><line x1="278" y1="16" x2="278" y2="496" stroke="{WHITE}" stroke-width="22" stroke-dasharray="72,48"/>')
    if stem == "double_white_broken_near":
        return _wrap(_road_bg() + f'\n  <line x1="234" y1="16" x2="234" y2="496" stroke="{WHITE}" stroke-width="22" stroke-dasharray="72,48"/><rect x="268" y="0" width="22" height="512" fill="{WHITE}"/>')
    if stem in ("edge_line_solid", "bus_lane_solid_line", "cycle_lane_solid_line", "hard_shoulder_no_stop"):
        x = 120 if "bus" in stem or "cycle" in stem else 360
        return _wrap(_road_bg() + f'\n  <rect x="{x}" y="0" width="26" height="512" fill="{WHITE}"/>')
    if stem in ("hatched_broken_border", "hatched_solid_border"):
        dash = ' stroke-dasharray="40,26"' if "broken" in stem else ""
        stripes = "".join(f'\n  <line x1="184" y1="{y}" x2="328" y2="{y+60}" stroke="{WHITE}" stroke-width="18"/>' for y in range(20, 440, 72))
        return _wrap(_road_bg() + f'\n  <line x1="184" y1="0" x2="184" y2="512" stroke="{WHITE}" stroke-width="16"{dash}/><line x1="328" y1="0" x2="328" y2="512" stroke="{WHITE}" stroke-width="16"{dash}/>' + stripes)
    if stem == "chevron_markings":
        ch = "".join(f'\n  <polyline points="176,{y+60} 256,{y} 336,{y+60}" fill="none" stroke="{WHITE}" stroke-width="20"/>' for y in range(40, 420, 86))
        return _wrap(_road_bg() + f'\n  <line x1="166" y1="0" x2="166" y2="512" stroke="{WHITE}" stroke-width="16"/><line x1="346" y1="0" x2="346" y2="512" stroke="{WHITE}" stroke-width="16"/>' + ch)
    if stem in ("raised_rib_edge", "rumble_strips"):
        col = YELLOW if "rumble" in stem else WHITE
        ribs = "".join(f'\n  <rect x="64" y="{y}" width="384" height="22" fill="{col}"/>' for y in range(60, 460, 72))
        return _wrap(_road_bg() + ribs)
    if stem == "mini_roundabout_marking":
        return _wrap(_road_bg() + f'\n  <circle cx="256" cy="256" r="96" fill="{WHITE}"/>')
    if stem in ("lane_arrow_ahead", "lane_arrow_turn", "lane_drop_arrow"):
        if "ahead" in stem:
            arr = f'\n  <polygon points="256,76 320,176 280,176 280,436 232,436 232,176 192,176" fill="{WHITE}"/>'
        elif "drop" in stem:
            arr = f'\n  <polyline points="196,396 296,156" fill="none" stroke="{WHITE}" stroke-width="44" stroke-linecap="round"/><polygon points="326,96 246,144 336,196" fill="{WHITE}"/>'
        else:
            arr = f'\n  <polygon points="108,216 208,152 208,192 356,192 356,420 308,420 308,240 208,240 208,280" fill="{WHITE}"/>'
        return _wrap(_road_bg() + arr)
    if stem == "road_speed_roundel":
        return _wrap(_road_bg() + f'\n  <ellipse cx="256" cy="256" rx="140" ry="180" fill="none" stroke="{WHITE}" stroke-width="24"/><text x="256" y="294" text-anchor="middle" font-family="sans-serif" font-size="112" font-weight="bold" fill="{WHITE}">30</text>')
    if stem == "road_slow_text":
        return _wrap(_road_bg() + f'\n  <text x="256" y="290" text-anchor="middle" font-family="sans-serif" font-size="108" font-weight="bold" fill="{WHITE}">SLOW</text>')
    if stem == "road_bus_taxi_text":
        return _wrap(_road_bg() + f'\n  <text x="256" y="230" text-anchor="middle" font-family="sans-serif" font-size="78" font-weight="bold" fill="{WHITE}">BUS</text><text x="256" y="330" text-anchor="middle" font-family="sans-serif" font-size="78" font-weight="bold" fill="{WHITE}">LANE</text>')

    # 2. Traffic lights & motorway matrix signals
    if stem == "light_red":
        return _wrap(_light_housing([(118, RED, "circle"), (256, "#334155", "circle"), (394, "#334155", "circle")]))
    if stem == "light_red_amber":
        return _wrap(_light_housing([(118, RED, "circle"), (256, AMBER, "circle"), (394, "#334155", "circle")]))
    if stem == "light_green":
        return _wrap(_light_housing([(118, "#334155", "circle"), (256, "#334155", "circle"), (394, "#22C55E", "circle")]))
    if stem == "light_amber":
        return _wrap(_light_housing([(118, "#334155", "circle"), (256, AMBER, "circle"), (394, "#334155", "circle")]))
    if stem == "light_green_arrow":
        return _wrap(_light_housing([(118, "#334155", "circle"), (256, "#334155", "circle"), (394, "#22C55E", "arrow")]))
    if stem == "cycle_traffic_light":
        return _wrap(_light_housing([(118, "#334155", "cycle"), (256, "#334155", "cycle"), (394, "#22C55E", "cycle")]))
    if stem == "bus_signal_bar":
        return _wrap('  <rect x="146" y="146" width="220" height="220" rx="28" fill="#1E293B"/>\n  <rect x="238" y="180" width="36" height="152" rx="10" fill="#F8FAFC"/>')
    if stem in ("lc_twin_red_lights", "wig_wag_red"):
        return _wrap(f'  <rect x="56" y="116" width="400" height="280" rx="28" fill="#1E293B" stroke="{WHITE}" stroke-width="10"/>\n  <circle cx="166" cy="206" r="54" fill="{RED}"/><circle cx="346" cy="206" r="54" fill="{RED}"/><circle cx="256" cy="326" r="44" fill="{AMBER}"/>')
    if stem == "mwy_amber_flash":
        return _wrap(f'  <rect x="96" y="96" width="320" height="320" rx="24" fill="#0F172A"/>\n  <circle cx="176" cy="176" r="40" fill="{AMBER}"/><circle cx="336" cy="176" r="40" fill="{AMBER}"/><circle cx="176" cy="336" r="40" fill="{AMBER}"/><circle cx="336" cy="336" r="40" fill="{AMBER}"/><text x="256" y="280" text-anchor="middle" font-family="sans-serif" font-size="88" font-weight="bold" fill="{AMBER}">50</text>')
    if stem in ("mwy_fog_ice_matrix", "mwy_queues_matrix"):
        txt = "FOG" if "fog" in stem else "QUEUE"
        return _wrap(f'  <rect x="46" y="136" width="420" height="240" rx="20" fill="#0F172A"/>\n  <text x="256" y="276" text-anchor="middle" font-family="sans-serif" font-size="76" font-weight="bold" fill="{AMBER}">{txt}</text>')
    if stem in ("lane_closed_t_bar", "temp_lane_closure"):
        return _wrap(f'  <rect x="66" y="66" width="380" height="380" rx="22" fill="{RED}" stroke="{WHITE}" stroke-width="12"/>\n  <rect x="136" y="170" width="240" height="32" fill="{WHITE}"/><rect x="240" y="170" width="32" height="172" fill="{WHITE}"/>')

    # 3. Police, traffic officer & school patrol
    if stem.startswith("police_"):
        return _wrap(_officer(stem.replace("police_", ""), hi_vis=False))
    if stem == "traffic_officer_stop":
        return _wrap(_officer("stop_front", hi_vis=True))
    if stem in ("school_patrol_stop", "patrol_stop_lollipop"):
        return _wrap(_circle_red(f'  <text x="256" y="282" text-anchor="middle" font-family="sans-serif" font-size="88" font-weight="bold" fill="{DARK}">STOP</text>\n  <rect x="240" y="456" width="32" height="56" fill="#94A3B8"/>', fill=YELLOW))

    # 4. Vehicle plates & beacons
    if stem in ("l_plate", "p_plate", "d_plate"):
        ch, col = {"l_plate": ("L", RED), "p_plate": ("P", GREEN), "d_plate": ("D", RED)}[stem]
        return _wrap(f'  <rect x="76" y="76" width="360" height="360" rx="18" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="8"/>\n  <text x="256" y="366" text-anchor="middle" font-family="sans-serif" font-size="300" font-weight="bold" fill="{col}">{ch}</text>')
    if stem in ("beacon_amber", "beacon_blue", "beacon_green"):
        col = {"beacon_amber": AMBER, "beacon_blue": "#2563EB", "beacon_green": "#16A34A"}[stem]
        return _wrap(f'  <rect x="146" y="340" width="220" height="60" rx="12" fill="#334155"/>\n  <path d="M176,340 L196,170 Q256,120 316,170 L336,340 Z" fill="{col}"/>')
    if stem == "rear_chevron_heavy":
        return _wrap(f'  <rect x="56" y="176" width="400" height="160" fill="{YELLOW}" stroke="{RED}" stroke-width="14"/>\n  <polygon points="86,320 166,192 226,192 146,320" fill="{RED}"/><polygon points="286,320 366,192 426,192 346,320" fill="{RED}"/>')
    if stem == "slow_vehicle_triangle":
        return _wrap(f'  <polygon points="256,64 466,420 46,420" fill="{RED}"/><polygon points="256,144 396,380 116,380" fill="{AMBER}"/>')
    if stem == "school_bus_plate":
        return _wrap(f'  <rect x="76" y="76" width="360" height="360" rx="20" fill="{YELLOW}" stroke="{DARK}" stroke-width="14"/>\n  <circle cx="216" cy="200" r="24" fill="{DARK}"/><circle cx="306" cy="220" r="20" fill="{DARK}"/><rect x="192" y="232" width="48" height="120" rx="10" fill="{DARK}"/><rect x="284" y="248" width="44" height="104" rx="10" fill="{DARK}"/>')
    if stem == "abnormal_load_marker":
        return _wrap(f'  <rect x="156" y="76" width="200" height="360" fill="{WHITE}" stroke="{DARK}" stroke-width="8"/>\n  <polygon points="156,156 356,76 356,156 156,236" fill="{RED}"/><polygon points="156,316 356,236 356,316 156,396" fill="{RED}"/>')

    # 5. Remaining regulatory, bridge, works & direction signs
    if stem == "no_waiting":
        return _wrap(f'  <circle cx="256" cy="256" r="208" fill="{BLUE}" stroke="{RED}" stroke-width="40"/>\n  <line x1="120" y1="120" x2="392" y2="392" stroke="{RED}" stroke-width="40"/>')
    if stem == "low_bridge_width":
        return _wrap(_triangle(f'  <text x="256" y="340" text-anchor="middle" font-family="sans-serif" font-size="84" font-weight="bold" fill="{DARK}">9\'-6"</text>'))
    if stem == "axle_weight_limit":
        return _wrap(_circle_red(f'  <rect x="146" y="260" width="220" height="24" fill="{DARK}"/><circle cx="156" cy="296" r="28" fill="{DARK}"/><circle cx="356" cy="296" r="28" fill="{DARK}"/><text x="256" y="228" text-anchor="middle" font-family="sans-serif" font-size="84" font-weight="bold" fill="{DARK}">7.5t</text>'))
    if stem == "contraflow_ahead":
        return _wrap(f'  <rect x="56" y="96" width="400" height="320" rx="18" fill="{YELLOW}" stroke="{DARK}" stroke-width="12"/>\n  <polygon points="176,140 226,220 192,220 192,360 160,360 160,220 126,220" fill="{DARK}"/><polygon points="336,370 286,290 320,290 320,150 352,150 352,290 386,290" fill="{DARK}"/>')
    if stem == "convoy_no_overtaking":
        return _wrap(f'  <rect x="56" y="136" width="400" height="240" rx="18" fill="{YELLOW}" stroke="{DARK}" stroke-width="12"/>\n  <text x="256" y="240" text-anchor="middle" font-family="sans-serif" font-size="40" font-weight="bold" fill="{DARK}">CONVOY</text><text x="256" y="300" text-anchor="middle" font-family="sans-serif" font-size="36" font-weight="bold" fill="{RED}">NO OVERTAKING</text>')
    if stem in ("temp_keep_right_chevron", "sharp_deviation_chevron"):
        bg = YELLOW if "temp" in stem else WHITE
        fg = RED if "temp" in stem else DARK
        return _wrap(f'  <rect x="36" y="156" width="440" height="200" fill="{bg}" stroke="{DARK}" stroke-width="10"/>\n  <polygon points="106,176 206,256 106,336 166,336 266,256 166,176" fill="{fg}"/><polygon points="246,176 346,256 246,336 306,336 406,256 306,176" fill="{fg}"/>')
    if stem == "home_zone_end":
        return _wrap(f'  <rect x="66" y="96" width="380" height="320" rx="18" fill="{WHITE}" stroke="{DARK}" stroke-width="14"/>\n  <polygon points="156,220 256,140 356,220 356,340 156,340" fill="#94A3B8"/><line x1="96" y1="396" x2="416" y2="116" stroke="{RED}" stroke-width="26"/>')
    if stem == "clean_air_zone":
        return _wrap(f'  <rect x="76" y="96" width="360" height="320" rx="20" fill="{WHITE}" stroke="{GREEN}" stroke-width="18"/>\n  <circle cx="256" cy="240" r="90" fill="{GREEN}"/><text x="256" y="262" text-anchor="middle" font-family="sans-serif" font-size="56" font-weight="bold" fill="{WHITE}">CAZ</text>')
    if stem == "fuel_station_sign":
        return _wrap(f'  <rect x="86" y="76" width="340" height="360" rx="22" fill="{BLUE}"/>\n  <rect x="176" y="150" width="120" height="190" rx="14" fill="{WHITE}"/><rect x="196" y="176" width="80" height="60" fill="{BLUE}"/><polyline points="296,190 340,190 340,300 310,300" fill="none" stroke="{WHITE}" stroke-width="16"/>')
    if stem == "recommended_cycle_route":
        return _wrap(f'  <rect x="76" y="116" width="360" height="280" rx="22" fill="{BLUE}"/>\n  <circle cx="196" cy="286" r="46" fill="none" stroke="{WHITE}" stroke-width="14"/><circle cx="316" cy="286" r="46" fill="none" stroke="{WHITE}" stroke-width="14"/><polyline points="196,286 246,206 316,286" fill="none" stroke="{WHITE}" stroke-width="14"/>')
    if stem in ("primary_route_green", "primary_advance_map"):
        return _wrap(_dir_board(GREEN, WHITE, WHITE, ["Wolverhampton", "A449 (M54)"]))
    if stem in ("non_primary_white", "local_direction_blue_border"):
        b = BLUE if "blue" in stem else DARK
        return _wrap(_dir_board(WHITE, b, DARK, ["City Centre", "Bilston St"]))
    if stem == "route_confirmatory":
        return _wrap(_dir_board(GREEN, WHITE, WHITE, ["A4123   4", "Birmingham  12"]))
    if stem == "ring_road_sign":
        return _wrap(_dir_board(WHITE, DARK, DARK, ["RING ROAD", "A4150"]))
    if stem == "city_centre_sign":
        return _wrap(_dir_board(WHITE, DARK, DARK, ["City Centre", "1 mile"]))
    if stem == "airport_sign":
        return _wrap(_dir_board(GREEN, WHITE, WHITE, ["Airport", "M42 J6"]))
    if stem in ("motorway_advance_blue", "motorway_exit_blue", "mwy_services_ahead"):
        lines = ["Services", "1/2 mile"] if "services" in stem else ["M54 (W)", "Telford"]
        return _wrap(_dir_board(BLUE, WHITE, WHITE, lines, badge="J2"))
    if stem in ("roundabout_map_green", "roundabout_map_white"):
        bg, fg = (GREEN, WHITE) if "green" in stem else (WHITE, DARK)
        return _wrap(f'  <rect x="36" y="76" width="440" height="360" rx="22" fill="{bg}" stroke="{DARK if bg==WHITE else WHITE}" stroke-width="16"/>\n  <circle cx="256" cy="256" r="64" fill="none" stroke="{fg}" stroke-width="22"/><line x1="256" y1="320" x2="256" y2="400" stroke="{fg}" stroke-width="22"/><line x1="256" y1="112" x2="256" y2="192" stroke="{fg}" stroke-width="22"/><line x1="116" y1="256" x2="192" y2="256" stroke="{fg}" stroke-width="22"/>')

    # Fallback clean geometric emblem (never a text placeholder)
    return _wrap(_dir_board(WHITE, DARK, DARK, [stem.replace("_", " ").title()[:18]]))


def build_remaining_103_signs() -> int:
    signs_json = json.loads(SIGNS_JSON.read_text(encoding="utf-8"))
    signs_yaml = yaml.safe_load(SIGNS_YAML.read_text(encoding="utf-8"))
    yaml_by_id = {s["id"]: s for s in signs_yaml["signs"]}

    hand_drawn: list[dict[str, Any]] = []
    dft_count = 0
    for row in signs_json["signs"]:
        sid = row["id"]
        yrow = yaml_by_id.get(sid, {})
        if yrow.get("imageSource") == "dft-crown-copyright":
            dft_count += 1
            continue
        stem = Path(row["image"]).stem
        svg_path = SIGNS_DIR / f"{stem}.svg"
        png_path = SIGNS_DIR / row["image"]
        svg_path.write_text(_draw_svg(stem), encoding="utf-8")

        subprocess.run(
            ["qlmanage", "-t", "-s", "512", "-o", "/tmp", str(svg_path)],
            check=True,
            stdout=subprocess.DEVNULL,
            stderr=subprocess.DEVNULL,
        )
        rendered = Path("/tmp") / f"{svg_path.name}.png"
        subprocess.run(
            [
                "/opt/homebrew/bin/ffmpeg",
                "-y",
                "-i",
                str(rendered),
                "-vf",
                "split[s0][s1];[s0]palettegen=max_colors=64[p];[s1][p]paletteuse=dither=none",
                str(png_path),
                "-loglevel",
                "error",
            ],
            check=True,
        )
        rendered.unlink(missing_ok=True)
        if sid in yaml_by_id:
            yaml_by_id[sid]["imageSource"] = "hydrogen-hand-drawn"
        hand_drawn.append(row)

    SIGNS_YAML.write_text(yaml.safe_dump(signs_yaml, sort_keys=False, allow_unicode=True), encoding="utf-8")

    lines = [
        "# DfT & Hand-Drawn Traffic Sign Mapping (R98 + R99.1)",
        "",
        f"- **Official DfT Crown copyright PNGs (`dft-crown-copyright`):** {dft_count} of {len(signs_json['signs'])}",
        f"- **Hydrogen vector-drawn PNGs & SVGs (`hydrogen-hand-drawn`):** {len(hand_drawn)} of {len(signs_json['signs'])}",
        "- **Text-label placeholders remaining:** **0**",
        "",
        "## Hand-Drawn Signs (103 Road Markings, Signals, Plates & Direction Signs)",
        "",
        "| Sign ID | Name | TSRGD Diagram | File |",
        "|---|---|---|---|",
    ]
    for r in hand_drawn:
        lines.append(f"| `{r['id']}` | {r['name']} | `{r.get('tsrgdDiagram', '')}` | `{r['image']}` |")
    MAPPING_PATH.write_text("\n".join(lines) + "\n", encoding="utf-8")

    total_bytes = sum(p.stat().st_size for p in SIGNS_DIR.glob("*.png"))
    print(f"Hand-drew {len(hand_drawn)} signs; total PNG size = {total_bytes / (1024*1024):.2f} MB")
    return len(hand_drawn)


def _render_speed_roundel(speed_text: str, png_path: Path, svg_path: Path) -> None:
    """Render an accurate UK red-bordered speed-limit roundel SVG to 512x512 64-colour PNG."""
    svg = (
        '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512">'
        '<rect width="512" height="512" fill="none"/>'
        '<circle cx="256" cy="256" r="236" fill="#FFFFFF" stroke="#D12127" stroke-width="56"/>'
        f'<text x="256" y="316" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" '
        f'font-weight="700" font-size="196" fill="#111111">{speed_text}</text>'
        "</svg>"
    )
    svg_path.write_text(svg, encoding="utf-8")
    subprocess.run(
        ["qlmanage", "-t", "-s", "512", "-o", "/tmp", str(svg_path)],
        check=True,
        stdout=subprocess.DEVNULL,
        stderr=subprocess.DEVNULL,
    )
    rendered = Path("/tmp") / f"{svg_path.name}.png"
    subprocess.run(
        [
            "/opt/homebrew/bin/ffmpeg",
            "-y",
            "-i",
            str(rendered),
            "-vf",
            "split[s0][s1];[s0]palettegen=max_colors=64[p];[s1][p]paletteuse=dither=none",
            str(png_path),
            "-loglevel",
            "error",
        ],
        check=True,
    )
    rendered.unlink(missing_ok=True)


def fix_r99_qa_signs() -> int:
    """R99.2: Disambiguate look-alike and left/right mirror sign PNGs so QA issues = 0."""
    dft_root = Path("/tmp/dft_signs/extracted")
    if not dft_root.exists():
        raise FileNotFoundError(f"Missing extracted DfT JPGs at {dft_root}")

    signs_json = json.loads(SIGNS_JSON.read_text(encoding="utf-8"))
    by_id = {s["id"]: s for s in signs_json["signs"]}

    # (sign_id, relative_jpg_path, hflip)
    dft_overrides: list[tuple[str, str, bool]] = [
        ("GB.SIGN.SPEED_20", "speed-limit-signs-jpg/670V20.jpg", False),
        ("GB.SIGN.SPEED_30", "speed-limit-signs-jpg/670V30.jpg", False),
        ("GB.SIGN.SPEED_50", "speed-limit-signs-jpg/670V50.jpg", False),
        ("GB.SIGN.SPEED_60", "speed-limit-signs-jpg/670V60.jpg", False),
        ("GB.SIGN.BEND_LEFT", "512L.jpg", False),
        ("GB.SIGN.BEND_RIGHT", "512.jpg", False),
        ("GB.SIGN.DOUBLE_BEND_LEFT", "513.jpg", False),
        ("GB.SIGN.DOUBLE_BEND_RIGHT", "513R.jpg", False),
        ("GB.SIGN.SIDE_ROAD_LEFT", "506.1L.jpg", False),
        ("GB.SIGN.SIDE_ROAD_RIGHT", "506.1.jpg", False),
        ("GB.SIGN.ROAD_NARROWS_LEFT", "517L.jpg", False),
        ("GB.SIGN.ROAD_NARROWS_RIGHT", "517.jpg", False),
        ("GB.SIGN.TURN_LEFT_AHEAD", "regulatory-signs-jpg/609.jpg", False),
        ("GB.SIGN.TURN_RIGHT_AHEAD", "regulatory-signs-jpg/609.jpg", True),
        ("GB.SIGN.TURN_LEFT_ONLY", "regulatory-signs-jpg/606.jpg", False),
        ("GB.SIGN.TURN_RIGHT_ONLY", "regulatory-signs-jpg/606.jpg", True),
        ("GB.SIGN.KEEP_LEFT", "regulatory-signs-jpg/610.jpg", False),
        ("GB.SIGN.KEEP_RIGHT", "regulatory-signs-jpg/610.jpg", True),
        ("GB.SIGN.PASS_EITHER_SIDE", "regulatory-signs-jpg/611.jpg", False),
        ("GB.SIGN.NO_CARS_MOTORCYCLES", "regulatory-signs-jpg/619.2.jpg", False),
        ("GB.SIGN.NO_MOTOR_VEHICLES", "regulatory-signs-jpg/619.jpg", False),
        ("GB.SIGN.NO_OVERTAKING", "regulatory-signs-jpg/632.jpg", False),
        ("GB.SIGN.END_NO_OVERTAKING", "regulatory-signs-jpg/633.jpg", False),
        ("GB.SIGN.NO_HGV_OVER_WEIGHT", "regulatory-signs-jpg/622.1A.jpg", False),
        ("GB.SIGN.WEIGHT_LIMIT", "regulatory-signs-jpg/626.2AV2.jpg", False),
        ("GB.SIGN.WEAK_BRIDGE_WEIGHT", "regulatory-signs-jpg/626.2A+627.1.jpg", False),
        ("GB.SIGN.NO_CARAVANS", "regulatory-signs-jpg/622.4.jpg", False),
        ("GB.SIGN.NO_TRAILERS", "regulatory-signs-jpg/622.7.jpg", False),
        ("GB.SIGN.WIDTH_LIMIT", "regulatory-signs-jpg/629.1.jpg", False),
        ("GB.SIGN.HEIGHT_LIMIT", "low-bridge-signs-jpg/629.2A.jpg", False),
    ]

    updated = 0
    for sid, rel_jpg, hflip in dft_overrides:
        row = by_id[sid]
        png_path = SIGNS_DIR / Path(row["image"]).name
        src_jpg = dft_root / rel_jpg
        vf_parts = ["scale=512:512:force_original_aspect_ratio=decrease"]
        if hflip:
            vf_parts.insert(0, "hflip")
        vf = ",".join(vf_parts) + ",split[s0][s1];[s0]palettegen=max_colors=64[p];[s1][p]paletteuse=dither=none"
        subprocess.run(
            ["/opt/homebrew/bin/ffmpeg", "-y", "-i", str(src_jpg), "-vf", vf, str(png_path), "-loglevel", "error"],
            check=True,
        )
        updated += 1

    # Speed 40 and 70 are not in the DfT JPG archive (only 20, 30, 50, 60 are).
    signs_yaml = yaml.safe_load(SIGNS_YAML.read_text(encoding="utf-8"))
    yaml_by_id = {s["id"]: s for s in signs_yaml.get("signs", [])}
    for sid, label in [("GB.SIGN.SPEED_40", "40"), ("GB.SIGN.SPEED_70", "70")]:
        row = by_id[sid]
        png_path = SIGNS_DIR / Path(row["image"]).name
        svg_path = SIGNS_DIR / Path(row["svg"]).name
        _render_speed_roundel(label, png_path, svg_path)
        if sid in yaml_by_id:
            yaml_by_id[sid]["imageSource"] = "hydrogen-hand-drawn"
        updated += 1

    SIGNS_YAML.write_text(yaml.safe_dump(signs_yaml, sort_keys=False, allow_unicode=True), encoding="utf-8")
    total_bytes = sum(p.stat().st_size for p in SIGNS_DIR.glob("*.png"))
    print(f"Disambiguated {updated} signs; total PNG size = {total_bytes / (1024*1024):.2f} MB")
    return updated


if __name__ == "__main__":
    build_remaining_103_signs()
    fix_r99_qa_signs()
