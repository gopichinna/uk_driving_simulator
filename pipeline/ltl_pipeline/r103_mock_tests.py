# ruff: noqa: E501
"""Generate 4 new 50-question mock theory test sets (set-21 to set-24) with 30% picture questions (R103.2)."""

from __future__ import annotations

import json
from typing import Any

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT

TESTS_DIR = REPO_ROOT / "content" / "quizzes" / "gb" / "tests"
TESTS_XA_DIR = TESTS_DIR / "en-XA"
THEORY_DIR = REPO_ROOT / "content" / "theory"
RULES_JSON_PATH = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "rules.json"


def _norm(s: str) -> str:
    return " ".join(s.lower().split())


def _to_set_question(
    q: dict[str, Any], qid: str, valid_rules: set[str], target_ans: int
) -> dict[str, Any]:
    rule_ids = [r for r in q.get("ruleIds", []) if r in valid_rules]
    rule = rule_ids[0] if rule_ids else "GB.POS.KEEP_LEFT"
    opts = list(q["options"])
    cur_ans = int(q["answer"])
    if cur_ans != target_ans:
        opts[cur_ans], opts[target_ans] = opts[target_ans], opts[cur_ans]
        if "optionImages" in q and len(q["optionImages"]) == 4:
            oimgs = list(q["optionImages"])
            oimgs[cur_ans], oimgs[target_ans] = oimgs[target_ans], oimgs[cur_ans]
        else:
            oimgs = None
    else:
        oimgs = list(q["optionImages"]) if "optionImages" in q else None

    out: dict[str, Any] = {
        "id": qid,
        "rule": rule,
        "topic": q["topic"],
        "question": q["question"],
        "options": opts,
        "answer": target_ans,
        "explain": q["reason"],
        "hc_rule": str(q["hcRule"]),
        "difficulty": int(q.get("difficulty", 1)),
    }
    if "image" in q:
        out["image"] = q["image"]
    if oimgs is not None:
        out["optionImages"] = oimgs
    return out


def build_sets_21_to_24() -> list[str]:
    valid_rules = set(json.loads(RULES_JSON_PATH.read_text(encoding="utf-8"))["rules"].keys())

    used_stems: set[str] = set()
    used_images: set[str] = set()
    for n in range(1, 21):
        p = TESTS_DIR / f"set-{n:02d}.json"
        doc = json.loads(p.read_text(encoding="utf-8"))
        for q in doc["questions"]:
            used_stems.add(_norm(q["question"]))
            if "image" in q:
                used_images.add(q["image"])

    sign_pool: list[dict[str, Any]] = []
    rule_pool: list[dict[str, Any]] = []
    for fp in sorted(THEORY_DIR.glob("*.json")):
        doc = json.loads(fp.read_text(encoding="utf-8"))
        for q in doc["questions"]:
            stem = _norm(q["question"])
            if stem in used_stems:
                continue
            if fp.name.startswith("signs_"):
                if q.get("image") not in used_images:
                    sign_pool.append(q)
            else:
                rule_pool.append(q)

    # Prioritise what_to_do & picture_to_meaning sign questions first so 15 distinct images per set
    sign_pool.sort(key=lambda x: (0 if x.get("kind") != "meaning_to_picture" else 1, x["id"]))
    assert len(sign_pool) >= 60, f"Need >= 60 fresh sign questions, got {len(sign_pool)}"
    assert len(rule_pool) >= 140, f"Need >= 140 fresh rules questions, got {len(rule_pool)}"

    # Interleave rule_pool by topic so each 35-question slice has broad DVSA topic spread
    by_topic: dict[str, list[dict[str, Any]]] = {}
    for q in rule_pool:
        by_topic.setdefault(q["topic"], []).append(q)
    interleaved_rules: list[dict[str, Any]] = []
    topics_order = sorted(by_topic.keys())
    while any(by_topic[t] for t in topics_order):
        for t in topics_order:
            if by_topic[t]:
                interleaved_rules.append(by_topic[t].pop(0))

    TESTS_XA_DIR.mkdir(parents=True, exist_ok=True)
    written: list[str] = []
    s_idx = 0
    r_idx = 0

    for set_num in range(21, 25):
        questions: list[dict[str, Any]] = []
        set_imgs: set[str] = set()
        # 15 picture questions (30%)
        while len(questions) < 15 and s_idx < len(sign_pool):
            cand = sign_pool[s_idx]
            s_idx += 1
            if cand["image"] in set_imgs:
                continue
            set_imgs.add(cand["image"])
            qid = f"s{set_num}_q{len(questions) + 1:02d}"
            questions.append(_to_set_question(cand, qid, valid_rules, len(questions) % 4))
        # 35 rules questions (70%)
        while len(questions) < 50 and r_idx < len(interleaved_rules):
            cand = interleaved_rules[r_idx]
            r_idx += 1
            qid = f"s{set_num}_q{len(questions) + 1:02d}"
            questions.append(_to_set_question(cand, qid, valid_rules, len(questions) % 4))

        assert len(questions) == 50, f"set-{set_num} only got {len(questions)} questions"
        doc = {
            "theoryTestFormatVersion": "0.1",
            "id": f"gb-theory-set-{set_num}",
            "setNumber": set_num,
            "passMark": 43,
            "questionCount": 50,
            "timeLimitMinutes": 57,
            "questions": questions,
        }
        out_en = TESTS_DIR / f"set-{set_num:02d}.json"
        out_en.write_text(json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

        xa_doc = json.loads(json.dumps(doc))
        for q in xa_doc["questions"]:
            q["question"] = pseudolocalise(q["question"])
            q["options"] = [pseudolocalise(o) for o in q["options"]]
            q["explain"] = pseudolocalise(q["explain"])
        (TESTS_XA_DIR / out_en.name).write_text(
            json.dumps(xa_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
        )
        written.append(out_en.name)

    print(f"Generated {len(written)} sets: {written}")
    return written


if __name__ == "__main__":
    build_sets_21_to_24()
