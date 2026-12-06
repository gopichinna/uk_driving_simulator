"""Theory question bank structural and factual linter (R86.3).

Scans all English theory question sets in content/theory/*.json and checks:
- 4 unique non-empty options per question
- valid integer answer index in [0, 3]
- unique question id and unique question prompt across the bank
- non-empty reason and hcRule fields
- no contradictory rule numbers between reason and hcRule
"""

from __future__ import annotations

import json
import re
from dataclasses import dataclass
from pathlib import Path

THEORY_DIR = Path(__file__).resolve().parents[2] / "content" / "theory"
NON_QUIZ_FILES = {"knowledge_cards.json", "sign_order.json", "fault_to_study.json"}


@dataclass
class LintIssue:
    file: str
    question_id: str
    message: str


def lint_theory_bank(theory_dir: Path = THEORY_DIR) -> tuple[int, list[LintIssue]]:
    """Lint all English theory quiz JSON files under theory_dir."""
    issues: list[LintIssue] = []
    seen_ids: dict[str, str] = {}
    seen_prompts: dict[str, str] = {}
    total = 0

    for fp in sorted(theory_dir.glob("*.json")):
        if fp.name in NON_QUIZ_FILES:
            continue
        data = json.loads(fp.read_text(encoding="utf-8"))
        questions = data.get("questions", []) if isinstance(data, dict) else []
        for q in questions:
            total += 1
            qid = str(q.get("id", "")).strip()
            prompt = str(q.get("question", "")).strip()
            options = q.get("options", [])
            answer = q.get("answer")
            reason = str(q.get("reason", "")).strip()
            hc_rule = str(q.get("hcRule", "")).strip()

            if not qid:
                issues.append(LintIssue(fp.name, "", "missing question id"))
            elif qid in seen_ids:
                issues.append(LintIssue(fp.name, qid, f"duplicate id (also in {seen_ids[qid]})"))
            else:
                seen_ids[qid] = fp.name

            norm_prompt = re.sub(r"\s+", " ", prompt.lower())
            if not norm_prompt:
                issues.append(LintIssue(fp.name, qid, "empty question text"))
            elif norm_prompt in seen_prompts:
                issues.append(
                    LintIssue(fp.name, qid, f"duplicate prompt with {seen_prompts[norm_prompt]}")
                )
            else:
                seen_prompts[norm_prompt] = f"{fp.name}:{qid}"

            if not isinstance(options, list) or len(options) != 4:
                issues.append(LintIssue(fp.name, qid, f"expected 4 options, got {len(options)}"))
                continue
            if any(not str(o).strip() for o in options):
                issues.append(LintIssue(fp.name, qid, "empty option text"))
            if len({str(o).strip().lower() for o in options}) != 4:
                issues.append(LintIssue(fp.name, qid, "duplicate option text"))

            if not isinstance(answer, int) or not (0 <= answer < 4):
                issues.append(LintIssue(fp.name, qid, f"invalid answer index: {answer!r}"))

            if not reason:
                issues.append(LintIssue(fp.name, qid, "empty reason"))
            if not hc_rule:
                issues.append(LintIssue(fp.name, qid, "empty hcRule"))
            else:
                m_hc = re.match(r"^(\d+)$", hc_rule)
                m_rs = re.match(r"^Rule\s+(\d+)\b", reason)
                if m_hc and m_rs and m_hc.group(1) != m_rs.group(1):
                    issues.append(
                        LintIssue(
                            fp.name,
                            qid,
                            f"hcRule={hc_rule} disagrees with reason prefix Rule {m_rs.group(1)}",
                        )
                    )

    return total, issues


def main() -> int:
    total, issues = lint_theory_bank()
    print(f"Theory lint scanned {total} questions: {len(issues)} issues")
    for issue in issues:
        print(f"  [{issue.file}] {issue.question_id}: {issue.message}")
    return 1 if issues else 0


if __name__ == "__main__":
    raise SystemExit(main())
