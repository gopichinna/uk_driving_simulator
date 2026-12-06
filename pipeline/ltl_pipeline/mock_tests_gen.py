# ruff: noqa: E501
"""Generate mock theory tests set-11 to set-15 and en-XA mirrors (R81.3)."""

from __future__ import annotations

import json
from collections import Counter
from pathlib import Path
from typing import Any

from ltl_pipeline.mock_tests_data import MOCK_TEXT_BANK
from ltl_pipeline.pseudolocale import pseudolocalise

REPO_ROOT = Path(__file__).resolve().parents[2]
TESTS_DIR = REPO_ROOT / "content" / "quizzes" / "gb" / "tests"
TESTS_XA_DIR = TESTS_DIR / "en-XA"
THEORY_DIR = REPO_ROOT / "content" / "theory"
SIGNS_PATH = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"

# 12 picture questions per set, split by topic to complete the 50-question target spread:
PICTURE_TOPIC_PLAN: list[str] = [
    "road_and_traffic_signs",
    "road_and_traffic_signs",
    "road_and_traffic_signs",
    "road_and_traffic_signs",
    "road_and_traffic_signs",
    "hazard_awareness",
    "hazard_awareness",
    "rules_of_the_road",
    "rules_of_the_road",
    "motorway_rules",
    "vulnerable_road_users",
    "other_types_of_vehicle",
]


def _pick_sign_pools(signs_list: list[dict[str, Any]]) -> dict[str, list[dict[str, Any]]]:
    """Group real signs from signs.json into topic pools."""
    pools: dict[str, list[dict[str, Any]]] = {
        "hazard_awareness": [],
        "rules_of_the_road": [],
        "motorway_rules": [],
        "vulnerable_road_users": [],
        "other_types_of_vehicle": [],
        "road_and_traffic_signs": [],
    }
    for s in signs_list:
        blob = f"{s.get('id', '')} {s.get('name', '')} {s.get('category', '')} {s.get('subcategory', '')} {s.get('meaning', '')}".lower()
        if "motorway" in blob or "hard shoulder" in blob:
            pools["motorway_rules"].append(s)
        elif any(
            k in blob
            for k in ("pedestrian", "cyclist", "cycle", "zebra", "school", "horse", "children")
        ):
            pools["vulnerable_road_users"].append(s)
        elif any(
            k in blob
            for k in ("bus", "tram", "goods vehicle", "lorry", "height", "weight", "length")
        ):
            pools["other_types_of_vehicle"].append(s)
        elif s.get("category") == "warning":
            pools["hazard_awareness"].append(s)
        elif s.get("category") in ("regulatory", "road_markings"):
            pools["rules_of_the_road"].append(s)
        else:
            pools["road_and_traffic_signs"].append(s)
    # Fallback so every pool has plenty of signs
    for k in pools:
        if len(pools[k]) < 15:
            pools[k].extend(s for s in signs_list if s not in pools[k])
    return pools


def _rotate_options(
    options: list[str],
    ans_idx: int,
    target_idx: int,
    opt_images: list[str] | None = None,
) -> tuple[list[str], int, list[str] | None]:
    n = len(options)
    shift = (target_idx - ans_idx) % n
    new_opts = options[n - shift :] + options[: n - shift]
    new_imgs = opt_images[n - shift :] + opt_images[: n - shift] if opt_images is not None else None
    return new_opts, target_idx, new_imgs


def _build_picture_question(
    sign: dict[str, Any],
    distractors: list[dict[str, Any]],
    topic: str,
    diff: int,
    set_num: int,
    q_idx: int,
) -> dict[str, Any]:
    is_m2p = q_idx % 2 == 1
    if is_m2p:
        stem = f"Mock test {set_num}: Which traffic sign shows '{sign['meaning']}'?"
        opts = [sign["name"]] + [d["name"] for d in distractors[:3]]
        opt_imgs = [sign["image"]] + [d["image"] for d in distractors[:3]]
        rot_opts, new_ans, rot_imgs = _rotate_options(opts, 0, (set_num + q_idx) % 4, opt_imgs)
        q_obj: dict[str, Any] = {
            "id": f"m{set_num}_pic_{q_idx + 1:02d}",
            "rule": (sign.get("relatedRules") or ["GB.SIGN.GENERAL"])[0],
            "topic": topic,
            "question": stem,
            "image": f"content/countries/gb/signs/{sign['image']}",
            "options": rot_opts,
            "optionImages": rot_imgs,
            "answer": new_ans,
            "explain": f"{sign.get('hcRule', 'Highway Code')}: {sign['name']} — {sign['whatToDo']}",
            "hc_rule": str(sign.get("hcRule", "")).replace("Rule ", "") or "109",
            "difficulty": diff,
        }
    else:
        stem = f"Mock test {set_num}: What instruction or warning does this sign ({sign['name']}) give?"
        opts = [sign["whatToDo"]] + [d["whatToDo"] for d in distractors[:3]]
        rot_opts, new_ans, _ = _rotate_options(opts, 0, (set_num + q_idx) % 4)
        q_obj = {
            "id": f"m{set_num}_pic_{q_idx + 1:02d}",
            "rule": (sign.get("relatedRules") or ["GB.SIGN.GENERAL"])[0],
            "topic": topic,
            "question": stem,
            "image": f"content/countries/gb/signs/{sign['image']}",
            "options": rot_opts,
            "answer": new_ans,
            "explain": f"{sign.get('hcRule', 'Highway Code')}: {sign['name']} — {sign['meaning']}",
            "hc_rule": str(sign.get("hcRule", "")).replace("Rule ", "") or "109",
            "difficulty": diff,
        }
    return q_obj


