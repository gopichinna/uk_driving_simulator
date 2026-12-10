using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The home screen and the category menus: the app is organised by what you want to do (Learn to drive, Theory test, Hazard perception, Highway Code, Road signs), each with its own
    /// colour and a short list of what you can do there, like the best theory apps. What sets this app apart is the first one: driving a real city.
    /// </summary>
    public sealed partial class DriveGame
    {
        private static bool s_homeShown;
        private string _category = "";

        private static readonly Color DriveBlue = new Color(0.11f, 0.38f, 0.72f), TheoryGreen = new Color(0.13f, 0.55f, 0.18f), HazardRed = new Color(0.68f, 0.10f, 0.14f),
            CodeTeal = new Color(0.0f, 0.58f, 0.62f), SignOrange = new Color(0.93f, 0.40f, 0.10f);

        private void OpenHome() { SyncDerivedCounters(); s_homeShown = true; SetMode(Mode.Home); }
        private void OpenCategory(string id) { _category = id; _categoryScroll = Vector2.zero; SetMode(Mode.Category); }
        private Vector2 _categoryScroll;

        private Color CategoryColour(string id) => id switch { "drive" => DriveBlue, "theory" => TheoryGreen, "hazard" => HazardRed, "code" => CodeTeal, _ => SignOrange };

        private void StartFreeDrive() { LessonSession.End(); _director = null; _nav = null; SetMode(Mode.Driving); }

        // ---------------- home ----------------

        private static void Pic(Rect r, Texture2D t) { if (t != null) GUI.DrawTexture(r, t, ScaleMode.StretchToFill, true); }

        private void DrawHome(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.04f, 0.07f, 0.15f, 1f));
            float sideW = KitSideNav(W, H, "home");

            // Banner with the skyline, the title and the profile button.
            float bannerH = H * 0.17f;
            Pic(new Rect(sideW + 2f, 0, W - sideW - 2f, bannerH), UiArt.Banner((int)(W - sideW), (int)bannerH));
            GUI.Label(new Rect(sideW + W * 0.025f, H * 0.025f, W * 0.6f, H * 0.08f), "Learn to Drive in the UK", new GUIStyle(_bigStyle) { alignment = TextAnchor.MiddleLeft, fontSize = UiScale.Font(H, 0.065f), normal = { textColor = Color.white } });
            GUI.Label(new Rect(sideW + W * 0.025f, H * 0.105f, W * 0.6f, H * 0.045f), "Theory  •  Practice  •  Real Road Skills", new GUIStyle(_smallStyle) { alignment = TextAnchor.MiddleLeft, fontStyle = FontStyle.Normal, fontSize = UiScale.Font(H, 0.032f), normal = { textColor = new Color(1f, 1f, 1f, 0.85f) } });
            float pf = H * 0.095f; var prof = new Rect(W - pf - W * 0.02f, H * 0.03f, pf, pf);
            Pic(prof, UiArt.Disc((int)pf, new Color(0.12f, 0.3f, 0.6f)));
            Pic(new Rect(prof.x + pf * 0.22f, prof.y + pf * 0.2f, pf * 0.56f, pf * 0.56f), UiArt.Icon("user", 128, Color.white));
            if (GUI.Button(prof, GUIContent.none, GUIStyle.none)) OpenSettings();

            // The progress strip: one number for everything, and the four counts.
            var o = OverallNumbers();
            float gx = sideW + W * 0.02f, gw = W - gx - W * 0.02f;
            var strip = new Rect(gx, H * 0.195f, gw, H * 0.135f);
            Pic(strip, UiArt.Tile((int)strip.width, (int)strip.height, new Color(0.1f, 0.17f, 0.34f), new Color(0.08f, 0.13f, 0.27f), H * 0.03f));
            Pic(new Rect(strip.x + 2, strip.y + 2, strip.width - 4, strip.height - 4), UiArt.Tile((int)strip.width - 4, (int)strip.height - 4, new Color(0.08f, 0.14f, 0.3f), new Color(0.07f, 0.12f, 0.25f), H * 0.028f));
            float rs = strip.height * 0.88f;
            Pic(new Rect(strip.x + strip.height * 0.12f, strip.y + (strip.height - rs) / 2f, rs, rs), UiArt.ProgressRing((int)rs, o.Fraction, Teal, new Color(1f, 1f, 1f, 0.12f)));
            GUI.Label(new Rect(strip.x + strip.height * 0.12f, strip.y, rs, strip.height), $"{Mathf.RoundToInt(o.Fraction * 100)}%", KitText(H, 0.036f, Color.white, true, TextAnchor.MiddleCenter));
            float sx = strip.x + strip.height * 1.15f;
            GUI.Label(new Rect(sx, strip.y + strip.height * 0.2f, strip.width * 0.2f, strip.height * 0.35f), "Your Progress", KitText(H, 0.036f, Color.white, true));
            GUI.Label(new Rect(sx, strip.y + strip.height * 0.52f, strip.width * 0.2f, strip.height * 0.3f), "Across all learning", KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.7f)));
            var stats = new (string icon, string value, string label)[] { ("wheel", $"{o.LessonsDone} / {o.LessonsTotal}", "Lessons"), ("clipboard", $"{o.TheoryPassed} / {o.TheoryTotal}", "Theory"), ("video", $"{o.ClipsTried} / {o.ClipsTotal}", "Hazard") };
            float cx0 = strip.x + strip.width * 0.36f, cw = strip.width * 0.19f;
            for (int i = 0; i < 3; i++)
            {
                float cx = cx0 + i * cw;
                Fill(new Rect(cx - 8, strip.y + strip.height * 0.18f, 2f, strip.height * 0.64f), new Color(1f, 1f, 1f, 0.12f));
                KitIcon(new Rect(cx + 8, strip.y + strip.height * 0.3f, strip.height * 0.36f, strip.height * 0.36f), stats[i].icon, Color.white);
                GUI.Label(new Rect(cx + 8 + strip.height * 0.42f, strip.y + strip.height * 0.14f, cw - strip.height * 0.5f, strip.height * 0.4f), stats[i].value, KitText(H, 0.036f, Color.white, true));
                GUI.Label(new Rect(cx + 8 + strip.height * 0.42f, strip.y + strip.height * 0.5f, cw - strip.height * 0.5f, strip.height * 0.32f), stats[i].label, KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.7f)));
            }
            KitIcon(new Rect(strip.xMax - strip.height * 0.55f, strip.y + strip.height * 0.28f, strip.height * 0.44f, strip.height * 0.44f), "chevron", Color.white);
            if (GUI.Button(strip, GUIContent.none, GUIStyle.none)) OpenMyProgress();

            // The six tiles.
            float gy = H * 0.355f, gh = H - gy - H * 0.035f, gap = W * 0.014f, tw = (gw - 2 * gap) / 3f, th = (gh - gap) / 2f;
            var tiles = new (string id, string name, string desc, string art, Color top, Color bottom)[]
            {
                ("drive", "Learn to Drive", "Lessons, free drive and the mock driving test", "car", new Color(0.12f, 0.5f, 1f), new Color(0.07f, 0.33f, 0.82f)),
                ("theory", "Theory Test", "Practice tests, quizzes and the mock test", "clipboard", new Color(0.12f, 0.7f, 0.3f), new Color(0.06f, 0.5f, 0.2f)),
                ("hazard", "Hazard Perception", "Practise clips and take the hazard test", "video", new Color(0.92f, 0.22f, 0.3f), new Color(0.72f, 0.1f, 0.18f)),
                ("code", "Highway Code", "Every rule in plain English and the glossary", "book", new Color(0.05f, 0.72f, 0.75f), new Color(0.0f, 0.52f, 0.58f)),
                ("signs", "Road Signs", "Learn every sign, quizzes and sign drives", "signs", new Color(1f, 0.58f, 0.1f), new Color(0.92f, 0.38f, 0.05f)),
                ("free", "Free to Try", "3 free lessons, tests, sign groups and hazard clips, plus 3 minutes of free drive a day", "gift", new Color(0.5f, 0.42f, 0.9f), new Color(0.33f, 0.28f, 0.72f)),
            };
            for (int i = 0; i < tiles.Length; i++)
            {
                var t = tiles[i];
                var r = new Rect(gx + (i % 3) * (tw + gap), gy + (i / 3) * (th + gap), tw, th);
                Pic(r, UiArt.Tile((int)r.width, (int)r.height, t.top, t.bottom, H * 0.03f));
                float artS = Mathf.Min(r.width * 0.3f, r.height * 0.5f);
                var ar = new Rect(r.xMax - artS - r.width * 0.05f, r.y + r.height * 0.2f, artS, artS);
                Pic(ar, UiArt.Illustration(t.art, 160));
                if (t.art == "signs")   // the "30" goes in the middle of the red ring, which is centred at (150, 90) of the 256-point picture and has an inner radius of 40
                {
                    float k = artS / 256f, cx = ar.x + 150f * k, cy = ar.y + 90f * k, side = 74f * k;
                    GUI.Label(new Rect(cx - side / 2f, cy - side / 2f, side, side), "30", new GUIStyle(_bigStyle) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(side * 0.62f), normal = { textColor = Color.black } });
                }
                float tx = r.x + r.width * 0.06f, textW = r.width * 0.55f;
                GUI.Label(new Rect(tx, r.y + r.height * 0.07f, r.width * 0.75f, r.height * 0.22f), t.name, new GUIStyle(_bigStyle) { alignment = TextAnchor.UpperLeft, fontSize = UiScale.Font(H, 0.038f), wordWrap = false, normal = { textColor = Color.white } });
                GUI.Label(new Rect(tx, r.y + r.height * 0.3f, textW, t.id == "free" ? r.height * 0.66f : r.height * 0.5f), t.desc, new GUIStyle(_textStyle) { fontStyle = FontStyle.Normal, fontSize = UiScale.Font(H, 0.026f), normal = { textColor = new Color(1f, 1f, 1f, 0.93f) } });
                if (t.id != "free")
                {
                    float pb = H * 0.065f;
                    Pic(new Rect(r.xMax - pb - r.width * 0.045f, r.yMax - pb - r.height * 0.07f, pb, pb), UiArt.PlayButton((int)pb, t.bottom));
                }
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { if (t.id == "free") OpenPaywall(); else OpenCategory(t.id); }
            }
        }

        // ---------------- a category ----------------

        private struct Item { public string Label, Sub; public System.Action Do; public bool Locked; }

        private List<Item> CategoryItems(string id)
        {
            var l = new List<Item>();
            void Add(string label, string sub, System.Action act, bool locked = false) => l.Add(new Item { Label = label, Sub = sub, Do = act, Locked = locked });
            switch (id)
            {
                case "drive":
                    {
                        var all = LessonsByStage(); int stageCount = 0, prevStage = -1;
                        foreach (var ls in all) if (ls.Stage != prevStage) { stageCount++; prevStage = ls.Stage; }
                        Add("Lessons", $"{all.Count} lessons in {stageCount} stages", OpenLessonMenu);
                    }
                    Add("Free drive", Ent.Everything ? "Drive anywhere on the map" : $"{Ent.FreeDriveSecondsPerDay / 60} minutes a day free", StartFreeDrive);
                    Add("Mock driving test", "Fixed route, examiner, marked like the real test", () => { if (Ent.CanTakeMockDrivingTest) LessonSession.BeginMockTest(); else OpenPaywall(); }, !Ent.CanTakeMockDrivingTest);
                    Add("Sign drives", "Short drives that pass one kind of sign", () => OpenSignDrives(() => OpenCategory("drive")));
                    Add("Today's plan", "A short plan for 5, 15 or 30 minutes", OpenToday);
                    var due = LessonSession.DueReviews();
                    if (due.Count > 0) Add("Review drive", $"{due.Count} due today", () => { SetMode(Mode.Driving); LessonSession.BeginReview(due[0].Item1, due[0].Item2); });
                    break;
                case "theory":
                    Add("Practice tests", "20 tests of 50 questions, answers at the end", OpenTheoryMenu);
                    Add("Mock test", "A full timed test with 50 questions", () => { int n = NextMockTheorySet(); if (Ent.CanTakeTheorySet(n)) StartTheory(n); else OpenPaywall(); });
                    Add("Quick 10", "Ten questions, answers straight away", StartQuick);
                    int dueQ = ReviewDueCount();
                    Add("Questions to review", dueQ > 0 ? $"{dueQ} due now" : "None due", () => { if (ReviewDueCount() > 0) StartReviewDue(); });
                    Add("Progress monitor", "How you are doing", OpenMyProgress);
                    Add("History", "Your tests in the last 30 days", OpenHistory);
                    break;
                case "hazard":
                    Add("How it works", "Learn the 12 kinds of hazard", OpenHazardGuide);
                    Add("Practise clips", $"{HazardClips.Count} clips, with a hint if you need one", OpenHazardMenu);
                    Add("Hazard test", "14 clips like the real test, scored out of 75", () => { if (Ent.CanTakeHazardTest) StartHazardTest(); else OpenPaywall(); }, !Ent.CanTakeHazardTest);
                    Add("Progress monitor", "How you are doing", OpenMyProgress);
                    Add("History", "Your tests in the last 30 days", OpenHistory);
                    break;
                case "code":
                    Add("Browse the Highway Code", "All 307 rules in plain English", OpenHighwayCode);
                    Add("Rules in the app", "The rules the game checks, by topic", OpenRulesList);
                    Add("Flash-cards", "Quick questions to test yourself", StartFlashCards);
                    Add("Glossary", "Driving words explained", OpenGlossary);
                    Add("Stopping distances", "See how far you need to stop", OpenStopping);
                    Add("Who goes first?", "Priority puzzles", OpenWgf);
                    break;
                default:
                    Add("Learn by group", "Signs and markings in themed groups", OpenSigns);
                    Add("Quiz", "Ten signs, answers straight away", () => StartSignQuiz(SearchableSigns(Signs, "")));
                    Add("Find a sign", "Search by name", OpenSigns);
                    Add("Sign drives", "Meet the signs on real roads", () => OpenSignDrives(() => OpenCategory("signs")));
                    Add("Look-alike signs", "Tell apart the ones that are easy to mix up", OpenSigns, !Ent.Everything);
                    break;
            }
            return l;
        }

        /// <summary>The next full test to offer as the "mock test": the first one you have not passed (so you do not repeat a pass), or number 1.</summary>
        private int NextMockTheorySet()
        {
            for (int n = 1; n <= TheorySetCount; n++) if (TheoryBest(n) < 43) return n;
            return 1;
        }

        private static string CategoryTitle(string id) => id switch { "drive" => "Learn to Drive", "theory" => "Theory Test", "hazard" => "Hazard Perception", "code" => "Highway Code", _ => "Road Signs" };

        private (string icon, Color col) ItemArt(string cat, string label)
        {
            Color accent = CategoryColour(cat);
            switch (label)
            {
                case "Lessons": return ("book", new Color(0.15f, 0.5f, 0.95f));
                case "Free drive": return ("wheel", new Color(0.15f, 0.68f, 0.35f));
                case "Mock driving test": return ("clipboard", new Color(0.18f, 0.52f, 0.9f));
                case "Sign drives": return ("triangle", new Color(0.85f, 0.22f, 0.22f));
                case "Today's plan": return ("calendar", new Color(0.52f, 0.42f, 0.88f));
                case "Review drive": case "History": case "Mock test": case "Hazard test": return ("clock", accent);
                case "Practice tests": case "Rules in the app": return ("clipboard", accent);
                case "Quick 10": case "Quiz": return ("play", accent);
                case "Progress monitor": return ("bars", accent);
                case "Practise clips": return ("video", accent);
                case "Who goes first?": return ("plus", accent);
                case "Find a sign": return ("search", accent);
                case "Learn by group": case "Look-alike signs": return ("triangle", accent);
                case "Stopping distances": return ("wheel", accent);
                default: return ("book", accent);
            }
        }

        private void DrawCategory(float W, float H)
        {
            var col = CategoryColour(_category);
            KitBackground(W, H);
            if (KitHeader(W, H, CategoryTitle(_category), "", _category == "drive", _category == "drive" ? (Color?)null : col * 0.8f)) OpenHome();
            var items = CategoryItems(_category);
            float x = W * 0.04f, w = W * 0.92f, y = H * 0.23f, gap = W * 0.02f, bw = (w - gap) / 2f, bh = H * 0.155f, vgap = H * 0.025f;
            var view = new Rect(0, y, W, H - y);
            _touchScrollRect = view;
            int rows = (items.Count + 1) / 2;
            _categoryScroll = GUI.BeginScrollView(view, _categoryScroll, new Rect(0, 0, W - 20, rows * (bh + vgap) + vgap));
            for (int i = 0; i < items.Count; i++)
            {
                bool wide = i == items.Count - 1 && items.Count % 2 == 1;
                var r = new Rect(x + (wide ? 0 : (i % 2) * (bw + gap)), (i / 2) * (bh + vgap), wide ? w : bw, bh);
                KitCard(r, H);
                var (icon, c) = ItemArt(_category, items[i].Label);
                float ts = bh * 0.7f;
                KitIconTile(new Rect(r.x + bh * 0.15f, r.y + (bh - ts) / 2f, ts, ts), c, icon, H);
                float tx = r.x + bh * 0.15f + ts + W * 0.018f;
                GUI.Label(new Rect(tx, r.y + bh * 0.12f, r.xMax - tx - bh * 0.7f, bh * 0.42f), items[i].Label + (items[i].Locked ? "  (Full Licence)" : ""), KitText(H, 0.04f, Color.white, true));
                GUI.Label(new Rect(tx, r.y + bh * 0.52f, r.xMax - tx - bh * 0.7f, bh * 0.4f), items[i].Sub, KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.7f), false, TextAnchor.UpperLeft, true));
                KitIcon(new Rect(r.xMax - bh * 0.6f, r.y + bh * 0.3f, bh * 0.4f, bh * 0.4f), "chevron", new Color(1f, 1f, 1f, 0.75f));
                if (GUI.Button(r, GUIContent.none, GUIStyle.none) && !_scrollBlock) items[i].Do();
            }
            GUI.EndScrollView();
        }
    }
}
