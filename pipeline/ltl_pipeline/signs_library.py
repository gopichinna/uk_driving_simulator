# ruff: noqa: E501
"""Generate GB full signs catalogue (R78.1), themed sign groups (R78.2), and sign question bank (R78.3)."""

from __future__ import annotations

import hashlib
import html
import json
import subprocess
import tempfile
from pathlib import Path
from typing import Any

import yaml

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT
from ltl_pipeline.signs_data import OGL_SOURCE, SIGN_GROUPS, SignDef
from ltl_pipeline.signs_defs_part1 import SIGNS_PART_1
from ltl_pipeline.signs_defs_part2 import SIGNS_PART_2

ALL_SIGNS: list[SignDef] = SIGNS_PART_1 + SIGNS_PART_2
SIGNS_DIR = REPO_ROOT / "content" / "countries" / "gb" / "signs"
SIGNS_YAML = REPO_ROOT / "content" / "countries" / "gb" / "signs.yaml"
SIGNS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
SIGN_GROUPS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "sign_groups.json"
THEORY_DIR = REPO_ROOT / "content" / "theory"
THEORY_XA_DIR = THEORY_DIR / "en-XA"

# Official UK traffic sign palette
RED = "#D4351C"
BLUE = "#005EA5"
GREEN = "#006853"
BROWN = "#7A4924"
YELLOW = "#FFD200"
AMBER = "#F5A623"
ORANGE = "#F47738"
DARK = "#1D1D1B"
WHITE = "#FFFFFF"
GREY_BORDER = "#888888"


def _svg_text_lines(label: str, cx: float, cy: float, size: float, fill: str) -> str:
    lines = label.split("\n")
    if len(lines) == 1:
        return (
            f'<text x="{cx}" y="{cy}" text-anchor="middle" dominant-baseline="central" '
            f'font-family="Arial,Helvetica,sans-serif" font-weight="700" '
            f'font-size="{size}" fill="{fill}">{html.escape(lines[0])}</text>'
        )
    dy = size * 1.15
    start_y = cy - (len(lines) - 1) * dy / 2.0
    parts = []
    for idx, line in enumerate(lines):
        parts.append(
            f'<text x="{cx}" y="{start_y + idx * dy:.1f}" text-anchor="middle" '
            f'dominant-baseline="central" font-family="Arial,Helvetica,sans-serif" '
            f'font-weight="700" font-size="{size}" fill="{fill}">{html.escape(line)}</text>'
        )
    return "\n  ".join(parts)


