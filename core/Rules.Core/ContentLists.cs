using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>The learner-friendly topics that group the rules (strings/en/rule_topics.json).</summary>
    public sealed class RuleTopics
    {
        public sealed class Topic
        {
            public string Id = "", Title = "", Description = "";
            public List<string> RuleIds = new List<string>();
        }

        public static readonly RuleTopics Empty = new RuleTopics();
        public List<Topic> Topics { get; } = new List<Topic>();

        /// <summary>The topic a rule belongs to, or null.</summary>
        public Topic? Of(string ruleId) => Topics.Find(t => t.RuleIds.Contains(ruleId));

        public static RuleTopics FromJson(string json)
        {
            var result = new RuleTopics();
            var root = MiniJson.Obj(MiniJson.Parse(json));
            if (root.Get("topics") is List<object?> list)
                foreach (var o in list)
                {
                    if (!(o is Dictionary<string, object?> d)) continue;
                    var t = new Topic { Id = d.Get("id") as string ?? "", Title = d.Get("title") as string ?? "", Description = d.Get("description") as string ?? "" };
                    if (d.Get("ruleIds") is List<object?> ids) foreach (var x in ids) if (x is string s) t.RuleIds.Add(s);
                    result.Topics.Add(t);
                }
            return result;
        }
    }

    /// <summary>The short how-to-play pages (strings/en/help.json).</summary>
    public sealed class HelpPages
    {
        public sealed class Page
        {
            public string Id = "", Title = "", Body = "";
        }

        public static readonly HelpPages Empty = new HelpPages();
        public List<Page> Pages { get; } = new List<Page>();

        public static HelpPages FromJson(string json)
        {
            var result = new HelpPages();
            var root = MiniJson.Obj(MiniJson.Parse(json));
            if ((root.Get("pages") ?? root.Get("cards")) is List<object?> list)
                foreach (var o in list)
                    if (o is Dictionary<string, object?> d)
                        result.Pages.Add(new Page { Id = d.Get("id") as string ?? "", Title = d.Get("title") as string ?? "", Body = d.Get("body") as string ?? "" });
            return result;
        }
    }
}
