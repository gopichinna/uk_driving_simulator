"""Tests for draft store listing and privacy notice constraints."""

from __future__ import annotations

import json
import re

import yaml

from ltl_pipeline.schema import REPO_ROOT

LISTING_PATH = REPO_ROOT / "content" / "store" / "en" / "listing.md"
CLAIMS_PATH = REPO_ROOT / "content" / "store" / "en" / "claims.yaml"
PRIVACY_PATH = REPO_ROOT / "content" / "store" / "en" / "privacy-draft.md"


def test_store_listing_lengths_and_disclaimers() -> None:
    text = LISTING_PATH.read_text(encoding="utf-8")
    assert "DRAFT: owner review needed" in text
    assert "not endorsed by or affiliated with DVSA" in text

    short_m = re.search(
        r"## Short description[^\n]*\n+([^\n#]+)",
        text,
    )
    assert short_m is not None
    short_desc = short_m.group(1).strip()
    assert 1 <= len(short_desc) <= 80

    full_m = re.search(
        r"## Full description[^\n]*\n+(.+)$",
        text,
        flags=re.DOTALL,
    )
    assert full_m is not None
    full_desc = full_m.group(1).strip()
    assert 100 <= len(full_desc) <= 4000


def test_privacy_draft_markers_and_open_questions() -> None:
    text = PRIVACY_PATH.read_text(encoding="utf-8")
    assert "DRAFT: owner and legal review needed" in text
    assert "analytics" in text.lower()
    assert "ads" in text.lower()


def test_listing_bullets_match_claims_yaml() -> None:
    claims_data = yaml.safe_load(CLAIMS_PATH.read_text(encoding="utf-8"))
    claims_by_id = {c["id"]: c for c in claims_data["claims"]}

    listing = LISTING_PATH.read_text(encoding="utf-8")
    today_sec = re.search(r"### What is included today\n(.*?)\n### ", listing, flags=re.DOTALL)
    soon_sec = re.search(r"### Coming soon\n(.*?)\n### ", listing, flags=re.DOTALL)
    assert today_sec is not None and soon_sec is not None

    for line in today_sec.group(1).strip().splitlines():
        if line.startswith("- "):
            m = re.search(r"<!--\s*claim:\s*([a-z0-9_]+)\s*-->", line)
            assert m is not None, f"Missing claim comment on shipped bullet: {line}"
            cid = m.group(1)
            assert cid in claims_by_id and claims_by_id[cid]["status"] == "shipped"

    for line in soon_sec.group(1).strip().splitlines():
        if line.startswith("- "):
            m = re.search(r"<!--\s*claim:\s*([a-z0-9_]+)\s*-->", line)
            assert m is not None, f"Missing claim comment on planned bullet: {line}"
            cid = m.group(1)
            assert cid in claims_by_id and claims_by_id[cid]["status"] == "planned"


def test_google_play_listing_en_md() -> None:
    play_listing = REPO_ROOT / "content" / "store" / "listing" / "en.md"
    assert play_listing.is_file()
    text = play_listing.read_text(encoding="utf-8")

    name_m = re.search(r"## App name[^\n]*\n+([^\n#]+)", text)
    short_m = re.search(r"## Short description[^\n]*\n+([^\n#]+)", text)
    full_m = re.search(r"## Full description[^\n]*\n+(.+)$", text, flags=re.DOTALL)
    assert name_m is not None and short_m is not None and full_m is not None

    app_name = name_m.group(1).strip()
    short_desc = short_m.group(1).strip()
    full_desc = full_m.group(1).strip()

    assert 1 <= len(app_name) <= 30, f"App name too long: {len(app_name)}"
    assert 1 <= len(short_desc) <= 80, f"Short desc too long: {len(short_desc)}"
    assert 100 <= len(full_desc) <= 4000, f"Full desc out of bounds: {len(full_desc)}"
    assert "not a substitute for lessons with an approved driving instructor" in text.lower()
    assert "not endorsed by or affiliated with dvsa" in text.lower()
    assert "Open Government Licence" in text
    assert "OpenStreetMap" in text
    assert "10 mock theory tests" in text
    assert "50 practice questions" in text
    assert "43 to pass" in text
    assert "57-minute" in text
    assert "does not guarantee" in text.lower()


