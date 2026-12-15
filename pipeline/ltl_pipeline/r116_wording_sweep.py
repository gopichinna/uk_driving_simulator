# ruff: noqa: E501
"""R116.1: Punctuation, capitalisation, and grammar sweep across all theory & quiz files."""

from __future__ import annotations

import json
import re
from typing import Any

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT

POOL_PATH = REPO_ROOT / "content" / "quizzes" / "gb" / "pool.json"
POOL_XA_PATH = REPO_ROOT / "content" / "quizzes" / "gb" / "pool.en-XA.json"
MOCK_DIR = REPO_ROOT / "content" / "quizzes" / "gb" / "mock"
MOCK_XA_DIR = MOCK_DIR / "en-XA"
LESSON_QUIZ_DIR = REPO_ROOT / "content" / "lessons" / "gb" / "quiz"
SIGN_STUDY_PATH = REPO_ROOT / "content" / "countries" / "gb" / "sign_study_path.json"
SIGN_STUDY_XA_PATH = REPO_ROOT / "content" / "countries" / "gb" / "sign_study_path.en-XA.json"
SWEEP_REPORT_PATH = REPO_ROOT / "docs" / "specs" / "wording-sweep.md"

MID_DOT_RE = re.compile(r"\.\s+[A-Z].*\?$")
DBL_WORD_RE = re.compile(r"\b([a-z]+)\s+\1\b", re.IGNORECASE)
KEEP_CAPS = (
    "UK", "GB", "DVLA", "DVSA", "MOT", "ABS", "ASL", "MSM", "HGV", "PCV",
    "SOS", "LED", "EU", "I", "H1", "H2", "H3", "Rule", "Highway", "Red",
    "Give", "Stop", "Box", "Zebra", "Pelican", "Puffin", "Toucan", "Pegasus",
    "Wales", "Scotland", "England", "London", "M54", "A", "B", "C", "D",
)


def _lower_first_unless_proper(s: str) -> str:
    if not s:
        return s
    first_word = s.split()[0].rstrip(".,:?!")
    if first_word in KEEP_CAPS or first_word.isupper():
        return s
    return s[0].lower() + s[1:]


def clean_stem(stem: str) -> str:
    s = re.sub(r"\s+", " ", stem.strip())
    s = re.sub(r"\s+([?.!,;:])", r"\1", s)
    s = DBL_WORD_RE.sub(r"\1", s)

    # Fix "Which sign matches this? Lane ..." -> "Which sign matches this: lane ...?"
    if s.startswith("Which sign matches this? "):
        rest = s[len("Which sign matches this? ") :].rstrip(".")
        s = f"Which sign matches this: {_lower_first_unless_proper(rest)}?"

    # Fix trailing ":" stems into proper questions ending in "?"
    if s.endswith(":"):
        body = s[:-1].strip()
        if body.lower().endswith(" mean"):
            s = f"What does {body[:-5].strip().lower()} mean?"
        elif body.lower().endswith(" is"):
            s = f"How is {body[:-3].strip().lower()} classified?"
        else:
            s = f"{body}?"

    # Fix mid-stem ". [A-Z]" before "?"
    while True:
        m = re.search(r"\.\s+([A-Z])", s)
        if not m or m.start() >= len(s) - 2:
            break
        before = s[: m.start()].rstrip()
        after = s[m.start() + 1 :].lstrip()
        sep = "," if before.lower().startswith(("if ", "when ", "what ", "which ", "as ", "while ", "before ", "after ", "unless ")) else ":"
        s = f"{before}{sep} {_lower_first_unless_proper(after)}"

    # Ensure question ends with "?"
    if not s.endswith("?"):
        s = s.rstrip(".!") + "?"

    if s and s[0].islower():
        s = s[0].upper() + s[1:]
    return s


def clean_text(text: str) -> str:
    t = re.sub(r"\s+", " ", text.strip())
    t = re.sub(r"\s+([?.!,;:])", r"\1", t)
    t = DBL_WORD_RE.sub(r"\1", t)
    if t and t[0].islower():
        t = t[0].upper() + t[1:]
    return t


def clean_options(opts: list[str]) -> list[str]:
    cleaned = [re.sub(r"\s+([?.!,;:])", r"\1", re.sub(r"\s+", " ", o.strip())) for o in opts]
    alpha_opts = [o for o in cleaned if o and o[0].isalpha()]
    caps = [o[0].isupper() for o in alpha_opts]
    if any(caps) and not all(caps):
        cleaned = [
            o[0].upper() + o[1:] if (o and o[0].isalpha()) else o
            for o in cleaned
        ]
    return cleaned


def sweep_question(q: dict[str, Any]) -> bool:
    changed = False
    new_stem = clean_stem(q["question"])
    if new_stem != q["question"]:
        q["question"] = new_stem
        changed = True

    new_opts = clean_options(q["options"])
    if new_opts != q["options"]:
        q["options"] = new_opts
        changed = True

    for key in ("explain", "explanation", "hint"):
        if key in q and isinstance(q[key], str):
            nt = clean_text(q[key])
            if nt != q[key]:
                q[key] = nt
                changed = True
    return changed


