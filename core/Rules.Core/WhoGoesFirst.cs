#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>"Who goes first?" puzzles (content/puzzles/who_goes_first.json): a simple junction scene (a layout and the road users on it) and a multiple-choice question.</summary>
    public sealed class WgfActor
    {
        public string Id = "", Type = "car", Arm = "south", Lane = "left", Travel = "ahead", Signal = "none";
    }

    /// <summary>A parked vehicle on a narrow-road puzzle. Side is left or right of the blue car's direction of travel; Along runs from the south (0) to the north (1).</summary>
    public sealed class WgfParked
    {
        public string Side = "left", Kind = "car";
        public double Along = -1;   // -1 = spread evenly
    }

    public sealed class WgfPuzzle
    {
        public string Id = "", Layout = "", Prompt = "", Question = "", HcRule = "", Reason = "";
        public List<WgfActor> Actors = new List<WgfActor>();
        public List<WgfParked> Parked = new List<WgfParked>();   // optional; empty means "draw the default two parked cars"
        public List<string> Options = new List<string>();
        public int AnswerIndex;

        /// <summary>The same puzzle with its options in a shuffled order (the right answer moves with its text).</summary>
        public WgfPuzzle Shuffled(Random rng)
        {
            var order = Enumerable.Range(0, Options.Count).OrderBy(_ => rng.Next()).ToList();
            return new WgfPuzzle
            {
                Id = Id, Layout = Layout, Prompt = Prompt, Question = Question, HcRule = HcRule, Reason = Reason, Actors = Actors, Parked = Parked,
                Options = order.Select(i => Options[i]).ToList(), AnswerIndex = order.IndexOf(AnswerIndex),
            };
        }

        public static List<WgfPuzzle> ListFromJson(string json)
        {
            var list = new List<WgfPuzzle>();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("puzzles") is List<object?> ps)
                foreach (var o in ps)
                {
                    if (!(o is Dictionary<string, object?> d)) continue;
                    string S(Dictionary<string, object?> x, string k, string dflt = "") => x.Get(k) as string ?? dflt;
                    var p = new WgfPuzzle { Id = S(d, "id"), Layout = S(d, "layout"), Prompt = S(d, "prompt"), Question = S(d, "question", "Who goes first?"), HcRule = S(d, "hcRule"), Reason = S(d, "reason"), AnswerIndex = d.Get("answerIndex") is double a ? (int)a : 0 };
                    if (d.Get("options") is List<object?> os) foreach (var x in os) if (x is string s) p.Options.Add(s);
                    if (d.Get("actors") is List<object?> acts)
                        foreach (var x in acts)
                            if (x is Dictionary<string, object?> ad)
                                p.Actors.Add(new WgfActor { Id = S(ad, "id"), Type = S(ad, "type", "car"), Arm = S(ad, "arm", "south"), Lane = S(ad, "lane", "left"), Travel = S(ad, "travel", "ahead"), Signal = S(ad, "signal", "none") });
                    if (d.Get("parked") is List<object?> pk)
                        foreach (var x in pk)
                            if (x is Dictionary<string, object?> pd)
                            {
                                string side = S(pd, "side", "left").ToLowerInvariant(), kind = S(pd, "kind", "car").ToLowerInvariant();
                                p.Parked.Add(new WgfParked { Side = side == "right" ? "right" : "left", Kind = kind == "van" || kind == "lorry" ? kind : "car", Along = pd.Get("along") is double al ? Math.Max(0, Math.Min(1, al)) : -1 });
                            }
                    if (p.Id.Length > 0 && p.Options.Count >= 2) list.Add(p);
                }
            return list;
        }

        /// <summary>A plain-English line for an actor, for the legend under the picture.</summary>
        public static string Describe(WgfActor a)
        {
            string name = string.Join(" ", a.Id.Split('_').Select(w => w.Length == 0 ? w : char.ToUpper(w[0]) + w.Substring(1))).Replace("Car", a.Type == "car" ? "car" : a.Type);
            string move = a.Travel switch { "left" => "turning left", "right" => "turning right", "cross" => "crossing", _ => "going ahead" };
            string sig = a.Signal switch { "left" => ", signalling left", "right" => ", signalling right", "blue_lights" => ", blue lights on", _ => "" };
            return $"{name}: from the {a.Arm}, {move}{sig}";
        }
    }
}