def render_sign_svg(s: SignDef) -> str:
    """Create a clean 128x128 vector SVG for a sign, marking, or signal."""
    svg_kind, label = s[15], s[16]
    header = '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 128 128">'
    footer = "</svg>\n"

    if svg_kind == "tri":
        body = (
            f'<polygon points="64,12 118,108 10,108" fill="{WHITE}" '
            f'stroke="{RED}" stroke-width="11" stroke-linejoin="round"/>\n  '
            + _svg_text_lines(label.replace("_", " ")[:12], 64, 78, 12 if len(label) > 5 else 18, DARK)
        )
    elif svg_kind == "tri_orange":
        body = (
            f'<polygon points="64,12 118,108 10,108" fill="{ORANGE}" '
            f'stroke="{RED}" stroke-width="10" stroke-linejoin="round"/>\n  '
            + _svg_text_lines(label, 64, 78, 13, DARK)
        )
    elif svg_kind == "inv_tri":
        body = (
            f'<polygon points="10,20 118,20 64,114" fill="{WHITE}" '
            f'stroke="{RED}" stroke-width="11" stroke-linejoin="round"/>\n  '
            + _svg_text_lines(label, 64, 48, 14, DARK)
        )
    elif svg_kind == "octagon":
        body = (
            f'<polygon points="42,10 86,10 118,42 118,86 86,118 42,118 10,86 10,42" '
            f'fill="{RED}" stroke="{WHITE}" stroke-width="4"/>\n  '
            + _svg_text_lines(label, 64, 64, 24, WHITE)
        )
    elif svg_kind == "circle_red":
        body = (
            f'<circle cx="64" cy="64" r="52" fill="{WHITE}" stroke="{RED}" stroke-width="12"/>\n  '
            + (_svg_text_lines(label.replace("_", " ")[:11], 64, 64, 28 if len(label) <= 3 else 13, DARK) if label else "")
        )
    elif svg_kind == "circle_red_slash":
        body = (
            f'<circle cx="64" cy="64" r="52" fill="{WHITE}" stroke="{RED}" stroke-width="12"/>\n  '
            + _svg_text_lines(label.replace("_", " "), 64, 64, 14, DARK)
            + f'\n  <line x1="28" y1="28" x2="100" y2="100" stroke="{RED}" stroke-width="10"/>'
        )
    elif svg_kind == "circle_red_solid":
        body = (
            f'<circle cx="64" cy="64" r="54" fill="{RED}"/>\n  '
            f'<rect x="22" y="54" width="84" height="20" rx="2" fill="{WHITE}"/>'
        )
    elif svg_kind == "circle_red_blue":
        extra = (
            f'<line x1="28" y1="28" x2="100" y2="100" stroke="{RED}" stroke-width="10"/>'
            if label == "slash"
            else f'<line x1="28" y1="28" x2="100" y2="100" stroke="{RED}" stroke-width="10"/>'
            f'<line x1="100" y1="28" x2="28" y2="100" stroke="{RED}" stroke-width="10"/>'
        )
        body = f'<circle cx="64" cy="64" r="52" fill="{BLUE}" stroke="{RED}" stroke-width="12"/>\n  {extra}'
    elif svg_kind == "circle_white":
        body = (
            f'<circle cx="64" cy="64" r="52" fill="{WHITE}" stroke="{DARK}" stroke-width="6"/>\n  '
            f'<line x1="28" y1="100" x2="100" y2="28" stroke="{DARK}" stroke-width="18"/>'
        )
    elif svg_kind == "circle_grey":
        body = (
            f'<circle cx="64" cy="64" r="52" fill="{WHITE}" stroke="{GREY_BORDER}" stroke-width="6"/>\n  '
            f'<line x1="28" y1="100" x2="100" y2="28" stroke="{GREY_BORDER}" stroke-width="12"/>\n  '
            + _svg_text_lines("END", 64, 64, 16, DARK)
        )
    elif svg_kind == "circle_blue":
        body = (
            f'<circle cx="64" cy="64" r="54" fill="{BLUE}"/>\n  '
            + _svg_text_lines(label.replace("_", " ")[:11], 64, 64, 24 if len(label) <= 3 else 13, WHITE)
        )
    elif svg_kind == "circle_yellow":
        body = (
            f'<circle cx="64" cy="64" r="52" fill="{YELLOW}" stroke="{RED}" stroke-width="10"/>\n  '
            + _svg_text_lines(label, 64, 64, 15, DARK)
        )
    elif svg_kind == "cross_red":
        body = (
            f'<line x1="22" y1="22" x2="106" y2="106" stroke="{RED}" stroke-width="18" stroke-linecap="round"/>\n  '
            f'<line x1="106" y1="22" x2="22" y2="106" stroke="{RED}" stroke-width="18" stroke-linecap="round"/>'
        )
    elif svg_kind in ("rect_blue", "rect_green", "rect_brown", "rect_red", "rect_orange"):
        bg = {
            "rect_blue": BLUE,
            "rect_green": GREEN,
            "rect_brown": BROWN,
            "rect_red": RED,
            "rect_orange": ORANGE,
        }[svg_kind]
        body = (
            f'<rect x="10" y="22" width="108" height="84" rx="8" fill="{bg}" '
            f'stroke="{WHITE}" stroke-width="4"/>\n  '
            + _svg_text_lines(label.replace("_", " "), 64, 64, 14 if len(label) > 4 else 24, WHITE)
        )
    elif svg_kind in ("rect_white", "rect_grey", "rect_yellow", "plate_white", "plate_yellow", "plate_white_red", "plate_white_green", "plate_yellow_red"):
        bg_map = {
            "rect_white": WHITE,
            "rect_grey": "#E6E6E6",
            "rect_yellow": YELLOW,
            "plate_white": WHITE,
            "plate_yellow": YELLOW,
            "plate_white_red": WHITE,
            "plate_white_green": WHITE,
            "plate_yellow_red": YELLOW,
        }
        stroke_map = {
            "plate_white_red": RED,
            "plate_white_green": GREEN,
            "plate_yellow_red": RED,
        }
        bg = bg_map[svg_kind]
        stroke = stroke_map.get(svg_kind, DARK)
        fg = RED if svg_kind == "plate_white_red" else (GREEN if svg_kind == "plate_white_green" else DARK)
        y, h = (32, 64) if svg_kind.startswith("plate_") else (22, 84)
        body = (
            f'<rect x="10" y="{y}" width="108" height="{h}" rx="6" fill="{bg}" '
            f'stroke="{stroke}" stroke-width="5"/>\n  '
            + _svg_text_lines(label, 64, 64, 28 if len(label) == 1 else 13, fg)
        )
    elif svg_kind == "rect_chevron":
        body = (
            f'<rect x="10" y="34" width="108" height="60" rx="4" fill="{DARK}" stroke="{WHITE}" stroke-width="3"/>\n  '
            f'<polygon points="48,38 30,64 48,90 62,90 44,64 62,38" fill="{WHITE}"/>\n  '
            f'<polygon points="84,38 66,64 84,90 98,90 80,64 98,38" fill="{WHITE}"/>'
        )
    elif svg_kind.startswith("signal") or svg_kind == "matrix":
        body = (
            f'<rect x="20" y="14" width="88" height="100" rx="10" fill="{DARK}" '
            f'stroke="{GREY_BORDER}" stroke-width="4"/>\n  '
            + _svg_text_lines(label.replace("_", " "), 64, 64, 14, AMBER if "AMBER" in label or svg_kind == "matrix" else (RED if "RED" in label else GREEN))
        )
    elif svg_kind == "beacon":
        col = {"AMBER": AMBER, "BLUE": BLUE, "GREEN": GREEN}.get(label, AMBER)
        body = (
            f'<rect x="44" y="88" width="40" height="18" rx="3" fill="{DARK}"/>\n  '
            f'<path d="M46,88 L46,56 A18,18 0 0,1 82,56 L82,88 Z" fill="{col}" stroke="{DARK}" stroke-width="3"/>'
        )
    elif svg_kind == "officer":
        body = (
            f'<circle cx="64" cy="34" r="14" fill="{BLUE}" stroke="{DARK}" stroke-width="3"/>\n  '
            f'<rect x="46" y="50" width="36" height="44" rx="6" fill="{BLUE}" stroke="{DARK}" stroke-width="3"/>\n  '
            + _svg_text_lines(label.replace("_", " "), 64, 110, 10, DARK)
        )
    else:  # road markings
        line_col = YELLOW if "yellow" in svg_kind or "box" in svg_kind else (RED if "red" in svg_kind else WHITE)
        body = (
            '<rect x="8" y="14" width="112" height="100" rx="6" fill="#3B3F46"/>\n  '
            f'<line x1="18" y1="64" x2="110" y2="64" stroke="{line_col}" stroke-width="8"/>\n  '
            + _svg_text_lines(label, 64, 34, 11, WHITE)
        )

    return header + "\n  " + body + "\n" + footer


