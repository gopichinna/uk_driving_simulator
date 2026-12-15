using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using LToLocal.Sim;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The Highway Code hub data (content/countries/gb/hc_hub.json, copied to Resources/Content/hc_hub): the "Get started" page, the Learn category order with short names
    /// and rule ranges, the keyword index (indexSubEntries) and its filters. The screens that use it are in DriveGame.HcUi.cs; this file holds the loader and the keyword index screen.
    /// If the file is missing or broken everything is empty and the hub behaves as before.
    /// </summary>
    public sealed partial class DriveGame
    {
        private sealed class HcHubCat { public int Order, Lo, Hi; public string Section = "", ShortName = ""; }
        private sealed class HcIdxEntry { public string Label = ""; public List<int> Rules = new List<int>(); }
        private sealed class HcIdxTopic { public string Topic = "", Filter = ""; public List<HcIdxEntry> Entries = new List<HcIdxEntry>(); }

        private sealed class HcHubData
        {
            public string StartTitle = "";
            public List<(string heading, string body)> Start = new List<(string heading, string body)>();
            public List<HcHubCat> Cats = new List<HcHubCat>();
            public List<(string id, string label)> Filters = new List<(string id, string label)>();
            public List<HcIdxTopic> Topics = new List<HcIdxTopic>();
        }

        private HcHubData _hcHub;
        private HcHubData HcHub => _hcHub ??= LoadHcHub();

        private static HcHubData LoadHcHub()
        {
            var hub = new HcHubData();
            var asset = Resources.Load<TextAsset>("Content/hc_hub");
            if (asset == null) return hub;
            try
            {
                var root = MiniJson.Obj(MiniJson.Parse(asset.text));
                if (root.Get("getStarted") is Dictionary<string, object> gs)
                {
                    hub.StartTitle = gs.Get("title") as string ?? "";
                    if (gs.Get("sections") is List<object> secs)
                        foreach (var o in secs)
                            if (o is Dictionary<string, object> sd) hub.Start.Add((sd.Get("heading") as string ?? "", sd.Get("body") as string ?? ""));
                }
                if (root.Get("learnCategories") is List<object> cats)
                    foreach (var o in cats)
                    {
                        if (!(o is Dictionary<string, object> d)) continue;
                        var c = new HcHubCat { Order = d.Get("order") is double od ? (int)od : 0, Section = d.Get("section") as string ?? "", ShortName = d.Get("shortName") as string ?? "" };
                        var nums = System.Text.RegularExpressions.Regex.Matches(d.Get("ruleRange") as string ?? "", @"\d+");
                        if (nums.Count == 0 || !int.TryParse(nums[0].Value, out c.Lo)) continue;
                        if (nums.Count < 2 || !int.TryParse(nums[nums.Count - 1].Value, out c.Hi)) c.Hi = c.Lo;
                        if (c.ShortName.Length == 0) c.ShortName = c.Section;
                        hub.Cats.Add(c);
                    }
                hub.Cats = hub.Cats.OrderBy(c => c.Order).ToList();
                if (root.Get("indexFilters") is List<object> fl)
                    foreach (var o in fl)
                        if (o is Dictionary<string, object> d && d.Get("id") is string id) hub.Filters.Add((id, d.Get("label") as string ?? id));
                if (root.Get("indexSubEntries") is List<object> topics)
                    foreach (var o in topics)
                    {
                        if (!(o is Dictionary<string, object> d) || !(d.Get("topic") is string name) || name.Length == 0) continue;
                        var t = new HcIdxTopic { Topic = name, Filter = d.Get("filter") as string ?? "" };
                        if (d.Get("entries") is List<object> es)
                            foreach (var eo in es)
                            {
                                if (!(eo is Dictionary<string, object> ed) || !(ed.Get("label") is string label)) continue;
                                var e = new HcIdxEntry { Label = label };
                                if (ed.Get("rules") is List<object> rl) foreach (var ro in rl) if (ro is double rn) e.Rules.Add((int)rn);
                                t.Entries.Add(e);
                            }
                        hub.Topics.Add(t);
                    }
            }
            catch (System.Exception e) { Debug.LogWarning("[LToLocal] Could not read hc_hub: " + e.Message); return new HcHubData(); }
            return hub;
        }

        /// <summary>The "Get started" page as text with ## headings, or an empty string when there is no data.</summary>
        private string HcGetStartedText()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var (heading, body) in HcHub.Start)
            {
                if (heading.Length > 0) sb.Append("## ").Append(heading).Append('\n');
                sb.Append(body).Append("\n\n");
            }
            return sb.ToString().Trim();
        }

        private void OpenHcGetStarted()
        {
            string title = HcHub.StartTitle.Length > 0 ? HcHub.StartTitle : "Get started";
            if (HcHub.Start.Count == 0) { OpenTextPage(title, HcGetStartedText(), Mode.HcHome); return; }   // no hub data: the plain text page
            _hcStartTab = 0; _hcStartScroll = Vector2.zero;
            SetMode(Mode.HcStart);
        }

        // ---------------- the "Get started" page: a tab list on the left, the sections on the right ----------------
        // The Highway Code builds it from hc_hub.json (Mode.HcStart); the other four categories read get_started.json (Mode.GetStarted). Both draw with DrawGetStartedPage.

        private sealed class GsTab { public string Id = "", Title = "", Icon = ""; public bool All; public List<(string icon, string heading, string body)> Sections = new List<(string icon, string heading, string body)>(); }
        private sealed class GsCat { public string Title = ""; public List<GsTab> Tabs = new List<GsTab>(); }

        private Vector2 _hcStartScroll;
        private int _hcStartTab;   // the chosen tab (shared by both modes)
        private string _gsId = "";
        private Dictionary<string, GsCat> _getStarted;

        private static readonly HashSet<string> GsIcons = new HashSet<string> { "home", "calendar", "bars", "clock", "trophy", "gear", "user", "back", "chevron", "check", "lock", "star", "plus", "play", "video", "search", "wheel", "book", "clipboard", "triangle", "pin", "layers", "eye", "people", "doc", "sign", "aid", "car", "list", "target", "terms", "refresh", "scales" };

        private Dictionary<string, GsCat> GetStartedData => _getStarted ??= LoadGetStarted();

        private static Dictionary<string, GsCat> LoadGetStarted()
        {
            var res = new Dictionary<string, GsCat>();
            var asset = Resources.Load<TextAsset>("Content/get_started");
            if (asset == null) return res;
            try
            {
                var root = MiniJson.Obj(MiniJson.Parse(asset.text));
                if (!(root.Get("categories") is Dictionary<string, object> cats)) return res;
                foreach (var kv in cats)
                {
                    if (!(kv.Value is Dictionary<string, object> cd)) continue;
                    var cat = new GsCat { Title = cd.Get("title") as string ?? "" };
                    if (cd.Get("tabs") is List<object> tabs)
                        foreach (var to in tabs)
                        {
                            if (!(to is Dictionary<string, object> td)) continue;
                            var tab = new GsTab { Id = td.Get("id") as string ?? "", Title = td.Get("title") as string ?? "", Icon = td.Get("icon") as string ?? "", All = td.Get("all") is bool ab && ab };
                            if (td.Get("sections") is List<object> secs)
                                foreach (var so in secs)
                                    if (so is Dictionary<string, object> sd)
                                    {
                                        string h = sd.Get("heading") as string ?? "", b = sd.Get("body") as string ?? "";
                                        if (h.Length == 0 && b.Length == 0) continue;
                                        tab.Sections.Add((sd.Get("icon") as string ?? "", h, b));
                                    }
                            if (tab.Title.Length == 0 || (!tab.All && tab.Sections.Count == 0)) continue;
                            cat.Tabs.Add(tab);
                        }
                    if (cat.Tabs.Count > 0) res[kv.Key] = cat;
                }
            }
            catch (System.Exception e) { Debug.LogWarning("[LToLocal] Could not read get_started: " + e.Message); return new Dictionary<string, GsCat>(); }
            return res;
        }

        /// <summary>True when get_started.json has a page for this category (the "Get started" tile is hidden otherwise).</summary>
        private bool HasGetStarted(string id) => GetStartedData.ContainsKey(id);

        private void OpenGetStarted(string id)
        {
            if (id == "code") { OpenHcGetStarted(); return; }
            if (!GetStartedData.ContainsKey(id)) return;
            _gsId = id; _hcStartTab = 0; _hcStartScroll = Vector2.zero;
            SetMode(Mode.GetStarted);
        }

        private void DrawGetStarted(float W, float H)
        {
            if (!GetStartedData.TryGetValue(_gsId, out var cat)) { OpenCategory(_gsId.Length > 0 ? _gsId : "drive"); return; }
            DrawGetStartedPage(W, H, cat, false, () => OpenCategory(_gsId));
        }

        private static string HcStartTabName(string heading)
        {
            string h = heading.ToLowerInvariant();
            if (h.Contains("must") || h.Contains("should")) return "Rules";
            if (h.Contains("where")) return "Where it applies";
            return heading;
        }

        private static string HcStartSectionIcon(string heading)
        {
            string h = heading.ToLowerInvariant();
            if (h.Contains("must") || h.Contains("should")) return "scales";
            if (h.Contains("where")) return "pin";
            return "book";
        }

        private void DrawHcStart(float W, float H)
        {
            var hub = HcHub;
            var cat = new GsCat { Title = hub.StartTitle };
            var overview = new GsTab { Id = "overview", Title = "Overview", Icon = "home" };
            foreach (var s in hub.Start) overview.Sections.Add((HcStartSectionIcon(s.heading), s.heading, s.body));
            cat.Tabs.Add(overview);
            for (int t = 1; t < hub.Start.Count; t++)   // tab k (k >= 1) shows section k; the first section, "What it is", is only in the Overview
            {
                var tab = new GsTab { Id = "s" + t, Title = HcStartTabName(hub.Start[t].heading), Icon = t == 1 ? "list" : "target" };
                tab.Sections.Add((HcStartSectionIcon(hub.Start[t].heading), hub.Start[t].heading, hub.Start[t].body));
                cat.Tabs.Add(tab);
            }
            DrawGetStartedPage(W, H, cat, true, () => SetMode(Mode.HcHome));
        }

        /// <summary>One "Get started" page: a tab list on the left (plus Key terms for the Highway Code), the chosen sections on the right as an icon, a bold heading and its text, with thin lines between.</summary>
        private void DrawGetStartedPage(float W, float H, GsCat cat, bool keyTerms, System.Action back)
        {
            KitBackground(W, H);
            string title = cat.Title.Length > 0 ? cat.Title : "Get started";
            if (KitTopBar(W, H, title, "book", out _)) { back(); return; }
            int secCount = cat.Tabs.Count;
            if (secCount == 0) return;
            if (_hcStartTab < 0 || _hcStartTab >= secCount) _hcStartTab = 0;

            // The tab list.
            float topY = H * 0.14f, sideX = W * 0.02f, sideW = W * 0.25f, rowH = H * 0.088f, pad = H * 0.012f;
            int tabCount = secCount + (keyTerms ? 1 : 0);
            var side = new Rect(sideX, topY, sideW, rowH * tabCount + pad * 2f);
            KitCard(side, H);
            for (int t = 0; t < tabCount; t++)
            {
                bool terms = t == secCount;
                string label = terms ? "Key terms" : cat.Tabs[t].Title;
                string icon = terms ? "terms" : cat.Tabs[t].Icon;
                bool sel = !terms && t == _hcStartTab;
                var row = new Rect(side.x + pad, side.y + pad + t * rowH, side.width - pad * 2f, rowH - H * 0.006f);
                if (sel) Pic(row, UiArt.Tile((int)row.width, (int)row.height, Teal, Teal * 0.85f, H * 0.015f));
                else if (t > 0) Fill(new Rect(row.x + 4f, row.y - H * 0.003f, row.width - 8f, 1f), new Color(1f, 1f, 1f, 0.1f));
                float ic = row.height * 0.46f;
                GsIcon(new Rect(row.x + row.height * 0.25f, row.y + (row.height - ic) / 2f, ic, ic), icon, sel ? Navy : Color.white);
                float lx = row.x + row.height * 0.25f + ic + row.height * 0.22f, lw = row.xMax - lx - 4f;
                GUI.Label(new Rect(lx, row.y, lw, row.height), label, KitText(H, KitFitSize(H, 0.026f, label, lw, true), sel ? Navy : Color.white, true));
                if (GUI.Button(row, GUIContent.none, GUIStyle.none))
                {
                    if (terms) OpenGlossary();
                    else { _hcStartTab = t; _hcStartScroll = Vector2.zero; }
                }
            }

            // The content panel.
            var panel = new Rect(side.xMax + W * 0.015f, topY, W - side.xMax - W * 0.015f - W * 0.02f, H - topY - H * 0.04f);
            KitCard(panel, H);
            var view = new Rect(panel.x + 6f, panel.y + 6f, panel.width - 12f, panel.height - 12f);
            _touchScrollRect = view;
            var shown = new List<(string icon, string heading, string body)>();
            var cur = cat.Tabs[_hcStartTab];
            if (cur.All) { for (int t = 0; t < secCount; t++) if (t != _hcStartTab && !cat.Tabs[t].All) shown.AddRange(cat.Tabs[t].Sections); }
            else shown.AddRange(cur.Sections);
            bool single = shown.Count == 1;
            float headSize = single ? 0.044f : 0.038f, bodySize = single ? 0.032f : 0.027f;
            float iconCol = H * 0.1f, cw = view.width - 24f, textW = cw - iconCol - H * 0.03f;
            var heads = new List<float>(); var bodies = new List<float>(); float total = H * 0.02f;
            for (int i = 0; i < shown.Count; i++)
            {
                float hh = Mathf.Ceil(KitText(H, headSize, Color.white, true, TextAnchor.UpperLeft, true).CalcHeight(new GUIContent(shown[i].heading), textW)) + 2f;
                float bb = Mathf.Ceil(KitText(H, bodySize, Color.white, false, TextAnchor.UpperLeft, true).CalcHeight(new GUIContent(shown[i].body), textW)) + 2f;
                heads.Add(hh); bodies.Add(bb);
                total += hh + bb + H * 0.05f;
            }
            _hcStartScroll = GUI.BeginScrollView(view, _hcStartScroll, new Rect(0, 0, cw, total));
            float y = H * 0.02f;
            for (int i = 0; i < shown.Count; i++)
            {
                if (i > 0) Fill(new Rect(H * 0.02f, y - H * 0.025f, cw - H * 0.04f, 1f), new Color(1f, 1f, 1f, 0.15f));
                float isz = H * 0.065f;
                GsIcon(new Rect(H * 0.02f + (iconCol - isz) / 2f, y + H * 0.004f, isz, isz), shown[i].icon, Color.white);
                float tx = iconCol + H * 0.02f;
                GUI.Label(new Rect(tx, y, textW, heads[i]), shown[i].heading, KitText(H, headSize, Color.white, true, TextAnchor.UpperLeft, true));
                GUI.Label(new Rect(tx, y + heads[i], textW, bodies[i]), shown[i].body, KitText(H, bodySize, new Color(1f, 1f, 1f, 0.9f), false, TextAnchor.UpperLeft, true));
                y += heads[i] + bodies[i] + H * 0.05f;
            }
            GUI.EndScrollView();
        }

        /// <summary>A kit icon by name from the data; an unknown or empty name draws a small dot.</summary>
        private void GsIcon(Rect r, string name, Color c)
        {
            if (name != null && GsIcons.Contains(name)) { KitIcon(r, name, c); return; }
            float d = Mathf.Min(r.width, r.height) * 0.3f;
            int px = Mathf.Max(4, (int)d);
            Pic(new Rect(r.center.x - d / 2f, r.center.y - d / 2f, d, d), UiArt.Tile(px, px, c, c, px / 2f));
        }

        // ---------------- the keyword index ----------------

        private Vector2 _hcIdxScroll;
        private int _hcIdxFilter;
        private readonly HashSet<string> _hcIdxOpen = new HashSet<string>();

        private void OpenHcIndex()
        {
            if (HcHub.Topics.Count == 0) { OpenHcList("Index", HighwayCode.Rules.OrderBy(r => r.Title).ToList(), Mode.HcHome, true); return; }   // no hub data: the plain A to Z list
            _hcIdxScroll = Vector2.zero;
            SetMode(Mode.HcIndex);
        }

        private List<HcRule> HcRulesFor(IEnumerable<int> numbers)
        {
            var list = new List<HcRule>();
            foreach (int n in numbers) { var r = HighwayCode.Find(n); if (r != null && !list.Contains(r)) list.Add(r); }
            return list;
        }

        private void DrawHcIndex(float W, float H)
        {
            KitBackground(W, H);
            if (KitTopBar(W, H, "Index", "bars", out _)) { SetMode(Mode.HcHome); return; }
            var hub = HcHub;
            var filters = hub.Filters;
            if (_hcIdxFilter >= filters.Count) _hcIdxFilter = 0;
            string filterId = filters.Count > 0 ? filters[_hcIdxFilter].id : "all";
            string filterLabel = filters.Count > 0 ? filters[_hcIdxFilter].label : "All topics";
            var chip = new Rect(W * 0.7f, H * 0.018f, W * 0.28f, H * 0.082f);
            if (filters.Count > 1 && KitChip(chip, Ui.Get("hc.index.filter", "Filter") + ": " + filterLabel, filterId != "all", H, "search")) { _hcIdxFilter = (_hcIdxFilter + 1) % filters.Count; _hcIdxScroll = Vector2.zero; }

            float x = W * 0.05f, w = W * 0.9f;
            var view = new Rect(x, H * 0.14f, w, H * 0.84f);
            _touchScrollRect = view;
            float rowH = H * 0.09f, gap = H * 0.01f, headH = H * 0.065f, indent = W * 0.04f, cw = w - 24;

            // Lay everything out first, then draw the rows that are on screen.
            var topics = hub.Topics.Where(t => filterId == "all" || t.Filter == filterId).OrderBy(t => t.Topic, System.StringComparer.OrdinalIgnoreCase).ToList();
            var rows = new List<(Rect r, int kind, HcIdxTopic topic, HcIdxEntry entry, string text)>();   // kind: 0 header, 1 topic, 2 leaf, 3 all-rules row
            var letterY = new List<(char c, float y)>();
            float y = 0; char last = '\0';
            rows.Add((new Rect(0, y, cw, rowH), 3, null, null, ""));
            y += rowH + gap;
            foreach (var t in topics)
            {
                char c = char.ToUpperInvariant(t.Topic[0]);
                if (c != last) { last = c; rows.Add((new Rect(0, y, cw, headH), 0, null, null, c.ToString())); letterY.Add((c, y)); y += headH; }
                rows.Add((new Rect(0, y, cw, rowH), 1, t, null, ""));
                y += rowH + gap;
                if (_hcIdxOpen.Contains(t.Topic))
                    foreach (var e in t.Entries)
                    {
                        rows.Add((new Rect(indent, y, cw - indent, rowH * 0.9f), 2, t, e, ""));
                        y += rowH * 0.9f + gap;
                    }
            }
            _hcIdxScroll = GUI.BeginScrollView(view, _hcIdxScroll, new Rect(0, 0, cw, y + 6));
            foreach (var (r, kind, topic, entry, text) in rows)
            {
                if (r.yMax < _hcIdxScroll.y - 4 || r.y > _hcIdxScroll.y + view.height + 4) continue;
                if (kind == 0) { GUI.Label(r, text, KitText(H, 0.04f, TqGold, true)); continue; }
                if (kind == 3)
                {
                    if (TqMenuRow(r, "A-Z", Color.Lerp(Teal, Color.black, 0.2f), "All rules, A to Z", $"{HighwayCode.Rules.Count} rules", "", false, H)) OpenHcList("Index", HighwayCode.Rules.OrderBy(z => z.Title).ToList(), Mode.HcIndex, true);
                    continue;
                }
                KitCard(r, H);
                if (kind == 1)
                {
                    bool open = _hcIdxOpen.Contains(topic.Topic);
                    int ruleCount = HcRulesFor(topic.Entries.SelectMany(e => e.Rules)).Count;
                    GUI.Label(new Rect(r.x + rowH * 0.3f, r.y + rowH * 0.06f, r.width - rowH * 1.6f, rowH * 0.5f), topic.Topic, KitText(H, 0.032f, Color.white, true, TextAnchor.MiddleLeft));
                    GUI.Label(new Rect(r.x + rowH * 0.3f, r.y + rowH * 0.54f, r.width - rowH * 1.6f, rowH * 0.4f), $"{topic.Entries.Count} topics, {ruleCount} rules", KitText(H, 0.022f, new Color(1f, 1f, 1f, 0.65f), false, TextAnchor.UpperLeft));
                    GUI.Label(new Rect(r.xMax - rowH * 1.0f, r.y, rowH * 0.8f, rowH), open ? "-" : "+", KitText(H, 0.05f, Teal, true, TextAnchor.MiddleCenter));
                    if (GUI.Button(r, GUIContent.none, GUIStyle.none) && !_scrollBlock) { if (!_hcIdxOpen.Remove(topic.Topic)) _hcIdxOpen.Add(topic.Topic); }
                }
                else
                {
                    var rules = HcRulesFor(entry.Rules);
                    float lh = r.height;
                    GUI.Label(new Rect(r.x + lh * 0.3f, r.y + lh * 0.04f, r.width - lh * 1.2f, lh * 0.56f), entry.Label, KitText(H, 0.026f, Color.white, true, TextAnchor.MiddleLeft));
                    GUI.Label(new Rect(r.x + lh * 0.3f, r.y + lh * 0.56f, r.width - lh * 1.2f, lh * 0.4f), rules.Count == 1 ? "1 rule" : $"{rules.Count} rules", KitText(H, 0.021f, new Color(1f, 1f, 1f, 0.65f), false, TextAnchor.UpperLeft));
                    KitIcon(new Rect(r.xMax - lh * 0.75f, r.y + lh * 0.25f, lh * 0.5f, lh * 0.5f), "chevron", new Color(1f, 1f, 1f, 0.7f));
                    if (GUI.Button(r, GUIContent.none, GUIStyle.none) && !_scrollBlock && rules.Count > 0)
                    {
                        OpenHcList(entry.Label, rules, Mode.HcIndex);
                        if (rules.Count == 1) OpenHcRule(rules[0], Mode.HcIndex);
                    }
                }
            }
            GUI.EndScrollView();
            // A to Z strip: tap a letter to jump to it.
            if (letterY.Count > 1)
            {
                float sx = W * 0.958f, sw = W * 0.036f, sh = view.height / Mathf.Max(letterY.Count, 14);
                var ls = KitText(H, 0.02f, TqGold, true, TextAnchor.MiddleCenter);
                for (int i = 0; i < letterY.Count; i++)
                {
                    var lr = new Rect(sx, view.y + i * sh, sw, sh);
                    GUI.Label(lr, letterY[i].c.ToString(), ls);
                    if (GUI.Button(lr, GUIContent.none, GUIStyle.none)) _hcIdxScroll = new Vector2(0, Mathf.Min(letterY[i].y, Mathf.Max(0, y + 6 - view.height)));
                }
            }
        }
    }
}
