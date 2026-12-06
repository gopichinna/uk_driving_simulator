"""Generate en-XA pseudo-locale strings from en/ string tables (~40% longer, accented)."""

from __future__ import annotations

import json
import math
from pathlib import Path
from typing import Any

from ltl_pipeline.schema import REPO_ROOT, validate_strings_file

EN_DIR = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en"
XA_DIR = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA"

ACCENT_MAP = str.maketrans(
    "AEIOUaeiou",
    "ÁÉÍÓÚáéíóú",
)


def pseudolocalise(text: str) -> str:
    """Accent plain text and expand by ~40% while keeping ICU {placeholders} intact."""
    out: list[str] = []
    depth = 0
    plain_len = 0
    for ch in text:
        if ch == "{":
            depth += 1
            out.append(ch)
        elif ch == "}":
            depth = max(0, depth - 1)
            out.append(ch)
        elif depth > 0:
            out.append(ch)
        else:
            out.append(ch.translate(ACCENT_MAP))
            plain_len += 1

    extra = max(4, math.ceil(plain_len * 0.40))
    pad = "~" * extra
    return f"[{''.join(out)} {pad}]"


def transform_strings_doc(data: dict[str, Any]) -> dict[str, Any]:
    """Return a pseudo-localised copy of a strings.v0 document."""
    result = dict(data)
    result["language"] = "en-XA"
    kind = data["kind"]

    if kind == "rules":
        new_rules: dict[str, dict[str, str]] = {}
        for rid, entry in data["rules"].items():
            new_rules[rid] = {k: pseudolocalise(v) for k, v in entry.items()}
        result["rules"] = new_rules
    elif kind == "glossary":
        new_terms: list[dict[str, Any]] = []
        for entry in data["terms"]:
            item = dict(entry)
            item["term"] = pseudolocalise(entry["term"])
            item["definition"] = pseudolocalise(entry["definition"])
            if "kmhHint" in entry:
                item["kmhHint"] = pseudolocalise(entry["kmhHint"])
            new_terms.append(item)
        result["terms"] = new_terms
    elif kind in ("ui", "voice", "lessons"):
        result["entries"] = {k: pseudolocalise(v) for k, v in data["entries"].items()}
    elif kind == "explainers":
        new_explainers: dict[str, dict[str, Any]] = {}
        for rid, card in data["explainers"].items():
            new_card = dict(card)
            for field in ("rule", "why", "mistake", "tip"):
                if field in card:
                    new_card[field] = pseudolocalise(card[field])
            if "severityNotes" in card:
                new_card["severityNotes"] = {
                    k: pseudolocalise(v) for k, v in card["severityNotes"].items()
                }
            new_explainers[rid] = new_card
        result["explainers"] = new_explainers
    elif kind == "rule_topics":
        new_topics: list[dict[str, Any]] = []
        for topic in data["topics"]:
            item = dict(topic)
            item["title"] = pseudolocalise(topic["title"])
            item["description"] = pseudolocalise(topic["description"])
            new_topics.append(item)
        result["topics"] = new_topics
    elif kind == "help":
        new_pages: list[dict[str, Any]] = []
        for page in data["pages"]:
            item = dict(page)
            item["title"] = pseudolocalise(page["title"])
            item["body"] = pseudolocalise(page["body"])
            item["a11yDescription"] = pseudolocalise(page["a11yDescription"])
            new_pages.append(item)
        result["pages"] = new_pages
    elif kind == "judging":
        new_cards: list[dict[str, Any]] = []
        for card in data["cards"]:
            item = dict(card)
            item["title"] = pseudolocalise(card["title"])
            item["body"] = pseudolocalise(card["body"])
            item["a11yDescription"] = pseudolocalise(card["a11yDescription"])
            new_cards.append(item)
        result["cards"] = new_cards
    elif kind == "flashcards":
        new_fc: list[dict[str, Any]] = []
        for card in data["cards"]:
            item = dict(card)
            item["front"] = pseudolocalise(card["front"])
            item["back"] = pseudolocalise(card["back"])
            new_fc.append(item)
        result["cards"] = new_fc
    elif kind == "knowledge_cards":
        new_kc: list[dict[str, Any]] = []
        for card in data["cards"]:
            item = dict(card)
            item["rule"] = pseudolocalise(card["rule"])
            item["why"] = pseudolocalise(card["why"])
            item["mistake"] = pseudolocalise(card["mistake"])
            item["tip"] = pseudolocalise(card["tip"])
            new_kc.append(item)
        result["cards"] = new_kc

    return result


def generate_pseudolocale(en_dir: Path = EN_DIR, xa_dir: Path = XA_DIR) -> list[Path]:
    """Generate all en-XA JSON files from en/*.json and validate them."""
    xa_dir.mkdir(parents=True, exist_ok=True)
    written: list[Path] = []
    for src in sorted(en_dir.glob("*.json")):
        data = json.loads(src.read_text(encoding="utf-8"))
        xa_data = transform_strings_doc(data)
        dest = xa_dir / src.name
        dest.write_text(
            json.dumps(xa_data, indent=2, ensure_ascii=False) + "\n",
            encoding="utf-8",
        )
        validate_strings_file(dest)
        written.append(dest)
    return written


if __name__ == "__main__":
    files = generate_pseudolocale()
    print("Generated pseudo-locale:", [str(p) for p in files])
