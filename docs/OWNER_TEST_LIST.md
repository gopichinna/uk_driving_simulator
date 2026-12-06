# Things for the owner to test on the phone

Kept by Claude. Newest group first. Tick them off (or delete them) once you have tried them; paste the bug report (Settings > Copy bug report) for anything odd.
Everything below passes the automated tests; the phone is the only place these can be judged.

## Not yet in any build (needs a new build first)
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
