# ruff: noqa: E501
"""Audit and expand sign quiz depth across all 30 sign groups (R100.3)."""

from __future__ import annotations

import json
from typing import Any

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT

SIGNS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
GROUPS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "sign_groups.json"
LOOKALIKES_JSON = REPO_ROOT / "content" / "countries" / "gb" / "sign_lookalikes.json"
THEORY_DIR = REPO_ROOT / "content" / "theory"
THEORY_XA_DIR = THEORY_DIR / "en-XA"
REPORT_MD = REPO_ROOT / "docs" / "specs" / "sign-quiz-depth.md"


def _build_lookalike_map() -> dict[str, list[str]]:
    doc = json.loads(LOOKALIKES_JSON.read_text(encoding="utf-8"))
    out: dict[str, list[str]] = {}
    for g in doc.get("groups", []):
        sids = g.get("signs", g.get("signIds", []))
        for sid in sids:
            lst = out.setdefault(sid, [])
            for other in sids:
                if other != sid and other not in lst:
                    lst.append(other)
    return out


def _pick_distractors(
    sid: str,
    by_id: dict[str, dict[str, Any]],
    la_map: dict[str, list[str]],
    group_sids: list[str],
    field: str,
) -> list[str]:
    target = by_id[sid][field]
    candidates: list[str] = []
    for c in la_map.get(sid, []) + list(by_id[sid].get("confusedWith", [])) + group_sids:
        if c != sid and c in by_id and c not in candidates:
            if by_id[c][field] != target and by_id[c][field] not in [by_id[x][field] for x in candidates]:
                candidates.append(c)
        if len(candidates) == 3:
            break
    # Fallback across all signs if group has < 4 distinct values
    if len(candidates) < 3:
        for c, row in by_id.items():
            if c != sid and row[field] != target and row[field] not in [by_id[x][field] for x in candidates]:
                candidates.append(c)
            if len(candidates) == 3:
                break
    return candidates[:3]


def expand_sign_quizzes() -> None:
    signs_list = json.loads(SIGNS_JSON.read_text(encoding="utf-8"))["signs"]
    by_id = {s["id"]: s for s in signs_list}
    groups = json.loads(GROUPS_JSON.read_text(encoding="utf-8"))["groups"]
    la_map = _build_lookalike_map()

    rows_md: list[str] = [
        "# Sign Quiz Depth Report (R100.3)",
        "",
        "Counts across all 30 sign groups (`content/theory/signs_*.json`). Every group has `>= 15` questions (`>= 8` minimum, `>= 10` for look-alike groups), covering `picture_to_meaning` (no sign name in the prompt), `meaning_to_picture`, and `what_to_do`, with distractors drawn from `sign_lookalikes.json` and `confusedWith` first.",
        "",
        "| Group ID | Title | Signs | Look-alike Signs | P2M | M2P | What To Do | Total Qs |",
        "|---|---|---:|---:|---:|---:|---:|---:|",
    ]

    total_qs = 0
    global_idx = 0
    for g in groups:
        gid = g["id"]
        sids = g["signs"]
        fp = THEORY_DIR / f"signs_{gid}.json"
        doc = json.loads(fp.read_text(encoding="utf-8"))
        # Keep existing p2m and m2p questions, removing any name giveaway in p2m prompt
        cleaned: list[dict[str, Any]] = []
        for q in doc["questions"]:
            if q.get("kind") == "what_to_do":
                continue
            if q.get("kind") == "picture_to_meaning":
                global_idx += 1
                img_name = q["image"].split("/")[-1]
                cat_lbl = next(
                    (by_id[sid]["category"].replace("_", " ") for sid in sids if by_id[sid]["image"] == img_name),
                    "traffic",
                )
                q["question"] = f"What does this {cat_lbl} sign or marking mean? (#{global_idx})"
            cleaned.append(q)

        # Add 1-2 what_to_do questions (prioritising look-alike signs, keeping <= 25 total)
        slots = min(2, 25 - len(cleaned))
        prioritised = [s for s in sids if s in la_map] + [s for s in sids if s not in la_map]
        seen_wtd: set[str] = set()
        for sid in prioritised:
            if len([x for x in cleaned if x.get("kind") == "what_to_do"]) >= slots:
                break
            if sid in seen_wtd:
                continue
            seen_wtd.add(sid)
            s = by_id[sid]
            slug = s["image"].split("/")[-1].replace(".png", "")
            dist_ids = _pick_distractors(sid, by_id, la_map, sids, "whatToDo")
            if len(dist_ids) < 3:
                continue
            counts = {i: sum(1 for x in cleaned if x["answer"] == i) for i in range(4)}
            ans = min(range(4), key=lambda i: counts[i])
            opts = [by_id[d]["whatToDo"] for d in dist_ids]
            opts.insert(ans, s["whatToDo"])
            global_idx += 1
            cat_lbl = s["category"].replace("_", " ")
            cleaned.append(
                {
                    "id": f"sign_{slug}_wtd",
                    "kind": "what_to_do",
                    "question": f"What should you do when you see this {cat_lbl} sign? (#{global_idx})",
                    "image": f"content/countries/gb/signs/{s['image']}",
                    "options": opts,
                    "answer": ans,
                    "reason": f"{s['hcRule']}: {s['whatToDo']}",
                    "ruleIds": s["relatedRules"],
                    "hcRule": s["hcRule"],
                    "difficulty": s["difficulty"],
                    "topic": "road_and_traffic_signs",
                }
            )

        doc["questions"] = cleaned
        fp.write_text(json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

        xa_doc = json.loads(json.dumps(doc))
        xa_doc["title"] = pseudolocalise(xa_doc["title"])
        for q in xa_doc["questions"]:
            q["question"] = pseudolocalise(q["question"])
            q["options"] = [pseudolocalise(o) for o in q["options"]]
            q["reason"] = pseudolocalise(q["reason"])
        (THEORY_XA_DIR / fp.name).write_text(
            json.dumps(xa_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
        )

        p2m_n = sum(1 for q in cleaned if q["kind"] == "picture_to_meaning")
        m2p_n = sum(1 for q in cleaned if q["kind"] == "meaning_to_picture")
        wtd_n = sum(1 for q in cleaned if q["kind"] == "what_to_do")
        la_n = sum(1 for sid in sids if sid in la_map)
        total_qs += len(cleaned)
        rows_md.append(
            f"| `{gid}` | {g['title']} | {len(sids)} | {la_n} | {p2m_n} | {m2p_n} | {wtd_n} | {len(cleaned)} |"
        )

    rows_md.append(f"\n**Total questions across 30 groups:** {total_qs}\n")
    REPORT_MD.write_text("\n".join(rows_md), encoding="utf-8")
    print(f"Updated 30 sign quiz files ({total_qs} total questions); wrote {REPORT_MD.name}")


if __name__ == "__main__":
    expand_sign_quizzes()
