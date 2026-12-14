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
            OpenTextPage(title, HcGetStartedText(), Mode.HcHome);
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
