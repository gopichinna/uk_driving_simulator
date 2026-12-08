# ruff: noqa: E501
"""Add content for the 20 uncovered Highway Code rules (R100.2)."""

from __future__ import annotations

import json
from typing import Any

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT

KC_EN = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "knowledge_cards.json"
FC_EN = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "flashcards.json"
TH_EN = REPO_ROOT / "content" / "theory" / "vulnerable_road_users.json"
TH_XA = REPO_ROOT / "content" / "theory" / "en-XA" / "vulnerable_road_users.json"
HC_RULES = REPO_ROOT / "content" / "countries" / "gb" / "hc_rules.json"
RULE_COVERAGE_MD = REPO_ROOT / "docs" / "specs" / "rule-coverage.md"

NEW_KNOWLEDGE_CARDS: list[dict[str, str]] = [
    {
        "id": "kc_r100_rule_1",
        "topic": "vulnerable_road_users",
        "rule": "Pedestrians must use the pavement or footway wherever one is provided.",
        "why": "Pavements separate people on foot from fast-moving road traffic.",
        "mistake": "Stepping into the road to walk when a clear pavement exists.",
        "tip": "Watch near narrow pavements where pedestrians may step round obstacles.",
        "hcRule": "Rule 1",
    },
    {
        "id": "kc_r100_rule_2",
        "topic": "vulnerable_road_users",
        "rule": "With no pavement, walk on the right facing oncoming traffic.",
        "why": "Facing traffic lets pedestrians see approaching cars and step aside.",
        "mistake": "Expecting rural lanes with no footway to be empty on your left.",
        "tip": "Expect walkers facing you on the left of country lanes.",
        "hcRule": "Rule 2",
    },
    {
        "id": "kc_r100_rule_3",
        "topic": "vulnerable_road_users",
        "rule": "Wear bright or reflective clothes in poor light or dark.",
        "why": "Dark clothing hides people until headlights are very close.",
        "mistake": "Driving fast on unlit streets where walkers wear dark coats.",
        "tip": "Use dipped headlights and scan kerbs in dusk and rain.",
        "hcRule": "Rule 3",
    },
    {
        "id": "kc_r100_rule_7",
        "topic": "vulnerable_road_users",
        "rule": "The Green Cross Code: find a safe place, stop, look, listen, and cross.",
        "why": "Stopping and checking both ways prevents stepping into fast traffic.",
        "mistake": "Rushing across between parked vehicles where drivers cannot see you.",
        "tip": "Expect children or distracted walkers near parked vans to cross suddenly.",
        "hcRule": "Rule 7",
    },
    {
        "id": "kc_r100_rule_8",
        "topic": "vulnerable_road_users",
        "rule": "Wait for pedestrians crossing a side road you are turning into.",
        "why": "Pedestrians crossing a junction have priority once they have started crossing.",
        "mistake": "Turning quickly into a side street across a pedestrian's path.",
        "tip": "Check the side-road mouth early and stop smoothly if anyone is crossing.",
        "hcRule": "Rule 8",
    },
    {
        "id": "kc_r100_rule_12",
        "topic": "vulnerable_road_users",
        "rule": "Take extra care near bus and cycle lanes where traffic moves fast.",
        "why": "Buses and cycles may approach faster than stopped queues beside them.",
        "mistake": "Waving a pedestrian across without checking the bus or cycle lane.",
        "tip": "Do not beckon pedestrians across multi-lane roads or bus lanes.",
        "hcRule": "Rule 12",
    },
    {
        "id": "kc_r100_rule_13",
        "topic": "vulnerable_road_users",
        "rule": "On shared paths, pedestrians and cyclists must keep to their marked side.",
        "why": "Separating walking and cycling space reduces sudden swerves and collisions.",
        "mistake": "Assuming shared-path users will stay clear when paths join a road.",
        "tip": "Slow down near shared-path exits where cyclists or walkers join the kerb.",
        "hcRule": "Rule 13",
    },
    {
        "id": "kc_r100_rule_21",
        "topic": "vulnerable_road_users",
        "rule": "At pedestrian signals, cross only when the green figure shows.",
        "why": "The green signal gives traffic a red light so crossing is safe.",
        "mistake": "Moving forward before the crossing clears when lights change.",
        "tip": "Always let anyone still on the crossing finish before you move off.",
        "hcRule": "Rule 21",
    },
    {
        "id": "kc_r100_rule_25",
        "topic": "vulnerable_road_users",
        "rule": "Toucan crossings let both pedestrians and cyclists cross together on green.",
        "why": "Cyclists ride across toucan crossings, so they arrive faster than walkers.",
        "mistake": "Checking only for slow walkers at a toucan crossing.",
        "tip": "Scan further along the approach path for cyclists at toucan crossings.",
        "hcRule": "Rule 25",
    },
    {
        "id": "kc_r100_rule_83",
        "topic": "vulnerable_road_users",
        "rule": "Motorcyclists and pillion passengers must wear a properly fastened safety helmet.",
        "why": "A fastened helmet protects the rider's head in a fall or crash.",
        "mistake": "Following motorcycles too closely or overlooking them at junctions.",
        "tip": "Look twice for motorcycles at every junction and give a two-second gap.",
        "hcRule": "Rule 83",
    },
]