def count_issues(qs: list[dict[str, Any]]) -> dict[str, int]:
    mid_dot = no_q = dbl = stray = opt_case = 0
    for q in qs:
        st = q["question"]
        if MID_DOT_RE.search(st):
            mid_dot += 1
        if not st.endswith("?"):
            no_q += 1
        for t in [st, *q["options"], q.get("explain", q.get("explanation", "")), q.get("hint", "")]:
            if DBL_WORD_RE.search(t):
                dbl += 1
            if "  " in t or " ?" in t or " ." in t or " ," in t:
                stray += 1
        caps = [o[0].isupper() for o in q["options"] if o and o[0].isalpha()]
        if any(caps) and not all(caps):
            opt_case += 1
    return {"mid_dot": mid_dot, "no_q": no_q, "dbl": dbl, "stray": stray, "opt_case": opt_case}


def run_sweep() -> dict[str, dict[str, dict[str, int]]]:
    stats: dict[str, dict[str, dict[str, int]]] = {}

    # 1. pool.json (+ en-XA)
    pool_doc = json.loads(POOL_PATH.read_text(encoding="utf-8"))
    pool_xa = json.loads(POOL_XA_PATH.read_text(encoding="utf-8"))
    before_pool = count_issues(pool_doc["questions"])
    for q, qx in zip(pool_doc["questions"], pool_xa["questions"]):
        if sweep_question(q):
            qx["question"] = pseudolocalise(q["question"])
            qx["options"] = [pseudolocalise(o) for o in q["options"]]
            qx["explain"] = pseudolocalise(q["explain"])
            qx["hint"] = pseudolocalise(q["hint"])
    POOL_PATH.write_text(json.dumps(pool_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    POOL_XA_PATH.write_text(json.dumps(pool_xa, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    stats["pool.json"] = {"before": before_pool, "after": count_issues(pool_doc["questions"])}

    # 2. Lesson quizzes
    l_all_before = []
    l_all_after = []
    for p in sorted(LESSON_QUIZ_DIR.glob("gb-*.json")):
        d = json.loads(p.read_text(encoding="utf-8"))
        l_all_before.extend(d["questions"])
    before_l = count_issues(l_all_before)
    for p in sorted(LESSON_QUIZ_DIR.glob("gb-*.json")):
        d = json.loads(p.read_text(encoding="utf-8"))
        changed = False
        for q in d["questions"]:
            if sweep_question(q):
                changed = True
        if changed:
            p.write_text(json.dumps(d, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
        l_all_after.extend(d["questions"])
    stats["lesson_quizzes"] = {"before": before_l, "after": count_issues(l_all_after)}

    # 3. Mock tests (+ en-XA)
    m_before, m_after = [], []
    for i in range(1, 21):
        p = MOCK_DIR / f"mock-{i:02d}.json"
        px = MOCK_XA_DIR / f"mock-{i:02d}.json"
        d = json.loads(p.read_text(encoding="utf-8"))
        dx = json.loads(px.read_text(encoding="utf-8"))
        m_before.extend(d["questions"])
        changed = False
        for q, qx in zip(d["questions"], dx["questions"]):
            if sweep_question(q):
                qx["question"] = pseudolocalise(q["question"])
                qx["options"] = [pseudolocalise(o) for o in q["options"]]
                qx["explain"] = pseudolocalise(q["explain"])
                qx["hint"] = pseudolocalise(q["hint"])
                changed = True
        if changed:
            p.write_text(json.dumps(d, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
            px.write_text(json.dumps(dx, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
        m_after.extend(d["questions"])
    stats["mock_tests"] = {"before": count_issues(m_before), "after": count_issues(m_after)}

    # 4. Sign study path (+ en-XA)
    sp = json.loads(SIGN_STUDY_PATH.read_text(encoding="utf-8"))
    spx = json.loads(SIGN_STUDY_XA_PATH.read_text(encoding="utf-8"))
    s_before = [q for g in sp["groups"] for q in g["quiz"]]
    for g, gx in zip(sp["groups"], spx["groups"]):
        for q, qx in zip(g["quiz"], gx["quiz"]):
            if sweep_question(q):
                qx["question"] = pseudolocalise(q["question"])
                qx["options"] = [pseudolocalise(o) for o in q["options"]]
                qx["explain"] = pseudolocalise(q["explain"])
                qx["hint"] = pseudolocalise(q["hint"])
    SIGN_STUDY_PATH.write_text(json.dumps(sp, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    SIGN_STUDY_XA_PATH.write_text(json.dumps(spx, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    s_after = [q for g in sp["groups"] for q in g["quiz"]]
    stats["sign_study_path"] = {"before": count_issues(s_before), "after": count_issues(s_after)}

    # Write docs/specs/wording-sweep.md
    lines = [
        "# Wording & Punctuation Sweep (R116.1)",
        "",
        "| Scope | Mid-stem `. [A-Z]` (before -> after) | Missing `?` (before -> after) | Doubled words | Stray spaces | Option case mismatch |",
        "|---|---|---|---|---|---|",
    ]
    for name, st in stats.items():
        b, a = st["before"], st["after"]
        lines.append(
            f"| `{name}` | {b['mid_dot']} -> {a['mid_dot']} | {b['no_q']} -> {a['no_q']} | "
            f"{b['dbl']} -> {a['dbl']} | {b['stray']} -> {a['stray']} | {b['opt_case']} -> {a['opt_case']} |"
        )
    lines.append("")
    SWEEP_REPORT_PATH.write_text("\n".join(lines), encoding="utf-8")
    return stats


if __name__ == "__main__":
    res = run_sweep()
    print(json.dumps(res, indent=2))
