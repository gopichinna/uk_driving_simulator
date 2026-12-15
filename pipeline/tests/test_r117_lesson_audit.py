"""R117 static audit tests across all 61 lessons and 161 scenarios."""

from __future__ import annotations

from ltl_pipeline.r117_lesson_audit import REPORT_PATH, build_report


def test_all_61_lessons_audit_zero_red() -> None:
    report, counts = build_report()
    assert counts["lessons"] == 61
    assert counts["scenarios"] == 161
    assert counts["red"] == 0
    assert REPORT_PATH.exists()
    assert REPORT_PATH.read_text(encoding="utf-8") == report