NEW_FLASHCARDS: list[dict[str, str]] = [
    {
        "id": "fc_r100_rule_29",
        "ruleId": "GB.HC.RULE_29",
        "topic": "vulnerable_road_users",
        "front": "Who can legally stop traffic so pedestrians can cross safely?",
        "back": "A police officer, traffic warden, or school crossing patrol. (Rule 29)",
        "hcRule": "29",
    },
    {
        "id": "fc_r100_rule_31",
        "ruleId": "GB.HC.RULE_31",
        "topic": "vulnerable_road_users",
        "front": "What should pedestrians do if an emergency vehicle approaches with sirens?",
        "back": "Stay on the pavement and do not cross the road. (Rule 31)",
        "hcRule": "31",
    },
    {
        "id": "fc_r100_rule_35",
        "ruleId": "GB.HC.RULE_35",
        "topic": "vulnerable_road_users",
        "front": "What hazard happens when a pavement is closed for street repairs?",
        "back": "Pedestrians may be directed into a temporary walkway in the road. (Rule 35)",
        "hcRule": "35",
    },
    {
        "id": "fc_r100_rule_50",
        "ruleId": "GB.HC.RULE_50",
        "topic": "vulnerable_road_users",
        "front": "What must horse riders wear if riding on the road in poor light?",
        "back": "Reflective clothing for rider and horse, plus front and rear lights. (Rule 50)",
        "hcRule": "50",
    },
    {
        "id": "fc_r100_rule_56",
        "ruleId": "GB.HC.RULE_56",
        "topic": "vulnerable_road_users",
        "front": "How should dogs be controlled near roads and traffic?",
        "back": "Keep dogs on a short lead on the pavement near traffic. (Rule 56)",
        "hcRule": "56",
    },
    {
        "id": "fc_r100_rule_59",
        "ruleId": "GB.HC.RULE_59",
        "topic": "vulnerable_road_users",
        "front": "What clothing and head protection should cyclists wear?",
        "back": "A fitted cycle helmet and bright or reflective clothing. (Rule 59)",
        "hcRule": "59",
    },
    {
        "id": "fc_r100_rule_60",
        "ruleId": "GB.HC.RULE_60",
        "topic": "vulnerable_road_users",
        "front": "Which lights and reflectors must a bicycle show at night?",
        "back": "A white front light, a red rear light, and a red rear reflector. (Rule 60)",
        "hcRule": "60",
    },
    {
        "id": "fc_r100_rule_66",
        "ruleId": "GB.HC.RULE_66",
        "topic": "vulnerable_road_users",
        "front": "When should cyclists ride single file instead of two abreast?",
        "back": "On narrow or busy roads and when riding round bends. (Rule 66)",
        "hcRule": "66",
    },
    {
        "id": "fc_r100_rule_67",
        "ruleId": "GB.HC.RULE_67",
        "topic": "vulnerable_road_users",
        "front": "What should a cyclist do before moving off, turning, or overtaking?",
        "back": "Look all around first and give a clear arm signal. (Rule 67)",
        "hcRule": "67",
    },
    {
        "id": "fc_r100_rule_72",
        "ruleId": "GB.HC.RULE_72",
        "topic": "vulnerable_road_users",
        "front": "Why do cyclists ride away from the kerb near junctions or in slow traffic?",
        "back": "To be clearly seen and stop drivers squeezing past unsafely. (Rule 72)",
        "hcRule": "72",
    },
]

