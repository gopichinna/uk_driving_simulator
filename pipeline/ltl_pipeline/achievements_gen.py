# ruff: noqa: E501
"""Generate 30 achievements (en + en-XA) and 30 badge icons in content/ui/icons/achievements/ (R85.1)."""

from __future__ import annotations

import json
import struct
import zlib
from typing import Any

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT

OUT_JSON = REPO_ROOT / "content" / "progress" / "achievements.json"
OUT_XA_JSON = REPO_ROOT / "content" / "progress" / "en-XA" / "achievements.json"
ICONS_DIR = REPO_ROOT / "content" / "ui" / "icons" / "achievements"
SIZE = 128

JOB_COLOURS: dict[str, tuple[int, int, int]] = {
    "signs_and_markings": (29, 112, 184),
    "theory_and_hazards": (46, 125, 82),
    "virtual_driving_test": (212, 136, 15),
}

# (id, job, name, description_le_15_words, counter, threshold)
ACHIEVEMENTS: list[tuple[str, str, str, str, str, int]] = [
    # 1. Signs and markings (10)
    (
        "ach_first_sign_group",
        "signs_and_markings",
        "First Sign Group",
        "Finish your first themed sign quiz with confidence.",
        "sign_quizzes_passed",
        1,
    ),
    (
        "ach_ten_signs",
        "signs_and_markings",
        "Ten Signs Spotted",
        "Learn ten everyday UK signs and road markings.",
        "signs_learned",
        10,
    ),
    (
        "ach_fifty_signs",
        "signs_and_markings",
        "Fifty Signs Strong",
        "Master fifty Highway Code signs across town and country.",
        "signs_learned",
        50,
    ),
    (
        "ach_hundred_signs",
        "signs_and_markings",
        "Century of Signs",
        "Learn one hundred official UK signs and markings.",
        "signs_learned",
        100,
    ),
    (
        "ach_all_signs",
        "signs_and_markings",
        "Whole Sign Book",
        "Learn all three hundred and seven UK road signs.",
        "signs_learned",
        307,
    ),
    (
        "ach_five_sign_quizzes",
        "signs_and_markings",
        "Quiz Explorer",
        "Pass five different themed sign quizzes.",
        "sign_quizzes_passed",
        5,
    ),
    (
        "ach_fifteen_sign_quizzes",
        "signs_and_markings",
        "Halfway There",
        "Pass fifteen themed sign and marking quizzes.",
        "sign_quizzes_passed",
        15,
    ),
    (
        "ach_thirty_sign_quizzes",
        "signs_and_markings",
        "All Thirty Groups",
        "Pass every themed sign quiz from warnings to motorways.",
        "sign_quizzes_passed",
        30,
    ),
    (
        "ach_lookalike_pro",
        "signs_and_markings",
        "Sharp Eyes",
        "Clear twenty look-alike sign pairs without mixing them up.",
        "lookalikes_cleared",
        20,
    ),
    (
        "ach_roadside_spotter",
        "signs_and_markings",
        "Roadside Spotter",
        "Spot fifty real signs while driving in 3D.",
        "signs_seen_driving",
        50,
    ),
    # 2. Theory and hazard awareness (10)
    (
        "ach_first_theory_pass",
        "theory_and_hazards",
        "First Theory Pass",
        "Score forty-three or more on a mock theory test.",
        "theory_tests_passed",
        1,
    ),
    (
        "ach_five_theory_passes",
        "theory_and_hazards",
        "Steady Scholar",
        "Pass five full fifty-question mock theory tests.",
        "theory_tests_passed",
        5,
    ),
    (
        "ach_ten_theory_passes",
        "theory_and_hazards",
        "Theory Ready",
        "Pass ten mock theory tests across mixed topics.",
        "theory_tests_passed",
        10,
    ),
    (
        "ach_flash_starter",
        "theory_and_hazards",
        "Card Starter",
        "Mark twenty-five Highway Code flash-cards as known.",
        "flashcards_known",
        25,
    ),
    (
        "ach_flash_master",
        "theory_and_hazards",
        "Card Collector",
        "Mark one hundred Highway Code flash-cards as known.",
        "flashcards_known",
        100,
    ),
    (
        "ach_review_cleared",
        "theory_and_hazards",
        "Clean Slate",
        "Answer twenty-five due review questions correctly.",
        "theory_questions_reviewed",
        25,
    ),
    (
        "ach_first_hazard",
        "theory_and_hazards",
        "Early Spotter",
        "Finish your first 3D hazard awareness clip.",
        "hazard_clips_completed",
        1,
    ),
    (
        "ach_ten_hazards",
        "theory_and_hazards",
        "Hazard Habit",
        "Complete ten original 3D hazard awareness clips.",
        "hazard_clips_completed",
        10,
    ),
    (
        "ach_hazard_pass",
        "theory_and_hazards",
        "Hazard Pass Mark",
        "Score forty-four or more on a 14-clip hazard set.",
        "best_hazard_score",
        44,
    ),
    (
        "ach_hazard_sharp",
        "theory_and_hazards",
        "Keen Anticipation",
        "Score sixty or more on a 14-clip hazard set.",
        "best_hazard_score",
        60,
    ),
    # 3. Virtual driving test with a coach (10)
    (
        "ach_first_drive",
        "virtual_driving_test",
        "First Pull Away",
        "Complete your very first 3D driving lesson.",
        "lessons_completed",
        1,
    ),
    (
        "ach_five_three_stars",
        "virtual_driving_test",
        "Smooth Driver",
        "Earn three stars on five different driving lessons.",
        "lessons_three_stars",
        5,
    ),
    (
        "ach_twenty_three_stars",
        "virtual_driving_test",
        "Consistent Craft",
        "Earn three stars on twenty driving lessons.",
        "lessons_three_stars",
        20,
    ),
    (
        "ach_coach_light",
        "virtual_driving_test",
        "Growing Independent",
        "Earn enough clean approaches to fade coach to Light.",
        "coach_faded_light",
        1,
    ),
    (
        "ach_clean_estop",
        "virtual_driving_test",
        "Quick and Straight",
        "Complete three clean emergency stops under target distance.",
        "emergency_stops_clean",
        3,
    ),
    (
        "ach_smtm_ready",
        "virtual_driving_test",
        "Bonnet and Cabin",
        "Answer ten Show Me, Tell Me checks correctly.",
        "smtm_correct",
        10,
    ),
    (
        "ach_first_mock_pass",
        "virtual_driving_test",
        "Mock Test Pass",
        "Pass a virtual driving test with zero serious faults.",
        "clean_mock_tests",
        1,
    ),
    (
        "ach_three_mock_passes",
        "virtual_driving_test",
        "Test Centre Calm",
        "Pass three virtual driving tests on different UK maps.",
        "clean_mock_tests",
        3,
    ),
    (
        "ach_three_day_streak",
        "virtual_driving_test",
        "Three Days Running",
        "Practise UK road rules on three separate days.",
        "streak_days",
        3,
    ),
    (
        "ach_seven_day_streak",
        "virtual_driving_test",
        "Steady Week",
        "Build a calm seven-day practice habit.",
        "streak_days",
        7,
    ),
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

    ihdr = struct.pack("!IIBBBBB", w, h, 8, 6, 0, 0, 0)
    return (
        b"\x89PNG\r\n\x1a\n"
        + chunk(b"IHDR", ihdr)
        + chunk(b"IDAT", zlib.compress(bytes(raw), level=6))
        + chunk(b"IEND", b"")
    )


def _render_badge(idx: int, job: str, name: str) -> tuple[str, bytes]:
    r, g, b = JOB_COLOURS[job]
    hex_c = f"#{r:02x}{g:02x}{b:02x}"
    buf = bytearray((0, 0, 0, 0) * (SIZE * SIZE))
    cx = cy = SIZE // 2
    for y in range(SIZE):
        dy = y - cy
        for x in range(SIZE):
            dx = x - cx
            d2 = dx * dx + dy * dy
            if d2 <= 54 * 54:
                px = (y * SIZE + x) * 4
                if d2 >= 46 * 46:
                    buf[px : px + 4] = bytes((255, 255, 255, 255))
                elif d2 <= 22 * 22 and (idx % 3 == 0):
                    buf[px : px + 4] = bytes((255, 255, 255, 255))
                else:
                    buf[px : px + 4] = bytes((r, g, b, 255))

    initials = "".join(w[0] for w in name.split()[:2]).upper()
    svg = (
        f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 128 128" width="128" height="128">\n'
        f'  <circle cx="64" cy="64" r="54" fill="{hex_c}" stroke="#ffffff" stroke-width="6"/>\n'
        f'  <text x="64" y="74" text-anchor="middle" font-family="sans-serif" font-size="32" font-weight="700" fill="#ffffff">{initials}</text>\n'
        f"</svg>\n"
    )
    return svg, _encode_rgba_png(buf)


def generate_achievements() -> dict[str, Any]:
    """Write achievements.json, en-XA mirror, and 30 SVG+PNG badge icons."""
    OUT_JSON.parent.mkdir(parents=True, exist_ok=True)
    OUT_XA_JSON.parent.mkdir(parents=True, exist_ok=True)
    ICONS_DIR.mkdir(parents=True, exist_ok=True)

    items = []
    for idx, (aid, job, name, desc, counter, threshold) in enumerate(ACHIEVEMENTS):
        assert len(desc.split()) <= 15, f"{aid} description > 15 words"
        svg_txt, png_bytes = _render_badge(idx, job, name)
        (ICONS_DIR / f"{aid}.svg").write_text(svg_txt, encoding="utf-8")
        (ICONS_DIR / f"{aid}.png").write_bytes(png_bytes)
        items.append(
            {
                "id": aid,
                "job": job,
                "name": name,
                "description": desc,
                "icon": f"content/ui/icons/achievements/{aid}.png",
                "criteria": {"counter": counter, "min": threshold},
            }
        )

    doc = {"achievementsFormatVersion": "0.1", "country": "GB", "achievements": items}
    OUT_JSON.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")

    xa_doc = {
        **doc,
        "achievements": [
            {
                **it,
                "name": pseudolocalise(it["name"]),
                "description": pseudolocalise(it["description"]),
            }
            for it in items
        ],
    }
    OUT_XA_JSON.write_text(
        json.dumps(xa_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    return doc


def main() -> None:
    doc = generate_achievements()
    print(f"Generated {len(doc['achievements'])} achievements and 60 icon files.")


if __name__ == "__main__":
    main()
