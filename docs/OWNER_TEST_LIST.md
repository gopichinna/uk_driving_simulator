# Things for the owner to test on the phone

Kept by Claude. Newest group first. Tick them off (or delete them) once you have tried them; paste the bug report (Settings > Copy bug report) for anything odd.
Everything below passes the automated tests; the phone is the only place these can be judged.

## START HERE: test pass for the next build (written 2026-12-06 night)
Tick as you go and send me screenshots of anything that looks wrong. The older items below are still valid; this list is the fast route through everything new.

**A. Layout and controls (10 min)**
- [ ] Driving screen at Normal text: the six buttons under the middle mirror ("Driver seat", "Reset", "Course", "Lessons", "Finish drive", "Settings") each on one line, nothing overlapping.
- [ ] Drive past a sign (for example traffic signals ahead): the sign card shows the picture, the name and what to do, clear of the steering buttons, speed limit and score box. No red error text at the bottom left.
- [ ] Settings: everything fits without scrolling. "Text size" cycles Normal, Large, Extra large. Look at Settings, Lessons, Signs, Theory and Hazard at Large: tell me which screens overflow.
- [ ] Settings > "Controls: left-handed": steering moves to the right, pedals and indicators to the left, and the left indicator "<<" is still on the left of the pair. Free look still works. Switch back.
- [ ] Steering buttons: wide enough to hit with a thumb, with a small gap between them. Tell me if they are too big or still too small.

**B. Hazard practice (10 min)**
- [ ] Open a clip: the start text fits in its box. Exit, View and Hint are big and easy to tap. Tapping View or Hint does not count as a hazard tap.
- [ ] The clip ends about 3 seconds after the hazard is over (they used to run 30+ seconds). Try 3 clips, including a school child crossing.
- [ ] Hint button, chase and seat views, "Show me" replay with the ring around the hazard (as before).
- [ ] Hazard clips now only show if they can play properly: Coventry clips with a looping path and the Leeds and Birmingham clips are hidden (so the list is shorter, about 17). Tell me how many you see.
- [ ] The learner's car no longer drives through the hazard: it slows and keeps a gap (cyclist, pedestrian, bus, car pulling out). Try the cyclist clips and the school crossing clip. Tell me if the car ever touches anyone, stops for too long, or looks odd.
- [ ] Night, dusk, rain and fog clips now really look like it (the clip says its conditions): night is dark with a short view, fog is thick (about 70 m), rain is greyer. Try one of each (the titles say "night", "fog", "rain", "dusk"). After you leave a night or fog clip the next normal clip should be daylight again. Tell me if any is too dark to see the hazard or the fog hides it completely.
- [ ] A bus is a long red vehicle, a van is a taller white one, a lorry is longest. Check the "bus pulling out" clip: you should see a bus.
- [ ] NEW "Hazard guide" button (bottom left of the hazard menu): five cards on what a developing hazard is (with a picture each), then 12 types of hazard. Open a type: what it looks like, early signs, what to do, Highway Code rules, and "Watch an example": a 10-second clip where the hazard is circled as it starts, with the hint and what to do; no scoring, and it takes you back to the guide. Check the pictures load, the text fits, the circle is on the right road user, and the example ends by itself. Also: the normal clip list has more clips now (night, rain, fog, dusk), and the tutorial clips are NOT in it.
- [ ] NEW "Hazard test (14 clips)" button, bottom of the hazard menu: like the real test: 14 clips with 15 hazards in all (75 points), back to back ("Clip 3 of 14"), no Hint, no feedback until the end, then a total score, PASS or not yet (pass mark 44 of 75), and a list where you tap a clip to practise it. Exit during the test ends it.

**B2. Car controls and "Show me" (new, 10 min)**
- [ ] A "Controls" chip sits to the right of the top button bar (Seat/Reset/Course/Lessons/Finish/Settings). Tap it: a panel of nine controls opens under the bar (Wash/Wipe, Front demist, Rear demist, Dipped, Main beam, Rear fog, Hazards, Horn, Handbrake) with icons. Switches light up green when on (Dipped and Main beam swap, like one lever); Wash/Wipe and Horn are push buttons. Check it does not cover the pedals or steering buttons, the icons are clear, and a swipe on the panel does not turn the view.
- [ ] Mock driving test: after about 75 seconds, on a straight stretch while moving, the examiner asks you to show one control ("When it is safe, show me how you switch on the rear windscreen demister"). A box shows the question and a countdown (8 s). Open Controls and press the right one: "Good". Do nothing, or press the wrong one: "Not in time" and one driving fault appears on the result sheet under "Vehicle checks". Tell me if the prompt fires at a bad moment (a junction, a bend), or never fires.
- [ ] Feedback in the game: Horn plays a two-note horn sound. Wash/Wipe shows a light spray and a wiper arm sweeping three times (with the wiper sound). Hazards flash both indicator lamps on the car (check in the chase view). Dipped or Main beam adds a headlight beam on the road ahead (best seen at night or in fog: try a night hazard clip or a night lesson; the beam may look weak in daylight). Rear fog, front and rear demist only light up on the panel (nothing to see in the game yet). Tell me if the horn is too loud or the wiper looks odd.

**B3. Achievements (new, 10 min)**
- [ ] Lessons list > "How I am doing" > "Achievements": 30 badges with icons, each showing "have of need" (for example "3 of 10") or "unlocked". Locked ones are faded. The title shows "N of 30".
- [ ] A green toast at the top ("Achievement unlocked" and the name) appears when one unlocks, on any screen: try knowing 10 signs, a first lesson, a first hazard clip, first theory pass, opening the app on 3 days in a row (3-day streak), knowing a flash-card ("Knew it" 25 times), spotting signs while driving (50 different), a clean emergency stop, passing a mock test. Tell me which unlock too early, too late or never.
- [ ] Not counted yet: the look-alike achievement ("ach_lookalike_pro") and the one Hydrogen cut ("ach_smtm_ready"). The counter for "best hazard test score" only counts a full Hazard test.

