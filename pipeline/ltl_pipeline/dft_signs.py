# ruff: noqa: E501
"""Map and convert official DfT TSRGD JPG traffic signs to 512px PNGs (R98.2-R98.3)."""

from __future__ import annotations

import json
import re
import subprocess
from pathlib import Path
from typing import Any

import yaml

from ltl_pipeline.schema import REPO_ROOT

SIGNS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
SIGNS_YAML = REPO_ROOT / "content" / "countries" / "gb" / "signs.yaml"
SIGNS_DIR = REPO_ROOT / "content" / "countries" / "gb" / "signs"
REPORT_PATH = REPO_ROOT / "docs" / "specs" / "sign-images-mapping.md"
DFT_DIR = Path("/tmp/dft_signs/extracted")


def _index_dft_jpgs(dft_dir: Path) -> dict[str, Path]:
    jpgs = sorted(list(dft_dir.rglob("*.jpg")) + list(dft_dir.rglob("*.JPG")))
    idx: dict[str, Path] = {}
    for j in jpgs:
        stem = j.stem.lower()
        idx.setdefault(stem, j)
        m = re.match(r"^(\d+(?:[-_.]\d+)?[a-z]?)", stem)
        if m:
            norm = m.group(1).replace("-", ".").replace("_", ".")
            idx.setdefault(norm, j)
            # Also index base digits without trailing letter (e.g. 530a -> 530)
            base = norm.rstrip("abcdefghijklmnopqrstuvwxyz")
            if base:
                idx.setdefault(base, j)
        # Index leading integer prefix (e.g. 530.1 -> 530)
        m2 = re.match(r"^(\d+)", stem)
        if m2:
            idx.setdefault(m2.group(1), j)
    return idx


def _find_match(tsrgd: str, idx: dict[str, Path]) -> Path | None:
    d = tsrgd.strip().lower()
    if not d:
        return None
    token = re.split(r"[\s(/,;]+", d)[0]
    for cand in (
        token,
        token.rstrip("abcdefghijklmnopqrstuvwxyz"),
        token.split(".")[0] if "." in token else "",
    ):
        if cand and cand in idx:
            return idx[cand]
    return None


def convert_and_replace(dft_dir: Path = DFT_DIR) -> tuple[int, list[dict[str, Any]]]:
    """Convert matched DfT JPGs to 512px PNGs, remove replaced placeholder SVGs, and write report."""
    idx = _index_dft_jpgs(dft_dir)
    signs_json = json.loads(SIGNS_JSON.read_text(encoding="utf-8"))
    signs_yaml = yaml.safe_load(SIGNS_YAML.read_text(encoding="utf-8"))

    matched_rows: list[tuple[str, str, str, str]] = []
    unmatched_rows: list[dict[str, Any]] = []

    yaml_by_id = {s["id"]: s for s in signs_yaml["signs"]}
    for row in signs_json["signs"]:
        sid = row["id"]
        tsrgd = str(row.get("tsrgdDiagram", ""))
        src = _find_match(tsrgd, idx)
        if not src:
            unmatched_rows.append(row)
            continue

        out_png = SIGNS_DIR / row["image"]
        tmp_png = Path("/tmp/dft_signs") / f"_tmp_{out_png.name}"
        subprocess.run(
            ["/usr/bin/sips", "-Z", "512", "-s", "format", "png", str(src), "--out", str(tmp_png)],
            check=True,
            stdout=subprocess.DEVNULL,
            stderr=subprocess.DEVNULL,
        )
        subprocess.run(
            [
                "/opt/homebrew/bin/ffmpeg",
                "-y",
                "-i",
                str(tmp_png),
                "-vf",
                "split[s0][s1];[s0]palettegen=max_colors=64[p];[s1][p]paletteuse=dither=none",
                str(out_png),
                "-loglevel",
                "error",
            ],
            check=True,
        )
        tmp_png.unlink(missing_ok=True)
        old_svg = out_png.with_suffix(".svg")
        if old_svg.is_file():
            old_svg.unlink()

        if sid in yaml_by_id:
            yaml_by_id[sid]["imageSource"] = "dft-crown-copyright"

        matched_rows.append((sid, tsrgd, src.name, row["image"]))

    SIGNS_YAML.write_text(yaml.safe_dump(signs_yaml, sort_keys=False, allow_unicode=True), encoding="utf-8")

    REPORT_PATH.parent.mkdir(parents=True, exist_ok=True)
    lines = [
        "# DfT Official Traffic Sign Mapping (R98.2 & R98.3)",
        "",
        f"Mapped **{len(matched_rows)} of {len(signs_json['signs'])}** signs in `signs.json` to official DfT JPGs (converted to 512 px max-side PNGs).",
        f"**{len(unmatched_rows)}** signs have no direct match in the 2002 DfT JPG packs (mostly 1000-series road markings, 3000-series light signals, police hand signals, and post-2002 signs) and remain as vector pictograms.",
        "",
        "## Unmatched Signs (Hand-Drawn / Non-JPG-Pack)",
        "",
        "| Sign ID | Name | TSRGD Diagram | File |",
        "|---|---|---|---|",
    ]
    for r in unmatched_rows:
        lines.append(f"| `{r['id']}` | {r['name']} | `{r.get('tsrgdDiagram', '')}` | `{r['image']}` |")
    REPORT_PATH.write_text("\n".join(lines) + "\n", encoding="utf-8")

    total_bytes = sum(p.stat().st_size for p in SIGNS_DIR.glob("*.png"))
    print(f"Converted {len(matched_rows)}/{len(signs_json['signs'])} signs; total PNG size = {total_bytes / (1024*1024):.2f} MB; unmatched = {len(unmatched_rows)}")
    return len(matched_rows), unmatched_rows


if __name__ == "__main__":
    convert_and_replace()