NEW_QUESTIONS: list[dict[str, Any]] = [
    {
        "id": "hc_vulnerable_and_cyclists_q25",
        "question": "Where should pedestrians walk when a pavement is available?",
        "options": [
            "On the pavement instead of the road",
            "Along the edge of the road",
            "In the cycle lane facing traffic",
            "In the bus lane",
        ],
        "answer": 0,
        "reason": "Rule 1: Always walk on the pavement or footway if one is provided.",
        "ruleIds": ["GB.HC.RULE_1"],
        "hcRule": "1",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q26",
        "question": "If a country road has no pavement, which side should pedestrians walk on?",
        "options": [
            "The left-hand side with their back to traffic",
            "The right-hand side facing oncoming traffic",
            "The centre of the carriageway",
            "Whichever side has smoother tarmac",
        ],
        "answer": 1,
        "reason": "Rule 2: Walking on the right lets pedestrians see oncoming vehicles.",
        "ruleIds": ["GB.HC.RULE_2"],
        "hcRule": "2",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q27",
        "question": "What should pedestrians wear in poor light or dark so drivers spot them?",
        "options": [
            "Dark wool coats and hats",
            "Sunglasses",
            "Light-coloured, bright, or reflective clothing",
            "Heavy boots only",
        ],
        "answer": 2,
        "reason": "Rule 3: Bright or reflective clothing helps drivers see walkers earlier.",
        "ruleIds": ["GB.HC.RULE_3"],
        "hcRule": "3",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q28",
        "question": "What is the first step of the Green Cross Code before stepping into the road?",
        "options": [
            "Run quickly across between parked cars",
            "Wave at drivers to make them stop",
            "Step off the kerb while looking at your phone",
            "Find a safe place, stop near the kerb, look, and listen",
        ],
        "answer": 3,
        "reason": "Rule 7: Stop near the kerb at a safe place, look both ways, and listen.",
        "ruleIds": ["GB.HC.RULE_7"],
        "hcRule": "7",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q29",
        "question": "You are turning into a side road and a pedestrian is already crossing the mouth. What must you do?",
        "options": [
            "Wait and give way to the pedestrian",
            "Sound your horn and drive round them",
            "Speed up to clear the junction",
            "Flash your headlights for priority",
        ],
        "answer": 0,
        "reason": "Rule 8: Turning traffic should give way to pedestrians crossing the side road.",
        "ruleIds": ["GB.HC.RULE_8"],
        "hcRule": "8",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q30",
        "question": "Why must pedestrians take extra care when crossing a bus or cycle lane?",
        "options": [
            "Buses and cycles cannot use headlights",
            "Buses and cycles may move faster than queued main traffic",
            "Bus lanes always have a 50 mph limit",
            "Pedestrians have priority everywhere in bus lanes",
        ],
        "answer": 1,
        "reason": "Rule 12: Buses and cycles may travel faster or opposite to main lanes.",
        "ruleIds": ["GB.HC.RULE_12"],
        "hcRule": "12",
        "difficulty": 2,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q31",
        "question": "How should pedestrians use a path shared with cyclists?",
        "options": [
            "Walk across the whole width of the path",
            "Stand in the cycle track when chatting",
            "Keep to the pedestrian side and watch for cycles",
            "Walk behind cyclists as close as possible",
        ],
        "answer": 2,
        "reason": "Rule 13: Keep to the pedestrian side on shared paths.",
        "ruleIds": ["GB.HC.RULE_13"],
        "hcRule": "13",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q32",
        "question": "When is it safe for a pedestrian to start crossing at a light-controlled crossing?",
        "options": [
            "As soon as the amber traffic light flashes",
            "Whenever the road looks quiet, even on red",
            "When the red figure is flashing",
            "Only when the steady green pedestrian figure shows",
        ],
        "answer": 3,
        "reason": "Rule 21: Start crossing only when the green figure is lit.",
        "ruleIds": ["GB.HC.RULE_21"],
        "hcRule": "21",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q33",
        "question": "Who is allowed to cross together on green at a toucan crossing?",
        "options": [
            "Both pedestrians and cyclists",
            "Pedestrians only",
            "Motorcycles and cars",
            "Buses and taxis only",
        ],
        "answer": 0,
        "reason": "Rule 25: Toucan ('two can') crossings are shared by pedestrians and cyclists.",
        "ruleIds": ["GB.HC.RULE_25"],
        "hcRule": "25",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q34",
        "question": "At a crossing with a police officer or school patrol, when may you cross?",
        "options": [
            "Whenever the traffic lights are off",
            "Only when the officer or patrol signals it is safe",
            "Right behind the patrol as they step out",
            "When the nearest car slows down",
        ],
        "answer": 1,
        "reason": "Rule 29: Follow the signals of the police officer, warden, or school patrol.",
        "ruleIds": ["GB.HC.RULE_29"],
        "hcRule": "29",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q35",
        "question": "What should pedestrians do if an ambulance approaches with blue lights and sirens?",
        "options": [
            "Run across quickly before it arrives",
            "Step into the road to wave it past",
            "Stay on the pavement and do not cross",
            "Cross halfway and wait on the centre line",
        ],
        "answer": 2,
        "reason": "Rule 31: Stay on the pavement when emergency vehicles approach.",
        "ruleIds": ["GB.HC.RULE_31"],
        "hcRule": "31",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q36",
        "question": "Why must drivers slow down near pavement repair works?",
        "options": [
            "Street lamps are always turned off",
            "Road markings are permanently removed",
            "Workers always close the whole town",
            "Pedestrians may be directed to walk in a temporary road lane",
        ],
        "answer": 3,
        "reason": "Rule 35: Closed pavements often divert pedestrians into the carriageway.",
        "ruleIds": ["GB.HC.RULE_35"],
        "hcRule": "35",
        "difficulty": 2,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q37",
        "question": "When riding a horse in the dark, what must the rider use?",
        "options": [
            "Reflective gear and front and rear lights",
            "Dark clothes to avoid dazzling cars",
            "Only a riding hat",
            "Hazard warning triangles",
        ],
        "answer": 0,
        "reason": "Rule 50: Riders should avoid the dark; if essential, wear reflective gear and lights.",
        "ruleIds": ["GB.HC.RULE_50"],
        "hcRule": "50",
        "difficulty": 2,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q38",
        "question": "How should a dog be walked along a road with traffic?",
        "options": [
            "Off the lead so it keeps up",
            "On a short lead on the pavement",
            "In the cycle lane on a long lead",
            "Walking on the road beside the kerb",
        ],
        "answer": 1,
        "reason": "Rule 56: Keep dogs on a short lead near traffic.",
        "ruleIds": ["GB.HC.RULE_56"],
        "hcRule": "56",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q39",
        "question": "What helps protect a cyclist and make them easier for drivers to see?",
        "options": [
            "Wearing dark clothing and headphones",
            "Riding without a rear reflector",
            "A fitted helmet and bright or reflective clothing",
            "Weaving between lanes",
        ],
        "answer": 2,
        "reason": "Rule 59: Wear a correctly fitted helmet and bright or reflective gear.",
        "ruleIds": ["GB.HC.RULE_59"],
        "hcRule": "59",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q40",
        "question": "Which lights must a bicycle show by law when ridden at night?",
        "options": [
            "Amber flashing lights front and rear",
            "A red front light only",
            "No lights if street lamps are lit",
            "A white front light, a red rear light, and a red rear reflector",
        ],
        "answer": 3,
        "reason": "Rule 60: Night cycling requires a white front light, red rear light, and red reflector.",
        "ruleIds": ["GB.HC.RULE_60"],
        "hcRule": "60",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q41",
        "question": "When should cyclists ride single file rather than two abreast?",
        "options": [
            "On narrow or busy roads and around bends",
            "Only on motorways",
            "Never, two abreast is always required",
            "Only when riding uphill",
        ],
        "answer": 0,
        "reason": "Rule 66: Ride single file on narrow or busy roads and round bends.",
        "ruleIds": ["GB.HC.RULE_66"],
        "hcRule": "66",
        "difficulty": 2,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q42",
        "question": "What must a cyclist do before moving off, turning, or passing a parked car?",
        "options": [
            "Ring their bell and pull out immediately",
            "Look around first and give a clear arm signal",
            "Ride onto the pavement without looking",
            "Wait for a horn signal from behind",
        ],
        "answer": 1,
        "reason": "Rule 67: Look around before manoeuvring and give clear arm signals.",
        "ruleIds": ["GB.HC.RULE_67"],
        "hcRule": "67",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q43",
        "question": "Why might a cyclist ride centrally near a junction?",
        "options": [
            "To race ahead of cars",
            "Because cycle lanes are closed at night",
            "To stay visible and prevent unsafe squeezing past",
            "To block buses from stopping",
        ],
        "answer": 2,
        "reason": "Rule 72: Riding centrally near junctions keeps cyclists visible and safe.",
        "ruleIds": ["GB.HC.RULE_72"],
        "hcRule": "72",
        "difficulty": 2,
        "topic": "vulnerable_road_users",
    },
    {
        "id": "hc_vulnerable_and_cyclists_q44",
        "question": "Who must wear a properly fastened safety helmet on a motorcycle?",
        "options": [
            "Only the rider on motorways",
            "Only passengers under 18",
            "Neither rider nor passenger below 30 mph",
            "Both the rider and any pillion passenger",
        ],
        "answer": 3,
        "reason": "Rule 83: Both motorcyclists and pillion passengers must wear fastened helmets.",
        "ruleIds": ["GB.HC.RULE_83"],
        "hcRule": "83",
        "difficulty": 1,
        "topic": "vulnerable_road_users",
    },
]


