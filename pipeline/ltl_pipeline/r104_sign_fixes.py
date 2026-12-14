# ruff: noqa: E501
"""Fix all Section A duplicate and Section B wrong sign pictures (R104.1 & R104.2)."""

from __future__ import annotations

import hashlib
import json
import subprocess
from pathlib import Path

import yaml

from ltl_pipeline.schema import REPO_ROOT

SIGNS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
SIGNS_YAML = REPO_ROOT / "content" / "countries" / "gb" / "signs.yaml"
SIGNS_DIR = REPO_ROOT / "content" / "countries" / "gb" / "signs"

RED = "#D12127"
BLUE = "#005EB8"
GREEN = "#00703C"
AMBER = "#F4A300"
YELLOW = "#FFD200"
DARK = "#111111"
GREY = "#64748B"
ROAD = "#475569"
WHITE = "#FFFFFF"


def _tri(inner: str, plate: str = "") -> str:
    if plate:
        body = (
            f'<polygon points="256,28 452,366 60,366" fill="{WHITE}" stroke="{RED}" stroke-width="34" stroke-linejoin="round"/>'
            f'<g transform="translate(0,-16) scale(0.84) translate(48,40)">{inner}</g>'
            f'<rect x="76" y="388" width="360" height="96" rx="16" fill="{WHITE}" stroke="{DARK}" stroke-width="10"/>'
            f'<text x="256" y="452" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="40" fill="{DARK}">{plate}</text>'
        )
    else:
        body = (
            f'<polygon points="256,40 472,430 40,430" fill="{WHITE}" stroke="{RED}" stroke-width="38" stroke-linejoin="round"/>'
            f"{inner}"
        )
    return f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512"><rect width="512" height="512" fill="none"/>{body}</svg>'


def _circle(inner: str, border: str = RED, fill: str = WHITE, plate: str = "") -> str:
    if plate:
        body = (
            f'<circle cx="256" cy="196" r="168" fill="{fill}" stroke="{border}" stroke-width="40"/>'
            f'<g transform="translate(0,-60) scale(0.76) translate(80,80)">{inner}</g>'
            f'<rect x="66" y="388" width="380" height="98" rx="16" fill="{WHITE}" stroke="{DARK}" stroke-width="10"/>'
            f'<text x="256" y="452" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="38" fill="{DARK}">{plate}</text>'
        )
    else:
        body = f'<circle cx="256" cy="256" r="228" fill="{fill}" stroke="{border}" stroke-width="48"/>{inner}'
    return f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512"><rect width="512" height="512" fill="none"/>{body}</svg>'


def _rect(bg: str, inner: str, border: str = DARK, bw: int = 12) -> str:
    return (
        '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512"><rect width="512" height="512" fill="none"/>'
        f'<rect x="32" y="64" width="448" height="384" rx="28" fill="{bg}" stroke="{border}" stroke-width="{bw}"/>'
        f"{inner}</svg>"
    )


def _plate(line1: str, line2: str = "", bg: str = WHITE, fg: str = DARK, border: str = DARK) -> str:
    txt = (
        f'<text x="256" y="276" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="72" fill="{fg}">{line1}</text>'
        if not line2
        else f'<text x="256" y="232" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="60" fill="{fg}">{line1}</text>'
        f'<text x="256" y="316" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="60" fill="{fg}">{line2}</text>'
    )
    return (
        '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512"><rect width="512" height="512" fill="none"/>'
        f'<rect x="28" y="128" width="456" height="256" rx="24" fill="{bg}" stroke="{border}" stroke-width="14"/>'
        f"{txt}</svg>"
    )


def _countdown(bars: int, bg: str, bar_col: str, border: str = DARK) -> str:
    rects = []
    for i in range(bars):
        y = 110 + i * 105
        rects.append(f'<polygon points="156,{y+40} 356,{y-20} 356,{y+30} 156,{y+90}" fill="{bar_col}"/>')
    return (
        '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512"><rect width="512" height="512" fill="none"/>'
        f'<rect x="148" y="24" width="216" height="464" rx="18" fill="{bg}" stroke="{border}" stroke-width="12"/>'
        f"{''.join(rects)}</svg>"
    )


def _road_strip(inner: str, bg: str = ROAD) -> str:
    return (
        '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512">'
        f'<rect x="32" y="32" width="448" height="448" rx="24" fill="{bg}"/>{inner}</svg>'
    )


