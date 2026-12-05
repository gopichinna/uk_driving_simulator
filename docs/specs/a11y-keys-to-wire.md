# Accessibility (`a11y.*`) Keys to Wire — L to Local

Generated from `docs/specs/accessibility-audit.md` (R71.4). All keys live in `content/countries/gb/strings/en/ui.json` and `en-XA/ui.json` (<= 15 words each).

| Screen | Control / Element | `ui.json` Key | Screen-Reader Text |
|---|---|---|---|
| **Rules list** (`DriveGame.Rules.cs`) | Screen announcement | `a11y.screen.rules` | Rules list, grouped by topic with revision sheets |
| **Rules list** | `Revise` button | `a11y.rules.revise` | Open the revision sheet for this topic |
| **Rules list** | Rule row | `a11y.rules.row` | Open the rule card for {rule} |
| **Rule card** (`DriveGame.Rules.cs`) | Screen announcement | `a11y.screen.rule_card` | Rule card showing Highway Code explanation and tip |
| **Rule card** | GOV.UK link button | `a11y.rule_card.govuk` | Open the official Highway Code page in your browser |
| **Rule card** | `Back` button | `a11y.rule_card.back` | Go back to the rules list |
| **Revision page** (`DriveGame.TextPage.cs`) | Screen announcement | `a11y.screen.revision` | Topic revision sheet with key rules to remember |
| **What's new** (`DriveGame.TextPage.cs`) | Screen announcement | `a11y.screen.whats_new` | What is new in this version of L to Local |
| **Credits** (`DriveGame.Credits.cs` / `TextPage`) | Screen announcement | `a11y.screen.credits` | Credits and open-data licences for maps and sounds |
| **Text pages** (`DriveGame.TextPage.cs`) | `Back` button | `a11y.text_page.back` | Close this page and return |
| **How to play** (`DriveGame.Help.cs`) | Screen announcement | `a11y.screen.how_to_play` | How to play guide and fault marking overview |
| **How to play** | `Previous` button | `a11y.help.previous` | Go to the previous help page |
| **How to play** | `Next` button | `a11y.help.next` | Go to the next help page |
| **Theory test** (`DriveGame.Theory.cs`) | Screen announcement | `a11y.screen.theory` | Theory practice test with four answer choices |
| **Theory test** | Answer choice A–D | `a11y.theory.option` | Select answer {letter} |
| **Theory test** | `Exit` button | `a11y.theory.exit` | Exit the theory test and return to menu |
| **First-run** (`DriveGame.FirstRun.cs`) | Screen announcement | `a11y.screen.first_run` | Welcome, age check, and free lessons offer |
| **First-run** | `I am 18 or older` | `a11y.first_run.confirm_18` | Confirm you are 18 or older to continue |
| **First-run** | `I am under 18` | `a11y.first_run.under_18` | Select if you are under 18 |
| **Settings** (`DriveGame.Debrief.cs`) | Screen announcement | `a11y.screen.settings` | Settings screen |
| **Settings** | `Copy bug report` | `a11y.settings.copy_bug_report` | Copy a plain-text bug report to your clipboard |
| **Settings** | `Reset progress` | `a11y.settings.reset_progress` | Delete all saved lesson progress and settings |
| **Settings** | `Close` button | `a11y.settings.close` | Close settings and return |
