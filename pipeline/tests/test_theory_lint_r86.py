"""Tests for ltl_pipeline.theory_lint (R86.3)."""

from __future__ import annotations

from ltl_pipeline.theory_lint import lint_theory_bank


def test_theory_bank_lints_cleanly() -> None:
    total, issues = lint_theory_bank()
    assert total >= 1000
    assert issues == [], f"Unexpected theory lint issues: {issues[:10]}"
