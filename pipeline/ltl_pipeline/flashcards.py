# ruff: noqa: E501
"""Generate 3 flash-cards per implemented rule in en and en-XA (R76.3)."""

from __future__ import annotations

import json
from typing import Any

import yaml

from ltl_pipeline.flashcards_extra_data import EXTRA_TOPIC_CARDS
from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT

RULES_YAML = REPO_ROOT / "content" / "countries" / "gb" / "rules.yaml"
EN_OUT = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en" / "flashcards.json"
XA_OUT = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA" / "flashcards.json"

# 3 original cards per implemented rule: (front <= 15w, back <= 15w, hcRule)
CARDS_BY_RULE: dict[str, list[tuple[str, str, str]]] = {
    "GB.OBS.LANE_CHANGE": [
        ("What must you check before changing lanes?", "Check mirrors and swipe to check your blind spot first. (Rule 133)", "133"),
        ("When should you signal for a lane change?", "Signal clearly after checking it is safe, before steering across. (Rule 103)", "103"),
        ("Can you change lanes without looking beside your car?", "No. Mirrors miss vehicles sitting alongside in your blind spot. (Rule 133)", "133"),
    ],
    "GB.SIG.TIMELY": [
        ("When should you give an indicator signal?", "In good time so others can react safely. (Rule 103)", "103"),
        ("Should you signal only as you start turning?", "No. Signal early before slowing or steering into the turn. (Rule 103)", "103"),
        ("What happens if you signal too late?", "Drivers and cyclists behind get no warning of your turn. (Rule 103)", "103"),
    ],
    "GB.SIG.MISLEADING": [
        ("What should you do with your indicator after a turn?", "Cancel it promptly so drivers ahead are not misled. (Rule 103)", "103"),
        ("Why is a forgotten indicator dangerous near side roads?", "Waiting drivers may pull out thinking you will turn. (Rule 103)", "103"),
        ("What if you signal early before passing a side road?", "Wait until past the side road so your signal is clear. (Rule 103)", "103"),
    ],
    "GB.POS.KEEP_LEFT": [
        ("Which side of the road do you drive on in GB?", "Keep to the left unless overtaking or directed otherwise. (Rule 160)", "160"),
        ("Which side should you pass a Keep Left island?", "Pass to the left of the island or bollard. (Rule 160)", "160"),
        ("When may you cross to the right side?", "Only to overtake, turn right, or pass a blocked lane safely. (Rule 160)", "160"),
    ],
    "GB.POS.DUAL_KEEP_LEFT": [
        ("Which lane should you use on a dual carriageway?", "Keep in the left lane unless overtaking slower vehicles. (Rule 137)", "137"),
        ("What should you do after overtaking on a dual carriageway?", "Move back to the left lane when safe. (Rule 137)", "137"),
        ("Is staying in the right lane allowed when the left is clear?", "No. Return left instead of blocking faster traffic. (Rule 137)", "137"),
    ],
    "GB.SPD.OVER_LIMIT": [
        ("What is the speed limit in a built-up area with street lights?", "30 mph unless signs show a different limit. (Rule 124)", "124"),
        ("What does a red-ringed 20 sign mean?", "Maximum legal speed limit of 20 mph. (Rule 124)", "124"),
        ("May you exceed the speed limit briefly to overtake?", "No. The speed limit is the legal maximum at all times. (Rule 124)", "124"),
    ],
    "GB.SPD.ZONE_CHANGE": [
        ("When must your speed match a new lower limit?", "Before you pass the lower speed limit sign. (Rule 124)", "124"),
        ("Where should you start braking for a 30 mph sign?", "Slow down before the sign, not after passing it. (Rule 124)", "124"),
        ("When may you speed up at a higher speed sign?", "Only after you pass the higher speed limit sign. (Rule 124)", "124"),
    ],
    "GB.GAP.TWO_SECOND": [
        ("What gap should you leave in dry weather?", "At least a two-second time gap behind the vehicle ahead. (Rule 126)", "126"),
        ("How do you measure a two-second gap?", "Pick a fixed sign and count two seconds after the car ahead. (Rule 126)", "126"),
        ("What if another car cuts into your two-second gap?", "Ease off gently to rebuild your two-second space. (Rule 126)", "126"),
    ],
    "GB.WX.WET_GAP": [
        ("What gap should you leave in the rain?", "At least a four-second gap, double the dry distance. (Rule 126)", "126"),
        ("Why do you need four seconds on wet roads?", "Wet tarmac doubles stopping distance and reduces tyre grip. (Rule 126)", "126"),
        ("Does a four-second wet gap apply in town too?", "Yes. Double your gap on wet roads at every speed. (Rule 126)", "126"),
    ],
    "GB.JCT.GIVE_WAY": [
        ("What does an upside-down red triangle mean?", "Slow down and give way to main-road traffic ahead. (Rule 172)", "172"),
        ("What road marking goes with a Give Way sign?", "Double broken white lines across your lane. (Rule 172)", "172"),
        ("Must you stop at Give Way if the road is clear?", "No, slow down and go if the way is completely clear. (Rule 172)", "172"),
    ],
    "GB.JCT.STOP_SIGN": [
        ("What must you do at a red Stop octagon?", "Come to a complete stop behind the solid white line. (Rule 171)", "171"),
        ("Can you roll slowly past a Stop sign if clear?", "No. You must stop completely before looking and moving off. (Rule 171)", "171"),
        ("Why is a Stop sign placed at some junctions?", "Sightlines are poor so you need a full stop to look. (Rule 171)", "171"),
    ],
    "GB.JCT.H2_PEDESTRIANS": [
        ("Who has priority when you turn into a side road?", "Pedestrians crossing or waiting to cross the side road. (Rule H2)", "H2"),
        ("What should you do if someone waits at a side-road kerb?", "Slow down, stop if needed, and let them cross safely. (Rule H2)", "H2"),
        ("Does Rule H2 apply when turning both left and right?", "Yes. Give way to pedestrians crossing any junction you turn into. (Rule H2)", "H2"),
    ],
    "GB.JCT.BOX": [
        ("When may you enter a yellow box junction?", "Only when your exit road is clear on the far side. (Rule 174)", "174"),
        ("What is the one exception for entering a box junction?", "Turning right when stopped only by oncoming traffic. (Rule 174)", "174"),
        ("May you stop inside a box junction in a queue?", "No. Blocking the yellow grid is a fault. (Rule 174)", "174"),
    ],
    "GB.JCT.TURN_FAR_GAP": [
        ("When turning right across oncoming traffic, what must you wait for?", "A safe gap with plenty of time to clear oncoming vehicles. (Rule 180)", "180"),
        ("Never force an oncoming driver to do what when turning right?", "Never force them to brake hard or swerve. (Rule 180)", "180"),
        ("Where do you wait before turning right into a side road?", "Just left of the centre line with wheels straight. (Rule 180)", "180"),
    ],
    "GB.JCT.TURN_NEAR": [
        ("Which lane and position should you take before turning left?", "Keep well to the left and signal in good time. (Rule 182)", "182"),
        ("Who must you watch on your left before turning left?", "Cyclists and pedestrians near the kerb or side road. (Rule 182)", "182"),
        ("Should you swing wide to the right before a left turn?", "No. Stay close to the left kerb unless driving a long vehicle. (Rule 182)", "182"),
    ],
    "GB.TL.RED": [
        ("What does a steady red traffic light mean?", "Stop behind the white stop line and wait. (Rule 175)", "175"),
        ("Can you turn left on a red light in Great Britain?", "No, unless a green filter arrow points left. (Rule 175)", "175"),
        ("Where should your front wheels stop at a red light?", "Behind the solid white stop line, never past it. (Rule 175)", "175"),
    ],
    "GB.TL.AMBER": [
        ("What does a steady amber traffic light mean?", "Stop at the line unless already too close to stop safely. (Rule 175)", "175"),
        ("Should you speed up on amber to beat the red light?", "No. Slow down and stop if safe to do so. (Rule 175)", "175"),
        ("When may you cross on an amber light?", "Only when stopping safely is no longer possible. (Rule 175)", "175"),
    ],
    "GB.TL.RED_AMBER": [
        ("What does red and amber lit together mean?", "Wait behind the stop line; green is about to show. (Rule 175)", "175"),
        ("May you start rolling forward on red and amber?", "No. Stay stopped until the green light shows. (Rule 175)", "175"),
        ("Which light follows red and amber?", "Steady green, meaning go if the junction is clear. (Rule 175)", "175"),
    ],
    "GB.TL.ASL": [
        ("What is the cycle box at traffic lights for?", "Gives cyclists a safe space ahead of queuing traffic. (Rule 178)", "178"),
        ("Where must you stop on red at an ASL?", "Behind the first white stop line before the cycle box. (Rule 178)", "178"),
        ("What if lights turn red while you are inside the cycle box?", "Wait there safely; do not reverse or block cyclists. (Rule 178)", "178"),
    ],
    "GB.RBT.GIVE_WAY_RIGHT": [
        ("Which way do you give way at a GB roundabout?", "Give way to traffic already approaching from your right. (Rule 185)", "185"),
        ("Which direction does traffic travel round a GB roundabout?", "Clockwise around the central island. (Rule 185)", "185"),
        ("Should you enter a roundabout if a car on the right must brake?", "No. Wait for a safe gap from the right. (Rule 185)", "185"),
    ],
    "GB.RBT.APPROACH_LANE": [
        ("Which lane do you use to turn left at a roundabout?", "Use the left-hand lane unless signs or markings say otherwise. (Rule 186)", "186"),
        ("Which lane do you usually take to turn right at a roundabout?", "Approach in the right-hand lane unless marked otherwise. (Rule 186)", "186"),
        ("Which lane is usually best for going straight ahead?", "Left-hand lane unless signs show a different lane. (Rule 186)", "186"),
    ],
    "GB.RBT.SIGNAL_APPROACH": [
        ("How do you signal on approach when turning left at a roundabout?", "Signal left before reaching the roundabout. (Rule 186)", "186"),
        ("How do you signal on approach when going straight ahead?", "Do not signal on approach; signal left after the previous exit. (Rule 186)", "186"),
        ("How do you signal on approach when turning right?", "Signal right as you approach, then switch to left to exit. (Rule 186)", "186"),
    ],
    "GB.RBT.SIGNAL_EXIT": [
        ("When should you signal left to leave a roundabout?", "Just after passing the exit before the one you want. (Rule 186)", "186"),
        ("Why is an exit signal important on a roundabout?", "It tells waiting drivers they can enter safely. (Rule 186)", "186"),
        ("What if you forget to signal left when exiting?", "Other drivers wait unnecessarily or misread your path. (Rule 186)", "186"),
    ],
    "GB.RBT.STAY_IN_LANE": [
        ("What must you do with lane markings on a multi-lane roundabout?", "Stay inside your marked lane until you exit. (Rule 186)", "186"),
        ("When should you move left on a multi-lane roundabout?", "Check mirrors and blind spot before moving out to exit. (Rule 186)", "186"),
        ("Why should you never cut across roundabout lanes?", "Other vehicles may be alongside you in the next lane. (Rule 186)", "186"),
    ],
    "GB.RBT.MINI": [
        ("How do you treat a painted white mini-roundabout circle?", "Drive around it clockwise and avoid driving over it. (Rule 188)", "188"),
        ("Who has priority at a mini-roundabout?", "Traffic approaching from your right, just like a full roundabout. (Rule 188)", "188"),
        ("Is there room to do a U-turn at most mini-roundabouts?", "Be careful; space is tight, so watch for turning traffic. (Rule 188)", "188"),
    ],
    "GB.RBT.WRONG_WAY": [
        ("May you turn left around a roundabout island to go right?", "No. Always go clockwise around the central island. (Rule 185)", "185"),
        ("What does a blue circle with white arrows mean at a roundabout?", "Go clockwise around the central island. (Rule 185)", "185"),
        ("What happens if you miss your roundabout exit?", "Keep going clockwise all the way round and try again. (Rule 186)", "186"),
    ],
    "GB.XNG.ZEBRA": [
        ("What must you do when someone waits at a zebra crossing?", "Slow down and stop to let them cross. (Rule 195)", "195"),
        ("Can you drive on before a pedestrian finishes crossing a zebra?", "Wait until they reach the pavement safely. (Rule 195)", "195"),
        ("What lights mark a zebra crossing?", "Flashing amber Belisha beacons on black-and-white poles. (Rule 195)", "195"),
    ],
    "GB.XNG.LIGHT_CROSSINGS": [
        ("What must you do at a red light on a pelican crossing?", "Stop behind the white line until green shows. (Rule 196)", "196"),
        ("What does a flashing amber light at a pelican crossing mean?", "Give way to anyone still on the crossing, then go if clear. (Rule 196)", "196"),
        ("Do puffin crossings use a flashing amber phase?", "No. Puffins go straight from red to red-and-amber, then green. (Rule 197)", "197"),
    ],
    "GB.XNG.ZIGZAG_OVERTAKE": [
        ("May you overtake a moving car on crossing zig-zag lines?", "No. Never overtake the lead vehicle on zig-zag lines. (Rule 191)", "191"),
        ("Why is overtaking banned on crossing zig-zags?", "A stopped car could hide someone stepping onto the crossing. (Rule 191)", "191"),
        ("Does the zig-zag overtaking ban apply to both sides of the crossing?", "Yes, on approach and exit zig-zag lines. (Rule 191)", "191"),
    ],
    "GB.PARK.ZIGZAG": [
        ("May you park or stop on white crossing zig-zags?", "No. Never park or stop on zig-zag lines. (Rule 191)", "191"),
        ("Why must crossing zig-zags stay clear of parked cars?", "So drivers and walkers can see each other clearly. (Rule 191)", "191"),
        ("May you drop off a passenger for five seconds on zig-zags?", "No. Stopping there is illegal at any time. (Rule 191)", "191"),
    ],
    "GB.VRU.PASS_CYCLIST": [
        ("How much room should you leave when overtaking a cyclist up to 30 mph?", "At least 1.5 metres; more at higher speeds. (Rule 163)", "163"),
        ("What should you do if there is not 1.5 m room past a cyclist?", "Hold back behind the cyclist until the road is wide enough. (Rule 163)", "163"),
        ("Why do cyclists ride away from the kerb?", "To avoid drains, potholes, and opening car doors. (Rule 213)", "213"),
    ],
    "GB.VRU.PASS_PEDESTRIAN": [
        ("How much room should you leave passing pedestrians in the road?", "At least 2 metres and drive at a low speed. (Rule 163)", "163"),
        ("Who sits at the top of the Highway Code road-user hierarchy?", "Pedestrians, especially children, older, and disabled people. (Rule H1)", "H1"),
        ("What should you do if a rural road has no pavement?", "Watch for walkers facing you and pass wide and slow. (Rule 206)", "206"),
    ],
    "GB.VRU.CYCLE_LANE_SOLID": [
        ("May you drive inside a cycle lane with a solid white line?", "No. Keep out during its hours of operation. (Rule 140)", "140"),
        ("May you park in a mandatory solid-line cycle lane?", "No, unless a sign explicitly allows loading at set times. (Rule 140)", "140"),
        ("What sign marks a mandatory cycle lane?", "A blue sign with a white bicycle and solid road line. (Rule 140)", "140"),
    ],
    "GB.VRU.CYCLE_LANE_BROKEN": [
        ("What does a broken white line on a cycle lane mean?", "Advisory cycle lane: keep out unless it is unavoidable and safe. (Rule 140)", "140"),
        ("Must you check for cyclists before entering a broken-line cycle lane?", "Yes. Give way to any cyclist already in the lane. (Rule 140)", "140"),
        ("Should you park in an advisory cycle lane?", "No, avoid parking there so cyclists stay safe. (Rule 140)", "140"),
    ],
    "GB.BUS.LANE_HOURS": [
        ("When may you drive in a bus lane?", "Only outside the hours shown on the blue sign. (Rule 141)", "141"),
        ("What if a bus lane sign shows no times?", "The bus lane operates 24 hours a day. (Rule 141)", "141"),
        ("Who else can usually use a with-flow bus lane?", "Pedal cyclists and taxis if shown on the blue sign. (Rule 141)", "141"),
    ],
    "GB.SCH.SLOW": [
        ("What should you do when passing a school warning sign?", "Slow down and watch for children near the kerb. (Rule 208)", "208"),
        ("What do flashing amber lights under a school sign mean?", "Children are crossing or a patrol is operating; slow down. (Rule 208)", "208"),
        ("Must you stop for a school crossing patrol holding a Stop sign?", "Yes, you must stop until everyone is off the road. (Rule 210)", "210"),
    ],
    "GB.VRU.PASS_HORSE": [
        ("How fast should you pass a horse?", "At 10 mph or less. (Rule 215)", "215"),
        ("How much room should you leave when passing a horse?", "At least 2 metres. (Rule 215)", "215"),
        ("May you sound your horn or rev your engine near a horse?", "No. It can frighten the horse. (Rule 215)", "215"),
    ],
    "GB.CALM.SPEED_HUMPS": [
        ("What should you do as you approach a speed hump?", "Slow down before it. (Rule 153)", "153"),
        ("Why are speed humps built in a street?", "To slow traffic near homes and schools. (Rule 153)", "153"),
        ("May you speed up between speed humps?", "No. Keep your speed down along the whole street. (Rule 153)", "153"),
    ],
    "GB.TEST.EMERGENCY_STOP": [
        ("What is your first goal when asked to do an emergency stop?", "Brake firmly right away and keep straight in your lane. (Rule 126)", "126"),
        ("What is the Highway Code dry stopping distance at 30 mph?", "23 metres: 9 m thinking plus 14 m braking. (Rule 126)", "126"),
        ("What must you check before moving off after an emergency stop?", "Check all mirrors and both blind spots. (Rule 159)", "159"),
    ],
}