**B4. Full Licence paywall (new, 10 min). Test it with the beta switch OFF.**
- [ ] Settings > "Unlock all lessons: off" (it is ON by default while we test; with it on nothing is locked and you will not see the paywall). Now: Lessons list: only the first 3 lessons and "Try the controls" are open; the others say "Full Licence". Theory test: practice tests 1 and 2 open, 3 and up say "Full Licence". Hazard menu: the first 3 clips open, the rest say "Full Licence", and the "Hazard test" button and the "Mock driving test" button also lead to the paywall. Signs, Highway Code, flash-cards, stopping distances, puzzles stay free.
- [ ] Tap any locked item: the paywall says what is free and what the Full Licence opens, with "Unlock for £14.99", "Restore purchase" and "Not now". "Unlock" is a TEST purchase (no money is taken): it unlocks everything and returns you to where you were. "Restore purchase" works after a test purchase. Settings > Reset progress clears the test purchase too. Tell me if the wording is wrong, if the price should be different, or if anything that should be free is locked (or the other way round).
- [ ] The real store purchase (RevenueCat) is not wired yet: it needs the Google Play developer account and a product. The screen and the rules are ready for it.

**B5. 14-day plan and examiner start (new, 10 min)**
- [ ] Today screen (Lessons list > Today): two buttons at the top, "Smart plan" and "14-day plan". The 14-day plan shows "Day N of 14" and a "Next day" button (you choose when to move on). For the chosen time (5, 15 or 30 minutes) it lists that day's items: a sign group, a lesson, a hazard clip, a "Who goes first?" puzzle, a theory practice test. Tap each: does it open the right thing, with a readable title? The choice and the day are remembered.
- [ ] Mock driving test, the first seconds: you hear the examiner say "leave the test centre" at the start and "join the road" a moment later (before the first directions). Tell me if it is missing, repeated, or too early or late.

**C. Signs and Highway Code (15 min)**
- [ ] Signs > "Sign drives": 13 drives. Start one (for example "Signs that tell you to stop or give way"): it loads the map, the sat-nav takes you along the route, a card shows at each sign, and at the end you see which signs you met (missed ones greyed) with "Quiz these signs" and "Drive it again".
- [ ] On the maps: signs for stop, give way, no entry, ahead only, one way, junction ahead, and bends (left bends point left, right bends right) appear and face the right way, without looking like a forest of signs.
- [ ] Rules > Highway Code > open rule 19 (zebra crossing), 22 (pelican) and a few others: a diagram appears under the summary with a caption. About 50 rules have one.
- [ ] Highway Code home > "Stopping distances" (last row): slide the speed from 20 to 70 mph; the yellow bar (thinking) and red bar (braking) grow; tap Wet and Ice and the braking part doubles then grows a lot. The total in metres and car lengths matches the Highway Code (30 mph = 23 m).
- [ ] Highway Code home > "Who goes first?" (last row, new): 10 junction puzzles. A junction is drawn with coloured boxes (arrows show where each road user is heading, an orange bar shows a signal, "P"/"B"/"C" mark a pedestrian, bus or cyclist), a description under the picture, and 3 or 4 answers. After you answer you see the Highway Code rule and a one-line reason. Check: do the pictures match the descriptions (the vehicle comes from the arm the text says, turns the way it says), can you read the text, does the answer buttons fit? Send me a screenshot of any picture that is confusing; this is my first version of the drawing.
- [ ] Sign mastery (new): each sign in a group list has a small badge top right: grey ring (not seen), amber dot (learning), green tick (known). The group title shows "N of M known". Open a sign card: its ring turns amber. Do a sign quiz ("Quiz these signs", then finish it): the signs you answered get an amber dot; a sign becomes a green tick only after it was right on 3 different days with no mistake in the last 5 tries (so you will not see a tick today; tell me if the amber dots appear and stay after you close the app).
- [ ] "How I am doing" (new): blue button to the right of "Today" at the top of the Lessons list. A one-page summary: lessons completed and 3-star count, stage reached, coach level, rules to work on (faults due for review), signs known and learning, mock theory tests passed (43 of 50 or more), questions due for review, hazard clips tried and your best clip. "Copy as text" copies it so you can paste it to an instructor or parent. Check the numbers match what you have done, nothing personal is in it, and the text fits. It also lists your last 3 mock driving tests (date, Pass or Not yet, driving faults out of 15, serious and dangerous counts, and the categories marked); take a mock test and check it appears.
- [ ] "Today" (new): the blue row at the top of the Lessons list. Choose 5, 15 or 30 minutes. You get a short list: due theory reviews first (if any), new signs (the most-tested first, skipping ones you know), your next unfinished lesson, the hazard clip you scored lowest on (or never tried), flash-cards, and at 30 minutes a 15-question mini mock. Tap an item to start it. Check: does each item start the right thing, does the 5/15/30 choice change the list and stay chosen next time, is the order sensible? A fault from a recent drive (one that is due for review) picks the lesson that teaches it, with the reason shown.
- [ ] Signs groups are no longer empty inside (stop and give way group shows 5 or more signs).

