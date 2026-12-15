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
        private void OpenCategory(string id) { _category = id; _categoryScroll = Vector2.zero; if (id == "code") { OpenHighwayCode(); return; } SetMode(Mode.Category); }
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
            KitUtilButtons(W, H);

            // The progress strip: one number for everything, and a number for each part.
            var o = OverallNumbers();
            float gx = sideW + W * 0.02f, gw = W - gx - W * 0.02f;
            var strip = new Rect(gx, H * 0.195f, gw, H * 0.135f);
            var cats = new (string id, string label)[] { ("drive", "Learn to Drive"), ("theory", "Theory Test"), ("hazard", "Hazard"), ("code", "Highway Code"), ("signs", "Road Signs") };
            var stats = new (string, string, float)[5];
            for (int i = 0; i < 5; i++) { int pct = CategoryPercent(cats[i].id); stats[i] = ($"{pct}%", cats[i].label, pct / 100f); }
            if (DrawProgressStrip(strip, o.Fraction, "Your Progress", "Across all learning", stats, H)) OpenMyProgress();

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
                if (DrawBigTile(r, t.name, t.desc, t.art, t.top, t.bottom, H, t.id != "free")) { if (t.id == "free") OpenPaywall(); else OpenCategory(t.id); }
            }
        }

        private static readonly (Color top, Color bottom)[] TilePalette =
        {
            (new Color(0.12f, 0.5f, 1f), new Color(0.07f, 0.33f, 0.82f)), (new Color(0.12f, 0.7f, 0.3f), new Color(0.06f, 0.5f, 0.2f)), (new Color(0.92f, 0.22f, 0.3f), new Color(0.72f, 0.1f, 0.18f)),
            (new Color(0.05f, 0.72f, 0.75f), new Color(0.0f, 0.52f, 0.58f)), (new Color(1f, 0.58f, 0.1f), new Color(0.92f, 0.38f, 0.05f)), (new Color(0.5f, 0.42f, 0.9f), new Color(0.33f, 0.28f, 0.72f)),
        };

        /// <summary>A big gradient tile with a picture, a name, a line of words and a play button: the same on Home and on every section page. Returns true when tapped.</summary>
        private bool DrawBigTile(Rect r, string name, string desc, string art, Color top, Color bottom, float H, bool play = true, bool locked = false)
        {
            Pic(r, UiArt.Tile((int)r.width, (int)r.height, top, bottom, H * 0.03f));
            bool small = r.height < H * 0.25f;
            float artS = Mathf.Min(r.width * 0.3f, r.height * (small ? 0.62f : 0.5f));
            var ar = new Rect(r.xMax - artS - r.width * 0.05f, r.y + r.height * (small ? 0.14f : 0.2f), artS, artS);
            Pic(ar, UiArt.Illustration(art, 160));
            if (art == "signs")   // the "30" goes in the middle of the red ring, which is centred at (150, 90) of the 256-point picture and has an inner radius of 40
            {
                float k = artS / 256f, cx = ar.x + 150f * k, cy = ar.y + 90f * k, side = 74f * k;
                GUI.Label(new Rect(cx - side / 2f, cy - side / 2f, side, side), "30", new GUIStyle(_bigStyle) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(side * 0.62f), normal = { textColor = Color.black } });
            }
            float tx = r.x + r.width * 0.06f, textW = r.width * 0.55f;
            GUI.Label(new Rect(tx, r.y + r.height * 0.07f, r.width * 0.75f, r.height * (small ? 0.3f : 0.22f)), name, new GUIStyle(_bigStyle) { alignment = TextAnchor.UpperLeft, fontSize = UiScale.Font(H, 0.038f), wordWrap = false, clipping = TextClipping.Clip, normal = { textColor = Color.white } });
            GUI.Label(new Rect(tx, r.y + r.height * (small ? 0.4f : 0.3f), textW, r.height * (small ? 0.55f : 0.5f)), desc, new GUIStyle(_textStyle) { fontStyle = FontStyle.Normal, fontSize = UiScale.Font(H, 0.026f), clipping = TextClipping.Clip, normal = { textColor = new Color(1f, 1f, 1f, 0.93f) } });
            if (locked) KitIcon(new Rect(r.xMax - H * 0.07f, r.y + H * 0.02f, H * 0.045f, H * 0.045f), "lock", new Color(1f, 1f, 1f, 0.9f));
            if (play && !small)
            {
                float pb = H * 0.065f;
                Pic(new Rect(r.xMax - pb - r.width * 0.045f, r.yMax - pb - r.height * 0.07f, pb, pb), UiArt.PlayButton((int)pb, bottom));
            }
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        /// <summary>The picture for a section page tile, from its name.</summary>
        private static string TileArt(string category, string label)
        {
            string l = label.ToLowerInvariant();
            if (l == "get started") return "book";
            if (category == "hazard") return l.Contains("guide") || l.Contains("progress") || l.Contains("history") || l.Contains("advice") ? "book" : "video";
            if (category == "signs") return "signs";
            if (category == "theory") return l.Contains("progress") || l.Contains("history") ? "book" : "clipboard";
            if (category == "code") return l.Contains("quiz") || l.Contains("progress") || l.Contains("index") ? "clipboard" : l.Contains("rules in") || l.Contains("stopping") ? "car" : l.Contains("who goes") ? "signs" : "book";
            return l.Contains("free drive") || l.Contains("mock") || l.Contains("review") ? "car" : l.Contains("sign") ? "signs" : l.Contains("lesson") ? "book" : "clipboard";
        }

        // ---------------- a category ----------------

        private struct Item { public string Label, Sub; public System.Action Do; public bool Locked; }

        private List<Item> CategoryItems(string id)
        {
            var l = new List<Item>();
            void Add(string label, string sub, System.Action act, bool locked = false) => l.Add(new Item { Label = label, Sub = sub, Do = act, Locked = locked });
            if (id != "code" && HasGetStarted(id)) Add("Get started", "How this section works", () => OpenGetStarted(id));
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
                    Add("Practice", "Revise by topic, answers straight away", () => OpenPractice(() => OpenCategory("theory")));
                    Add("Mock tests", "20 tests of 50 questions, answers at the end", OpenTheoryMenu);
                    Add("Quick 10", "Ten questions, answers straight away", StartQuick);
                    int dueQ = ReviewDueCount();
                    Add("Questions to review", dueQ > 0 ? $"{dueQ} due now" : "None due", () => { if (ReviewDueCount() > 0) StartReviewDue(); });
                    Add("Progress monitor", "How you are doing", OpenMyProgress);
                    Add("History", "Your tests in the last 30 days", OpenHistory);
                    break;
                case "hazard":
                    Add(Ui.Get("hazard.hub.help_videos.title", "Help videos"), Ui.Get("hazard.hub.help_videos.subtitle", "See what a developing hazard looks like and how scoring works."), OpenHazardHelpVideos);
                    Add(Ui.Get("hazard.hub.practise_clips.title", "Practise clips"), Ui.Get("hazard.hub.practise_clips.subtitle", $"{HazardClips.Count} practice clips, with a hint if you need one"), OpenHazardClips);
                    Add(Ui.Get("hazard.hub.mock_test.title", "Mock hazard test"), Ui.Get("hazard.hub.mock_test.subtitle", "14 clips, 15 hazards, pass mark 44 out of 75."), () => { if (Ent.CanTakeHazardTest) StartHazardTest(); else OpenPaywall(); }, !Ent.CanTakeHazardTest);
                    Add(Ui.Get("hazard.hub.progress.title", "Progress monitor"), Ui.Get("hazard.hub.progress.subtitle", "Track your average score and clips you have mastered."), OpenMyProgress);
                    Add(Ui.Get("hazard.hub.advice_short", "Advice and info"), Ui.Get("hazard.hub.advice.subtitle", "Read official scoring rules and common mistakes to avoid."), OpenHazardAdvice);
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
                    if (StudyPath.Count > 0) Add("Study path", $"{StudyPath.Count} groups, in order", OpenSignStudy);
                    Add("Quiz", "Ten signs, answers straight away", () => StartSignQuiz(SearchableSigns(Signs, "")));
                    Add("Find a sign", "Search by name", OpenSignFind);
                    Add("Sign drives", "Meet the signs on real roads", () => OpenSignDrives(() => OpenCategory("signs")));
                    Add("Look-alike signs", "Tell apart the ones that are easy to mix up", OpenLookAlikeSigns, !Ent.Everything);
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

        private static string CategoryTitle(string id) => id switch { "drive" => "Learn to Drive", "theory" => "Theory Test", "hazard" => Ui.Get("hazard.hub.title", "Hazard Perception"), "code" => "Highway Code", _ => "Road Signs" };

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
                case "Practice tests": case "Mock tests": case "Practice": case "Rules in the app": return ("clipboard", accent);
                case "Quick 10": case "Quiz": return ("play", accent);
                case "Progress monitor": return ("bars", accent);
                case "Practise clips": return ("video", accent);
                case "Who goes first?": return ("plus", accent);
                case "Find a sign": return ("search", accent);
                case "Learn by group": case "Look-alike signs": case "Study path": return ("triangle", accent);
                case "Stopping distances": return ("wheel", accent);
                default: return ("book", accent);
            }
        }

        private static string CategoryBlurb(string id) => id switch { "drive" => "Lessons, free drive and the mock driving test", "theory" => "Practice tests, quizzes and the mock test", "hazard" => "Practise clips and take the hazard test", "code" => "Every rule in plain English and the glossary", _ => "Learn every sign, quizzes and sign drives" };

        private void DrawCategory(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.04f, 0.07f, 0.15f, 1f));
            float sideW = KitSideNav(W, H, _category);
            if (KitPageHeader(W, H, sideW, CategoryTitle(_category), CategoryBlurb(_category))) OpenHome();
            var items = CategoryItems(_category);
            float gx = sideW + W * 0.02f, gw = W - gx - W * 0.02f;
            if (DrawSectionStrip(new Rect(gx, H * 0.195f, gw, H * 0.135f), _category, H)) OpenMyProgress();
            var home = HomeTileArea(sideW, W, H);
            int start = _category == "drive" ? 0 : _category == "theory" ? 1 : _category == "hazard" ? 2 : _category == "code" ? 3 : 4;
            for (int i = 0; i < items.Count; i++)
            {
                var (top, bottom) = TilePalette[(start + i) % TilePalette.Length];
                if (DrawBigTile(HomeTileRect(i, home), items[i].Label, items[i].Sub, TileArt(_category, items[i].Label), top, bottom, H, true, items[i].Locked) && !_scrollBlock) items[i].Do();
            }
        }

        /// <summary>The area the tiles sit in, below the progress strip: the same on Home and on every section page.</summary>
        private Rect HomeTileArea(float sideW, float W, float H) { float gx = sideW + W * 0.02f, gy = H * 0.355f; return new Rect(gx, gy, W - gx - W * 0.02f, H - gy - H * 0.035f); }

        /// <summary>Tile number i in rows of three, every tile the size of Home's (two rows fill the area). A short last row is left as it is.</summary>
        private static Rect HomeTileRect(int i, Rect area)
        {
            float gap = Screen.width * 0.014f, tw = (area.width - 2 * gap) / 3f, th = (area.height - gap) / 2f;
            return new Rect(area.x + (i % 3) * (tw + gap), area.y + (i / 3) * (th + gap), tw, th);
        }
    }
}
