#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    public sealed class FlashCard
    {
        public string Id = "", RuleId = "", Front = "", Back = "", HighwayCode = "";
    }

    /// <summary>The flash-card deck (strings/en/flashcards.json) and how a session of cards is chosen: cards you got wrong come back first, then cards you have not yet known.</summary>
    public sealed class FlashCardDeck
    {
        public static readonly FlashCardDeck Empty = new FlashCardDeck();
        public List<FlashCard> Cards { get; } = new List<FlashCard>();

        public static FlashCardDeck FromJson(string json)
        {
            var d = new FlashCardDeck();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("cards") is List<object?> list)
                foreach (var o in list)
                {
                    if (!(o is Dictionary<string, object?> c)) continue;
                    string S(string k) => c.Get(k) as string ?? "";
                    var card = new FlashCard { Id = S("id"), RuleId = S("ruleId"), Front = S("front"), Back = S("back"), HighwayCode = S("hcRule") };
                    if (card.Id.Length > 0 && card.Front.Length > 0) d.Cards.Add(card);
                }
            return d;
        }

        /// <summary>Up to <paramref name="count"/> cards: the due ones to practise again first, then ones not yet known, in a seeded random order. When every card is known, all of them again.</summary>
        public List<FlashCard> Session(IReadOnlyCollection<string> dueIds, ISet<string> knownIds, int count, int seed)
        {
            var rng = new Random(seed);
            var byId = Cards.ToDictionary(c => c.Id);
            var result = new List<FlashCard>();
            foreach (var id in dueIds) if (byId.TryGetValue(id, out var c) && result.Count < count) result.Add(c);
            var pool = Cards.Where(c => !knownIds.Contains(c.Id) && !result.Contains(c)).ToList();
            if (pool.Count == 0) pool = Cards.Where(c => !result.Contains(c)).ToList();
            foreach (var c in pool.OrderBy(_ => rng.Next())) { if (result.Count >= count) break; result.Add(c); }
            return result;
        }
    }
}
