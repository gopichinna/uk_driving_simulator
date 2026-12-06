# Beta Test Matrix (R92.2)

**Target devices:** Android 10, 12, 14, 15 (small 5.5" 1080p, standard 6.4" 1080p, tablet/large 10"); iOS 15+ (TestFlight).

| Feature | Test Case | Expected Result | What a Bug Looks Like | Target Devices / OS |
|---|---|---|---|---|
| **Lessons & Stages** | Open Stage 0–8, launch Lesson 1 and Stage Test | Opens briefing card, loads map, records completion | Missing card text, wrong stage grouping, crash on load | Android 10–15, all sizes |
| **Theory Tests** | Run Quick 10 and 50-question set-01..20 | 57-min timer, 43/50 pass, 4 shuffled options | Wrong answer marked right, broken image, freeze | Android 10–15, small & std |
| **Picture Questions** | Answer 5 sign picture questions in theory | Crisp sign image shown above/beside options | Blank/stretched image or wrong option image | Android 10–15 |
| **Review Due** | Miss 2 questions, open Review Due | Missed items appear in queue; clear when mastered | Empty queue after miss, or mastered item stuck | Android 10–15 |
| **Hazard Practice & Show Me** | Play 2 clips (day + night/rain) and tap Show Me | 5-to-1 score, tap-spam guard, circled hazard & voice | Score stays 0 on valid tap, voice cut-off, no circle | Android 10–15, audio on |
| **Signs Screen & Quiz** | Browse 30 groups, open a sign card, take quiz | 307 signs load with memoryTip/mixUp and 2 questions | Missing SVG/PNG, text clipped, quiz fails to score | Android 10–15 |
| **Highway Code Browser** | Search "bus lane" and open Rule 141 + Annex 5 | Instant search, rule summary, diagram, GOV.UK link | Empty list, missing rule 1–307, broken link | Android 10–15 |
| **Flash-cards** | Open Flash-cards, flip 5 cards, tap Knew it / Not yet | Card flips cleanly, counts update | Text overflow or wrong rule pairing | Android 10–15 |
| **Mock Driving Test** | Complete 10-min Coventry or Wolverhampton route | Examiner cues, SMTM, E-stop, DL25 result sheet | Off-route false alarm, stuck examiner prompt | Android 12–15, std & tablet |
| **Result Sheet & Debrief** | Finish drive with >= 1 fault, tap fault row | DL25 categories, study card link, bird's-eye replay | Wrong category count, dead study link | Android 10–15 |
| **Coach & Tutorial** | Complete first-run 18+ gate and 5-card tutorial | Tutorial cards 1–5 readable; coach fades after 3 clean | Tutorial stuck, voice overlaps | Android 10–15 |
| **Steering & Free Look** | Test `<` / `>` buttons, wheel mode, and swipe look | Smooth steering, responsive camera, pedals reachable | Twitchy steering, swipe blocked by UI | Android 10–15, 5.5"–10" |
| **Settings & Large Text** | Toggle Mirrors, Coach, Text Size (Normal/Large/XL) | Setting persists across restart, no overlapping text | Overlapping buttons at XL, PlayerPrefs reset | Android 10–15, 5.5" |
