# ruff: noqa: E501
"""Generate 5 mock theory test sets (set-16 to set-20) + en-XA mirrors (R91.5)."""

from __future__ import annotations

import json
import re
from pathlib import Path
from typing import Any

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT

TESTS_DIR = REPO_ROOT / "content" / "quizzes" / "gb" / "tests"
TESTS_XA_DIR = TESTS_DIR / "en-XA"
THEORY_DIR = REPO_ROOT / "content" / "theory"
NON_QUIZ = {"knowledge_cards.json", "sign_order.json", "fault_to_study.json", "stopping_distances_slider.json"}


def _norm(text: str) -> str:
    return re.sub(r"\s+", " ", text.strip().lower())


def generate_sets_16_to_20() -> list[Path]:
    used_prompts: set[str] = set()
    for fp in sorted(TESTS_DIR.glob("set-*.json")):
        if int(fp.stem.split("-")[1]) <= 15:
            doc = json.loads(fp.read_text(encoding="utf-8"))
            for q in doc.get("questions", []):
                used_prompts.add(_norm(q.get("question", "")))

    sign_pool: list[dict[str, Any]] = []
    text_pool: list[dict[str, Any]] = []
    for fp in sorted(THEORY_DIR.glob("*.json")):
        if fp.name in NON_QUIZ:
            continue
        doc = json.loads(fp.read_text(encoding="utf-8"))
        for q in doc.get("questions", []):
            np = _norm(q.get("question", ""))
            if not np or np in used_prompts:
                continue
            used_prompts.add(np)
            item = {
                "id": q["id"],
                "rule": (q.get("ruleIds") or ["GB.POS.KEEP_LEFT"])[0],
                "topic": q.get("topic", "rules_of_the_road"),
                "question": q["question"],
                "options": q["options"],
                "answer": q["answer"],
                "explain": q["reason"],
                "hc_rule": str(q.get("hcRule", "109")),
                "difficulty": int(q.get("difficulty", 1)),
            }
            if q.get("image"):
                item["image"] = q["image"]
            if q.get("optionImages"):
                item["optionImages"] = q["optionImages"]
            if fp.name.startswith("signs_"):
                sign_pool.append(item)
            else:
                text_pool.append(item)

    TESTS_XA_DIR.mkdir(parents=True, exist_ok=True)
    written: list[Path] = []
    s_idx = 0
    t_idx = 0
    for set_num in range(16, 21):
        chosen: list[dict[str, Any]] = []
        # 12 picture/sign questions (~24%) + 38 non-sign questions = 50
        for _ in range(12):
            if s_idx < len(sign_pool):
                chosen.append(dict(sign_pool[s_idx]))
                s_idx += 1
        while len(chosen) < 50 and t_idx < len(text_pool):
            chosen.append(dict(text_pool[t_idx]))
            t_idx += 1
        while len(chosen) < 50 and s_idx < len(sign_pool):
            chosen.append(dict(sign_pool[s_idx]))
            s_idx += 1

        # Enforce 40/40/20 difficulty mix (20 d1, 20 d2, 10 d3)
        for i, q in enumerate(chosen):
            q["id"] = f"s{set_num}_q{i + 1:02d}"
            q["difficulty"] = 1 if i < 20 else (2 if i < 40 else 3)

        doc = {
            "theoryTestFormatVersion": "0.1",
            "id": f"gb-theory-set-{set_num:02d}",
            "setNumber": set_num,
            "passMark": 43,
            "questionCount": 50,
            "timeLimitMinutes": 57,
            "questions": chosen,
        }
        out_en = TESTS_DIR / f"set-{set_num:02d}.json"
        out_en.write_text(json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

        xa_doc = dict(doc)
        xa_doc["questions"] = [
            {
                **q,
                "question": pseudolocalise(q["question"]),
                "options": [pseudolocalise(o) for o in q["options"]],
                "explain": pseudolocalise(q["explain"]),
            }
            for q in chosen
        ]
        out_xa = TESTS_XA_DIR / f"set-{set_num:02d}.json"
        out_xa.write_text(json.dumps(xa_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
        written.append(out_en)

    return written


def main() -> None:
    res = generate_sets_16_to_20()
    print(f"Generated {len(res)} mock theory sets (set-16..set-20) + en-XA mirrors.")


if __name__ == "__main__":
    main()