def _build_svgs() -> dict[str, str]:
    svgs: dict[str, str] = {}

    # --- Section B Warning signs ---
    svgs["GB.SIGN.QUEUES_LIKELY"] = _tri(
        f'<rect x="166" y="205" width="180" height="36" rx="10" fill="{DARK}"/>'
        f'<rect x="180" y="260" width="152" height="34" rx="10" fill="{DARK}"/>'
        f'<rect x="196" y="312" width="120" height="32" rx="10" fill="{DARK}"/>',
        plate="Queues likely",
    )
    svgs["GB.SIGN.TRAFFIC_SIGNALS_AHEAD"] = _tri(
        f'<rect x="216" y="160" width="80" height="210" rx="16" fill="{DARK}"/>'
        f'<circle cx="256" cy="204" r="24" fill="{RED}"/>'
        f'<circle cx="256" cy="264" r="24" fill="{AMBER}"/>'
        f'<circle cx="256" cy="324" r="24" fill="#16A34A"/>'
    )
    svgs["GB.SIGN.LOW_BRIDGE_ARCH"] = _tri(
        f'<polygon points="256,142 230,188 282,188" fill="{DARK}"/>'
        f'<polygon points="256,392 230,346 282,346" fill="{DARK}"/>'
        f'<text x="256" y="286" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="70" fill="{DARK}">14\'-6"</text>'
    )
    svgs["GB.SIGN.OPENING_BRIDGE"] = _tri(
        f'<rect x="128" y="326" width="90" height="26" fill="{DARK}"/>'
        f'<rect x="294" y="326" width="90" height="26" fill="{DARK}"/>'
        f'<polygon points="186,326 246,204 268,216 208,338" fill="{DARK}"/>'
        f'<path d="M138 386 Q196 364 256 386 T374 386" fill="none" stroke="{BLUE}" stroke-width="14"/>'
    )
    svgs["GB.SIGN.TRAMWAY_CROSSING"] = _tri(
        f'<rect x="186" y="218" width="140" height="122" rx="18" fill="{DARK}"/>'
        f'<rect x="206" y="240" width="42" height="44" rx="6" fill="{WHITE}"/>'
        f'<rect x="264" y="240" width="42" height="44" rx="6" fill="{WHITE}"/>'
        f'<line x1="226" y1="218" x2="256" y2="176" stroke="{DARK}" stroke-width="12"/>'
        f'<line x1="286" y1="218" x2="256" y2="176" stroke="{DARK}" stroke-width="12"/>'
        f'<line x1="166" y1="362" x2="346" y2="362" stroke="{DARK}" stroke-width="12"/>'
    )
    svgs["GB.SIGN.FORD_AHEAD"] = _tri(
        f'<path d="M132 344 Q194 304 256 344 T380 344" fill="none" stroke="{BLUE}" stroke-width="18"/>'
        f'<path d="M150 384 Q202 352 256 384 T362 384" fill="none" stroke="{BLUE}" stroke-width="14"/>'
        f'<text x="256" y="280" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="68" fill="{DARK}">FORD</text>'
    )
    svgs["GB.SIGN.WILD_ANIMALS"] = _tri(
        f'<path d="M180 346 L210 274 L276 266 L326 218 L340 232 L308 272 L316 346 L292 346 L284 294 L224 300 L204 346 Z" fill="{DARK}"/>'
        f'<path d="M326 218 L314 182 M326 218 L348 188" stroke="{DARK}" stroke-width="10" stroke-linecap="round"/>'
    )
    svgs["GB.SIGN.WILD_FOWL"] = _tri(
        f'<ellipse cx="206" cy="316" rx="34" ry="20" fill="{DARK}"/><circle cx="232" cy="286" r="14" fill="{DARK}"/>'
        f'<ellipse cx="296" cy="328" rx="30" ry="18" fill="{DARK}"/><circle cx="320" cy="300" r="12" fill="{DARK}"/>'
        f'<path d="M220 206 L256 184 L292 206" fill="none" stroke="{DARK}" stroke-width="12" stroke-linecap="round"/>'
    )
    svgs["GB.SIGN.HORSES_PONIES"] = _tri(
        f'<path d="M174 352 L194 274 L280 264 L320 218 L344 234 L318 274 L328 352 L304 352 L296 296 L218 302 L198 352 Z" fill="{DARK}"/>'
    )
    svgs["GB.SIGN.CATTLE_CROSSING"] = _tri(
        f'<rect x="178" y="256" width="136" height="66" rx="14" fill="{DARK}"/>'
        f'<rect x="184" y="314" width="18" height="46" fill="{DARK}"/><rect x="290" y="314" width="18" height="46" fill="{DARK}"/>'
        f'<rect x="304" y="242" width="46" height="42" rx="10" fill="{DARK}"/>'
        f'<path d="M316 242 L308 220 M338 242 L346 220" stroke="{DARK}" stroke-width="10" stroke-linecap="round"/>'
    )
    svgs["GB.SIGN.CYCLE_ROUTE_AHEAD"] = _tri(
        f'<circle cx="194" cy="330" r="36" fill="none" stroke="{DARK}" stroke-width="14"/>'
        f'<circle cx="318" cy="330" r="36" fill="none" stroke="{DARK}" stroke-width="14"/>'
        f'<path d="M194 330 L242 264 L302 264 L318 330 M242 264 L268 330 L194 330" fill="none" stroke="{DARK}" stroke-width="12"/>'
    )
    svgs["GB.SIGN.ROAD_WORKS_AHEAD"] = _tri(
        f'<circle cx="256" cy="200" r="24" fill="{DARK}"/>'
        f'<path d="M256 228 L230 306 L194 366 M256 228 L286 286 L316 340" stroke="{DARK}" stroke-width="20" stroke-linecap="round" fill="none"/>'
        f'<polygon points="274,368 354,368 318,324" fill="{DARK}"/>'
    )
    svgs["GB.SIGN.ROAD_CLOSED_AHEAD"] = _rect(
        RED,
        f'<text x="256" y="216" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="60" fill="{WHITE}">ROAD</text>'
        f'<text x="256" y="286" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="60" fill="{WHITE}">CLOSED</text>'
        f'<text x="256" y="356" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="60" fill="{WHITE}">AHEAD</text>',
        border=WHITE,
        bw=14,
    )
    svgs["GB.SIGN.TEMP_UNEVEN_SURFACE"] = _tri(
        f'<path d="M138 354 Q196 290 256 354 Q316 290 374 354" fill="{DARK}"/>',
        plate="Uneven road",
    )
    svgs["GB.SIGN.WORKS_TRAFFIC_EXIT"] = _plate("WORKS", "TRAFFIC ONLY", bg=WHITE, fg=RED, border=RED)
    svgs["GB.SIGN.TEMP_RAMP_AHEAD"] = _tri(
        f'<polygon points="150,358 362,358 362,318 240,318 190,358" fill="{DARK}"/>',
        plate="Ramp ahead",
    )
    svgs["GB.SIGN.LC_COUNTDOWN_300"] = _countdown(3, WHITE, RED)
    svgs["GB.SIGN.LC_COUNTDOWN_200"] = _countdown(2, WHITE, RED)
    svgs["GB.SIGN.LC_COUNTDOWN_100"] = _countdown(1, WHITE, RED)
    svgs["GB.SIGN.PLAYGROUND_AHEAD"] = _tri(
        f'<circle cx="222" cy="230" r="20" fill="{DARK}"/><rect x="206" y="254" width="32" height="92" rx="10" fill="{DARK}"/>'
        f'<circle cx="292" cy="248" r="18" fill="{DARK}"/><rect x="278" y="270" width="28" height="76" rx="10" fill="{DARK}"/>',
        plate="Playground",
    )
    svgs["GB.SIGN.SCHOOL_PATROL_AHEAD"] = _tri(
        f'<circle cx="236" cy="222" r="22" fill="{DARK}"/><rect x="216" y="248" width="40" height="106" rx="12" fill="{DARK}"/>'
        f'<circle cx="316" cy="232" r="28" fill="{RED}" stroke="{DARK}" stroke-width="6"/><line x1="316" y1="260" x2="316" y2="356" stroke="{DARK}" stroke-width="10"/>',
        plate="Patrol",
    )

    # --- Section B Regulatory & Information ---
    svgs["GB.SIGN.AHEAD_ONLY"] = _circle(
        f'<polygon points="256,104 166,224 224,224 224,404 288,404 288,224 346,224" fill="{WHITE}"/>',
        border=BLUE,
        fill=BLUE,
    )
    svgs["GB.SIGN.END_NO_OVERTAKING"] = _circle(
        f'<rect x="128" y="216" width="108" height="76" rx="16" fill="{DARK}"/>'
        f'<rect x="276" y="216" width="108" height="76" rx="16" fill="{DARK}"/>'
        f'<line x1="112" y1="398" x2="400" y2="110" stroke="{DARK}" stroke-width="34"/>',
        border=GREY,
        fill=WHITE,
    )
    svgs["GB.SIGN.NO_BUSES"] = _circle(
        f'<rect x="148" y="182" width="216" height="148" rx="20" fill="{DARK}"/>'
        f'<rect x="172" y="204" width="168" height="58" rx="8" fill="{WHITE}"/>'
        f'<circle cx="194" cy="342" r="20" fill="{DARK}"/><circle cx="318" cy="342" r="20" fill="{DARK}"/>'
    )
    svgs["GB.SIGN.NO_CARAVANS"] = _circle(
        f'<rect x="132" y="220" width="144" height="84" rx="22" fill="{DARK}"/>'
        f'<rect x="156" y="236" width="54" height="32" fill="{WHITE}"/>'
        f'<rect x="292" y="246" width="90" height="52" rx="10" fill="{DARK}"/>'
        f'<line x1="274" y1="290" x2="296" y2="290" stroke="{DARK}" stroke-width="12"/>'
    )
    svgs["GB.SIGN.NO_HORSE_DRAWN"] = _circle(
        f'<rect x="152" y="232" width="110" height="56" rx="10" fill="{DARK}"/><circle cx="206" cy="306" r="28" fill="none" stroke="{DARK}" stroke-width="12"/>'
        f'<path d="M262 266 L340 246 L358 214 L374 226 L354 274 L354 328 L334 328 L334 282 L286 286" fill="{DARK}"/>'
    )
    svgs["GB.SIGN.BUS_LANE"] = _rect(
        BLUE,
        f'<rect x="92" y="128" width="160" height="256" fill="{BLUE}" stroke="{WHITE}" stroke-width="8"/>'
        f'<rect x="276" y="128" width="144" height="256" fill="{BLUE}" stroke="{WHITE}" stroke-width="8"/>'
        f'<rect x="122" y="176" width="100" height="110" rx="14" fill="{WHITE}"/>'
        f'<text x="172" y="346" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="38" fill="{WHITE}">BUS</text>'
        f'<polygon points="348,176 312,240 336,240 336,340 360,340 360,240 384,240" fill="{WHITE}"/>',
        border=WHITE,
    )
    svgs["GB.SIGN.CONTRAFLOW_BUS_LANE"] = _rect(
        BLUE,
        f'<rect x="92" y="128" width="160" height="256" fill="{BLUE}" stroke="{WHITE}" stroke-width="8"/>'
        f'<rect x="276" y="128" width="144" height="256" fill="{BLUE}" stroke="{WHITE}" stroke-width="8"/>'
        f'<polygon points="172,354 134,284 158,284 158,200 186,200 186,284 210,284" fill="{WHITE}"/>'
        f'<text x="172" y="182" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="34" fill="{WHITE}">BUS</text>'
        f'<polygon points="348,166 312,236 336,236 336,340 360,340 360,236 384,236" fill="{WHITE}"/>',
        border=WHITE,
    )
    svgs["GB.SIGN.NO_MOTORCYCLES_BUS_LANE"] = _rect(
        BLUE,
        f'<rect x="116" y="160" width="120" height="120" rx="14" fill="{WHITE}"/>'
        f'<circle cx="344" cy="240" r="68" fill="{WHITE}" stroke="{RED}" stroke-width="20"/>'
        f'<line x1="300" y1="284" x2="388" y2="196" stroke="{RED}" stroke-width="18"/>'
        f'<text x="256" y="388" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="42" fill="{WHITE}">BUS LANE</text>',
        border=WHITE,
    )
    svgs["GB.SIGN.WIDTH_LIMIT"] = _circle(
        f'<polygon points="94,256 154,214 154,298" fill="{DARK}"/>'
        f'<polygon points="418,256 358,214 358,298" fill="{DARK}"/>'
        f'<text x="256" y="280" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="78" fill="{DARK}">6\'-6"</text>'
    )
    svgs["GB.SIGN.HOSPITAL_AHEAD"] = _rect(
        BLUE,
        f'<text x="256" y="284" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="220" fill="{WHITE}">H</text>'
        f'<rect x="136" y="330" width="240" height="76" rx="10" fill="{RED}"/>'
        f'<text x="256" y="386" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="56" fill="{WHITE}">A &amp; E</text>',
        border=WHITE,
    )
    svgs["GB.SIGN.NO_THROUGH_SIDE"] = _rect(
        BLUE,
        f'<rect x="150" y="128" width="56" height="256" fill="{WHITE}"/>'
        f'<rect x="206" y="228" width="118" height="48" fill="{WHITE}"/>'
        f'<rect x="324" y="196" width="38" height="112" fill="{RED}"/>',
        border=WHITE,
    )
    svgs["GB.SIGN.NO_THROUGH_FOR_HGV"] = _rect(
        BLUE,
        f'<rect x="136" y="128" width="120" height="84" rx="10" fill="{WHITE}"/>'
        f'<rect x="156" y="246" width="56" height="150" fill="{WHITE}"/>'
        f'<rect x="212" y="296" width="124" height="44" fill="{WHITE}"/>'
        f'<rect x="336" y="264" width="38" height="108" fill="{RED}"/>',
        border=WHITE,
    )
    svgs["GB.SIGN.TAXI_RANK_SIGN"] = _plate("TAXI", "RANK", bg=YELLOW, fg=DARK, border=DARK)
    svgs["GB.SIGN.BUS_STOP_FLAG"] = _rect(
        WHITE,
        f'<circle cx="256" cy="196" r="88" fill="none" stroke="{RED}" stroke-width="34"/>'
        f'<rect x="136" y="176" width="240" height="42" fill="{BLUE}"/>'
        f'<text x="256" y="384" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="58" fill="{DARK}">BUS STOP</text>',
        border=DARK,
    )
    svgs["GB.SIGN.EV_CHARGING_SIGN"] = _rect(
        BLUE,
        f'<text x="190" y="316" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="210" fill="{WHITE}">P</text>'
        f'<rect x="300" y="180" width="96" height="148" rx="14" fill="#16A34A"/>'
        f'<text x="348" y="274" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="54" fill="{WHITE}">EV</text>',
        border=WHITE,
    )
    svgs["GB.SIGN.PUBLIC_FOOTPATH"] = _plate("Public", "footpath ->", bg=GREEN, fg=WHITE, border=WHITE)
    svgs["GB.SIGN.SPEED_10"] = _circle(
        f'<text x="256" y="316" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="196" fill="{DARK}">10</text>'
    )
    svgs["GB.SIGN.MWY_COUNTDOWN_300"] = _countdown(3, BLUE, WHITE, border=WHITE)
    svgs["GB.SIGN.MWY_COUNTDOWN_200"] = _countdown(2, BLUE, WHITE, border=WHITE)
    svgs["GB.SIGN.MWY_COUNTDOWN_100"] = _countdown(1, BLUE, WHITE, border=WHITE)
    svgs["GB.SIGN.MWY_LANE_GAIN"] = _rect(
        BLUE,
        f'<polygon points="180,140 144,210 168,210 168,380 192,380 192,210 216,210" fill="{WHITE}"/>'
        f'<polygon points="270,140 234,210 258,210 258,380 282,380 282,210 306,210" fill="{WHITE}"/>'
        f'<polygon points="360,140 324,210 348,210 348,380 372,380 372,210 396,210" fill="{WHITE}"/>'
        f'<path d="M408 380 Q360 310 360 240" fill="none" stroke="{WHITE}" stroke-width="20"/>',
        border=WHITE,
    )
    svgs["GB.SIGN.MWY_LANE_DROP"] = _rect(
        BLUE,
        f'<polygon points="180,140 144,210 168,210 168,380 192,380 192,210 216,210" fill="{WHITE}"/>'
        f'<polygon points="270,140 234,210 258,210 258,380 282,380 282,210 306,210" fill="{WHITE}"/>'
        f'<path d="M354 380 L354 270 L398 210" fill="none" stroke="{WHITE}" stroke-width="22"/>',
        border=WHITE,
    )
    svgs["GB.SIGN.PED_RED_MAN"] = _rect(
        DARK,
        f'<circle cx="256" cy="172" r="34" fill="{RED}"/>'
        f'<rect x="220" y="218" width="72" height="114" rx="18" fill="{RED}"/>'
        f'<rect x="224" y="330" width="26" height="86" fill="{RED}"/>'
        f'<rect x="262" y="330" width="26" height="86" fill="{RED}"/>',
        border=GREY,
    )
    svgs["GB.SIGN.PED_GREEN_MAN"] = _rect(
        DARK,
        '<circle cx="256" cy="168" r="34" fill="#22C55E"/>'
        '<path d="M256 212 L222 296 L188 408 M256 212 L294 294 L328 408 M216 250 L298 250" '
        'stroke="#22C55E" stroke-width="30" stroke-linecap="round" fill="none"/>',
        border=GREY,
    )
    svgs["GB.SIGN.PLATE_DISTANCE_200YDS"] = _plate("200 yds")
    svgs["GB.SIGN.PLATE_HUMPS_1_MILE"] = _plate("Humps for", "1 mile")
    svgs["GB.SIGN.PLATE_STOP_100YDS"] = _plate("STOP", "100 yds")
    svgs["GB.SIGN.PLAY_STREET_SIGN"] = _circle("", plate="Play street")
    svgs["GB.SIGN.NO_VEHICLES_EXCEPT_ACCESS"] = _circle("", plate="Except for access")
    svgs["GB.SIGN.HARD_SHOULDER_NO_STOP"] = _road_strip(
        f'<rect x="64" y="32" width="96" height="448" fill="{GREY}"/>'
        f'<line x1="164" y1="32" x2="164" y2="480" stroke="{WHITE}" stroke-width="18"/>'
        f'<circle cx="112" cy="256" r="36" fill="{RED}"/>'
        f'<text x="316" y="246" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="38" fill="{WHITE}">HARD</text>'
        f'<text x="316" y="294" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="38" fill="{WHITE}">SHOULDER</text>'
    )
    svgs["GB.SIGN.CYCLE_ROUTE_NUMBER"] = _rect(
        BLUE,
        f'<circle cx="196" cy="316" r="36" fill="none" stroke="{WHITE}" stroke-width="14"/>'
        f'<circle cx="316" cy="316" r="36" fill="none" stroke="{WHITE}" stroke-width="14"/>'
        f'<text x="256" y="218" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="96" fill="{WHITE}">5</text>',
        border=WHITE,
    )
    svgs["GB.SIGN.HOME_ZONE_END"] = _rect(
        WHITE,
        f'<polygon points="156,220 256,144 356,220 356,340 156,340" fill="{BLUE}"/>'
        f'<line x1="90" y1="400" x2="422" y2="112" stroke="{RED}" stroke-width="32"/>',
        border=DARK,
    )

    # --- Remaining Section A duplicates ---
    svgs["GB.SIGN.STAGGERED_LEFT_RIGHT"] = _tri(
        f'<line x1="256" y1="164" x2="256" y2="384" stroke="{DARK}" stroke-width="26"/>'
        f'<line x1="170" y1="244" x2="256" y2="244" stroke="{DARK}" stroke-width="24"/>'
        f'<line x1="256" y1="316" x2="342" y2="316" stroke="{DARK}" stroke-width="24"/>'
    )
    svgs["GB.SIGN.SLIP_ROAD_MERGE_SIGN"] = _tri(
        f'<polygon points="256,154 220,230 244,230 244,384 268,384 268,230 292,230" fill="{DARK}"/>'
        f'<path d="M168 384 Q226 300 244 252" fill="none" stroke="{DARK}" stroke-width="22"/>'
    )
    svgs["GB.SIGN.MINI_ROUNDABOUT_WARNING"] = _tri(
        f'<circle cx="256" cy="296" r="64" fill="none" stroke="{DARK}" stroke-width="24" stroke-dasharray="90 42"/>'
    )
    svgs["GB.SIGN.SINGLE_TRACK_ROAD"] = _tri(
        f'<line x1="226" y1="184" x2="226" y2="384" stroke="{DARK}" stroke-width="18"/>'
        f'<line x1="286" y1="184" x2="286" y2="384" stroke="{DARK}" stroke-width="18"/>',
        plate="Single track",
    )
    svgs["GB.SIGN.END_DUAL_CARRIAGEWAY_ORDER"] = _tri(
        f'<path d="M214 384 L214 264 L244 214 M298 384 L298 264 L268 214" fill="none" stroke="{DARK}" stroke-width="20"/>',
        plate="End dual cway",
    )
    svgs["GB.SIGN.PEDESTRIANS_IN_ROAD"] = _tri(
        f'<circle cx="256" cy="212" r="22" fill="{DARK}"/>'
        f'<path d="M256 240 L226 320 L198 380 M256 240 L286 320 L314 380 M214 276 L298 276" stroke="{DARK}" stroke-width="22" stroke-linecap="round" fill="none"/>'
    )
    svgs["GB.SIGN.OVERHEAD_CABLE_PLATE"] = _tri(
        f'<path d="M264 178 L220 272 L268 272 L238 378" fill="none" stroke="{DARK}" stroke-width="22" stroke-linejoin="round"/>',
        plate="25,000 volts",
    )
    svgs["GB.SIGN.LANE_CLOSED_T_BAR"] = _rect(
        RED,
        f'<rect x="136" y="180" width="240" height="44" fill="{WHITE}"/>'
        f'<rect x="234" y="224" width="44" height="160" fill="{WHITE}"/>',
        border=WHITE,
    )
    svgs["GB.SIGN.WIG_WAG_RED"] = _rect(
        DARK,
        f'<circle cx="164" cy="200" r="46" fill="{RED}"/><circle cx="348" cy="200" r="46" fill="{RED}"/>'
        f'<circle cx="256" cy="342" r="46" fill="{AMBER}"/>',
        border=WHITE,
    )
    svgs["GB.SIGN.LC_KEEP_CLEAR_BOX"] = _road_strip(
        f'<rect x="96" y="136" width="320" height="240" fill="none" stroke="{YELLOW}" stroke-width="18"/>'
        f'<line x1="96" y1="136" x2="416" y2="376" stroke="{YELLOW}" stroke-width="14"/>'
        f'<line x1="416" y1="136" x2="96" y2="376" stroke="{YELLOW}" stroke-width="14"/>'
        f'<text x="256" y="106" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="38" fill="{WHITE}">KEEP CLEAR</text>'
    )
    svgs["GB.SIGN.PUFFIN_CROSSING_SIGN"] = _rect(
        DARK,
        f'<circle cx="176" cy="216" r="44" fill="{RED}"/>'
        f'<circle cx="336" cy="216" r="44" fill="#22C55E"/>'
        f'<text x="256" y="376" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="48" fill="{WHITE}">PUFFIN</text>',
        border=GREY,
    )
    svgs["GB.SIGN.SMART_MWY_VARIABLE"] = _rect(
        DARK,
        f'<circle cx="256" cy="256" r="154" fill="{DARK}" stroke="{RED}" stroke-width="34"/>'
        f'<text x="256" y="296" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="140" fill="{WHITE}">60</text>',
        border=GREY,
    )
    svgs["GB.SIGN.LANE_LINE_BROKEN"] = _road_strip(
        f'<line x1="256" y1="48" x2="256" y2="148" stroke="{WHITE}" stroke-width="20"/>'
        f'<line x1="256" y1="206" x2="256" y2="306" stroke="{WHITE}" stroke-width="20"/>'
        f'<line x1="256" y1="364" x2="256" y2="464" stroke="{WHITE}" stroke-width="20"/>'
    )
    svgs["GB.SIGN.CYCLE_LANE_BROKEN_LINE"] = _road_strip(
        f'<rect x="48" y="32" width="144" height="448" fill="{GREEN}"/>'
        f'<line x1="192" y1="48" x2="192" y2="140" stroke="{WHITE}" stroke-width="18"/>'
        f'<line x1="192" y1="210" x2="192" y2="302" stroke="{WHITE}" stroke-width="18"/>'
        f'<line x1="192" y1="372" x2="192" y2="464" stroke="{WHITE}" stroke-width="18"/>'
    )
    svgs["GB.SIGN.CYCLE_LANE_SOLID_LINE"] = _road_strip(
        f'<rect x="48" y="32" width="144" height="448" fill="{GREEN}"/>'
        f'<line x1="192" y1="32" x2="192" y2="480" stroke="{WHITE}" stroke-width="22"/>'
    )
    svgs["GB.SIGN.PARKING_BLUE_P"] = _rect(
        BLUE,
        f'<text x="256" y="352" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="280" fill="{WHITE}">P</text>',
        border=WHITE,
    )
    svgs["GB.SIGN.EMERGENCY_REFUGE_AREA"] = _rect(
        BLUE,
        f'<rect x="96" y="136" width="320" height="240" rx="18" fill="#F97316"/>'
        f'<text x="256" y="294" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="112" fill="{WHITE}">SOS</text>',
        border=WHITE,
    )
    svgs["GB.SIGN.PRIMARY_ADVANCE_MAP"] = _rect(
        GREEN,
        f'<circle cx="256" cy="240" r="56" fill="none" stroke="{WHITE}" stroke-width="20"/>'
        f'<line x1="256" y1="296" x2="256" y2="400" stroke="{WHITE}" stroke-width="20"/>'
        f'<line x1="256" y1="184" x2="256" y2="110" stroke="{WHITE}" stroke-width="20"/>'
        f'<line x1="312" y1="240" x2="406" y2="240" stroke="{WHITE}" stroke-width="20"/>',
        border=WHITE,
    )
    svgs["GB.SIGN.MOTORWAY_EXIT_BLUE"] = _rect(
        BLUE,
        f'<text x="256" y="220" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="72" fill="{WHITE}">M54 J2</text>'
        f'<polygon points="364,280 288,280 318,244 294,224 232,296 294,368 318,348 288,312 364,312" fill="{WHITE}"/>',
        border=WHITE,
    )
    svgs["GB.SIGN.PLATE_GIVE_WAY_100YDS"] = _plate("GIVE WAY", "100 yds")
    svgs["GB.SIGN.CYCLE_LANE"] = _circle(
        f'<circle cx="176" cy="288" r="46" fill="none" stroke="{WHITE}" stroke-width="16"/>'
        f'<circle cx="336" cy="288" r="46" fill="none" stroke="{WHITE}" stroke-width="16"/>'
        f'<path d="M176 288 L236 206 L310 206 L336 288 M236 206 L268 288 L176 288" fill="none" stroke="{WHITE}" stroke-width="14"/>',
        border=BLUE,
        fill=BLUE,
    )
    svgs["GB.SIGN.CYCLE_CONTRAFLOW"] = _rect(
        BLUE,
        f'<circle cx="172" cy="260" r="56" fill="{BLUE}" stroke="{WHITE}" stroke-width="12"/>'
        f'<polygon points="172,150 144,196 200,196" fill="{WHITE}"/>'
        f'<polygon points="348,166 312,236 336,236 336,340 360,340 360,236 384,236" fill="{WHITE}"/>',
        border=WHITE,
    )
    svgs["GB.SIGN.RED_ROUTE_NO_STOPPING"] = _circle(
        f'<line x1="120" y1="120" x2="392" y2="392" stroke="{RED}" stroke-width="44"/>'
        f'<line x1="392" y1="120" x2="120" y2="392" stroke="{RED}" stroke-width="44"/>',
        border=RED,
        fill=BLUE,
        plate="RED ROUTE",
    )
    svgs["GB.SIGN.RESTRICTED_PARKING_ZONE"] = _plate("RESTRICTED", "PARKING ZONE", bg=WHITE, fg=RED, border=RED)
    svgs["GB.SIGN.SCHOOL_PATROL_STOP"] = _circle(
        f'<text x="256" y="294" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="112" fill="{DARK}">STOP</text>',
        border=RED,
        fill=YELLOW,
    )
    svgs["GB.SIGN.PATROL_STOP_LOLLIPOP"] = _circle(
        f'<text x="256" y="284" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="96" fill="{DARK}">STOP</text>'
        f'<text x="256" y="362" text-anchor="middle" font-family="Helvetica,Arial,sans-serif" font-weight="700" font-size="40" fill="{DARK}">CHILDREN</text>',
        border=RED,
        fill=WHITE,
    )
    return svgs