**D. Lessons and tests (20 min)**
- [ ] Lessons list: stage headings are in order Stage 0, 1, 2 and so on without repeats; lessons are numbered one after another.
- [ ] Six buttons at the bottom of the lesson list all fit: Theory test, Hazard practice, Signs, Rules, Mock driving test, Free drive.
- [ ] Stage tests (new from Hydrogen): at the end of each stage there is a short test of 4 questions. Tell me if stage 0 asks about bus lanes (it should not; I have told Hydrogen).
- [ ] Theory test: mock tests now go up to 15. Open one from 11 to 15 and check the question count (50), timer (57 min) and the pass mark (43).
- [ ] Mock driving test on Wolverhampton (route and examiner), then on Coventry, the ring road and the M54: they now follow a fixed route with the examiner's directions, and in about one test in three an emergency stop. Tell me if the route drives end to end or the car ends up off the route.
- [ ] Loading screens show a tip (20 new tips) and the first-run tutorial has a fifth card "Learn as you go".

**E. Install and general**
- [ ] The app starts without a red console. Open the Settings > Copy bug report and tell me if the frame rate and worst frame time look OK (no long stutter on the city maps).

## Details for each item (needs a new build first)
- [ ] **Controls layout (rules in docs/specs/touch-controls.md).** Settings > "Controls: right-handed / left-handed" mirrors steering, pedals and indicators (the left indicator stays on the left of the pair). Steering buttons are now at least 56 dp wide (about 8.5% of the screen) with a small gap. While the STOP banner shows, the lesson line hides. Check both layouts: can you reach everything, does free look still work, do the buttons overlap anything?
- [ ] **Text size and touch sizes (from Android guidance: text at least 16 sp, buttons at least 48 dp).** Settings now has "Text size: Normal / Large / Extra large" (tap to cycle). All main button and text sizes go through one place now, with a 16 sp floor, and button text is a little bigger. Check Settings, the lessons list, theory, signs and hazard screens at Normal and at Extra large: nothing should be cut off or overlapping. Tell me which screens overflow at Large.
- [ ] **Hazard screen fixes (your screenshots).** (1) Each clip now ends 3 s after the hazard is over (when its window ends or you have driven past the person or vehicle who is the hazard): clips went from 32 to 42 s down to 17 to 30 s. (2) The start text is wrapped in a large box (it was cut off on both sides). (3) Exit, View and Hint buttons are bigger (about 20% of the screen wide, 14% tall) with larger text; a tap on a button no longer counts as a hazard tap (View and Hint used to). (4) "Tap anywhere when you see a hazard" is larger with a backing, and the progress line is thicker. Check all of it, and tell me if the buttons are now the right size or still too small.
- [ ] **Sign drives (new).** Signs screen > "Sign drives" (13 short drives on Coventry, the ring road and the M54, one per group of signs). It loads the map, the sat-nav takes you along the route (spoken directions), a card appears at each sign you reach, and at the end you see which signs you met (the ones you missed are greyed), with "Quiz these signs". Also check the sign pictures on the maps now include stop, no entry, ahead only, junction ahead and bend signs facing the right way, and that it does not look like a forest of signs.
- [ ] **Hazard practice changes (your feedback).** (1) Clips now play from behind the car (chase view) by default; the "View: chase / seat" button at top right switches to the driver's seat. (2) Each clip now stops about 3.5 s after its last hazard (it used to run 11 to 16 s on). (3) Help if you cannot find the hazard: a "Hint" button during the clip (a tip on what to look for; once the hazard starts to develop a yellow ring shows where; using it caps that clip's points at 3 of 5), and after the clip a "Show me" button next to each hazard: replays it at half speed with the hazard circled and the explanation on screen. Check the ring sits on the right person or vehicle (the game picks the road user that moves most in the hazard window; Hydrogen will mark the exact one), the chase view does not hide the hazard, and Show me ends back on the results.
- [ ] **Lesson list order (your video 2026-12-06).** The list printed a stage heading every time the stage changed while following the lesson file numbers, so stages repeated and jumped (28 was Stage 4, 29 Stage 1...). Now every stage appears once, in order (Stage 0 to 8), the lessons inside a stage in order, and the numbers are 0, 1, 2, ... in the order you see them. Check the whole list scrolls in a sensible order, the "Final test: Mock driving test" lessons are last, and nothing is missing.
- [ ] **Fixes from your report (2026-12-06):** (1) Signs groups were empty inside (a wrong key in my loader for Hydrogen's file): each group should now list its signs with pictures; (2) the Settings close button is now an "X" at the top right (the bottom Close is gone); (3) the lesson menu bottom row now has six buttons: Theory test, Hazard practice, Signs, Rules, Mock driving test, Free drive: check they fit and none overlap; (4) "Mock driving test" was not reachable from any menu before: it now starts the Wolverhampton mock test (pre-test question, route, examiner, result sheet).
- [ ] **Examiner feedback on the result sheet and "Practise this next" (new).** The result sheet now has a short examiner comment under each fault category, and a "Practise this next" button. The normal drive debrief has a "Practise next" button too. It lists the rules you faulted most (worst first) with: Rule card, Flash-cards (for that rule), Questions (a short theory test on the topic) and Revision (a short sheet). Check the comments sound like an examiner and match the fault, the buttons only light up when there is something behind them, and Back returns to where you were.
- [ ] **Mock driving test follows a real route (Wolverhampton).** The car starts at the route's start. The examiner speaks directions about 100 m before each decision ("At the end of the road, turn left", "At the roundabout, take the second exit", "Follow the road ahead"); in the middle the examiner says the independent driving brief and the sat-nav takes over for that section; in about one test in three there is an emergency stop on a straight bit. The test ends when you reach the end of the route. If you leave the route for more than 15 seconds the examiner goes quiet and the sat-nav takes you on. Check the directions are said at the right moment for the junction you are at, and tell me about any wrong or confusing one (give the road).
- [ ] **Show me, tell me pictures.** On the pre-test answer page a labelled picture shows where to look or what to touch.
- [ ] **Result sheet uses the official category names** (for example "Use of speed", "Move off (safety)").
- [ ] **Coach fades as you improve ("Coach hints: adaptive" in Settings).** Each kind of advice (junction, roundabout, crossing, cyclist ahead) gives up to 3 clean approaches in a row at full, then drops to a shorter, lighter version; a serious fault brings it straight back. Check it does not go silent too soon. "Reset progress" clears it.
- [ ] **Highway Code browser (new).** Rules screen, bottom left: "Highway Code". All 307 rules by section (14 sections), a search box (a rule number like 126, or words like "roundabout"), and "Knowledge cards" (32 short cards for rules that cannot be driven). Open a rule: its strength (MUST, MUST NOT, SHOULD, Advice), a plain summary, how the app teaches it, the game's rule card and sign pictures you can tap (Back returns to the rule), any knowledge card for it, and "Read it on GOV.UK" (opens the browser). Check the text fits, scrolling is smooth, and the summaries match what you know of the Code.
- [ ] **Real signs in the maps (new).** Warning and information signs now appear with their real pictures beside the road: roundabout ahead, traffic signals ahead, give way, road narrows, pedestrians in road, one way, dual carriageway ends, queues likely (plus the school signs and speed limits that were already there). Check they face you as you drive towards them, the picture is readable from a distance, and nothing floats in the middle of the road. Bend signs are not drawn yet (the data does not say which way the bend goes). The signs sit on a grey backing board.
- [ ] **"You are passing a sign" card (new).** The first time you approach a sign, a small card pops up on the left with its picture, name and what to do (6 seconds, at most twice per sign ever, never in a mock test). Check it appears at a good moment, does not hide the road, and the wording matches the sign.
- [ ] **Flash-cards (new).** Rules screen, bottom right: "Flash-cards". 10 cards a session: a question; tap the card to turn it over (answer and Highway Code rule); then "Knew it" or "Not yet". Cards you did not know come back after 1, 3, 7, 14 and 30 days; cards you knew are set aside until the whole deck (111 cards) has been through. Check the text fits the card and the buttons only work after you turn it over.
- [ ] **Mock driving test now starts like the real one.** Lessons > Mock test: first a screen with the examiner's welcome (voice), the eyesight-check note, then one "tell me" vehicle safety question: read it, say your answer out loud, tap "Show the answer", then "I knew it" or "Not yet" ("Not yet" counts as one driving fault on the result sheet, as in the real test). Then the drive: the examiner's opening lines are spoken; in about one test in three the examiner warns you ("Shortly I will ask you to stop in an emergency") and later says "Stop!" with a red STOP banner; stop as fast and straight as you safely can. The examiner says pass or fail at the end. Check voices are not cut off and not too loud.
- [ ] **Emergency stop practice scenarios** (3 in the lessons, suburb and rural): a warning at 4 s, "Stop!" at 13 s. A good stop gives a green "Good emergency stop"; slow reaction, gentle braking or swerving gives a fault. Tell me if the distances feel too strict or too easy.
- [ ] **Coach prompts now use Hydrogen's script and voice.** On the city maps, advice before junctions, roundabouts, zebra crossings and cyclists ahead, spoken (if Coach voice is on and Coach hints is on Full). Check wording, timing and that it is not too chatty.
- [ ] **14 hazard awareness clips** (Theory menu > Hazard awareness practice): each opens on its own map and plays from the driver's seat. Tell me which clips look wrong (a hazard in the wrong place, someone walking through a wall, a clip that is too hard or too easy).
- [ ] **Hazard awareness practice (new, one sample clip).** Theory test menu > "Hazard awareness practice". The clip loads the suburb map, then you watch from the driver's seat: a quiet street with a parked van; tap anywhere when you see a hazard start to develop (here a child steps out from behind the van). Check: the view is the driver's seat, the van and child appear in the right place on the road, tapping flashes a yellow border, tapping early scores 4 or 5 of 5, tapping all the time scores 0, the result screen explains the hazard, "Watch again" and Back work. The real clips come from Hydrogen (R79.1); this one is a test.
- [ ] **Theory review (spaced repetition).** Theory menu, bottom left: "Review due (N)". Questions you get wrong in any theory test (numbered tests, Quick 10, topic tests) come back tomorrow, then after 3, 7, 14 and 30 days as you get them right; right at the end of that ladder and they are learned. Check: get a few wrong, finish the test, then the button should say "Review: none due" until tomorrow (change the phone date to test) and then offer them. Check it does not collide with the Back button.
- [ ] **Mock driving test result sheet (new).** After a mock driving test, the result screen has a "Result sheet" button: a table like the real test's, fault categories down the side (for example "Junctions: observation", "Use of speed") with driving, serious and dangerous marks across, worst first, the total and Practice pass or fail. Tap a row to see the rule card for that fault; Back returns to the sheet. Check it reads like the real thing and nothing is cut off.
- [ ] **Signs and markings screen (data is now in: 307 signs in 30 groups).** The lesson menu now has a "Signs" button (bottom row, between Theory test and Rules). Until Hydrogen delivers the catalogue it shows "No signs found yet". When the data is in: groups list with search, a grid of sign pictures, a card for each sign (picture, what it means, what to do, Highway Code rule, look-alikes you can tap), and "Quiz these signs" (10 questions made from the signs: picture to meaning and meaning to picture). Check pictures are sharp and not stretched, text fits, and the quiz answers are right.
- [ ] **Picture questions in the theory test** (614 sign questions now in the topic tests, "Short tests by topic"): a sign picture above the question, or answers as a 2 by 2 grid of pictures.
- [ ] **"How to drive" tutorial.** After the age check there are now four cards (steer with < and >, gas and brake, indicators, swipe to look), each read aloud once, then "Try 3 lessons free". Replay from Settings > How to play > "Show welcome again". Check the wording matches the controls you actually have, and that the voice is not cut off when you tap Next.
- [ ] **"Try the controls" lesson** (lesson 0, free, not one of the 3 free lessons): on the quietest road, drive to a marked point, stop and indicate. It should be impossible to fail by clumsiness.
- [ ] **Guided coach (first version, text only).** On the city maps (Wolverhampton, Coventry, M54, ring road and so on, in lessons and free drive) the amber strip at the top now gives advance advice before things: "Traffic lights ahead: slow down and be ready to stop", "Give way ahead...", "Stop sign ahead...", "Roundabout ahead...", "Zebra crossing ahead...", "Junction ahead: check your mirror, signal...". Check it comes at a sensible distance (not too late, not too early), once per place, and does not cover other hints. In mock tests it should be silent (like an examiner). Settings has "Coach hints: full / light / off". Tell me which prompts are wrong or missing. This is the start of the guided coach in the plan; the proper script and voice come from Hydrogen.
- [ ] **Leeds and Birmingham are gone from the app.** Course button should only cycle the maps we keep. Lessons 49 to 51 and Mock Test C used Birmingham and will be hidden until Hydrogen moves them to other maps. "Show welcome again" moved from Settings to the bottom of How to play.
- [ ] **Smoothness work (for the AI-car stutter).** Three changes: the three mirrors now take turns (one redraws per frame, about 20 times a second each, and look 160 m back instead of 250), the on-screen controls no longer make garbage every frame, and Android frame pacing is on. Compare against the last build on Birmingham and Coventry, the heaviest maps. Settings has a new "Mirrors: on/off" switch: turn mirrors off and see whether that helps more. Tell me what you see.
- [ ] **Leeds city centre map** (new, appears under the Course button): loads, roads and lanes look right, bus lanes and one-way streets work, the lap is drivable. (No people walk there yet: Hydrogen is adding routes.)
- [ ] **Red error "Can't add component CapsuleCollider" (bug report 2026-12-06).** Cause: the crossing-light poles used a built-in cylinder, which the phone build cannot make. The lights are now plain boxes. Check: no red text at the bottom left on any map; crossing lights still show (a pole with three lenses at signalled crossings, for example Coventry or Birmingham).
- [ ] **Steering buttons half the size.** "<" and ">" are now half as wide and half as tall, bottom left. Check they are still easy to hit with a thumb; tell me if you want them a bit bigger or in a different place.
- [ ] **AI cars stutter then go.** I changed one likely cause: Android frame pacing (the phone runs at 120 Hz while the game asks for 60, which can make moving cars judder). I could not see it in the simulation itself: the AI cars' speeds are smooth there. Check whether it is better. If not: tell me which map, whether it happens as cars appear or all the time, then paste the bug report straight after (it now includes the worst frame time).
- [ ] **Richer bug report.** Settings > Copy bug report now also carries the frame rate and worst frame time, the scene, the controls mode, and the last errors (message, the first lines of the stack, how many times). If something stutters again, paste the report straight after: it should name the error without a video.
- [ ] **Rain following gap (new rule `GB.WX.WET_GAP`).** In a rain scenario (a lesson variant with rain), following a car closer than 4 s gives a minor fault (under 4 s for 3 s), serious under 2.5 s. It replaces the 2-second rule while it rains. Dry weather is unchanged at 2 s.
- [ ] **Stutter and red text on the roundabout course (bug report 2026-12-05).** The red lines in your video were the Unity console repeating a NullReferenceException every frame. Cause found: the crossing lights from the previous course were still being updated after you changed course. Fixed. Check: Free drive, press Course until you reach "Single-lane roundabout", drive for 30 s. No stutter and no red text. Also try Course through all maps in turn.
- [ ] **New controls: steering buttons.** Bottom left there are now two big buttons, "<" and ">", instead of the wheel. Hold one to steer (the wheel turns progressively, about 0.6 s to full lock) and let go to centre. Settings has "Steering: buttons / wheel" to go back to the wheel. Tell me if they steer too fast or too slow, and where you want them.
- [ ] **New controls: free look.** Put a finger anywhere that is not a button (the sky, the road in the middle) and swipe: the view turns that way; let go and it swings back ahead. Works in both Chase and Seat views. The old "Look left / Look right" buttons are gone. Check it works while holding gas or steering with the other thumbs, and that it does not trigger when you tap the top row of buttons.
- [ ] **Sat-nav voice.** In an independent-driving drive or the mock test, the sat-nav now speaks ("In 200 metres, turn left", "Now, turn left", "Recalculating your route", "You have arrived"). Check each is said once per step, is not cut off by the coach, and matches the text on screen. Switch Coach voice off in Settings: it should go quiet.
- [ ] **Colour changes for colour-blind players.** Crossing lights green is now blue-green; cycle lanes are teal (not green); debrief Serious is amber-orange and Dangerous is pinker; Pass and Fail colours changed. Check they still look right and the three severities are easy to tell apart.
- [ ] **Credits page** now shows the full list from the content pack (maps, Highway Code, voice, sounds, fonts, engine).
- [ ] **Keep left on dual carriageways (rule changed).** Staying in the right-hand lane with nothing to overtake now gives a minor fault after 6 s (was 10 s), and a serious one if faster traffic is close behind you for 3 s. Check on the ring road and M54 that this feels fair, not nagging.
- [ ] **Stopping on zig-zags (new rule `GB.PARK.ZIGZAG`).** Zig-zag lines beside a crossing: stop on them for 2 s with nobody crossing: minor fault; over 3 s: serious. Stopping for someone waiting or crossing, or behind a stopped car, should be fine.
- [ ] **Amber at crossing lights.** Drive towards lights at about 25 mph; when they turn amber with plenty of room you should stop; going through gives a serious fault. Very close when it turns amber: no fault.
- [ ] **Stopping on the crossing.** Stop with your front on the crossing for 2 s: minor fault; 4 s: serious.
- [ ] **Settings layout.** The bottom buttons are now two rows of three: Copy bug report, How to play, What's new; then Credits, Show welcome. Check nothing overlaps the Close button or runs off the screen, on your phone.
- [ ] **Credits page** (Settings > Credits): the OpenStreetMap, Highway Code, coach voice (CC BY 4.0) and sound credits read well and scroll. The voice credit is a licence requirement, so tell me if it is cut off.
- [ ] **Hints at the top of the screen** for the new things: "Bus lane: keep out while it is in use", "Cycle lane: keep out", and at signalled crossings (within about 40 m) the light state, such as "Crossing lights red: stop at the line". Check they appear at the right time and do not hide the road.
- [ ] **Zig-zag lines** beside zebra crossings (most visible on Coventry): white zig-zags along both kerbs. Some may stop short on one side.
- [ ] **First-run screens.** Clear the app's data (or install on a fresh phone): Welcome, Age check (18 or older), then "Try 3 lessons free", then the lesson menu. "I am under 18" shows the notice and a Close button. They should not appear again on the next launch. The line "Map data © OpenStreetMap contributors" is at the bottom.
- [ ] **Flashing amber at pelican crossings.** Drive up while the light flashes amber with the crossing clear: no fault. Someone on the crossing and you drive over the line: serious fault. (Only pelicans flash; puffins and toucans do not.)
- [ ] **Lessons 39 to 44** (mini-roundabouts, lights and crossings, bus and cycle lanes, speed limit changes): each opens, the start position is on a sensible road, the lesson's rule actually comes up on the route, and the explanation after the drive matches what happened. Tell me which lesson and scenario number if a route is wrong.
- [ ] **Birmingham city centre map** (new): appears when you cycle courses with the Course button. Check it loads in reasonable time, roads look right, bus lanes (red) and cycle lanes (green) appear, nothing is floating or missing, and the lap route works.
- [ ] **Lessons 45 to 48** (zebra crossings, school streets, dual carriageway driving, Mock Test B): each opens, starts on a sensible road, and the rule being taught comes up.
- [ ] **All screens' texts.** About 54 more button and label texts now come from the strings file. Skim the Rules screen, theory test, lesson screens and Settings for any blank, cut-off or odd text.
- [ ] **Speed limit drops (new rule `GB.SPD.ZONE_CHANGE`).** Drive from a 40 mph road onto a 30 mph road at 40 mph: expect a fault saying you reached the sign too fast. Slowing down before the sign: no fault. Watch for false faults when the limit changes at a junction.
- [ ] **Bus lanes (new rule `GB.BUS.LANE_HOURS`).** Red lane with a white edge line. Drive in one for 2 s: minor fault; for about 4 s or 30 m: serious. Signalling left into a side road should not fault. Check they look right on Wolverhampton (Ring Road) and the ring road map.
- [ ] **Cycle lanes (new rules `GB.VRU.CYCLE_LANE_SOLID` and `GB.VRU.CYCLE_LANE_BROKEN`).** A green strip beside the left lane, with a solid (mandatory) or broken (advisory) edge line. Drive normally in the lane: no fault. Drift left so the car sits on the strip: minor fault after a moment (solid) or after about 3 s (broken); worse with a cyclist near. Check the strip does not look like part of the driving lane or cover pavements oddly.
- [ ] **Crossing lights (new rule `GB.XNG.LIGHT_CROSSINGS`).** Pelican, puffin and toucan crossings now have a pole with red, amber and green lights, each on its own cycle (about 40 s). Drive up on red and stop behind the line: no fault. Drive over the line on red: fault (serious; minor if you only creep over). Check the lights are visible from a distance, face the oncoming car, and change colour. Not judged yet: amber, flashing amber, blocking the crossing.

- [ ] **Short theory tests by topic.** Theory menu, scroll below the 10 practice tests: five topic tests (signalled crossings, bus and cycle lanes, speed limits and zones, dual carriageways, mini-roundabouts). Each opens a short test; check the questions read well and the answers are right.

## In the last build (installed on the phone)
- [ ] **How to play** (Settings): the help pages and the "how you are judged" cards read well and scroll.
- [ ] **Rules screen:** grouped by topic; each topic has a **Revise** button that opens a short sheet.
- [ ] **What's new** (Settings): shows the changelog and scrolls.
- [ ] **Debrief:** each fault shows why it was minor or serious, plus a "Next time" tip.
- [ ] **Coach voice:** repeat the same fault twice in one drive; the second time the coach gives the tip.
- [ ] **Lessons list:** each lesson shows Easy/Medium/Hard and minutes; the learn card has a one-line summary.
- [ ] **Audio:** listen for crackle or clipping in voice lines and engine loops (the sounds were compressed).
- [ ] **Button texts:** Back / Next / Exit look and work as before.

## Still open from earlier builds
- [ ] **B1 (false "passed someone in the road"):** drive Tettenhall at 25 to 30 mph for a minute; there should be no such fault.
- [ ] **B2 (mini-roundabouts):** on Coventry, the path should curve round the painted disc, not straight over it.
- [ ] **Roundabout hint:** amber strip "Roundabout: go clockwise, signal left to leave" while on a roundabout.
- [ ] **Theory:** Quick 10, and "Practise wrong ones" after a result; answers in a different order each time.
- [ ] **Copy bug report** puts a report on the clipboard.

## B6. Saving progress (new)
- [ ] Do some lessons, press Home to leave the app, swipe it away from recent apps, reopen: stars, streak and sign progress are all still there.
- [ ] Reopen after a phone restart: same.

## B7. Small gaps closed (new)
- [ ] Car, open Controls, press Front demist: a pale mist on the windscreen clears from the top in about 4 seconds.
- [ ] With Dipped, Main beam, Front/Rear demist, Rear fog or Hazards on, small coloured lamps show under the Controls button (hazards lamp flashes). Close the panel to see them.
- [ ] "Who goes first?": each car has its name under it (e.g. "Blue car") and matches the answer options.
- [ ] Sign quizzes: answering sign questions right (where the sign has look-alikes) counts towards the "Sharp Eyes" achievement (20 signs).

## B8. Hazard test timing and tap feel (new)
- [ ] Each hazard clip now starts about 5 seconds before the hazard begins to develop and ends about 3 seconds after: no long wait.
- [ ] Tap anywhere on the screen (you do not have to hit the cyclist); a short buzz tells you the tap registered.

## B9. Tidier driving screen (new)
- [ ] The row of seven buttons is now just "Menu" and "Controls". Menu opens: Seat/Chase, Reset, Course, Lessons, Finish, Settings. Each works, and the menu closes after a pick.
- [ ] Opening Controls closes Menu (and the other way round). You can still steer and use the pedals while a panel is open.
- [ ] Mirrors are 20% smaller. The fault tally is a small box under the left mirror. The speed limit sign sits next to your mph. The map name appears higher and goes after about 2 seconds.

## B10. Fixes from the second test (new)
- [ ] Controls panel opens and shows all nine controls with the Menu button still visible (it was empty after the tidy).
- [ ] No "junction ahead" voice (the text hint can still show). The red error box over the wheel is gone.
- [ ] Gas and brake are the same size (20% smaller). Both signal buttons sit on top of the gas pedal.
- [ ] Sign card ("You are passing a sign") is in the left column under the fault box, not over the wheel. The lesson goal line is just under Menu.
- [ ] In a stop-style lesson (pull up safely): after stopping 3 seconds a green "Done: see my result" button appears; tap it for the result. It does not appear in "drive to the finish point" lessons.

## B11. More small features (new)
- [ ] Settings has a "Vibration: on/off" button (tap it and feel a buzz); hazard taps buzz only when it is on.
- [ ] Signs home: first row "Look-alike signs"; open it, tap "Quiz these signs".
- [ ] "Show me, tell me" achievement counts the pre-drive question ("I knew it") and a Controls check passed in a mock test.
- [ ] Settings > Copy bug report now includes "Saved from earlier runs" (errors kept on the phone).
- [ ] Rules screen: rules without a title now show readable text, not codes (until Hydrogen adds the real titles).
- [ ] Hazard test: "Clip 3 of 14" shows at the top while a clip plays.
- [ ] Settings > Reset progress: lessons, stars and signs start again, but the Full Licence (if bought) and your settings (text size, left-handed, vibration) stay.

## B12. Subtitles (new)
- [ ] While the coach or examiner speaks (a coach hint, the mock test examiner, the sat-nav), the words show in a box in the middle of the screen for as long as the voice plays.
- [ ] Settings > "Subtitles: on/off" turns them off and on. "Copy bug report" now shows its status message on its own button.

## B13. First-launch question (new)
- [ ] After "Age check" a new screen asks "How much driving have you done?" with three buttons (new / a few lessons / driven before). Picking one moves on to the four "how to drive" cards.
- [ ] If you pick "driven before", Today (15 minutes) shows a hazard clip and a 10-question mini mock test as well as your next lesson. The other two answers keep the flash-cards.
- [ ] To see the question again: Settings > Reset progress (it restarts the first-launch screens).

## B14. Glossary (new; appears only once Hydrogen's R102 content is in)
- [ ] Rules screen has a "Glossary" button (four buttons along the bottom now: Back, Highway Code, Glossary, Flash-cards). It opens an A to Z list; typing in the box narrows it; each word shows its meaning and an example.

## B15. Signs in the world (Hydrogen R101)
- [ ] Drive Wolverhampton, Coventry, the ring road, suburb, rural and Queslett: many more different signs stand beside the road now (240 kinds on the maps, up from 28). The "You are passing a sign" card shows for them.
- [ ] M54 motorway: speed limit and warning signs now stand beside the carriageway and on the slip roads, as well as the blue junction signs.
- [ ] Hazard test: 42 clips to draw from now (16 at dusk, night, rain or fog). Nothing should feel too long, and the hazard should be close enough to see.

## B16. Fixes from the third test
- [ ] Glossary: tap a word to open it (it turns light blue and shows its Highway Code rules and small sign pictures); tap a sign picture to see the sign card and Back returns to the glossary; tap the word again to close it.
- [ ] Rules > Revise: the lists show plain names ("Pull away safely") instead of codes like GB.HAZ.BUS_PULL_OUT.
- [ ] Flash-cards: "Card 1 of 10" no longer sits under the Exit button.
- [ ] Settings > Reset progress (tap twice to confirm): goes straight to the welcome screens, the age check, "How much driving have you done?" and the how-to-drive cards, like a fresh install. Your purchase and settings stay.
- [ ] Sign quizzes: no two identical pictures as answers; A B C D badges fully visible; after the quiz, "See wrong answers" shows the pictures, and "All questions" steps through every question.

## B17. Free and paid (decided 2026-12-08)
Turn off Settings > "Unlock all lessons" first, otherwise nothing is locked while testing.
- [ ] Free: first 3 theory tests (and first 3 short topic tests), first 3 sign groups and 3 sign drives, first 3 rule topics, first 3 hazard clips, first 3 lessons, flash-cards, puzzles, glossary.
- [ ] Everything beyond that shows "Full Licence" and opens the paywall when tapped. The Look-alike signs row and the mock driving test and the hazard test are Full Licence only. Sign search only finds signs in the free groups.
- [ ] Free drive: while driving with no lesson, a clock "Free drive 3:00" counts down beside Controls. At 0:00 a screen offers Lessons or the Full Licence. Next day it starts again at 3:00. Reset progress does not give the minutes back.
- [ ] The paywall text lists what is free and what is paid.

## B18. New home, categories, history, quiz feedback (new)
- [ ] The app now opens on a landscape Home: five coloured tiles (Learn to Drive, Theory Test, Hazard Perception, Highway Code, Road Signs) with your progress on each, and a left column with Today's plan, History, My progress, Achievements and Settings.
- [ ] Each tile opens a coloured menu with big outlined buttons for what you can do there (like the 4-in-1 app). Check every button opens the right screen. Back (the arrow, or Back on the screen) returns Home.
- [ ] Driving screen: the Menu button's first item is now "Home". The lesson list has Home and Free drive at the bottom.
- [ ] History (Home > History, also under Theory Test and Hazard Perception): what you finished in the last 30 days, newest first, grouped by day: theory tests, quizzes, hazard clips and tests, lessons (stars), mock driving tests, with the score and Passed / Not passed. Finish a test, close the app, open History two days later: it is still there. Entries older than 30 days disappear.
- [ ] Quizzes (topic tests, sign quizzes, Quick 10, review): after you pick an answer it shows Correct / Incorrect at once, the right answer in green, a wrong pick in red, and the explanation. The numbered practice tests and mock test still keep the answers until the end.
- [ ] Picture answers: the one you tap is lit blue (and green/red after a quiz answer). The A B C D badges are fully visible.
- [ ] Settings: one button "Test as: everything open / free player / paid player" replaces "Unlock all lessons". Pick "free player" to see the Full Licence locks on theory tests, signs, rules, mock driving test and hazard test. (A test purchase from the paywall makes you a "paid player" and keeps everything open: that is why only the lessons looked locked before.)

## B19. Learn to Drive screens redesigned (new)
- [ ] Learn to Drive menu: dark theme, road picture in the header, big cards with coloured icons (Lessons, Free drive, Mock driving test, Sign drives, Today's plan) and arrows. The other four category menus use the same style in their colour.
- [ ] Lessons: stage bars, each lesson a card with stars, Easy/Medium/Hard, minutes and a green play button (a lock for locked stages, "Full Licence" if paid). Home and Free drive buttons along the bottom.
- [ ] Today's Plan: Smart plan / 14-day plan switch, 5 / 15 / 30 minute chips, task cards with icons, minutes and a tick box; 14-day plan shows "Day 1 of 14" and Next day.
- [ ] Sign drives: each drive shows its first sign, number of signs, time and a play button.
- [ ] Mock driving test intro: the briefing, an L plate and car, four fact chips and a big "Start mock test" button; the back arrow returns to Learn to Drive.

## B20. Lesson screens redesigned (new)
- [ ] Lesson intro: slim top bar with back arrow, wheel icon, "Lesson 0. Try the controls", a Free badge, minutes and your stars; left, the lesson picture and a facts strip (difficulty, duration, format); right, "About this lesson" with the summary and the key points as cards; Back, Highway Code and a big green "Start lesson" at the bottom.
- [ ] Drive result: "Well driven" or "Not quite yet", four number tiles (Minor, Serious, Dangerous, Good points), the pass rule, then See faults / Try again / Next.
- [ ] Quick quiz: question card, lettered answer cards, green and red after you answer with an explanation, Next.
- [ ] Lesson complete: three stars, what they mean, "What to remember" cards, Try again and Back to lessons.

## B21. Home, Progress, History and Achievements redesigned (new)
- [ ] Home: a "Your Progress" strip (percentage ring, lessons, theory and hazard counts; tap it for the Progress page) above six compact tiles. The left navigation reads Home, Today's Plan, Progress, History, Achievements, Settings.
- [ ] Progress (was "How I am doing"): tabs Overview, Driving Lessons, Theory Test, Hazard, Road Signs. Overview has the ring and four counts, a Learning Summary (stage reached, coach hints, rules to work on, questions for review) and an Activity box (streak, activities in 30 days). "Copy as text" still works.
- [ ] History: filter chips (All activity, Lessons, Theory tests, Hazard clips, Quizzes), a Last 7/14/30 days button (tap to change), four count tiles, then "No history yet" with a Start learning button or your list by day.
- [ ] Achievements: your progress card with trophy, count, bar and percent; each achievement shows its picture, description, "have / need" and a bar; unlocked ones are green.
- [ ] The left navigation stays on these four screens and highlights where you are.
- [ ] Progress > Overview > Activity: the right-hand box now shows "total learning time (last 7 days)", counted while you use the app (it pauses after a minute with no touch, and is kept when you reset progress). Use the app for a few minutes, then check it goes up.

## B22. Today's Plan, History tabs and Settings (new)
- [ ] Today's Plan now has the left navigation like History and Achievements. In the 14-day plan, "Previous day", "Day 3 of 14" and "Next day" let you move forwards and back.
- [ ] History: the filter chips are sized to their words (nothing cut off).
- [ ] Settings in panels: Driving (steering sensitivity slider you drag, steering help, coach hints, mirrors), Audio & Feedback (sounds, coach voice, subtitles, vibration as on/off switches), Controls (buttons or wheel; right or left handed), Display (text size), Tester tools (Test as open/free/paid, Reset progress), and four link cards (How to Play, What's New, Credits, Copy bug report). Scroll down for the lower ones.
- [ ] Settings opened from the driving screen's Menu goes back to driving; from Home it goes back to Home.
