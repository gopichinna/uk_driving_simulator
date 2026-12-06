#nullable enable
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>The "what is a hazard?" guide (content/hazard/guide/hazard_types.json): five intro cards and twelve types of developing hazard, each with early signs, actions and example clips.</summary>
    public sealed class HazardGuide
    {
        public sealed class IntroCard { public string Id = "", Title = "", Body = "", Diagram = ""; }

        public sealed class HazardType
        {
            public string Id = "", Title = "", WhatItLooksLike = "";
            public List<string> EarlySigns = new List<string>(), Actions = new List<string>(), HcRules = new List<string>(), ClipIds = new List<string>();
            /// <summary>The tutorial clip for this type (the clip id that starts with "tut_"), or empty.</summary>
            public string TutorialClipId { get { foreach (var c in ClipIds) if (c.StartsWith("tut_")) return c; return ""; } }
        }

        public List<IntroCard> IntroCards = new List<IntroCard>();
        public List<HazardType> Types = new List<HazardType>();

        public static HazardGuide FromJson(string json)
        {
            var g = new HazardGuide();
            var o = MiniJson.Obj(MiniJson.Parse(json));
            string S(Dictionary<string, object?> d, string k) => d.Get(k) as string ?? "";
            void Strings(object? v, List<string> into) { if (v is List<object?> l) foreach (var x in l) if (x is string s) into.Add(s); }
            if (o.Get("introCards") is List<object?> cards)
                foreach (var c in cards)
                    if (c is Dictionary<string, object?> d)
                        g.IntroCards.Add(new IntroCard { Id = S(d, "id"), Title = S(d, "title"), Body = S(d, "body"), Diagram = System.IO.Path.GetFileNameWithoutExtension(S(d, "diagram")) });
            if (o.Get("hazardTypes") is List<object?> types)
                foreach (var t in types)
                    if (t is Dictionary<string, object?> d)
                    {
                        var ht = new HazardType { Id = S(d, "id"), Title = S(d, "title"), WhatItLooksLike = S(d, "whatItLooksLike") };
                        Strings(d.Get("earlySigns"), ht.EarlySigns); Strings(d.Get("actions"), ht.Actions); Strings(d.Get("hcRules"), ht.HcRules); Strings(d.Get("clipIds"), ht.ClipIds);
                        g.Types.Add(ht);
                    }
            return g;
        }
    }
}