def apply_r100_2() -> None:
    kc = json.loads(KC_EN.read_text(encoding="utf-8"))
    kc_ids = {c["id"] for c in kc["cards"]}
    for c in NEW_KNOWLEDGE_CARDS:
        c_with_diag = {**c, "diagram": c.get("diagram", "content/diagrams/knowledge/kc_ani_passing_horses.png")}
        if c["id"] not in kc_ids:
            kc["cards"].append(c_with_diag)
    KC_EN.write_text(json.dumps(kc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    fc = json.loads(FC_EN.read_text(encoding="utf-8"))
    fc_ids = {c["id"] for c in fc["cards"]}
    for c in NEW_FLASHCARDS:
        if c["id"] not in fc_ids:
            fc["cards"].append(c)
    FC_EN.write_text(json.dumps(fc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    th = json.loads(TH_EN.read_text(encoding="utf-8"))
    q_ids = {q["id"] for q in th["questions"]}
    for q in NEW_QUESTIONS:
        if q["id"] not in q_ids:
            th["questions"].append(q)
    TH_EN.write_text(json.dumps(th, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    th_xa = json.loads(json.dumps(th))
    for q in th_xa["questions"]:
        q["question"] = pseudolocalise(q["question"])
        q["options"] = [pseudolocalise(o) for o in q["options"]]
        q["reason"] = pseudolocalise(q["reason"])
    TH_XA.write_text(json.dumps(th_xa, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    kc_nums = {1, 2, 3, 7, 8, 12, 13, 21, 25, 83}
    fc_nums = {29, 31, 35, 50, 56, 59, 60, 66, 67, 72}
    hc = json.loads(HC_RULES.read_text(encoding="utf-8"))
    for r in hc["rules"]:
        n = r.get("number")
        if n in kc_nums and r.get("status") == "none":
            r["status"] = "taught"
        elif n in fc_nums and r.get("status") == "none":
            r["status"] = "theory_only"
    HC_RULES.write_text(json.dumps(hc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    driven = sum(1 for r in hc["rules"] if r.get("status") == "driven")
    taught = sum(1 for r in hc["rules"] if r.get("status") == "taught")
    theory_only = sum(1 for r in hc["rules"] if r.get("status") == "theory_only")
    none_cnt = sum(1 for r in hc["rules"] if r.get("status") == "none")
    RULE_COVERAGE_MD.write_text(
        "\n".join([
            "# Highway Code Rule Coverage & Top 20 Gaps (R97.1 -> R100.2)",
            "",
            "Refreshed coverage across all app surfaces after Round R100.2:",
            "- **3D Driving & Debrief:** 27 rules judged live (`Rules.Core`), 53 driving lessons + 8 stage tests (`gb-s0-53`..`gb-s7-60`), 13 Sign Drives.",
            "- **Visual & Interactive Study:** 40 rule diagrams (`content/diagrams/rules/`), 40 Who Goes First puzzles (`who_goes_first.json`), 12 Hazard Guide types + 40 hazard clips.",
            f"- **Knowledge & Theory:** {len(kc['cards'])} Knowledge Cards, {len(fc['cards'])} Flash-cards, 20 50-question Theory Tests (`set-01`..`set-20`), and 307 Highway Code rules.",
            "",
            "## Summary Counts (307 Rules)",
            f"- **Driven:** {driven} | **Taught:** {taught} | **Theory only:** {theory_only} | **Not covered:** {none_cnt}",
            "",
            "## R100.2 — Top 20 Previously Uncovered Rules Now Covered",
            "",
            "- **10 Knowledge Cards + Theory Qs (`taught`):** Rules `1, 2, 3, 7, 8, 12, 13, 21, 25, 83`.",
            "- **10 Flash-cards + Theory Qs (`theory_only`):** Rules `29, 31, 35, 50, 56, 59, 60, 66, 67, 72`.",
            "- **Theory Set Updated:** `content/theory/hc_vulnerable_and_cyclists.json` (+ `en-XA`) now has 44 questions.",
            "",
        ]),
        encoding="utf-8",
    )

    print(
        f"Knowledge cards={len(kc['cards'])}, Flashcards={len(fc['cards'])}, "
        f"hc_vulnerable_and_cyclists={len(th['questions'])}, "
        f"HC status: driven={driven} taught={taught} theory_only={theory_only} none={none_cnt}"
    )


if __name__ == "__main__":
    apply_r100_2()
