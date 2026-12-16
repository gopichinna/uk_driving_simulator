# ruff: noqa: E501
"""R120: Generate and validate content/countries/gb/get_started.json (+ en-XA)."""

from __future__ import annotations

import json
from typing import Any

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT

OUT_EN = REPO_ROOT / "content" / "countries" / "gb" / "get_started.json"
OUT_XA = REPO_ROOT / "content" / "countries" / "gb" / "get_started.en-XA.json"

DATA: dict[str, Any] = {
    "getStartedVersion": "0.1",
    "country": "GB",
    "language": "en",
    "sources": [
        {
            "topic": "Theory test & hazard perception pass marks",
            "url": "https://www.gov.uk/theory-test",
            "checkedDate": "2026-12-16",
        },
        {
            "topic": "Hazard perception test format",
            "url": "https://www.gov.uk/theory-test/hazard-perception-test",
            "checkedDate": "2026-12-16",
        },
        {
            "topic": "The Highway Code wording and terms",
            "url": "https://www.gov.uk/guidance/the-highway-code",
            "checkedDate": "2026-12-16",
        },
    ],
    "categories": {
        "drive": {
            "title": "Get started with Learn to Drive",
            "tabs": [
                {"id": "overview", "title": "Overview", "icon": "home", "all": True, "sections": []},
                {
                    "id": "lessons",
                    "title": "How lessons work",
                    "icon": "book",
                    "sections": [
                        {
                            "icon": "book",
                            "heading": "Stages, drives and quiz",
                            "body": "Lessons are grouped in stages 0 to 7. Each lesson has short drives and a three-question quiz. Read the card first, then drive.",
                        },
                        {
                            "icon": "star",
                            "heading": "Faults and stars",
                            "body": "Clean drives earn up to three stars. A crash or serious fault ends the drive. Tap Try again to repeat and beat your score.",
                        },
                        {
                            "icon": "lock",
                            "heading": "Unlocking lessons",
                            "body": "Lessons unlock one by one as you earn stars. Finish a stage to open its stage test and move forward.",
                        },
                    ],
                },
                {
                    "id": "free_drive",
                    "title": "Free drive",
                    "icon": "wheel",
                    "sections": [
                        {
                            "icon": "wheel",
                            "heading": "Practise without a test",
                            "body": "Drive freely on any unlocked map. There is no pass or fail. Use it to practise steering, braking, and lane position.",
                        }
                    ],
                },
                {
                    "id": "mock_test",
                    "title": "Mock driving test",
                    "icon": "clipboard",
                    "sections": [
                        {
                            "icon": "clipboard",
                            "heading": "Examiner route and marking",
                            "body": "Follow a fixed route with sat nav or road signs. Pass with at most 15 driving faults and zero serious faults.",
                        }
                    ],
                },
            ],
        },
        "theory": {
            "title": "Get started with the Theory Test",
            "tabs": [
                {"id": "overview", "title": "Overview", "icon": "home", "all": True, "sections": []},
                {
                    "id": "practice",
                    "title": "Practice",
                    "icon": "book",
                    "sections": [
                        {
                            "icon": "book",
                            "heading": "14 official categories",
                            "body": "Practise across all 14 DVSA categories. You see the right answer straight away. Use hints if stuck and flag hard questions.",
                        }
                    ],
                },
                {
                    "id": "mock_tests",
                    "title": "Mock tests",
                    "icon": "clipboard",
                    "sections": [
                        {
                            "icon": "clock",
                            "heading": "50 questions in 57 minutes",
                            "body": "Each mock test has 50 questions and a 57-minute timer. The pass mark is 43 out of 50. Answers show at the end.",
                        }
                    ],
                },
                {
                    "id": "review",
                    "title": "Review and progress",
                    "icon": "bars",
                    "sections": [
                        {
                            "icon": "bars",
                            "heading": "Track weak topics",
                            "body": "Revisit flagged or missed questions to build memory. Your progress bars show which categories need more practice before test day.",
                        }
                    ],
                },
            ],
        },
        "hazard": {
            "title": "Get started with Hazard perception",
            "tabs": [
                {"id": "overview", "title": "Overview", "icon": "home", "all": True, "sections": []},
                {
                    "id": "scoring",
                    "title": "How scoring works",
                    "icon": "star",
                    "sections": [
                        {
                            "icon": "star",
                            "heading": "0 to 5 per hazard",
                            "body": "Tap as soon as a hazard starts to develop. Earlier taps score up to 5 points. Random or rhythmic tapping scores 0.",
                        },
                        {
                            "icon": "check",
                            "heading": "Pass mark 44 of 75",
                            "body": "The real DVSA hazard test has 14 clips and 15 developing hazards. You need at least 44 out of 75 to pass.",
                        },
                    ],
                },
                {
                    "id": "clips",
                    "title": "Practise clips",
                    "icon": "video",
                    "sections": [
                        {
                            "icon": "video",
                            "heading": "Practice clips on UK roads",
                            "body": "Our 60 clips are made for practice and are not DVSA clips. Replay each clip to see the scoring window.",
                        }
                    ],
                },
                {
                    "id": "mock_hazard",
                    "title": "Mock hazard test",
                    "icon": "play",
                    "sections": [
                        {
                            "icon": "play",
                            "heading": "Full 14-clip test",
                            "body": "Play 14 clips in a row with 15 developing hazards. One clip has two hazards. You see your score out of 75 at the end.",
                        }
                    ],
                },
            ],
        },
        "signs": {
            "title": "Get started with Road Signs",
            "tabs": [
                {"id": "overview", "title": "Overview", "icon": "home", "all": True, "sections": []},
                {
                    "id": "sign_groups",
                    "title": "Sign groups",
                    "icon": "triangle",
                    "sections": [
                        {
                            "icon": "triangle",
                            "heading": "Circles, triangles and rectangles",
                            "body": "Circles give orders. Triangles warn of hazards ahead. Rectangles give information and directions on the road.",
                        }
                    ],
                },
                {
                    "id": "study_path",
                    "title": "Study path",
                    "icon": "book",
                    "sections": [
                        {
                            "icon": "book",
                            "heading": "12 ordered groups",
                            "body": "Work through 12 short groups in order, from regulatory signs to road markings. Finish each group with a 10-question quiz.",
                        }
                    ],
                },
                {
                    "id": "lookalikes",
                    "title": "Look-alike signs",
                    "icon": "search",
                    "sections": [
                        {
                            "icon": "search",
                            "heading": "Spot small differences",
                            "body": "Compare easily confused signs side by side. Learn one clear clue to tell each pair apart quickly.",
                        }
                    ],
                },
                {
                    "id": "sign_drives",
                    "title": "Sign drives",
                    "icon": "pin",
                    "sections": [
                        {
                            "icon": "pin",
                            "heading": "Obey signs on the road",
                            "body": "Practise spotting and obeying real signs during a drive. Every sign on the map matches Great Britain road rules.",
                        }
                    ],
                },
            ],
        },
        "highway_code": {
            "title": "Get started with the Highway Code",
            "tabs": [
                {"id": "overview", "title": "Overview", "icon": "home", "all": True, "sections": []},
                {
                    "id": "using_code",
                    "title": "Using the Code",
                    "icon": "book",
                    "sections": [
                        {
                            "icon": "book",
                            "heading": "What it is",
                            "body": "The Highway Code sets out the rules for all road users in Great Britain. Following it keeps everyone safe.",
                        },
                        {
                            "icon": "triangle",
                            "heading": "MUST and SHOULD rules",
                            "body": "MUST and MUST NOT are legal rules. Breaking them is an offence. SHOULD and SHOULD NOT are advice used to judge fault.",
                        },
                        {
                            "icon": "pin",
                            "heading": "Where the rules apply",
                            "body": "The Highway Code applies to England, Scotland, and Wales. It covers pedestrians, cyclists, riders, drivers, and people with animals.",
                        },
                    ],
                },
                {
                    "id": "key_terms",
                    "title": "Key terms",
                    "icon": "search",
                    "sections": [
                        {
                            "icon": "check",
                            "heading": "MUST and SHOULD",
                            "body": "MUST means a rule backed by law. SHOULD means safe advice that courts can still consider after a crash.",
                        },
                        {
                            "icon": "triangle",
                            "heading": "Give way and junction",
                            "body": "Give way means wait and let priority traffic pass first. A junction is where two or more roads meet.",
                        },
                        {
                            "icon": "wheel",
                            "heading": "Nearside and offside",
                            "body": "In Great Britain, nearside is the left side closest to the kerb. Offside is the right side closest to oncoming traffic.",
                        },
                        {
                            "icon": "pin",
                            "heading": "Carriageway and dual carriageway",
                            "body": "A carriageway is the part of the road for vehicles. A dual carriageway has a central reservation dividing opposite traffic.",
                        },
                        {
                            "icon": "video",
                            "heading": "Hazard",
                            "body": "A hazard is anything ahead that makes you change speed, change direction, or stop.",
                        },
                    ],
                },
            ],
        },
    },
}


def main() -> None:
    OUT_EN.write_text(json.dumps(DATA, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    xa = json.loads(json.dumps(DATA))
    xa["language"] = "en-XA"
    for cat in xa["categories"].values():
        cat["title"] = pseudolocalise(cat["title"])
        for tab in cat["tabs"]:
            tab["title"] = pseudolocalise(tab["title"])
            for sec in tab["sections"]:
                sec["heading"] = pseudolocalise(sec["heading"])
                sec["body"] = pseudolocalise(sec["body"])
    OUT_XA.write_text(json.dumps(xa, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    print(f"Wrote {OUT_EN} and {OUT_XA}")


if __name__ == "__main__":
    main()
