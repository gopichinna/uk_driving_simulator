"""Tests for R111 results/celebration strings, hazard hub pages, and Highway Code hub data."""

from __future__ import annotations

import json

from ltl_pipeline.schema import REPO_ROOT

UI_EN = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "ui.json"
UI_XA = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "ui.json"
HUB_PAGES = REPO_ROOT / "content" / "hazard" / "guide" / "hub_pages.json"
HUB_PAGES_XA = REPO_ROOT / "content" / "hazard" / "guide" / "hub_pages.en-XA.json"
HC_HUB = REPO_ROOT / "content" / "countries" / "gb" / "hc_hub.json"
HC_HUB_XA = REPO_ROOT / "content" / "countries" / "gb" / "hc_hub.en-XA.json"
HC_RULES = REPO_ROOT / "content" / "countries" / "gb" / "hc_rules.json"


def test_r111_result_and_hazard_ui_keys_present() -> None:
    en = json.loads(UI_EN.read_text(encoding="utf-8"))["entries"]
    xa = json.loads(UI_XA.read_text(encoding="utf-8"))["entries"]
    required = [
        "result.headline.top",
        "result.headline.good",
        "result.headline.ok",
        "result.headline.low",
        "result.score",
        "result.share_title",
        "result.share_text",
        "result.review",
        "result.get_help",
        "result.next.lesson.pass",
        "result.next.lesson.not_yet",
        "result.next.practice.pass",
        "result.next.practice.not_yet",
        "result.next.mock.pass",
        "result.next.mock.not_yet",
        "result.next.hazard_clip.pass",
        "result.next.hazard_clip.not_yet",
        "result.next.hazard_test.pass",
        "result.next.hazard_test.not_yet",
        "result.btn.review_answers",
        "result.btn.try_again",
        "result.btn.back_to_clips",
        "result.btn.next_lesson",
        "result.btn.review_clip",
        "result.btn.rate",
        "result.btn.share",
        "hazard.hub.title",
        "hazard.hub.help_videos.title",
        "hazard.hub.help_videos.subtitle",
        "hazard.hub.practise_clips.title",
        "hazard.hub.practise_clips.subtitle",
        "hazard.hub.mock_test.title",
        "hazard.hub.mock_test.subtitle",
        "hazard.hub.progress.title",
        "hazard.hub.progress.subtitle",
        "hazard.hub.advice.title",
        "hazard.hub.advice.subtitle",
        "hazard.popup.title",
        "hazard.popup.bullet1",
        "hazard.popup.bullet2",
        "hazard.popup.bullet3",
        "hazard.popup.bullet4",
        "hazard.popup.continue",
        "hazard.popup.dont_show_again",
    ]
    for k in required:
        assert k in en, f"Missing {k} in en/ui.json"
        assert k in xa, f"Missing {k} in en-XA/ui.json"
    assert en["result.share_text"] == "I scored {a}/{b} in L to Local"


def test_r111_hazard_hub_pages_under_120_words() -> None:
    doc = json.loads(HUB_PAGES.read_text(encoding="utf-8"))
    doc_xa = json.loads(HUB_PAGES_XA.read_text(encoding="utf-8"))
    assert len(doc["helpVideos"]) >= 4
    assert len(doc_xa["helpVideos"]) == len(doc["helpVideos"])
    assert len(doc["advicePages"]) == 4
    assert len(doc_xa["advicePages"]) == 4
    for page in doc["advicePages"]:
        words = page["body"].split()
        assert len(words) < 120, f"{page['id']} has {len(words)} words (>= 120)"


def test_r111_hc_hub_matches_hc_rules_sections() -> None:
    hc_hub = json.loads(HC_HUB.read_text(encoding="utf-8"))
    hc_hub_xa = json.loads(HC_HUB_XA.read_text(encoding="utf-8"))
    hc_rules = json.loads(HC_RULES.read_text(encoding="utf-8"))

    valid_nums = {r["number"] for r in hc_rules["rules"]}
    sections = []
    for r in hc_rules["rules"]:
        if r["section"] not in sections:
            sections.append(r["section"])

    hub_sections = [c["section"] for c in hc_hub["learnCategories"]]
    assert hub_sections == sections
    assert len(hc_hub_xa["learnCategories"]) == len(sections)

    filter_ids = {f["id"] for f in hc_hub["indexFilters"]}
    assert len(hc_hub["indexSubEntries"]) >= 6
    for group in hc_hub["indexSubEntries"]:
        assert group["filter"] in filter_ids
        for entry in group["entries"]:
            assert entry["rules"], f"{entry['label']} has no rules"
            for num in entry["rules"]:
                assert num in valid_nums, f"Unknown HC rule {num} in {entry['label']}"