def render_pngs_from_svgs(svg_paths: list[Path]) -> None:
    """Batch-render SVGs to 512x512 transparent RGBA PNGs using macOS qlmanage."""
    if not svg_paths:
        return
    with tempfile.TemporaryDirectory() as tmpdir:
        tmp = Path(tmpdir)
        chunk_size = 50
        for i in range(0, len(svg_paths), chunk_size):
            chunk = svg_paths[i : i + chunk_size]
            subprocess.run(
                ["qlmanage", "-t", "-s", "256", "-o", str(tmp), *[str(p) for p in chunk]],
                check=True,
                stdout=subprocess.DEVNULL,
                stderr=subprocess.DEVNULL,
            )
        for svg_path in svg_paths:
            rendered = tmp / f"{svg_path.name}.png"
            target = svg_path.with_suffix(".png")
            if rendered.is_file():
                target.write_bytes(rendered.read_bytes())


def validate_catalogue() -> None:
    """Verify uniqueness, group coverage, ruleIds, confusedWith, and word limits."""
    rules_data = yaml.safe_load((REPO_ROOT / "content" / "countries" / "gb" / "rules.yaml").read_text(encoding="utf-8"))
    valid_rules = {r["id"] for r in rules_data["rules"]}
    by_id: dict[str, SignDef] = {}
    for s in ALL_SIGNS:
        sid = s[0]
        assert sid not in by_id, f"Duplicate sign id: {sid}"
        by_id[sid] = s

    seen_in_groups: dict[str, str] = {}
    for gid, _title, _summary, _diff, sids in SIGN_GROUPS:
        assert 4 <= len(sids) <= 16, f"Group {gid} size {len(sids)} out of range"
        for sid in sids:
            assert sid in by_id, f"Group {gid} references unknown sign {sid}"
            assert sid not in seen_in_groups, f"Sign {sid} in multiple groups: {seen_in_groups[sid]} and {gid}"
            seen_in_groups[sid] = gid

    missing = set(by_id) - set(seen_in_groups)
    assert not missing, f"Signs missing from groups: {sorted(missing)}"

    for s in ALL_SIGNS:
        sid, _slug, _name, _tsrgd, _cat, _sub, _shape, _col, diff, _hc, _sec, meaning, what_to_do, rel_rules, confused, _k, _lbl = s
        assert 1 <= diff <= 3
        assert len(meaning.split()) <= 25, f"{sid} meaning too long: {len(meaning.split())} words"
        assert len(what_to_do.split()) <= 20, f"{sid} whatToDo too long: {len(what_to_do.split())} words"
        for rid in rel_rules:
            assert rid in valid_rules, f"{sid} unknown rule {rid}"
        assert 1 <= len(confused) <= 20, f"{sid} confusedWith must have 1-20 items"
        for cid in confused:
            assert cid in by_id and cid != sid, f"{sid} invalid confusedWith {cid}"


