#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>One "show me, tell me" vehicle safety question (virtual_test/show_me_tell_me.json): asked before the drive ("tell me") or during it ("show me").</summary>
    public sealed class VehicleSafetyQuestion
    {
        public string Id = "", Kind = "", Question = "", Explanation = "", HowToShow = "", CommonMistake = "", Source = "", Image = "";
        public bool IsTellMe => Kind == "tell_me";
        public bool IsShowMe => Kind == "show_me";
    }

    public sealed class VehicleSafetyQuestions
    {
        public static readonly VehicleSafetyQuestions Empty = new VehicleSafetyQuestions();
        public List<VehicleSafetyQuestion> Questions { get; } = new List<VehicleSafetyQuestion>();

        public static VehicleSafetyQuestions FromJson(string json)
        {
            var r = new VehicleSafetyQuestions();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("questions") is List<object?> list)
                foreach (var o in list)
                {
                    if (!(o is Dictionary<string, object?> d)) continue;
                    string S(string k) => d.Get(k) as string ?? "";
                    var q = new VehicleSafetyQuestion { Id = S("id"), Kind = S("kind"), Question = S("question"), Explanation = S("explanation"), HowToShow = S("howToShow"), CommonMistake = S("commonMistake"), Source = S("source"), Image = S("image") };
                    if (q.Id.Length > 0 && q.Question.Length > 0) r.Questions.Add(q);
                }
            return r;
        }

        /// <summary>A question of the kind, chosen by the seed (the same seed always gives the same one).</summary>
        public VehicleSafetyQuestion? Pick(bool tellMe, int seed)
        {
            var pool = Questions.Where(q => tellMe ? q.IsTellMe : q.IsShowMe).ToList();
            return pool.Count == 0 ? null : pool[new Random(seed).Next(pool.Count)];
        }
    }
}
