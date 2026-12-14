using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The look of the Highway Code section: a hub of tiles (Learn, Index, Bookmarks, Quiz, Progress Monitor and the tools), the Learn list of topics with a search bar, the A to Z index,
    /// the bookmarks, and a rule page. The data and search are in Rules.Core (HighwayCodeCatalogue).
    /// </summary>
    public sealed partial class DriveGame
    {
        private static readonly Color[] HcDots = { new Color(1f, 0.72f, 0.25f), new Color(0.4f, 0.85f, 0.5f), new Color(0.35f, 0.75f, 1f), new Color(0.75f, 0.6f, 1f), new Color(1f, 0.5f, 0.6f), new Color(0.3f, 0.85f, 0.8f), new Color(1f, 0.6f, 0.3f), new Color(0.6f, 0.85f, 0.35f) };
        private GUIStyle _hcField;
        private bool _hcListAlpha;
        private Mode _hcListReturn = Mode.HcLearn;

        // ---------------- bookmarks ----------------

        private HashSet<int> HcBookmarkSet()
        {
            var set = new HashSet<int>();
            foreach (var p in PlayerPrefs.GetString("hc_bookmarks", "").Split(',')) if (int.TryParse(p, out int n)) set.Add(n);
            return set;
        }
        private bool HcIsBookmarked(int n) => HcBookmarkSet().Contains(n);

        private HashSet<int> _hcDone;
        /// <summary>The rules you have marked as done.</summary>
        private HashSet<int> HcDoneSet()
        {
            if (_hcDone != null) return _hcDone;
            _hcDone = new HashSet<int>();
            foreach (var p in PlayerPrefs.GetString("hc_done", "").Split(',')) if (int.TryParse(p, out int n)) _hcDone.Add(n);
            return _hcDone;
        }
        private void HcToggleDone(int n)
        {
            var set = HcDoneSet();
            if (!set.Remove(n)) set.Add(n);
            PlayerPrefs.SetString("hc_done", string.Join(",", set.OrderBy(x => x)));
            PlayerPrefs.Save();
        }
        private void HcToggleBookmark(int n)
        {
            var set = HcBookmarkSet();
            if (!set.Remove(n)) set.Add(n);
            PlayerPrefs.SetString("hc_bookmarks", string.Join(",", set.OrderBy(x => x)));
            PlayerPrefs.Save();
        }

        private void OpenHcList(string title, List<HcRule> list, Mode back, bool alpha = false)
        {
            _hcListReturn = back; _hcListAlpha = alpha;
            OpenHcList(title, list);
            _hcListReturn = back; _hcListAlpha = alpha;
        }

        /// <summary>
        /// Opens the in-app Highway Code on the rules that teach the given game rule ids (a lesson's learn card ruleIds), so the player never leaves the app.
        /// Shows the first matching rule with the others as Previous / Next; Back goes to returnTo. With no Highway Code rule, falls back to the in-app rule card,
        /// and only then to the GOV.UK page (fallbackUrl, may be empty).
        /// </summary>
        private void OpenHighwayCodeFor(IReadOnlyList<string> ruleIds, string fallbackUrl, Mode returnTo)
        {
            if (ruleIds != null && ruleIds.Count > 0)
            {
                var found = new List<HcRule>();
                foreach (var id in ruleIds)
                    foreach (var r in HighwayCode.Rules)
                        if (r.AppRuleIds.Contains(id) && !found.Contains(r)) found.Add(r);
                if (found.Count > 0)
                {
                    OpenHcList("This lesson", found, returnTo);
                    OpenHcRule(found[0], returnTo);
                    return;
                }
                foreach (var id in ruleIds)
                    if (Explainers.For(id) != null) { _openRuleId = id; _ruleCardReturn = returnTo; SetMode(Mode.RuleCard); return; }
            }
            if (!string.IsNullOrEmpty(fallbackUrl)) Application.OpenURL(fallbackUrl);
        }

        // ---------------- pieces ----------------

        private static Color HcForceColour(HcRule r) => r.Force == "must" || r.Force == "must_not" ? new Color(1f, 0.5f, 0.45f) : r.Force == "info" ? new Color(0.6f, 0.8f, 1f) : new Color(1f, 0.82f, 0.4f);

        private void HcSearchBox(Rect r, float H) => SearchBox(r, H, ref _hcSearch, "Search the Highway Code (a word or a rule number)", () => { if (_hcSearch.Trim().Length > 0) OpenHcList($"Search: {_hcSearch.Trim()}", HighwayCode.Search(_hcSearch), Mode.HcHome); });

        /// <summary>A search box: a magnifier, the typing area and a Search button.</summary>
        private void SearchBox(Rect r, float H, ref string text, string placeholder, System.Action go)
        {
            Pic(r, UiArt.Glass((int)(r.width / 2), (int)(r.height / 2), 0.5f * r.height * 0.3f, new Color(0.1f, 0.18f, 0.34f, 0.95f), new Color(0.07f, 0.12f, 0.26f, 0.95f), new Color(1f, 1f, 1f, 0.25f), 1.5f));
            KitIcon(new Rect(r.x + r.height * 0.28f, r.y + r.height * 0.25f, r.height * 0.5f, r.height * 0.5f), "search", new Color(1f, 1f, 1f, 0.7f));
            _hcField ??= new GUIStyle(GUI.skin.textField) { alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip, padding = new RectOffset(0, 0, 0, 0) };
            _hcField.fontSize = UiScale.Font(H, 0.032f);
            _hcField.normal.background = _hcField.hover.background = _hcField.active.background = _hcField.focused.background = null;
            _hcField.normal.textColor = _hcField.hover.textColor = _hcField.active.textColor = _hcField.focused.textColor = Color.white;
            float bw = r.width * 0.16f;
            var field = new Rect(r.x + r.height * 1.0f, r.y, r.width - r.height * 1.0f - bw - r.height * 0.3f, r.height);
            text = GUI.TextField(field, text, _hcField);
            if (text.Length == 0) GUI.Label(field, placeholder, KitText(H, 0.028f, new Color(1f, 1f, 1f, 0.45f), false, TextAnchor.MiddleLeft));
            if (KitButton(new Rect(r.xMax - bw - r.height * 0.1f, r.y + r.height * 0.1f, bw, r.height * 0.8f), "Search", H, true)) go();
        }

        private bool HcTile(Rect r, string icon, Color col, string title, string sub, float H)
        {
            KitCard(r, H);
            float ts = r.height * 0.5f;
            KitIconTile(new Rect(r.x + r.height * 0.16f, r.y + (r.height - ts) / 2f, ts, ts), col, icon, H);
            float tx = r.x + r.height * 0.16f + ts + r.height * 0.14f, tw = r.xMax - tx - r.height * 0.1f;
            GUI.Label(new Rect(tx, r.y + r.height * 0.15f, tw, r.height * 0.4f), title, KitText(H, title.Length > 11 ? 0.027f : 0.032f, Color.white, true, TextAnchor.MiddleLeft));
            GUI.Label(new Rect(tx, r.y + r.height * 0.5f, tw, r.height * 0.42f), sub, KitText(H, 0.023f, new Color(1f, 1f, 1f, 0.7f), false, TextAnchor.UpperLeft, true));
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        // ---------------- the hub ----------------

        private void DrawHcHome(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.04f, 0.07f, 0.15f, 1f));
            float sideW = KitSideNav(W, H, "code");
            if (KitPageHeader(W, H, sideW, "Highway Code", CategoryBlurb("code"))) OpenHome();
            var cat = HighwayCode;
            float x = sideW + W * 0.02f, w = W - x - W * 0.02f;
            if (cat.Rules.Count == 0) { GUI.Label(new Rect(x, H * 0.3f, w, H * 0.2f), "The Highway Code is not loaded yet.", KitText(H, 0.036f, Color.white, false, TextAnchor.MiddleCenter)); return; }
            if (DrawSectionStrip(new Rect(x, H * 0.195f, w, H * 0.135f), "code", H)) OpenMyProgress();
            int saved = HcBookmarkSet().Count;
            var tileList = new List<(string icon, Color col, string title, string sub, System.Action act)>();
            if (HcGetStartedText().Length > 0) tileList.Add(("book", new Color(0.2f, 0.7f, 0.45f), Ui.Get("hc.hub.get_started", "Get started"), "What the Highway Code is and how to read it", OpenHcGetStarted));
            tileList.AddRange(new (string icon, Color col, string title, string sub, System.Action act)[]
            {
                ("book", new Color(0.0f, 0.62f, 0.66f), "Learn", $"{cat.Rules.Count} rules by topic", () => { _hcScroll = Vector2.zero; SetMode(Mode.HcLearn); }),
                ("bars", new Color(0.25f, 0.5f, 0.95f), "Index", "Every rule, A to Z", OpenHcIndex),
                ("star", new Color(0.9f, 0.6f, 0.15f), "Bookmarks", saved > 0 ? $"{saved} saved" : "Rules you save", () => { var set = HcBookmarkSet(); OpenHcList("Bookmarks", cat.Rules.Where(r => set.Contains(r.Number)).OrderBy(r => r.Number).ToList(), Mode.HcHome); }),
                ("check", new Color(0.15f, 0.65f, 0.4f), "Quiz", "Quick questions to test yourself", StartFlashCards),
                ("trophy", new Color(0.55f, 0.45f, 0.95f), "Progress Monitor", "How you are doing", OpenMyProgress),
                ("wheel", new Color(0.85f, 0.3f, 0.35f), "Rules in the app", "What the game checks, by topic", OpenRulesList),
                ("clipboard", new Color(0.2f, 0.7f, 0.75f), "Glossary", "Driving words explained", OpenGlossary),
                ("clock", new Color(0.93f, 0.4f, 0.1f), "Stopping distances", "See how far you need to stop", OpenStopping),
                ("triangle", new Color(0.4f, 0.55f, 0.85f), "Who goes first?", $"{WgfAll.Count} junction puzzles", OpenWgf),
            });
            var tiles = tileList.ToArray();
            // The search bar and the nine tiles (each the size of Home's) scroll together.
            var home = HomeTileArea(sideW, W, H);
            var view = new Rect(sideW + 2f, home.y, W - sideW - 2f, home.height);
            _touchScrollRect = view;
            float gap = W * 0.014f, searchH = H * 0.08f, th = (home.height - gap) / 2f;
            int rows = (tiles.Length + 2) / 3;
            _hcScroll = GUI.BeginScrollView(view, _hcScroll, new Rect(0, 0, view.width - 20, searchH + gap + rows * (th + gap)));
            float lx = home.x - view.x;
            HcSearchBox(new Rect(lx, 0, home.width, searchH), H);
            for (int i = 0; i < tiles.Length; i++)
            {
                var r = HomeTileRect(i, new Rect(lx, searchH + gap, home.width, home.height));
                var (top, bottom) = TilePalette[(3 + i) % TilePalette.Length];
                if (DrawBigTile(r, tiles[i].title, tiles[i].sub, TileArt("code", tiles[i].title), top, bottom, H, true) && !_scrollBlock) tiles[i].act();
            }
            GUI.EndScrollView();
        }

        // ---------------- Learn: the topics ----------------

        private void DrawHcLearn(float W, float H)
        {
            KitBackground(W, H);
            if (KitTopBar(W, H, "Learn", "book", out _)) SetMode(Mode.HcHome);
            var cat = HighwayCode;
            float x = W * 0.05f, w = W * 0.9f;
            HcSearchBox(new Rect(x, H * 0.14f, w, H * 0.085f), H);
            GUI.Label(new Rect(x, H * 0.235f, w, H * 0.06f), "All categories", KitText(H, 0.036f, Color.white, true));
            // The rows: the 14 categories from hc_hub.json (in its order, short names, a read dot each), or the rule sections as before if that file is missing.
            var done = HcDoneSet();
            var rows = new List<(string title, string sub, Color dot, System.Action open)>();
            foreach (var hc in HcHub.Cats)
            {
                var inRange = cat.Rules.Where(z => z.Number >= hc.Lo && z.Number <= hc.Hi).OrderBy(z => z.Number).ToList();
                if (inRange.Count == 0) continue;
                int read = inRange.Count(z => done.Contains(z.Number));
                Color dotColour = read == 0 ? new Color(0.55f, 0.6f, 0.7f) : read >= inRange.Count ? TqOk : new Color(1f, 0.72f, 0.25f);
                string name = hc.ShortName; var list = inRange;
                rows.Add((name, $"{read} of {inRange.Count} done", dotColour, () => OpenHcList(name, list, Mode.HcLearn)));
            }
            if (rows.Count == 0)
            {
                var sections = cat.Sections.ToList();
                for (int i = 0; i < sections.Count; i++)
                {
                    string section = sections[i]; var inSection = cat.InSection(section);
                    rows.Add((ShortSection(section), $"{inSection.Count(z => done.Contains(z.Number))} of {inSection.Count} done", HcDots[i % HcDots.Length], () => OpenHcList(ShortSection(section), inSection, Mode.HcLearn)));
                }
            }
            if (KnowledgeCards.Count > 0) rows.Add(("Knowledge cards", $"{KnowledgeCards.Count} short cards", HcDots[rows.Count % HcDots.Length], () => { _kcScroll = Vector2.zero; SetMode(Mode.KnowledgeList); }));
            var view = new Rect(x, H * 0.3f, w, H * 0.68f);
            _touchScrollRect = view;
            float rowH = H * 0.1f, gap = H * 0.012f, colW = (w - 24 - W * 0.014f) / 2f;
            int total = rows.Count;
            _hcScroll = GUI.BeginScrollView(view, _hcScroll, new Rect(0, 0, w - 24, ((total + 1) / 2) * (rowH + gap) + 6));
            for (int i = 0; i < total; i++)
            {
                var r = new Rect((i % 2) * (colW + W * 0.014f), (i / 2) * (rowH + gap), colW, rowH);
                KitCard(r, H);
                string title = rows[i].title;
                if (title.Length > 40) title = title.Substring(0, 38).TrimEnd() + "…";
                Pic(new Rect(r.x + rowH * 0.22f, r.y + rowH * 0.38f, rowH * 0.24f, rowH * 0.24f), UiArt.Disc((int)(rowH * 0.24f), rows[i].dot));
                float tx = r.x + rowH * 0.7f;
                GUI.Label(new Rect(tx, r.y + rowH * 0.06f, r.width - tx + r.x - rowH * 0.8f, rowH * 0.58f), title, KitText(H, 0.028f, Color.white, true, TextAnchor.MiddleLeft));
                GUI.Label(new Rect(tx, r.y + rowH * 0.58f, r.width - tx + r.x - rowH * 0.8f, rowH * 0.36f), rows[i].sub, KitText(H, 0.022f, new Color(1f, 1f, 1f, 0.65f), false, TextAnchor.UpperLeft));
                KitIcon(new Rect(r.xMax - rowH * 0.7f, r.y + rowH * 0.25f, rowH * 0.5f, rowH * 0.5f), "chevron", new Color(1f, 1f, 1f, 0.7f));
                if (GUI.Button(r, GUIContent.none, GUIStyle.none) && !_scrollBlock) rows[i].open();
            }
            GUI.EndScrollView();
        }

        // ---------------- a list of rules (a topic, the index, bookmarks, search results) ----------------

        private void DrawHcList(float W, float H)
        {
            KitBackground(W, H);
            if (KitTopBar(W, H, _hcListTitle, _hcListTitle == "Bookmarks" ? "star" : "book", out _)) SetMode(_hcListReturn);
            float x = W * 0.05f, w = W * 0.9f;
            GUI.Label(new Rect(W - W * 0.02f - W * 0.2f, H * 0.018f, W * 0.2f, H * 0.082f), $"{_hcList.Count} rules", KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.MiddleRight));
            var view = new Rect(x, H * 0.14f, w, H * 0.84f);
            _touchScrollRect = view;
            float rowH = H * 0.1f, gap = H * 0.012f, colW = (w - 24 - W * 0.014f) / 2f, headH = H * 0.065f;
            if (_hcList.Count == 0)
            {
                GUI.Label(view, _hcListTitle == "Bookmarks" ? "No bookmarks yet. Open a rule and tap the star to save it." : "No rules found.", KitText(H, 0.034f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.MiddleCenter, true));
                return;
            }
            // Lay the rows out first (letters as headers in the index), then draw the ones that are on screen.
            var items = new List<(Rect r, HcRule rule, string head)>();
            var letterY = new List<(char c, float y)>();
            float y = 0; int col = 0; char last = '\0';
            foreach (var rule in _hcList)
            {
                if (_hcListAlpha)
                {
                    char c = char.ToUpperInvariant(rule.Title.Length > 0 ? rule.Title[0] : '#');
                    if (c != last) { if (col == 1) { y += rowH + gap; col = 0; } last = c; items.Add((new Rect(0, y, w - 24, headH), null, c.ToString())); letterY.Add((c, y)); y += headH; }
                }
                items.Add((new Rect(col * (colW + W * 0.014f), y, colW, rowH), rule, null));
                if (++col == 2) { col = 0; y += rowH + gap; }
            }
            if (col == 1) y += rowH + gap;
            _hcListScroll = GUI.BeginScrollView(view, _hcListScroll, new Rect(0, 0, w - 24, y + 6));
            foreach (var (r, rule, head) in items)
            {
                if (r.yMax < _hcListScroll.y - 4 || r.y > _hcListScroll.y + view.height + 4) continue;
                if (rule == null) { GUI.Label(r, head, KitText(H, 0.04f, TqGold, true)); continue; }
                KitCard(r, H);
                float ts = rowH * 0.74f; var tile = new Rect(r.x + rowH * 0.13f, r.y + (rowH - ts) / 2f, ts, ts);
                var fc = HcForceColour(rule);
                KitTint(tile, fc * 0.55f, fc * 0.35f, H);
                GUI.Label(tile, rule.Number.ToString(), KitText(H, rule.Number > 99 ? 0.022f : 0.028f, Color.white, true, TextAnchor.MiddleCenter));
                float tx = tile.xMax + rowH * 0.18f;
                GUI.Label(new Rect(tx, r.y + rowH * 0.06f, r.xMax - tx - rowH * 0.9f, rowH * 0.58f), rule.Title, KitText(H, 0.027f, Color.white, true, TextAnchor.MiddleLeft, true));
                GUI.Label(new Rect(tx, r.y + rowH * 0.62f, r.xMax - tx - rowH * 0.9f, rowH * 0.34f), rule.ForceLabel, KitText(H, 0.022f, fc, true, TextAnchor.UpperLeft));
                if (HcDoneSet().Contains(rule.Number)) { Pic(new Rect(r.xMax - rowH * 0.95f, r.y + rowH * 0.06f, rowH * 0.3f, rowH * 0.3f), UiArt.Disc((int)(rowH * 0.3f), TqOk)); KitIcon(new Rect(r.xMax - rowH * 0.915f, r.y + rowH * 0.095f, rowH * 0.23f, rowH * 0.23f), "check", Navy); }
                if (HcIsBookmarked(rule.Number)) KitIcon(new Rect(r.xMax - rowH * 0.95f, r.y + rowH * 0.42f, rowH * 0.34f, rowH * 0.34f), "star", TqGold);
                KitIcon(new Rect(r.xMax - rowH * 0.5f, r.y + rowH * 0.28f, rowH * 0.36f, rowH * 0.36f), "chevron", new Color(1f, 1f, 1f, 0.7f));
                if (GUI.Button(r, GUIContent.none, GUIStyle.none) && !_scrollBlock) OpenHcRule(rule, Mode.HcList);
            }
            GUI.EndScrollView();
            // A to Z strip: tap a letter to jump to it.
            if (_hcListAlpha && letterY.Count > 1)
            {
                float sx = W * 0.958f, sw = W * 0.036f, sh = view.height / Mathf.Max(letterY.Count, 14);
                var ls = KitText(H, 0.02f, TqGold, true, TextAnchor.MiddleCenter);
                for (int i = 0; i < letterY.Count; i++)
                {
                    var lr = new Rect(sx, view.y + i * sh, sw, sh);
                    GUI.Label(lr, letterY[i].c.ToString(), ls);
                    if (GUI.Button(lr, GUIContent.none, GUIStyle.none)) _hcListScroll = new Vector2(0, Mathf.Min(letterY[i].y, Mathf.Max(0, y + 6 - view.height)));
                }
            }
        }

        // ---------------- one rule ----------------

        private void DrawHcRule(float W, float H)
        {
            KitBackground(W, H);
            var r = _hcOpen;
            if (r == null) { SetMode(Mode.HcHome); return; }
            if (KitTopBar(W, H, $"Rule {r.Number}", "book", out _)) SetMode(_hcRuleReturn);
            bool marked = HcIsBookmarked(r.Number);
            float bs = H * 0.074f;
            if (TqTopButton(new Rect(W - W * 0.02f - bs, H * 0.022f, bs, bs), "star", marked, H)) HcToggleBookmark(r.Number);
            float x = W * 0.05f, w = W * 0.9f, y0 = H * 0.14f;
            var view = new Rect(x, y0, w, H * 0.72f);
            _touchScrollRect = view;
            float cw = w - 24, pad = 24f;
            var cards = KnowledgeCards.Where(c => c.Numbers().Contains(r.Number)).ToList();
            var diagram = r.Diagram.Length > 0 ? RuleDiagram(r.Diagram) : null;
            string how = r.Status == "driven" ? "You are judged on this rule when you drive." : r.Status == "taught" ? "Taught in lessons, signs and questions." : r.Status == "theory_only" ? "Practised in theory questions and cards." : "Not taught by driving in this app yet.";
            float Layout(bool draw)
            {
                float cy = 0;
                // 1. The rule itself.
                var sumStyle = KitText(H, 0.032f, Color.white, false, TextAnchor.UpperLeft, true);
                float sh = sumStyle.CalcHeight(new GUIContent(r.Summary), cw - pad * 2);
                float h1 = H * 0.075f + sh + pad;
                if (draw)
                {
                    var c1 = new Rect(0, cy, cw, h1); KitCard(c1, H);
                    var fc = HcForceColour(r);
                    GUI.Label(new Rect(c1.x + pad, c1.y + H * 0.012f, c1.width - pad * 2, H * 0.06f), $"{r.ForceLabel}   ·   {ShortSection(r.Section)}", KitText(H, 0.028f, fc, true));
                    GUI.Label(new Rect(c1.x + pad, c1.y + H * 0.075f, c1.width - pad * 2, sh), r.Summary, sumStyle);
                }
                cy += h1 + H * 0.014f;
                // 2. The diagram.
                if (diagram != null)
                {
                    float side = H * 0.42f, h2 = side + H * 0.15f;
                    if (draw)
                    {
                        var c2 = new Rect(0, cy, cw, h2); KitCard(c2, H);
                        Fill(new Rect(c2.center.x - side / 2f - 4, c2.y + pad - 4, side + 8, side + 8), Color.white);
                        GUI.DrawTexture(new Rect(c2.center.x - side / 2f, c2.y + pad, side, side), diagram, ScaleMode.ScaleToFit);
                        GUI.Label(new Rect(c2.x + pad, c2.y + pad + side + 8, c2.width - pad * 2, H * 0.07f), RuleDiagramCaption(r.Diagram), KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.UpperCenter, true));
                    }
                    cy += h2 + H * 0.014f;
                }
                // 3. How the app uses it, and what to open.
                int rows = r.AppRuleIds.Take(3).Count(id => Explainers.For(id) != null);
                bool signs = r.SignIds.Count > 0;
                float h3 = H * 0.075f + rows * H * 0.085f + (signs ? H * 0.17f : 0) + pad * 0.5f;
                if (draw)
                {
                    var c3 = new Rect(0, cy, cw, h3); KitCard(c3, H);
                    GUI.Label(new Rect(c3.x + pad, c3.y + H * 0.012f, c3.width - pad * 2, H * 0.06f), how, KitText(H, 0.026f, new Color(0.6f, 0.85f, 1f), false, TextAnchor.MiddleLeft));
                    float yy = c3.y + H * 0.075f;
                    foreach (var id in r.AppRuleIds.Take(3))
                    {
                        if (Explainers.For(id) == null) continue;
                        var rt = Rules.For(id); string label = rt != null && rt.Title.Length > 0 ? rt.Title : ReadableRuleId(id);
                        var rr = new Rect(c3.x + pad * 0.5f, yy, c3.width - pad, H * 0.075f);
                        KitButton(rr, "Rule card: " + label, H, false, "book");
                        if (GUI.Button(rr, GUIContent.none, GUIStyle.none) && !_scrollBlock) { _openRuleId = id; _ruleCardReturn = Mode.HcRule; SetMode(Mode.RuleCard); }
                        yy += H * 0.085f;
                    }
                    float sx = c3.x + pad, ss = H * 0.15f;
                    foreach (var sid in r.SignIds.Take(6))
                    {
                        var sign = Signs.Find(sid); if (sign == null) continue;
                        var cell = new Rect(sx, yy, ss, ss);
                        Pic(cell, UiArt.Glass((int)(ss / 2), (int)(ss / 2), 0.5f * ss * 0.15f, new Color(1f, 1f, 1f, 0.95f), new Color(0.9f, 0.93f, 1f, 0.95f), new Color(1f, 1f, 1f, 0.3f), 1.5f));
                        var tex = SignTexture(sign.Image);
                        if (tex != null) GUI.DrawTexture(new Rect(cell.x + 6, cell.y + 6, ss - 12, ss - 12), tex, ScaleMode.ScaleToFit);
                        if (GUI.Button(cell, GUIContent.none, GUIStyle.none) && !_scrollBlock) { _signOpen = sign; _signCardReturn = Mode.HcRule; SetMode(Mode.SignCard); }
                        sx += ss + W * 0.01f;
                    }
                }
                if (rows > 0 || signs || true) cy += h3 + H * 0.014f;
                // 4. Knowledge cards.
                foreach (var c in cards)
                {
                    string t = c.Rule + "\n" + c.Why + (c.Mistake.Length > 0 ? "\nCommon mistake: " + c.Mistake : "") + (c.Tip.Length > 0 ? "\nTip: " + c.Tip : "");
                    var ks = KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.92f), false, TextAnchor.UpperLeft, true);
                    float kh = ks.CalcHeight(new GUIContent(t), cw - pad * 2), h4 = H * 0.075f + kh + pad;
                    if (draw)
                    {
                        var c4 = new Rect(0, cy, cw, h4); KitCard(c4, H);
                        Fill(new Rect(c4.x + 12, c4.y + 16, 6f, H * 0.045f), TqGold);
                        GUI.Label(new Rect(c4.x + 30, c4.y + 8, c4.width - 60, H * 0.06f), "Knowledge card", KitText(H, 0.03f, TqGold, true));
                        GUI.Label(new Rect(c4.x + pad, c4.y + H * 0.075f, c4.width - pad * 2, kh), t, ks);
                    }
                    cy += h4 + H * 0.014f;
                }
                return cy;
            }
            float total = Layout(false);
            _hcRuleScroll = GUI.BeginScrollView(view, _hcRuleScroll, new Rect(0, 0, cw, total + 6));
            Layout(true);
            GUI.EndScrollView();

            // Previous, Done and Next: work through the list, and on to the next chapter, without going back.
            float bh = H * 0.095f, by = H - bh - H * 0.025f, bw = W * 0.24f;
            int idx = _hcList.FindIndex(z => z.Number == r.Number);
            bool isDone = HcDoneSet().Contains(r.Number);
            var cat = HighwayCode;
            var sections = cat.Sections.ToList();
            int si = sections.IndexOf(r.Section);
            bool hasPrev = idx > 0, hasNext = idx >= 0 && idx < _hcList.Count - 1;
            int nextSection = !hasNext && idx >= 0 && _hcListReturn == Mode.HcLearn && si >= 0 && si + 1 < sections.Count ? si + 1 : -1;
            if (r.Url.Length > 0 && KitChip(new Rect(W - W * 0.02f - bs - W * 0.012f - W * 0.15f, H * 0.022f, W * 0.15f, bs), "GOV.UK", false, H, "chevron")) Application.OpenURL(r.Url);
            if (hasPrev && KitButton(new Rect(x, by, bw, bh), "Previous", H, false, "back")) { _hcOpen = _hcList[idx - 1]; _hcRuleScroll = Vector2.zero; }
            if (KitButton(new Rect(W * 0.5f - bw / 2f, by, bw, bh), isDone ? "Done ✓" : "Mark as done", H, false, isDone ? "check" : "")) HcToggleDone(r.Number);
            var next = new Rect(x + w - bw * 1.3f, by, bw * 1.3f, bh);
            if (hasNext) { if (KitButton(next, "Next rule", H, true, "play")) { _hcOpen = _hcList[idx + 1]; _hcRuleScroll = Vector2.zero; } }
            else if (nextSection >= 0)
            {
                string name = ShortSection(sections[nextSection]);
                GUI.Label(new Rect(next.x - W * 0.08f, by - H * 0.05f, next.width + W * 0.08f, H * 0.045f), name, KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.75f), false, TextAnchor.MiddleRight));
                if (KitButton(next, "Next chapter", H, true, "play")) { var list = cat.InSection(sections[nextSection]); if (list.Count > 0) { OpenHcList(name, list, Mode.HcLearn); _hcOpen = list[0]; _hcRuleReturn = Mode.HcList; _hcRuleScroll = Vector2.zero; SetMode(Mode.HcRule); } }
            }
            else if (KitButton(next, "Finish", H, true, "check")) SetMode(_hcRuleReturn);
        }

        // ---------------- knowledge cards ----------------

        private void DrawKnowledgeList(float W, float H)
        {
            KitBackground(W, H);
            if (KitTopBar(W, H, "Knowledge cards", "star", out _)) SetMode(Mode.HcLearn);
            var list = KnowledgeCards;
            float x = W * 0.05f, w = W * 0.9f;
            GUI.Label(new Rect(x, H * 0.135f, w, H * 0.06f), "Short cards for rules you cannot practise by driving.", KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.8f)));
            var view = new Rect(x, H * 0.21f, w, H * 0.77f);
            _touchScrollRect = view;
            float rowH = H * 0.1f, gap = H * 0.012f, colW = (w - 24 - W * 0.014f) / 2f;
            _kcScroll = GUI.BeginScrollView(view, _kcScroll, new Rect(0, 0, w - 24, ((list.Count + 1) / 2) * (rowH + gap) + 6));
            for (int i = 0; i < list.Count; i++)
            {
                var r = new Rect((i % 2) * (colW + W * 0.014f), (i / 2) * (rowH + gap), colW, rowH);
                if (r.yMax < _kcScroll.y - 4 || r.y > _kcScroll.y + view.height + 4) continue;
                if (TqMenuRow(r, "★", new Color(0.9f, 0.6f, 0.15f), list[i].Rule, list[i].HighwayCode, "", false, H))
                    OpenTextPage("Knowledge card", $"{list[i].Rule}\n\n## Why it matters\n{list[i].Why}\n\n## A common mistake\n{list[i].Mistake}\n\n## Tip\n{list[i].Tip}\n\n{list[i].HighwayCode}", Mode.KnowledgeList);
            }
            GUI.EndScrollView();
        }
    }
}