def build_mock_tests() -> list[Path]:
    """Generate set-11..set-15 and en-XA mirrors."""
    TESTS_XA_DIR.mkdir(parents=True, exist_ok=True)
    signs_doc = json.loads(SIGNS_PATH.read_text(encoding="utf-8"))
    signs_list: list[dict[str, Any]] = signs_doc["signs"]
    topic_pools = _pick_sign_pools(signs_list)
    used_sign_ids: set[str] = set()

    # Pre-split MOCK_TEXT_BANK across 5 sets
    # Each topic has 5*N items; assign item i to set (i % 5)
    written: list[Path] = []
    for set_idx in range(5):
        set_num = 11 + set_idx
        questions: list[dict[str, Any]] = []
        # 1. Pull 38 text questions for this set
        for topic, rows in MOCK_TEXT_BANK.items():
            per_set = len(rows) // 5
            chunk = rows[set_idx * per_set : (set_idx + 1) * per_set]
            for j, (diff, hc_rule, rule_id, stem, opts, ans, explain) in enumerate(chunk):
                target_ans = (len(questions) + set_idx) % 4
                rot_opts, new_ans, _ = _rotate_options(opts, ans, target_ans)
                questions.append(
                    {
                        "id": f"m{set_num}_{topic[:4]}_{j + 1:02d}",
                        "rule": rule_id,
                        "topic": topic,
                        "question": stem,
                        "options": rot_opts,
                        "answer": new_ans,
                        "explain": explain,
                        "hc_rule": hc_rule,
                        "difficulty": diff,
                    }
                )

        # Compute remaining difficulty budget to hit exact 20 / 20 / 10
        d_counts = Counter(q["difficulty"] for q in questions)
        diff_pool = (
            [1] * max(0, 20 - d_counts[1])
            + [2] * max(0, 20 - d_counts[2])
            + [3] * max(0, 10 - d_counts[3])
        )
        while len(diff_pool) < len(PICTURE_TOPIC_PLAN):
            diff_pool.append(2)

        # 2. Add 12 picture questions (unique sign across all 60)
        for p_idx, topic in enumerate(PICTURE_TOPIC_PLAN):
            pool = topic_pools[topic]
            sign = next((s for s in pool if s["id"] not in used_sign_ids), None)
            if sign is None:
                sign = next(s for s in signs_list if s["id"] not in used_sign_ids)
            used_sign_ids.add(sign["id"])

            # 3 distractors from other signs with distinct whatToDo/name
            distractors = [
                s
                for s in signs_list
                if s["id"] != sign["id"]
                and s["name"] != sign["name"]
                and s["whatToDo"] != sign["whatToDo"]
            ]
            # Pick 3 spread across list
            step = max(1, len(distractors) // 7)
            chosen_d = [distractors[(p_idx * 11 + k * step) % len(distractors)] for k in range(3)]
            questions.append(
                _build_picture_question(
                    sign=sign,
                    distractors=chosen_d,
                    topic=topic,
                    diff=diff_pool[p_idx],
                    set_num=set_num,
                    q_idx=p_idx,
                )
            )

        # Final answer balance pass across all 50 questions
        for idx, q in enumerate(questions):
            target = idx % 4
            if q["answer"] != target:
                rot_opts, new_ans, rot_imgs = _rotate_options(
                    q["options"], q["answer"], target, q.get("optionImages")
                )
                q["options"] = rot_opts
                q["answer"] = new_ans
                if rot_imgs is not None:
                    q["optionImages"] = rot_imgs

        payload = {
            "theoryTestFormatVersion": "0.1",
            "id": f"gb-theory-set-{set_num}",
            "setNumber": set_num,
            "passMark": 43,
            "questionCount": 50,
            "timeLimitMinutes": 57,
            "questions": questions,
        }
        out_path = TESTS_DIR / f"set-{set_num}.json"
        out_path.write_text(
            json.dumps(payload, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
        )
        written.append(out_path)

        xa_payload = {
            **payload,
            "questions": [
                {
                    **q,
                    "question": pseudolocalise(q["question"]),
                    "options": [pseudolocalise(o) for o in q["options"]],
                    "explain": pseudolocalise(q["explain"]),
                }
                for q in questions
            ],
        }
        xa_path = TESTS_XA_DIR / f"set-{set_num}.json"
        xa_path.write_text(
            json.dumps(xa_payload, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
        )
        written.append(xa_path)

    return written


def main() -> None:
    files = build_mock_tests()
    print(f"Wrote {len(files)} mock test & en-XA files (set-11..set-15).")


if __name__ == "__main__":
    main()
