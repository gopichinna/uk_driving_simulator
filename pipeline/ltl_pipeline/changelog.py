"""Generate a draft CHANGELOG section from git commits since docs/CHANGELOG.md."""

from __future__ import annotations

import re
import subprocess
from pathlib import Path

from ltl_pipeline.schema import REPO_ROOT

CHANGELOG_MD = REPO_ROOT / "docs" / "CHANGELOG.md"


def latest_changelog_date(path: Path = CHANGELOG_MD) -> str | None:
    """Return the newest YYYY-MM-DD heading in docs/CHANGELOG.md, or None."""
    if not path.is_file():
        return None
    for line in path.read_text(encoding="utf-8").splitlines():
        m = re.match(r"^##\s+(\d{4}-\d{2}-\d{2})\b", line.strip())
        if m:
            return m.group(1)
    return None


def draft_changelog_since(since_date: str | None = None, repo_root: Path = REPO_ROOT) -> str:
    """Return a plain-English draft changelog block for commits after since_date."""
    if since_date is None:
        since_date = latest_changelog_date()
    cmd = ["git", "log", "--date=short", "--pretty=format:%ad %s"]
    if since_date:
        cmd.append(f"--since={since_date}T00:00:00Z")
    res = subprocess.run(cmd, cwd=repo_root, capture_output=True, text=True, check=False)
    commits = [ln.strip() for ln in res.stdout.splitlines() if ln.strip()]
    lines = ["## Draft Changes", ""]
    for c in commits[:10]:
        lines.append(f"- {c}")
    if not commits:
        lines.append("- No new commits since the last changelog entry.")
    lines.append("- **What to try:** <add one line telling testers what to try in this build>")
    return "\n".join(lines) + "\n"


if __name__ == "__main__":
    print(draft_changelog_since())
