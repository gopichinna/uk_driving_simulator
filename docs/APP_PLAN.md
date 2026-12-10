# L to Local: the plan in one page (2026-12-06)

**What the app is.** A mobile game that teaches UK driving: learn the rules and signs, practise the theory test, train hazard awareness, then take a virtual driving test with a calm coach. English only for v1. A free tier (first lessons) and a paid tier, with an ad-free option.

## What we have built (the four pillars)

| Pillar | What is in the app now |
|---|---|
| **1. Learn to drive** | 53 lessons in 9 stages (controls, junctions, roundabouts, crossings, bus and cycle lanes, dual carriageways, motorways, weather) with 8 short stage tests; 258 scenarios; a calm voice coach that fades as you improve; steering buttons or wheel, free look, left-handed layout, text size; "Today" plan (5, 15 or 30 minutes) |
| **2. Signs and Highway Code** | All 307 signs in 30 groups (picture, meaning, what to do, look-alikes), sign quizzes, sign mastery badges, 13 "sign drives" on real maps, all 307 Highway Code rules in plain English with about 50 diagrams, 32 knowledge cards, flash-cards, stopping distances explainer, "Who goes first?" puzzles |
| **3. Theory and hazard** | 20 theory sets (the mock tests are 50 questions in 57 minutes, pass 43) plus topic tests, picture questions, spaced review of what you got wrong; hazard awareness: 34 clips, a guide with 12 hazard types and example clips, a real-test-style hazard test |
| **4. Virtual driving test** | Mock driving test on fixed routes (18 routes, examiner directions, independent driving with sat-nav, emergency stop in about one test in three, show me / tell me questions with pictures), a result sheet with the official fault categories, examiner feedback and "practise this next" |

**Maps in the app:** Wolverhampton, Coventry, ring road, M54 motorway, suburb, rural, Queslett roundabout, plus the small practice maps. Leeds and Birmingham were removed on purpose (no more maps before launch).

**Behind it:** an engine-free C# core with about 500 automated tests, a Python content pipeline (Hydrogen) that checks every piece of content, and an Android build I install on your phone.

## Where we are heading (in order)

1. **Make the hazard test real (now).** Fix or replace 7 broken clips, reach 14 playable clips with 15 hazards (Hydrogen R93), then a full 14-clip test.
2. **Polish and trust (next).** Fix every overlap and layout problem you find at Normal and Large text; stage tests that really test their stage; routes checked on every map (Hydrogen R94); achievements and the daily plan finished (R95).
3. **Beta (soon).** Test matrix and instructor review pack are written (Hydrogen R92). Next: a small group of real learners and one driving instructor reviews the rules, the examiner's marking and the hazard clips.
4. **Store release.** Store text and screenshots from the app as it really is, privacy and age gate (done), content freeze, then the first release.
5. **After launch (frozen until then).** Reversing manoeuvres and parking (v1.1), more maps only if learners ask, other languages, iOS.

## What we are NOT doing before launch
No new maps. No new rule families. No new languages. Everything goes into making the four pillars solid.

## How to help most
- Test with the list at the top of `docs/OWNER_TEST_LIST.md` and send screenshots of anything that looks wrong.
- Tell me which screens are hardest to use on your phone.
- Decide when we are ready to invite beta testers (the invitation text is ready).

## Update 2026-12-08
- **Signs:** all 307 now have real pictures (204 official DfT images under the Open Government Licence, 103 drawn from Highway Code / TSRGD descriptions: Hydrogen R98 and R99). A "Look-alike signs" practice row is on the signs home.
- **Hazard test:** each clip plays from 5 s before the first hazard starts to develop until 3 s after it is over (about 15 s on average across 40 clips); tap anywhere, a short buzz confirms the tap (can be turned off in Settings).
- **Driving screen tidied:** one Menu button plus Controls, 20% smaller mirrors, gas and brake the same size with both signals on top of gas, fault tally and sign card moved off the steering wheel, a green "Done: see my result" button after you stop in a stop-style lesson.
- **Safer saving:** progress saves when you leave the app; loaders survive damaged data; "Reset progress" keeps the purchase and your settings; errors are kept on the phone for bug reports.
- **Next:** Hydrogen R100 (rule titles, the 20 uncovered rules, sign quiz depth, placed-signs audit, hazard test blueprint); then the owner test pass, beta, and the design polish (animations, home screen) after the core is tested.