def _build_question_bank(by_id: dict[str, SignDef]) -> list[tuple[str, dict[str, Any]]]:
    """Generate 30 theory files (2 questions per sign = 614 total, 14-24 per file)."""
    files: list[tuple[str, dict[str, Any]]] = []
    for gid, title, _summary, _diff, sids in SIGN_GROUPS:
        questions: list[dict[str, Any]] = []
        for idx, sid in enumerate(sids):
            s = by_id[sid]
            slug, name, hc_rule, meaning, rel_rules, confused = s[1], s[2], s[9], s[11], s[13], s[14]
            img_path = f"content/countries/gb/signs/{slug}.png"
            # Deterministic balanced answer slot 0..3
            h = int(hashlib.md5(sid.encode("utf-8")).hexdigest(), 16)
            ans_p2m = (h + idx) % 4
            ans_m2p = (h + idx + 2) % 4

            # 1. Picture to meaning (4 text options)
            distractor_meanings = [by_id[c][11] for c in confused[:3]]
            opts_p2m = distractor_meanings[:]
            opts_p2m.insert(ans_p2m, meaning)
            questions.append(
                {
                    "id": f"sign_{slug}_p2m",
                    "kind": "picture_to_meaning",
                    "question": f"What does this traffic sign or marking ({name}) mean?",
                    "image": img_path,
                    "options": opts_p2m,
                    "answer": ans_p2m,
                    "reason": f"{hc_rule}: {s[12]}",
                    "ruleIds": rel_rules,
                    "hcRule": hc_rule,
                    "difficulty": s[8],
                    "topic": "traffic_signs",
                }
            )

            # 2. Meaning to picture (4 short names + optionImages from confusedWith)
            opts_m2p_ids = list(confused[:3])
            opts_m2p_ids.insert(ans_m2p, sid)
            questions.append(
                {
                    "id": f"sign_{slug}_m2p",
                    "kind": "meaning_to_picture",
                    "question": f"Which sign matches this? {meaning}",
                    "image": img_path,
                    "options": [by_id[o][2] for o in opts_m2p_ids],
                    "optionImages": [f"{by_id[o][1]}.png" for o in opts_m2p_ids],
                    "answer": ans_m2p,
                    "reason": f"{hc_rule}: {name}. {s[12]}",
                    "ruleIds": rel_rules,
                    "hcRule": hc_rule,
                    "difficulty": s[8],
                    "topic": "traffic_signs",
                }
            )

        topic_id = f"signs_{gid}"
        doc = {
            "theoryTopicFormatVersion": "0.1",
            "id": topic_id,
            "title": f"Signs: {title}",
            "questions": questions,
        }
        files.append((f"{topic_id}.json", doc))
    return files


