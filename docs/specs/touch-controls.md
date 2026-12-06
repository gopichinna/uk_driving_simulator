# Touch controls and HUD rules

Agreed 2026-12-06 from Android guidance (48 dp targets, 16 sp text), Fortnite's mobile design notes, and racing games (GRID, Asphalt, Mario Kart Tour). Every screen follows these.

1. **Sizes.** Touch targets at least 48 dp; text sized from the screen height through `UiScale` (the 16 sp idea made labels overflow on a 440 dpi phone, so the floor is 11 sp). Settings offers Text size: Normal, Large, Extra large.
2. **Layout.** Right-handed by default: steering left, pedals and indicators right. Settings has Controls: left-handed, which mirrors all of it (as GRID's Mirrored Mode).
3. **Steering.** Two hold-to-steer buttons (at least 56 dp wide, 4 dp apart), free look by swiping anywhere that is not a control.
4. **Pedals.** Gas is the largest, brake beside it; both light up and sink when pressed.
5. **Indicators.** Above the brake, so the pedal thumb signals without moving.
6. **Map and sat-nav.** Small and central; next turn and distance only, never a full map.
7. **One message at a time.** Priority: emergency stop, rule alert, sat-nav, coach tip. A lower message waits until the higher one has gone.
8. **Buttons are not hazard taps.** In the hazard test a tap on a button never counts as a hazard tap.