def apply_sign_fixes() -> int:
    sjson = json.loads(SIGNS_JSON.read_text(encoding="utf-8"))
    syaml = yaml.safe_load(SIGNS_YAML.read_text(encoding="utf-8"))
    by_id = {s["id"]: s for s in sjson["signs"]}
    y_by_id = {s["id"]: s for s in syaml["signs"]}

    svgs = _build_svgs()
    fixed = 0
    for sid, svg_text in svgs.items():
        row = by_id[sid]
        png_path = SIGNS_DIR / Path(row["image"]).name
        svg_path = SIGNS_DIR / Path(row["svg"]).name
        svg_path.write_text(svg_text, encoding="utf-8")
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
        if sid in y_by_id:
            y_by_id[sid]["imageSource"] = "hydrogen-hand-drawn"
        fixed += 1

    SIGNS_YAML.write_text(yaml.safe_dump(syaml, sort_keys=False, allow_unicode=True), encoding="utf-8")

    # Verify duplicate hashes == 0
    by_hash: dict[str, list[str]] = {}
    for s in sjson["signs"]:
        h = hashlib.sha256((SIGNS_DIR / s["image"]).read_bytes()).hexdigest()
        by_hash.setdefault(h, []).append(s["id"])
    dups = [v for v in by_hash.values() if len(v) > 1]
    total_mb = sum(p.stat().st_size for p in SIGNS_DIR.glob("*.png")) / (1024 * 1024)
    print(f"Fixed {fixed} signs; remaining duplicate hash groups = {len(dups)}; total PNG size = {total_mb:.2f} MB")
    for g in dups:
        print("  DUP:", g)
    return len(dups)


if __name__ == "__main__":
    apply_sign_fixes()