def test_every_claim_has_valid_evidence_files() -> None:
    claims_data = yaml.safe_load(CLAIMS_PATH.read_text(encoding="utf-8"))
    for claim in claims_data["claims"]:
        evidence = claim.get("evidence")
        assert evidence, f"Claim {claim['id']} is missing evidence paths"
        for rel_path in evidence:
            target = REPO_ROOT / rel_path
            assert target.is_file(), f"Claim {claim['id']} points to missing file: {rel_path}"


def test_docs_store_listing_limits_and_claims() -> None:
    import json

    docs_listing = REPO_ROOT / "docs" / "store" / "listing.md"
    assert docs_listing.is_file()
    text = docs_listing.read_text(encoding="utf-8")

    # No banned wording
    lower = text.lower()
    for banned in ("official", "dvsa", "dvla"):
        assert not re.search(rf"\b{banned}\b", lower), f"Banned word found: {banned}"

    title_m = re.search(r"## Title[^\n]*\n+([^\n#]+)", text)
    short_m = re.search(r"## Short description[^\n]*\n+([^\n#]+)", text)
    full_m = re.search(
        r"## Full description[^\n]*\n+(.*?)\n## Screenshot captions",
        text,
        flags=re.DOTALL,
    )
    new_m = re.search(r"## What's new[^\n]*\n+([^\n#]+)", text)
    assert title_m and short_m and full_m and new_m

    assert 1 <= len(title_m.group(1).strip()) <= 30
    assert 1 <= len(short_m.group(1).strip()) <= 80
    assert 100 <= len(full_m.group(1).strip()) <= 4000
    assert 1 <= len(new_m.group(1).strip()) <= 500

    # Verify 8 screenshot captions match content/store/screenshots.json
    shots_data = json.loads(
        (REPO_ROOT / "content" / "store" / "screenshots.json").read_text(encoding="utf-8")
    )
    valid_captions = {s["id"]: s["caption"] for s in shots_data["shots"]}
    cap_sec = re.search(r"## Screenshot captions[^\n]*\n+(.*?)\n## Keywords", text, flags=re.DOTALL)
    assert cap_sec is not None
    cap_lines = [ln for ln in cap_sec.group(1).strip().splitlines() if ln.strip()]
    assert len(cap_lines) == 8
    for ln in cap_lines:
        m = re.match(r"^\d+\.\s*`([a-z0-9_]+)`:\s*(.+)$", ln.strip())
        assert m is not None, f"Bad caption line: {ln}"
        sid, cap = m.group(1), m.group(2).strip()
        assert valid_captions.get(sid) == cap

    # Every claim tag in Full description is a shipped claim in claims.yaml
    claims_data = yaml.safe_load(CLAIMS_PATH.read_text(encoding="utf-8"))
    shipped_ids = {c["id"] for c in claims_data["claims"] if c["status"] == "shipped"}
    found_claims = re.findall(r"<!--\s*claim:\s*([a-z0-9_]+)\s*-->", full_m.group(1))
    assert len(found_claims) >= 5
    for cid in found_claims:
        assert cid in shipped_ids, f"Unshipped or unknown claim: {cid}"

    assert "18+" in text
    assert "£14.99" in text
    assert "© OpenStreetMap contributors" in text


def test_credits_cover_all_audio_licences() -> None:
    licences_md = (REPO_ROOT / "content" / "audio" / "LICENCES.md").read_text(encoding="utf-8")
    credits_json = json.loads(
        (REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "credits.json").read_text(
            encoding="utf-8"
        )
    )
    credits_xa = (
        REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "credits.json"
    )
    assert credits_xa.is_file()
    credits_md = (REPO_ROOT / "docs" / "store" / "credits.md").read_text(encoding="utf-8")
    credits_text = "\n".join(credits_json["entries"].values())

    expected_markers = [
        "© OpenStreetMap contributors",
        "ODbL",
        "Open Government Licence",
        "MIT Licence",
        "CC BY 4.0",
        "Public Domain",
        "CC0 1.0 Universal",
        "owner-supplied",
    ]
    for marker in expected_markers:
        assert marker in licences_md or marker in {
            "© OpenStreetMap contributors",
            "ODbL",
            "Open Government Licence",
        }
        assert marker in credits_text, f"Missing {marker!r} in credits.json"
        assert marker in credits_md, f"Missing {marker!r} in docs/store/credits.md"


