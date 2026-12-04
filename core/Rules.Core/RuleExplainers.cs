using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>The short rule explainer cards (content/countries/gb/strings/en/explainers.json): the rule, why it matters, the common mistake.</summary>
    public sealed class RuleExplainers
    {
        public sealed class Card
        {
            public string Rule = "", Why = "", Mistake = "", HighwayCode = "", Tip = "", MinorNote = "", SeriousNote = "";
        }

        public static readonly RuleExplainers Empty = new RuleExplainers();

        private readonly Dictionary<string, Card> _cards = new Dictionary<string, Card>();

        public int Count => _cards.Count;

        /// <summary>Rule ids that have a card, in order.</summary>
        public List<string> Ids()
        {
            var ids = new List<string>(_cards.Keys);
            ids.Sort(System.StringComparer.Ordinal);
            return ids;
        }

        public Card? For(string ruleId) => _cards.TryGetValue(ruleId, out var c) ? c : null;

        public static RuleExplainers FromJson(string json)
        {
            var result = new RuleExplainers();
            var root = MiniJson.Obj(MiniJson.Parse(json));
            if (root.Get("explainers") is Dictionary<string, object?> all)
                foreach (var kv in all)
                {
                    if (!(kv.Value is Dictionary<string, object?> o)) continue;
                    result._cards[kv.Key] = new Card
                    {
                        Rule = o.Get("rule") as string ?? "", Why = o.Get("why") as string ?? "", Mistake = o.Get("mistake") as string ?? "",
                        HighwayCode = o.Get("hcRule") as string ?? "", Tip = o.Get("tip") as string ?? "",
                        MinorNote = (o.Get("severityNotes") as Dictionary<string, object?>)?.Get("minor") as string ?? "",
                        SeriousNote = (o.Get("severityNotes") as Dictionary<string, object?>)?.Get("serious") as string ?? "",
                    };
                }
            return result;
        }
    }
}
