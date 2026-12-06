# ruff: noqa: E501
"""Generate 40 original top-down rule diagrams (SVG + 768px PNG) and manifest (R90.1)."""

from __future__ import annotations

import json
import struct
import zlib
from pathlib import Path
from typing import Any

from ltl_pipeline.schema import REPO_ROOT

RULES_DIAGRAM_DIR = REPO_ROOT / "content" / "diagrams" / "rules"
EXPLAINERS_EN = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "explainers.json"
EXPLAINERS_XA = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "explainers.json"

# Colour-blind-safe palette aligned with docs/specs/colour-accessibility.md
ASPHALT = (92, 94, 102)
GRASS = (212, 228, 200)
WHITE = (245, 247, 250)
AMBER = (255, 179, 26)
BUS_RED = (184, 64, 64)
CYCLE_GREEN = (77, 158, 97)
PLAYER_BLUE = (29, 112, 184)
OTHER_GREY = (160, 168, 178)
DARK = (13, 15, 20)


def _hex(c: tuple[int, int, int]) -> str:
    return f"#{c[0]:02x}{c[1]:02x}{c[2]:02x}"


class DualCanvas:
    """768x768 (or configurable) dual SVG + PNG renderer."""

    def __init__(self, size: int = 768, bg: tuple[int, int, int] = GRASS) -> None:
        self.size = size
        self.bg = bg
        self.buf = bytearray(size * size * 3)
        for i in range(size * size):
            self.buf[i * 3 : i * 3 + 3] = bytes(bg)
        self.svg_elems: list[str] = [
            f'<svg xmlns="http://www.w3.org/2000/svg" width="{size}" height="{size}" viewBox="0 0 {size} {size}">',
            f'  <rect width="{size}" height="{size}" fill="{_hex(bg)}"/>',
        ]

    def rect(self, x: int, y: int, w: int, h: int, color: tuple[int, int, int]) -> None:
        x0, y0 = max(0, x), max(0, y)
        x1, y1 = min(self.size, x + w), min(self.size, y + h)
        cbytes = bytes(color)
        for yy in range(y0, y1):
            row = yy * self.size * 3
            for xx in range(x0, x1):
                idx = row + xx * 3
                self.buf[idx : idx + 3] = cbytes
        self.svg_elems.append(f'  <rect x="{x}" y="{y}" width="{w}" height="{h}" fill="{_hex(color)}"/>')

    def circle(self, cx: int, cy: int, r: int, color: tuple[int, int, int]) -> None:
        r2 = r * r
        cbytes = bytes(color)
        for yy in range(max(0, cy - r), min(self.size, cy + r + 1)):
            dy = yy - cy
            row = yy * self.size * 3
            for xx in range(max(0, cx - r), min(self.size, cx + r + 1)):
                dx = xx - cx
                if dx * dx + dy * dy <= r2:
                    idx = row + xx * 3
                    self.buf[idx : idx + 3] = cbytes
        self.svg_elems.append(f'  <circle cx="{cx}" cy="{cy}" r="{r}" fill="{_hex(color)}"/>')

    def car(self, cx: int, cy: int, w: int, h: int, color: tuple[int, int, int]) -> None:
        self.rect(cx - w // 2 - 3, cy - h // 2 - 3, w + 6, h + 6, DARK)
        self.rect(cx - w // 2, cy - h // 2, w, h, color)

    def write(self, svg_path: Path, png_path: Path) -> None:
        svg_path.parent.mkdir(parents=True, exist_ok=True)
        svg_path.write_text("\n".join(self.svg_elems) + "\n</svg>\n", encoding="utf-8")

        def chunk(tag: bytes, data: bytes) -> bytes:
            return (
                struct.pack("!I", len(data))
                + tag
                + data
                + struct.pack("!I", zlib.crc32(tag + data) & 0xFFFFFFFF)
            )

        raw = bytearray()
        stride = self.size * 3
        for y in range(self.size):
            raw.append(0)
            raw.extend(self.buf[y * stride : (y + 1) * stride])
        ihdr = struct.pack("!IIBBBBB", self.size, self.size, 8, 2, 0, 0, 0)
        png = (
            b"\x89PNG\r\n\x1a\n"
            + chunk(b"IHDR", ihdr)
            + chunk(b"IDAT", zlib.compress(bytes(raw), level=6))
            + chunk(b"IEND", b"")
        )
        png_path.write_bytes(png)


# 40 rule diagrams: (filename_stem, hc_rules, app_rule_ids, layout_kind, caption, alt_text)
RULE_DIAGRAM_SPECS: list[tuple[str, list[int], list[str], str, str, str]] = [
    ("crossroads_priority", [146, 170], ["GB.JCT.PRIORITY"], "crossroads", "Check all arms at a crossroads before moving out.", "Top-down crossroads with blue player car waiting behind dashed line."),
    ("tjunction_give_way", [172], ["GB.JCT.GIVE_WAY"], "tjunction", "Stop or slow at Give Way lines and check both ways.", "Top-down T-junction showing blue car yielding to main-road car."),
    ("right_turn_across_oncoming", [179, 180], ["GB.JCT.TURN_FAR_GAP"], "crossroads_turn", "Wait in the centre until oncoming traffic clears before turning right.", "Blue car waiting in centre before turning right across grey car."),
    ("roundabout_left_exit", [184, 186], ["GB.RBT.LANE_CHOICE"], "roundabout", "Use the left lane and signal left for the first exit.", "Top-down roundabout with blue car in outer lane taking left exit."),
    ("roundabout_straight_ahead", [185, 186], ["GB.RBT.STAY_IN_LANE"], "roundabout", "Approach in the left lane and signal left after the previous exit.", "Top-down roundabout showing blue car going straight ahead."),
    ("roundabout_right_exit", [186], ["GB.RBT.SIGNAL_EXIT"], "roundabout", "Use the right lane, signal right, then signal left before exiting.", "Top-down roundabout with blue car using inner lane to turn right."),
    ("mini_roundabout", [188], ["GB.RBT.MINI"], "mini_roundabout", "Give way to the right and drive round the painted centre circle.", "Top-down mini-roundabout with white circle and blue car curving left."),
    ("box_junction", [174], ["GB.TL.CLEAR_JUNCTION"], "box_junction", "Do not enter the yellow box unless your exit is clear.", "Top-down yellow hatched box junction with blue car waiting outside."),
    ("zebra_crossing", [195, 19], ["GB.XNG.ZEBRA"], "zebra", "Slow early and stop for anyone waiting on a zebra crossing.", "Top-down zebra crossing stripes with blue car stopped behind line."),
    ("pelican_crossing", [196, 22], ["GB.XNG.PELICAN_FLASHING"], "signals", "Stop on red and give way during flashing amber.", "Top-down crossing with amber signal and stopped blue car."),
    ("puffin_crossing", [197, 23], ["GB.XNG.PUFFIN"], "signals", "Wait until the red signal clears and pedestrians finish crossing.", "Top-down signal crossing with red light and stopped blue car."),
    ("bus_lane_hours", [141], ["GB.BUS.LANE_HOURS"], "bus_lane", "Stay out of active bus lanes marked by a solid white line.", "Red-surfaced bus lane on left with blue car in adjacent lane."),
    ("cycle_lane_mandatory", [140], ["GB.CYC.MANDATORY_LANE"], "cycle_lane", "Keep out of mandatory cycle lanes bordered by a solid line.", "Green cycle lane on left with blue car keeping clear."),
    ("overtaking_cyclist_1_5m", [163], ["GB.VRU.PASS_CYCLIST"], "overtake", "Give cyclists at least 1.5 metres of room when passing.", "Blue car passing wide around cyclist in green lane."),
    ("overtaking_single_carriageway", [162, 167], ["GB.OVT.CLEAR_AHEAD"], "overtake", "Overtake only when the road ahead is clear and safe.", "Blue car passing grey vehicle on two-lane road."),
    ("narrow_road_parked_cars", [163, 213], ["GB.OVT.PARKED_GIVE_WAY"], "narrow", "Give way to oncoming traffic when parked cars block your side.", "Blue car waiting behind parked grey car for oncoming vehicle."),
    ("dual_carriageway_keep_left", [137, 138], ["GB.POS.DUAL_KEEP_LEFT"], "dual", "Keep to the left lane on dual carriageways unless overtaking.", "Dual carriageway with central island and blue car in left lane."),
    ("motorway_join_slip", [259], ["GB.MWY.JOIN_SLIP"], "slip_join", "Match traffic speed on the slip road and merge into a gap.", "Slip road merging into motorway left lane with blue car."),
    ("motorway_leave_slip", [273], ["GB.MWY.LEAVE_SLIP"], "slip_leave", "Move left early, signal, and slow down on the exit slip.", "Blue car moving left onto motorway exit slip road."),
    ("stopping_distances_dry", [126], ["GB.GAP.STOPPING_DISTANCE"], "gap_long", "Higher speeds sharply increase thinking and braking distances.", "Straight road showing blue car and long stopping zone."),
    ("following_gap_dry_2s", [126], ["GB.GAP.TWO_SECOND"], "gap_short", "Leave at least a two-second gap in dry weather.", "Two cars in left lane separated by a two-second buffer."),
    ("following_gap_wet_4s", [227], ["GB.WX.WET_GAP"], "gap_long", "Double your following gap to four seconds in wet weather.", "Two cars in left lane separated by a four-second wet buffer."),
    ("school_zone_zigzags", [208, 243], ["GB.PARK.ZIGZAG"], "school", "Never stop or park on yellow school zig-zag markings.", "Road outside school with yellow zig-zags and moving blue car."),
    ("level_crossing_barriers", [291, 293], ["GB.XNG.LEVEL_CROSSING"], "crossing_rail", "Stop behind the white line when red lights flash or barriers close.", "Railway tracks crossing road with blue car stopped behind line."),
    ("tram_stop_priority", [303, 305], ["GB.TRAM.PRIORITY"], "crossing_rail", "Do not overtake a tram on the passenger boarding side.", "Tram tracks in road with blue car holding back."),
    ("filtering_motorcyclists", [160, 211], ["GB.JCT.H3_CYCLISTS"], "overtake", "Check mirrors and blind spots for motorcycles filtering between lanes.", "Queued traffic with motorcycle lane gap and blue car."),
    ("emergency_vehicle_pull_left", [219], ["GB.EMG.LET_PASS"], "dual", "Pull left safely to let emergency vehicles with blue lights pass.", "Blue car pulling left while emergency vehicle passes on right."),
    ("reversing_check_all_round", [200, 202], ["GB.MAN.REVERSE"], "tjunction", "Look all around and check blind spots before and while reversing.", "Blue car positioned near side road checking around."),
    ("parallel_parking_with_traffic", [239, 248], ["GB.PARK.WITH_TRAFFIC"], "narrow", "Park facing the flow of traffic in marked bays.", "Blue car parked on left facing forward with traffic flow."),
    ("hill_parking_wheels", [252], ["GB.PARK.HILL"], "narrow", "Apply the handbrake and turn front wheels to the kerb on hills.", "Blue car parked close to left kerb."),
    ("advanced_stop_line_cycle_box", [178], ["GB.TL.ASL_STOP_LINE"], "cycle_box", "Stop behind the first white line so cyclists can wait ahead.", "Green cycle box ahead of stopped blue car at traffic lights."),
    ("double_white_solid_lines", [129], ["GB.OVT.DOUBLE_WHITE"], "double_line", "Do not cross or straddle a solid white line nearer your side.", "Two-lane road with double solid white centre lines."),
    ("hatched_markings_solid", [130], ["GB.POS.HATCHED_SOLID"], "double_line", "Do not enter hatched areas bordered by a solid white line.", "Road with amber/white hatched central strip and blue car."),
    ("merge_in_turn", [134], ["GB.POS.MERGE_IN_TURN"], "dual", "Use both lanes up to the merge point and take turns.", "Two lanes merging smoothly into one lane."),
    ("passing_horse_rider_10mph_2m", [215], ["GB.VRU.PASS_HORSE"], "overtake", "Pass horses at 10 mph or less with at least two metres space.", "Blue car giving wide clearance past rider on left."),
    ("smart_motorway_red_x", [258, 262], ["GB.MWY.RED_X"], "smart_mwy", "Never drive in a motorway lane closed by a red X signal.", "Three-lane motorway with red X lane closed and blue car left."),
    ("hard_shoulder_emergency_area", [269, 270], ["GB.MWY.HARD_SHOULDER"], "smart_mwy", "Use the hard shoulder or emergency area only in a breakdown.", "Motorway with amber emergency area on far left."),
    ("pedestrians_turning_h2", [170], ["GB.JCT.H2_PEDESTRIANS"], "tjunction", "Give way to pedestrians crossing the road you are turning into.", "Blue car yielding before turning into side road with crossing."),
    ("door_dutch_reach", [239], ["GB.HAZ.CAR_DOOR_OPENS"], "cycle_lane", "Open your door with your far hand and check for cyclists.", "Parked car beside green cycle lane with clearance margin."),
    ("country_road_passing_place", [155, 156], ["GB.POS.PASSING_PLACE"], "narrow", "Pull into a left passing place to let oncoming traffic pass.", "Single-track road with left passing bay and blue car."),
]

RULE_DIAGRAM_BY_NUMBER: dict[int, str] = {}
for _stem, _nums, _, _, _, _ in RULE_DIAGRAM_SPECS:
    for _n in _nums:
        RULE_DIAGRAM_BY_NUMBER.setdefault(_n, f"content/diagrams/rules/{_stem}.png")


def _draw_layout(c: DualCanvas, kind: str) -> None:
    s = c.size
    mid = s // 2
    rw = 220
    if kind in ("crossroads", "crossroads_turn", "box_junction"):
        c.rect(mid - rw // 2, 0, rw, s, ASPHALT)
        c.rect(0, mid - rw // 2, s, rw, ASPHALT)
        if kind == "box_junction":
            c.rect(mid - rw // 2 + 8, mid - rw // 2 + 8, rw - 16, rw - 16, AMBER)
            c.rect(mid - rw // 2 + 22, mid - rw // 2 + 22, rw - 44, rw - 44, ASPHALT)
        c.car(mid - 50, mid + 170, 48, 84, PLAYER_BLUE)
        if kind == "crossroads_turn":
            c.car(mid + 50, mid - 170, 48, 84, OTHER_GREY)
    elif kind == "tjunction":
        c.rect(0, mid - rw // 2, s, rw, ASPHALT)
        c.rect(mid - rw // 2, mid, rw, mid, ASPHALT)
        c.rect(mid - rw // 2, mid + rw // 2, rw // 2, 8, WHITE)
        c.car(mid - 50, mid + 180, 48, 84, PLAYER_BLUE)
        c.car(mid + 160, mid - 50, 84, 48, OTHER_GREY)
    elif kind in ("roundabout", "mini_roundabout"):
        c.rect(mid - 90, 0, 180, s, ASPHALT)
        c.rect(0, mid - 90, s, 180, ASPHALT)
        c.circle(mid, mid, 150, ASPHALT)
        c.circle(mid, mid, 60 if kind == "roundabout" else 34, GRASS if kind == "roundabout" else WHITE)
        c.car(mid - 45, mid + 210, 44, 78, PLAYER_BLUE)
    elif kind in ("zebra", "signals", "cycle_box"):
        c.rect(mid - 120, 0, 240, s, ASPHALT)
        if kind == "zebra":
            for xx in range(mid - 105, mid + 100, 32):
                c.rect(xx, mid - 30, 16, 60, WHITE)
        elif kind == "cycle_box":
            c.rect(mid - 115, mid - 60, 230, 75, CYCLE_GREEN)
            c.rect(mid - 115, mid + 20, 230, 8, WHITE)
        else:
            c.rect(mid - 115, mid - 12, 230, 10, WHITE)
            c.circle(mid + 135, mid - 10, 22, AMBER)
        c.car(mid - 55, mid + 140, 48, 84, PLAYER_BLUE)
    elif kind in ("bus_lane", "cycle_lane"):
        c.rect(mid - 150, 0, 300, s, ASPHALT)
        c.rect(mid - 150, 0, 95, s, BUS_RED if kind == "bus_lane" else CYCLE_GREEN)
        c.rect(mid - 55, 0, 8, s, WHITE)
        c.car(mid + 35, mid + 80, 48, 84, PLAYER_BLUE)
    elif kind in ("dual", "smart_mwy"):
        c.rect(mid - 170, 0, 340, s, ASPHALT)
        c.rect(mid - 12, 0, 24, s, GRASS if kind == "dual" else AMBER)
        if kind == "smart_mwy":
            c.rect(mid + 85, mid - 140, 60, 60, BUS_RED)
        c.car(mid - 90, mid + 100, 48, 84, PLAYER_BLUE)
    elif kind in ("slip_join", "slip_leave"):
        c.rect(mid - 80, 0, 240, s, ASPHALT)
        c.rect(mid - 200, mid - 60 if kind == "slip_join" else mid - 140, 130, 200, ASPHALT)
        c.car(mid - 140, mid + 40, 46, 80, PLAYER_BLUE)
    elif kind in ("gap_short", "gap_long"):
        c.rect(mid - 120, 0, 240, s, ASPHALT)
        c.car(mid - 50, mid - 180 if kind == "gap_long" else mid - 90, 48, 84, OTHER_GREY)
        c.car(mid - 50, mid + 180, 48, 84, PLAYER_BLUE)
    elif kind == "school":
        c.rect(mid - 120, 0, 240, s, ASPHALT)
        for yy in range(120, s - 120, 64):
            c.rect(mid - 115, yy, 14, 38, AMBER)
        c.car(mid - 45, mid + 80, 48, 84, PLAYER_BLUE)
    elif kind == "crossing_rail":
        c.rect(mid - 120, 0, 240, s, ASPHALT)
        c.rect(0, mid - 30, s, 12, DARK)
        c.rect(0, mid + 18, s, 12, DARK)
        c.car(mid - 50, mid + 160, 48, 84, PLAYER_BLUE)
    elif kind == "double_line":
        c.rect(mid - 130, 0, 260, s, ASPHALT)
        c.rect(mid - 10, 0, 6, s, WHITE)
        c.rect(mid + 4, 0, 6, s, WHITE)
        c.car(mid - 65, mid + 90, 48, 84, PLAYER_BLUE)
    else:  # overtake, narrow
        c.rect(mid - 120, 0, 240, s, ASPHALT)
        c.car(mid - 60, mid - 40, 44, 78, OTHER_GREY)
        c.car(mid + 20, mid + 120, 48, 84, PLAYER_BLUE)


def generate_rule_diagrams() -> list[dict[str, Any]]:
    RULES_DIAGRAM_DIR.mkdir(parents=True, exist_ok=True)
    manifest: list[dict[str, Any]] = []
    app_to_diagram: dict[str, str] = {}

    for stem, hc_nums, app_ids, kind, caption, alt in RULE_DIAGRAM_SPECS:
        c = DualCanvas(768)
        _draw_layout(c, kind)
        svg_path = RULES_DIAGRAM_DIR / f"{stem}.svg"
        png_path = RULES_DIAGRAM_DIR / f"{stem}.png"
        c.write(svg_path, png_path)
        rel_png = f"content/diagrams/rules/{stem}.png"
        for aid in app_ids:
            app_to_diagram[aid] = rel_png
        manifest.append(
            {
                "id": stem,
                "svg": f"content/diagrams/rules/{stem}.svg",
                "png": rel_png,
                "hcRules": hc_nums,
                "appRuleIds": app_ids,
                "caption": caption,
                "altText": alt,
            }
        )

    (RULES_DIAGRAM_DIR / "manifest.json").write_text(
        json.dumps({"schemaVersion": "0.1", "diagrams": manifest}, indent=2) + "\n",
        encoding="utf-8",
    )

    for exp_path in (EXPLAINERS_EN, EXPLAINERS_XA):
        if exp_path.is_file():
            doc = json.loads(exp_path.read_text(encoding="utf-8"))
            cards = doc.get("cards", {})
            for rid, diag in app_to_diagram.items():
                if rid in cards and isinstance(cards[rid], dict):
                    cards[rid]["diagram"] = diag
            exp_path.write_text(json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    return manifest


def main() -> None:
    m = generate_rule_diagrams()
    print(f"Generated {len(m)} rule diagrams in {RULES_DIAGRAM_DIR} and updated explainers.json.")


if __name__ == "__main__":
    main()
