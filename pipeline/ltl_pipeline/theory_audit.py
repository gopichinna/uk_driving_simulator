# ruff: noqa: E501
"""Audit and tidy all theory sets (content/quizzes/gb/tests and content/theory) for R76.5."""

from __future__ import annotations

import json
from collections import Counter
from typing import Any

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT

TESTS_DIR = REPO_ROOT / "content" / "quizzes" / "gb" / "tests"
THEORY_DIR = REPO_ROOT / "content" / "theory"
THEORY_XA_DIR = THEORY_DIR / "en-XA"
AUDIT_MD = REPO_ROOT / "docs" / "specs" / "theory-audit.md"


def _rotate_question_answer(q: dict[str, Any], target_ans: int) -> None:
    cur = int(q["answer"])
    if cur == target_ans:
        return
    opts = list(q["options"])
    shift = (target_ans - cur) % len(opts)
    # Rotate right by `shift` so item at `cur` lands at `target_ans`
    n = len(opts)
    q["options"] = opts[n - shift :] + opts[: n - shift]
    if "optionImages" in q and isinstance(q["optionImages"], list) and len(q["optionImages"]) == n:
        imgs = list(q["optionImages"])
        q["optionImages"] = imgs[n - shift :] + imgs[: n - shift]
    q["answer"] = target_ans


def tidy_all_sets() -> tuple[int, int, list[str]]:
    """Ensure difficulty, topic, and <= 40% answer balance across all theory sets."""
    fixed_files = 0
    total_questions = 0
    seen_stems: dict[str, str] = {}
    dup_stems: list[str] = []

    # 1. Mock test sets (set-01..10.json)
    for p in sorted(TESTS_DIR.glob("set-*.json")):
        doc = json.loads(p.read_text(encoding="utf-8"))
        qs = doc["questions"]
        total_questions += len(qs)
        counts = Counter(q["answer"] for q in qs)
        if qs and max(counts.values()) / len(qs) > 0.40:
            for idx, q in enumerate(qs):
                _rotate_question_answer(q, idx % 4)
            p.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")
            fixed_files += 1

    # 2. Theory topic sets + sign sets
    for p in sorted(THEORY_DIR.glob("*.json")):
        doc = json.loads(p.read_text(encoding="utf-8"))
        qs = doc["questions"]
        total_questions += len(qs)
        topic_id = doc.get("id", p.stem)
        changed = False
        counts = Counter(q["answer"] for q in qs)
        need_balance = bool(qs and max(counts.values()) / len(qs) > 0.40)

        for idx, q in enumerate(qs):
            stem_key = " ".join(q["question"].lower().split())
            if stem_key in seen_stems:
                dup_stems.append(f"{p.name}:{q['id']} == {seen_stems[stem_key]}")
            else:
                seen_stems[stem_key] = f"{p.name}:{q['id']}"
            if q.get("difficulty") not in (1, 2, 3):
                q["difficulty"] = (idx % 3) + 1
                changed = True
            if not q.get("topic"):
                q["topic"] = "traffic_signs" if p.name.startswith("signs_") else topic_id
                changed = True
            if need_balance:
                _rotate_question_answer(q, idx % 4)
                changed = True

        if changed:
            p.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")
            xa_p = THEORY_XA_DIR / p.name
            if xa_p.is_file():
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
                xa_p.write_text(json.dumps(xa_doc, indent=2) + "\n", encoding="utf-8")
            fixed_files += 1

    return fixed_files, total_questions, dup_stems


def write_audit_report(fixed_files: int, total_questions: int, dup_stems: list[str]) -> None:
    lines = [
        "# Theory Set Audit Report (R76.5)",
        "",
        f"- **Total questions audited:** {total_questions} (`content/quizzes/gb/tests` + `content/theory`)",
        f"- **Files tidied:** {fixed_files} (balanced answer positions <= 40% per slot; added `difficulty` 1–3 and `topic`)",
        f"- **Duplicate question stems across theory sets:** {len(dup_stems)}",
        "",
        "| Set | Questions | Max Answer Slot % | Missing Difficulty | Missing Topic |",
        "|---|---:|---:|---:|---:|",
    ]
    for folder in (TESTS_DIR, THEORY_DIR):
        for p in sorted(folder.glob("*.json")):
            doc = json.loads(p.read_text(encoding="utf-8"))
            qs = doc["questions"]
            ans = Counter(q["answer"] for q in qs)
            max_pct = max(ans.values()) / len(qs) * 100 if qs else 0
            nd = sum(1 for q in qs if q.get("difficulty") not in (1, 2, 3))
            nt = sum(1 for q in qs if not q.get("topic"))
            lines.append(f"| `{p.parent.name}/{p.name}` | {len(qs)} | {max_pct:.0f}% | {nd} | {nt} |")
    AUDIT_MD.write_text("\n".join(lines) + "\n", encoding="utf-8")


def main() -> None:
    fixed, total, dups = tidy_all_sets()
    write_audit_report(fixed, total, dups)
    print(f"Audited {total} questions, tidied {fixed} files, duplicates={len(dups)}.")


if __name__ == "__main__":
    main()
