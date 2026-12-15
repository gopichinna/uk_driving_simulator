"""R116 wording sweep, lesson quiz fit, and learn-card readability tests."""

from __future__ import annotations

import json
import re
from pathlib import Path

from ltl_pipeline.r116_wording_sweep import count_issues

REPO_ROOT = Path(__file__).resolve().parents[2]
CONTENT = REPO_ROOT / "content"


def _load_json(path: Path) -> dict:
    return json.loads(path.read_text(encoding="utf-8"))


def test_pool_wording_clean_and_xa_parity() -> None:
    pool = _load_json(CONTENT / "quizzes" / "gb" / "pool.json")
    pool_xa = _load_json(CONTENT / "quizzes" / "gb" / "pool.en-XA.json")
    assert count_issues(pool["questions"]) == {
        "mid_dot": 0,
        "no_q": 0,
        "dbl": 0,
        "stray": 0,
        "opt_case": 0,
    }
    assert len(pool["questions"]) == len(pool_xa["questions"])


def test_lesson_quizzes_wording_and_unique_stems() -> None:
    quiz_dir = CONTENT / "lessons" / "gb" / "quiz"
    files = sorted(quiz_dir.glob("gb-*.json"))
    assert len(files) == 61
    for path in files:
        data = _load_json(path)
        qs = data["questions"]
        assert count_issues(qs) == {
            "mid_dot": 0,
            "no_q": 0,
            "dbl": 0,
            "stray": 0,
            "opt_case": 0,
        }, path.name
        stems = [(q.get("question") or q.get("stem", "")).strip() for q in qs]
        assert len(stems) == len(set(stems)), f"Duplicate stem in {path.name}"


def test_mock_tests_wording_clean() -> None:
    mock_dir = CONTENT / "quizzes" / "gb" / "mock"
    files = sorted(mock_dir.glob("mock-[0-9][0-9].json"))
    assert len(files) == 20
    for path in files:
        data = _load_json(path)
        assert count_issues(data["questions"]) == {
            "mid_dot": 0,
            "no_q": 0,
            "dbl": 0,
            "stray": 0,
            "opt_case": 0,
        }, path.name


def test_sign_study_quizzes_wording_clean() -> None:
    data = _load_json(CONTENT / "countries" / "gb" / "sign_study_path.json")
    qs = []
    for group in data.get("groups", []):
        qs.extend(group.get("quiz") or group.get("questions", []))
    assert qs
    assert count_issues(qs) == {
        "mid_dot": 0,
        "no_q": 0,
        "dbl": 0,
        "stray": 0,
        "opt_case": 0,
    }


def test_learn_cards_readability_and_definitions() -> None:
    lesson_files = sorted((CONTENT / "lessons" / "gb").glob("[0-9][0-9]-*.json"))
    assert len(lesson_files) == 61
    by_num: dict[str, str] = {}
    for path in lesson_files:
        data = _load_json(path)
        num = path.name[:2]
        blocks = data.get("learnCard", {}).get("blocks", [])
        card = " ".join(blocks)
        by_num[num] = card
        words = card.split()
        assert len(words) <= 70, f"{path.name}: {len(words)} words"
        sentences = [s.strip() for s in re.split(r"[.!?]+", card) if s.strip()]
        for sent in sentences:
            sw = sent.split()
            assert len(sw) <= 15, f"{path.name}: sentence has {len(sw)} words: {sent}"

    assert "give way" in by_num["04"].lower()
    assert "advanced stop line" in by_num["08"].lower()
    assert "asl" in by_num["08"].lower()
    assert "box junction" in by_num["10"].lower()


def test_lesson_00_quiz_fit() -> None:
    q0 = _load_json(CONTENT / "lessons" / "gb" / "quiz" / "gb-s0-00-try-the-controls.json")
    stems = " ".join((q.get("question") or q.get("stem", "")).lower() for q in q0["questions"])
    assert "pedal" in stems
    assert "speed" in stems
