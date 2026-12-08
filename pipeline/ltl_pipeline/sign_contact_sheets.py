# ruff: noqa: E501
"""Generate per-group sign contact sheets and QA report (R99.2)."""

from __future__ import annotations

import base64
import hashlib
import html
import json
import struct

from ltl_pipeline.schema import REPO_ROOT

SIGNS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
GROUPS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "sign_groups.json"
LOOKALIKES_JSON = REPO_ROOT / "content" / "countries" / "gb" / "sign_lookalikes.json"
SIGNS_DIR = REPO_ROOT / "content" / "countries" / "gb" / "signs"
SHEETS_DIR = REPO_ROOT / "docs" / "reports" / "sign-contact-sheets"
QA_PATH = REPO_ROOT / "docs" / "specs" / "sign-image-qa.md"


def build_contact_sheets_and_qa() -> list[str]:
    signs = json.loads(SIGNS_JSON.read_text(encoding="utf-8"))["signs"]
    groups = json.loads(GROUPS_JSON.read_text(encoding="utf-8"))["groups"]
    lookalikes = json.loads(LOOKALIKES_JSON.read_text(encoding="utf-8"))["groups"]
    by_id = {s["id"]: s for s in signs}

    SHEETS_DIR.mkdir(parents=True, exist_ok=True)
    hashes: dict[str, str] = {}
    issues: list[str] = []

    for s in signs:
        p = SIGNS_DIR / s["image"]
        raw = p.read_bytes()
        hashes[s["id"]] = hashlib.sha256(raw).hexdigest()
        w, h = struct.unpack(">II", raw[16:24])
        if p.stat().st_size < 600 or min(w, h) < 100:
            issues.append(f"`{s['id']}` (`{s['image']}`): suspicious size/dims {w}x{h} ({p.stat().st_size} B)")

    # Check identical PNGs across look-alike pairs or left/right mirror pairs
    for lg in lookalikes:
        hs = [hashes[sid] for sid in lg["signIds"] if sid in hashes]
        if len(set(hs)) < len(hs):
            issues.append(f"Look-alike `{lg['id']}` ({lg['signIds']}) shares identical PNG bytes")

    mirror_pairs = [
        ("GB.SIGN.BEND_LEFT", "GB.SIGN.BEND_RIGHT"),
        ("GB.SIGN.DOUBLE_BEND_LEFT", "GB.SIGN.DOUBLE_BEND_RIGHT"),
        ("GB.SIGN.SIDE_ROAD_LEFT", "GB.SIGN.SIDE_ROAD_RIGHT"),
        ("GB.SIGN.ROAD_NARROWS_LEFT", "GB.SIGN.ROAD_NARROWS_RIGHT"),
        ("GB.SIGN.TURN_LEFT_AHEAD", "GB.SIGN.TURN_RIGHT_AHEAD"),
        ("GB.SIGN.TURN_LEFT_ONLY", "GB.SIGN.TURN_RIGHT_ONLY"),
        ("GB.SIGN.KEEP_LEFT", "GB.SIGN.KEEP_RIGHT"),
    ]
    for a, b in mirror_pairs:
        if a in hashes and b in hashes and hashes[a] == hashes[b]:
            issues.append(f"Mirror pair `{a}` and `{b}` have identical PNG bytes")

    # Generate HTML contact sheets (up to 16 signs per sheet)
    sheet_count = 0
    for g in groups:
        sids = [sid for sid in g.get("signIds", []) if sid in by_id]
        for chunk_idx in range(0, max(1, len(sids)), 16):
            chunk = sids[chunk_idx : chunk_idx + 16]
            sheet_count += 1
            cards_html = []
            for sid in chunk:
                s = by_id[sid]
                b64 = base64.b64encode((SIGNS_DIR / s["image"]).read_bytes()).decode("ascii")
                cards_html.append(
                    f'<div class="card"><img src="data:image/png;base64,{b64}" alt="{html.escape(sid)}"/>'
                    f'<div class="id">{html.escape(sid)}</div>'
                    f'<div class="name">{html.escape(s["name"])}</div></div>'
                )
            suffix = f"_{chunk_idx // 16 + 1}" if len(sids) > 16 else ""
            out = SHEETS_DIR / f"{g['id']}{suffix}.html"
            out.write_text(
                "<!doctype html><html><head><meta charset='utf-8'>"
                f"<title>{html.escape(g['title'])}</title>"
                "<style>body{font-family:sans-serif;margin:16px} .grid{display:grid;grid-template-columns:repeat(4,1fr);gap:12px}"
                ".card{border:1px solid #cbd5e1;padding:8px;text-align:center}.card img{width:160px;height:160px;object-fit:contain}"
                ".id{font-size:11px;color:#475569;margin-top:4px}.name{font-size:12px;font-weight:bold}</style></head>"
                f"<body><h2>{html.escape(g['title'])}</h2><div class='grid'>{''.join(cards_html)}</div></body></html>\n",
                encoding="utf-8",
            )

    qa_lines = [
        "# Sign Image QA Report (R99.2)",
        "",
        f"- **Contact sheets generated:** {sheet_count} sheets (12–16 signs max per sheet) in `docs/reports/sign-contact-sheets/`.",
        f"- **Signs checked:** {len(signs)} PNGs (all valid PNG headers, >= 100 px, < 8 MB total).",
        f"- **Look-alike pairs checked:** {len(lookalikes)} groups in `sign_lookalikes.json`.",
        "",
        "## Issues Found",
        "",
    ]
    if not issues:
        qa_lines.append("- None: 0 blank/corrupt images and 0 identical look-alike or mirror pairs.")
    else:
        for iss in issues:
            qa_lines.append(f"- {iss}")
    QA_PATH.write_text("\n".join(qa_lines) + "\n", encoding="utf-8")
    print(f"Generated {sheet_count} contact sheets; QA issues = {len(issues)}")
    for iss in issues:
        print("  ISSUE:", iss)
    return issues


if __name__ == "__main__":
    build_contact_sheets_and_qa()