def build_flashcards() -> None:
    """Validate and write flashcards.json (en and en-XA) for every implemented rule."""
    rules_data = yaml.safe_load(RULES_YAML.read_text(encoding="utf-8"))
    implemented = sorted(
        r["id"] for r in rules_data["rules"] if r.get("implementation", {}).get("status") == "implemented"
    )
    missing = set(implemented) - set(CARDS_BY_RULE)
    assert not missing, f"Implemented rules missing flash-cards: {sorted(missing)}"

    cards: list[dict[str, Any]] = []
    xa_cards: list[dict[str, Any]] = []
    for rid in implemented:
        for idx, (front, back, hc_rule) in enumerate(CARDS_BY_RULE[rid], start=1):
            assert len(front.split()) <= 15, f"{rid}#{idx} front > 15 words"
            assert len(back.split()) <= 15, f"{rid}#{idx} back > 15 words"
            cid = f"fc_{rid.lower().replace('.', '_')}_{idx}"
            cards.append(
                {
                    "id": cid,
                    "ruleId": rid,
                    "front": front,
                    "back": back,
                    "hcRule": hc_rule,
                }
            )
            xa_cards.append(
                {
                    "id": cid,
                    "ruleId": rid,
                    "front": pseudolocalise(front),
                    "back": pseudolocalise(back),
                    "hcRule": hc_rule,
                }
            )

    for topic, items in EXTRA_TOPIC_CARDS.items():
        for idx, (front, back, hc_rule, rid) in enumerate(items, start=1):
            assert len(front.split()) <= 15, f"{topic}#{idx} front > 15 words"
            assert len(back.split()) <= 15, f"{topic}#{idx} back > 15 words"
            cid = f"fc_r97_{topic}_{idx}"
            cards.append(
                {
                    "id": cid,
                    "ruleId": rid,
                    "topic": topic,
                    "front": front,
                    "back": back,
                    "hcRule": hc_rule,
                }
            )
            xa_cards.append(
                {
                    "id": cid,
                    "ruleId": rid,
                    "topic": topic,
                    "front": pseudolocalise(front),
                    "back": pseudolocalise(back),
                    "hcRule": hc_rule,
                }
            )

    en_doc = {"stringsFormatVersion": "0.1", "country": "GB", "language": "en", "kind": "flashcards", "cards": cards}
    xa_doc = {"stringsFormatVersion": "0.1", "country": "GB", "language": "en-XA", "kind": "flashcards", "cards": xa_cards}
    EN_OUT.write_text(json.dumps(en_doc, indent=2) + "\n", encoding="utf-8")
    XA_OUT.write_text(json.dumps(xa_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    print(f"Wrote {len(cards)} flash-cards across {len(implemented)} rules.")


if __name__ == "__main__":
    build_flashcards()
