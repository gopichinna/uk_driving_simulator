# ruff: noqa: E501
"""40 new original flash-cards (8 per topic for the 5 weakest topics) for R97.3."""

from __future__ import annotations

EXTRA_TOPIC_CARDS: dict[str, list[tuple[str, str, str, str]]] = {
    "documents": [
        ("What must you have before driving a car on any UK public road?", "A valid driving licence, motor insurance, and road tax. (Rule 97)", "97", "GB.DOC.LICENCE"),
        ("When does a new car first need an MOT test in Great Britain?", "When the car is three years old. (Rule 97)", "97", "GB.DOC.MOT"),
        ("What is the minimum level of motor insurance required by law?", "Third-party insurance covering injury or damage to others. (Rule 97)", "97", "GB.DOC.INSURANCE"),
        ("How many penalty points in your first two years revoke your driving licence?", "Six or more penalty points. (New Drivers Act)", "97", "GB.DOC.NEW_DRIVER"),
        ("Who may supervise a learner driver in a car?", "Someone aged 21+ with a full licence for three years. (Rule 97)", "97", "GB.DOC.SUPERVISOR"),
        ("What must a learner driver display clearly on the front and rear?", "Red L-plates (or D-plates in Wales). (Rule 97)", "97", "GB.DOC.L_PLATES"),
        ("How long do you have to produce documents at a police station if asked?", "Within seven days. (Rule 97)", "97", "GB.DOC.PRODUCE"),
        ("What must you tell DVLA about if it could affect your driving?", "Any notifiable medical condition or eyesight change. (Rule 92)", "92", "GB.DOC.MEDICAL"),
    ],
    "incidents_accidents_emergencies": [
        ("What is the first thing to do if your vehicle breaks down on a motorway?", "Pull onto the hard shoulder or emergency area if possible. (Rule 275)", "275", "GB.INC.MWY_STOP"),
        ("After stopping in a breakdown on a motorway, where should everyone wait?", "Out via the left doors and behind the safety barrier. (Rule 275)", "275", "GB.INC.WAIT_SAFE"),
        ("Should you place a warning triangle on a motorway after a breakdown?", "No, never place a warning triangle on a motorway. (Rule 275)", "275", "GB.INC.NO_TRIANGLE"),
        ("If another driver is injured in a crash, should you remove their helmet?", "No, leave a motorcyclist's helmet on unless essential. (Annex 7)", "283", "GB.INC.HELMET"),
        ("What must you do if you damage another vehicle or property and cannot stop?", "Report the incident to the police within 24 hours. (Rule 286)", "286", "GB.INC.REPORT_24H"),
        ("In a tunnel fire, if you cannot drive out, what should you do?", "Switch off the engine and leave via emergency exits. (Rule 281)", "281", "GB.INC.TUNNEL_FIRE"),
        ("How should you warn traffic after a breakdown on a normal two-way road?", "Switch on hazard lights and place a triangle 45 metres behind. (Rule 274)", "274", "GB.INC.TRIANGLE_45M"),
        ("What three emergency numbers can you call for help on UK roads?", "999 or 112 (or 101 for non-emergencies). (Rule 283)", "283", "GB.INC.CALL_999"),
    ],
    "vehicle_loading": [
        ("How must any roof-rack or boot load be carried safely?", "Secured firmly so it cannot fall or block your view. (Rule 98)", "98", "GB.LOAD.SECURE"),
        ("What can happen if you overload the rear boot of your car?", "Steering feels light and dipped headlights dazzle oncoming drivers. (Rule 98)", "98", "GB.LOAD.AXLE_WEIGHT"),
        ("Where can you find your car's maximum allowed towing weight?", "In the vehicle handbook or on the VIN plate. (Rule 98)", "98", "GB.LOAD.TOW_WEIGHT"),
        ("What extra mirror check is needed when towing a wide trailer or caravan?", "Fit extension mirrors so you can see clearly behind. (Rule 98)", "98", "GB.LOAD.MIRRORS"),
        ("What must you fit to a load sticking more than 1 metre behind?", "Make it clearly visible with a marker or cloth. (Rule 98)", "98", "GB.LOAD.OVERHANG"),
        ("What is the maximum speed for a car towing a trailer on a motorway?", "60 mph, and you cannot use the right lane on 3+ lanes. (Rule 124)", "124", "GB.LOAD.TOW_SPEED"),
        ("If a towed trailer begins to snake or sway, what should you do?", "Ease off the accelerator gently and avoid sharp braking. (Rule 98)", "98", "GB.LOAD.SNAKING"),
        ("How should heavy luggage be packed inside an estate car or hatchback?", "Low down and forward against the rear seat backs. (Rule 98)", "98", "GB.LOAD.PACK_LOW"),
    ],
    "other_types_of_vehicle": [
        ("Why do large lorries sometimes move right before turning left?", "Long trailers swing wide and need extra room to clear kerbs. (Rule 221)", "221", "GB.VEH.LORRY_SWING"),
        ("Where are a lorry driver's main blind spots?", "Close in front, directly behind, and down both sides. (Rule 221)", "221", "GB.VEH.BLIND_SPOTS"),
        ("What should you do when a tram approaches on a shared city street?", "Keep clear of the tracks; trams cannot steer round you. (Rule 306)", "306", "GB.VEH.TRAMS"),
        ("Why should you keep well back from a grit lorry or snowplough?", "Its spreaders throw grit and its stopping gap is long. (Rule 220)", "220", "GB.VEH.GRITTER"),
        ("What do flashing amber beacons on a slow works vehicle mean?", "A slow-moving or stationary hazard ahead; pass with care. (Rule 220)", "220", "GB.VEH.AMBER_BEACON"),
        ("Why do motorcyclists often ride near the middle or left of their lane?", "To avoid drain covers, oil, and improve their view. (Rule 211)", "211", "GB.VEH.MOTO_POS"),
        ("What should you do if a long vehicle is reversing across a road?", "Stop well back and let its banksman guide it safely. (Rule 202)", "202", "GB.VEH.REVERSING_HGV"),
        ("How should you pass a mobility scooter on the road?", "Slow down, give plenty of room, and be patient. (Rule 214)", "214", "GB.VEH.MOBILITY"),
    ],
    "safety_and_your_vehicle": [
        ("What is the legal minimum tyre tread depth for cars in Great Britain?", "1.6 mm across the central three-quarters of the tyre. (Rule 97)", "97", "GB.SAF.TYRE_16MM"),
        ("From what distance must you be able to read a modern number plate?", "20 metres in good daylight. (Rule 92)", "92", "GB.SAF.EYESIGHT_20M"),
        ("How should you adjust your head restraint to protect against whiplash?", "Level with the top of your ears and close behind. (Rule 97)", "97", "GB.SAF.HEAD_RESTRAINT"),
        ("Where must a rear-facing baby seat NEVER be fitted?", "On a front seat with an active passenger airbag. (Rule 100)", "100", "GB.SAF.AIRBAG_BABY"),
        ("When must children use a child car seat in Great Britain?", "Until age 12 or 135 cm tall, whichever comes first. (Rule 100)", "100", "GB.SAF.CHILD_SEAT"),
        ("Why should you check tyre pressures when tyres are cold?", "Warm tyres expand and give a false higher reading. (Rule 97)", "97", "GB.SAF.COLD_TYRES"),
        ("What does the anti-lock braking system help you keep during hard braking?", "Steering control so you can still steer round hazards. (Rule 120)", "120", "GB.SAF.BRAKE_STEER"),
        ("How often should you take a break on a long motorway journey?", "At least 15 minutes every two hours of driving. (Rule 91)", "91", "GB.SAF.TIREDNESS"),
    ],
}