def test_release_notes_and_screenshot_captions() -> None:
    rn_path = REPO_ROOT / "docs" / "store" / "release-notes.md"
    assert rn_path.is_file()
    text = rn_path.read_text(encoding="utf-8")

    play_m = re.search(
        r"## Google Play Release Notes[^\n]*\n+(.*?)\n---",
        text,
        flags=re.DOTALL,
    )
    web_m = re.search(
        r"## Website Release Notes[^\n]*\n+(.*?)\n---",
        text,
        flags=re.DOTALL,
    )
    assert play_m is not None and web_m is not None
    play_notes = play_m.group(1).strip()
    web_notes = web_m.group(1).strip()
    assert 50 <= len(play_notes) <= 500
    assert len(web_notes) > len(play_notes)

    shots_data = json.loads(
        (REPO_ROOT / "content" / "store" / "screenshots.json").read_text(encoding="utf-8")
    )
    expected_ids = [s["id"] for s in shots_data["shots"]]
    assert len(expected_ids) == 9

    rows = re.findall(
        r"^\|\s*`([a-z0-9_]+)`\s*\|\s*([^|]+?)\s*\|\s*([^|]+?)\s*\|$",
        text,
        flags=re.MULTILINE,
    )
    assert [r[0] for r in rows] == expected_ids
    for sid, short_cap, long_cap in rows:
        assert 1 <= len(short_cap) <= 40, f"{sid} short caption too long: {len(short_cap)}"
        assert len(short_cap) < len(long_cap) <= 90, (
            f"{sid} long caption invalid length: {len(long_cap)}"
        )


def test_every_city_pack_source_md_has_osm_attribution() -> None:
    cities_dir = REPO_ROOT / "content" / "cities"
    pack_dirs = sorted(p for p in cities_dir.iterdir() if p.is_dir())
    assert len(pack_dirs) >= 9
    for pack_dir in pack_dirs:
        src = pack_dir / "SOURCE.md"
        assert src.is_file(), f"Missing SOURCE.md in {pack_dir.name}"
        text = src.read_text(encoding="utf-8")
        assert "© OpenStreetMap contributors" in text, (
            f"{pack_dir.name}/SOURCE.md missing '© OpenStreetMap contributors'"
        )


def test_ios_listing_lengths_and_age_rating() -> None:
    ios_path = REPO_ROOT / "docs" / "store" / "listing-ios.md"
    assert ios_path.is_file()
    text = ios_path.read_text(encoding="utf-8")

    name_m = re.search(r"## App Name[^\n]*\n+([^\n#]+)", text)
    sub_m = re.search(r"## Subtitle[^\n]*\n+([^\n#]+)", text)
    promo_m = re.search(r"## Promotional Text[^\n]*\n+([^\n#]+)", text)
    kw_m = re.search(r"## Keywords[^\n]*\n+([^\n#]+)", text)
    desc_m = re.search(
        r"## Description[^\n]*\n+(.*?)\n## Screenshot Captions",
        text,
        flags=re.DOTALL,
    )
    assert name_m and sub_m and promo_m and kw_m and desc_m
    assert 1 <= len(name_m.group(1).strip()) <= 30
    assert 1 <= len(sub_m.group(1).strip()) <= 30
    assert 1 <= len(promo_m.group(1).strip()) <= 170
    assert 1 <= len(kw_m.group(1).strip()) <= 100
    assert 100 <= len(desc_m.group(1).strip()) <= 4000
    assert "17+" in text and "18+" in text

    cap_sec = re.search(
        r"## Screenshot Captions[^\n]*\n+(.*?)\n## App Store Age Rating",
        text,
        flags=re.DOTALL,
    )
    assert cap_sec is not None
    cap_lines = [ln for ln in cap_sec.group(1).strip().splitlines() if ln.strip()]
    assert len(cap_lines) == 9
