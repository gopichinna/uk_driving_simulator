using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using LToLocal.Sim;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The Highway Code browser: all 307 rules by section, searchable by number or words, each with a plain-English summary, how strong it is (MUST, SHOULD...), the signs
    /// and game rules that teach it, any knowledge card for it, and a link to GOV.UK. Opened from the Rules screen.
    /// </summary>
    public sealed partial class DriveGame
    {
        private HighwayCodeCatalogue _hc;
        private List<KnowledgeCard> _knowledge;
        private Vector2 _hcScroll, _hcListScroll, _hcRuleScroll, _kcScroll;
        private string _hcSearch = "", _hcListTitle = "";
        private List<HcRule> _hcList = new List<HcRule>();
        private HcRule _hcOpen;
        private Mode _hcRuleReturn = Mode.HcList;

        private HighwayCodeCatalogue HighwayCode => _hc ??= Load("Content/hc_rules", HighwayCodeCatalogue.FromJson, HighwayCodeCatalogue.Empty);
        private List<KnowledgeCard> KnowledgeCards => _knowledge ??= Load("Content/knowledge_cards", KnowledgeCard.ListFromJson, new List<KnowledgeCard>());

        private void OpenHighwayCode()
        {
            _hcScroll = Vector2.zero;
            SetMode(Mode.HcHome);
        }

        private void OpenHcList(string title, List<HcRule> list)
        {
            _hcListTitle = title; _hcList = list; _hcListScroll = Vector2.zero;
            SetMode(Mode.HcList);
        }

        private void OpenHcRule(HcRule rule, Mode back)
        {
            _hcOpen = rule; _hcRuleReturn = back; _hcRuleScroll = Vector2.zero;
            SetMode(Mode.HcRule);
        }

        private static string ShortSection(string s)
        {
            int i = s.LastIndexOf(" (", System.StringComparison.Ordinal);
            return i > 0 ? s.Substring(0, i) : s;
        }

        private readonly Dictionary<string, Texture2D> _ruleDiagrams = new Dictionary<string, Texture2D>();
        private Dictionary<string, string> _diagramCaptions;
        private Texture2D RuleDiagram(string name)
        {
            if (!_ruleDiagrams.TryGetValue(name, out var t)) _ruleDiagrams[name] = t = Resources.Load<Texture2D>("Content/diagrams/" + name);
            return t;
        }
        private string RuleDiagramCaption(string name)
        {
            if (_diagramCaptions == null)
            {
                _diagramCaptions = new Dictionary<string, string>();
                var a = Resources.Load<TextAsset>("Content/diagrams_manifest");
                if (a != null && MiniJson.Obj(MiniJson.Parse(a.text)).Get("diagrams") is List<object> list)
                    foreach (var o in list) if (o is Dictionary<string, object> d && d.Get("id") is string id) _diagramCaptions[id] = d.Get("caption") as string ?? "";
            }
            return _diagramCaptions.TryGetValue(name, out var c) ? c : "";
        }

    }
}