def build_all() -> None:
    """Validate and write signs.yaml, SVGs, 512px PNGs, sign_groups.json, and theory files."""
    validate_catalogue()
    SIGNS_DIR.mkdir(parents=True, exist_ok=True)
    THEORY_DIR.mkdir(parents=True, exist_ok=True)
    THEORY_XA_DIR.mkdir(parents=True, exist_ok=True)

    by_id = {s[0]: s for s in ALL_SIGNS}
    svg_paths: list[Path] = []
    signs_yaml_rows: list[dict[str, Any]] = []

    for s in ALL_SIGNS:
        sid, slug, name, tsrgd, cat, sub, shape, col, diff, hc_rule, hc_sec, meaning, what_to_do, rel_rules, confused, _k, _lbl = s
        svg_path = SIGNS_DIR / f"{slug}.svg"
        if not svg_path.is_file():
            svg_path.write_text(render_sign_svg(s), encoding="utf-8")
        svg_paths.append(svg_path)
        signs_yaml_rows.append(
            {
                "id": sid,
                "name": name,
                "tsrgdDiagram": tsrgd,
                "category": cat,
                "subcategory": sub,
                "meaning": meaning,
                "whatToDo": what_to_do,
                "hcRule": hc_rule,
                "hcSection": hc_sec,
                "shape": shape,
                "colour": col,
                "confusedWith": confused,
                "difficulty": diff,
                "relatedRules": rel_rules,
                "sourceUrl": hc_sec,
                "image": f"content/countries/gb/signs/{slug}.png",
                "svg": f"content/countries/gb/signs/{slug}.svg",
                "imageSource": OGL_SOURCE,
            }
        )

    render_pngs_from_svgs(svg_paths)

    yaml_doc = {
        "signsFormatVersion": "0.1",
        "country": "GB",
        "licence": {
            "status": "verified",
            "name": "Open Government Licence v3.0 (Crown copyright)",
            "url": "https://www.gov.uk/guidance/traffic-sign-images",
            "notes": (
                "DfT road traffic sign images and TSRGD diagrams are Crown copyright and "
                "reusable under the Open Government Licence v3.0. Reproductions must be "
                "accurate, not misleading, and not used as manufacturing templates."
            ),
        },
        "signs": signs_yaml_rows,
    }
    SIGNS_YAML.write_text(yaml.safe_dump(yaml_doc, sort_keys=False, allow_unicode=True), encoding="utf-8")

    # R78.1b: Game data contract signs.json with filename-only image field
    json_signs = [{**row, "image": Path(row["image"]).name} for row in signs_yaml_rows]
    SIGNS_JSON.write_text(json.dumps({"signs": json_signs}, indent=2) + "\n", encoding="utf-8")

    groups_doc = {
        "signGroupsFormatVersion": "0.1",
        "country": "GB",
        "groups": [
            {
                "id": gid,
                "title": title,
                "summary": summary,
                "difficulty": diff,
                "signs": sids,
            }
            for gid, title, summary, diff, sids in SIGN_GROUPS
        ],
    }
    SIGN_GROUPS_JSON.write_text(json.dumps(groups_doc, indent=2) + "\n", encoding="utf-8")

    q_files = _build_question_bank(by_id)
    for fname, doc in q_files:
        (THEORY_DIR / fname).write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")
        xa_doc = {
            **doc,
            "title": pseudolocalise(doc["title"]),
            "questions": [
                {
                    **q,
                    "question": pseudolocalise(q["question"]),
                    "options": [pseudolocalise(o) for o in q["options"]],
                    "reason": pseudolocalise(q["reason"]),
                }
                for q in doc["questions"]
            ],
        }
        (THEORY_XA_DIR / fname).write_text(json.dumps(xa_doc, indent=2) + "\n", encoding="utf-8")

    total_q = sum(len(d["questions"]) for _, d in q_files)
    print(f"Generated {len(ALL_SIGNS)} signs, {len(SIGN_GROUPS)} groups, {len(q_files)} theory files ({total_q} questions).")


if __name__ == "__main__":
    build_all()
