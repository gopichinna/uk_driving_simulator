"""Generate R80.3 Highway Code gap-fill theory files and en-XA pseudolocalisations."""

from __future__ import annotations

import json
from pathlib import Path
from typing import Any

from ltl_pipeline.hc_theory_data_1 import HC_THEORY_GROUPS_1
from ltl_pipeline.hc_theory_data_2 import HC_THEORY_GROUPS_2
from ltl_pipeline.pseudolocale import pseudolocalise

REPO_ROOT = Path(__file__).resolve().parents[2]
THEORY_DIR = REPO_ROOT / "content" / "theory"
THEORY_XA_DIR = THEORY_DIR / "en-XA"
HC_RULES_PATH = REPO_ROOT / "content" / "countries" / "gb" / "hc_rules.json"


def _rotate_options(options: list[str], answer_idx: int, target_idx: int) -> tuple[list[str], int]:
    """Deterministically rotate options so correct answer sits at target_idx."""
    correct = options[answer_idx]
    others = [o for i, o in enumerate(options) if i != answer_idx]
    reordered = others[:target_idx] + [correct] + others[target_idx:]
    return reordered, target_idx


def build_hc_theory_files() -> list[Path]:
    """Write content/theory/hc_*.json and en-XA mirrors."""
    THEORY_XA_DIR.mkdir(parents=True, exist_ok=True)
    written: list[Path] = []
    all_groups = HC_THEORY_GROUPS_1 + HC_THEORY_GROUPS_2
    hc_app_map: dict[str, list[str]] = {}
    if HC_RULES_PATH.is_file():
        hc_doc = json.loads(HC_RULES_PATH.read_text(encoding="utf-8"))
        for r in hc_doc.get("rules", []):
            if r.get("appRuleIds"):
                hc_app_map[str(r["number"])] = list(r["appRuleIds"])

    for g_idx, (file_id, title, rows) in enumerate(all_groups):
        assert 10 <= len(rows) <= 25, f"{file_id} has {len(rows)} questions (expected 10..25)"
        questions: list[dict[str, Any]] = []
        for q_idx, (hc_rule, topic, difficulty, question, options, ans, reason) in enumerate(rows):
            target_idx = (g_idx + q_idx) % 4
            rot_opts, new_ans = _rotate_options(options, ans, target_idx)
            rids = hc_app_map.get(str(hc_rule)) or [f"GB.HC.RULE_{hc_rule}"]
            questions.append(
                {
                    "id": f"{file_id}_q{q_idx + 1:02d}",
                    "question": question,
                    "options": rot_opts,
                    "answer": new_ans,
                    "reason": reason,
                    "ruleIds": rids,
                    "hcRule": hc_rule,
                    "difficulty": difficulty,
                    "topic": topic,
                }
            )

        payload = {
            "theoryTopicFormatVersion": "0.1",
            "id": file_id,
            "title": title,
            "questions": questions,
        }
        out_path = THEORY_DIR / f"{file_id}.json"
        out_path.write_text(
            json.dumps(payload, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
        )
        written.append(out_path)

        xa_payload = {
            "theoryTopicFormatVersion": "0.1",
            "id": file_id,
            "title": pseudolocalise(title),
            "questions": [
                {
                    **q,
                    "question": pseudolocalise(q["question"]),
                    "options": [pseudolocalise(o) for o in q["options"]],
                    "reason": pseudolocalise(q["reason"]),
                }
                for q in questions
            ],
        }
        xa_path = THEORY_XA_DIR / f"{file_id}.json"
        xa_path.write_text(
            json.dumps(xa_payload, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
        )
        written.append(xa_path)

    return written


def main() -> None:
    files = build_hc_theory_files()
    print(f"Wrote {len(files)} theory & en-XA files ({len(files) // 2} topic sets).")


if __name__ == "__main__":
    main()
