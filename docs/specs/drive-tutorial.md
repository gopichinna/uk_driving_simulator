# Drive Tutorial Spec — "How to Drive" (`R74.2`)

Four-card swipeable tutorial shown once right after the 18+ age check (or re-opened from Settings).

---

## 1. Cards (`ui.json` + `en-XA`)

| Step | Title (`<= 22` chars) | Body (`<= 20` words, one idea) | `ui.json` Keys | Voice Key |
|---|---|---|---|---|
| 1 | `Steer with < and >` | `Hold < or > on the left to steer. Lane assist helps keep you centred.` | `tutorial.card.1.title`, `tutorial.card.1.body` | `voice.tutorial.steer` |
| 2 | `Gas and brake` | `Press the right pedal to go and the left pedal to slow or stop.` | `tutorial.card.2.title`, `tutorial.card.2.body` | `voice.tutorial.pedals` |
| 3 | `Indicators` | `Tap the left or right indicator before turning or changing lanes.` | `tutorial.card.3.title`, `tutorial.card.3.body` | `voice.tutorial.indicators` |
| 4 | `Swipe to look` | `Swipe the screen to look left or right at junctions and blind spots.` | `tutorial.card.4.title`, `tutorial.card.4.body` | `voice.tutorial.look` |

- **Buttons (`<= 22` chars):** `tutorial.btn_next` (`"Next"`), `tutorial.btn_start` (`"Start driving"`).
- **Accessibility:** `a11y.tutorial.card`, `a11y.tutorial.next`, `a11y.tutorial.start`.
