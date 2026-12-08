using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using LToLocal.Rules;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class RuleCardTitleTests
    {
        private static string RepoRoot()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content")))
                dir = dir.Parent;
            return dir!.FullName;
        }

        [Test]
        public void EveryTopicExplainerAndCoreRuleHasFullTitledCardInEnAndEnXa()
        {
            var root = RepoRoot();
            var stringsDir = Path.Combine(root, "content", "countries", "gb", "strings");
            var topics = RuleTopics.FromJson(File.ReadAllText(Path.Combine(stringsDir, "en", "rule_topics.json")));
            var explainers = RuleExplainers.FromJson(File.ReadAllText(Path.Combine(stringsDir, "en", "explainers.json")));

            var expectedIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var t in topics.Topics)
                foreach (var id in t.RuleIds)
                    expectedIds.Add(id);
            foreach (var id in explainers.Ids())
                expectedIds.Add(id);

            var coreDir = Path.Combine(root, "core", "Rules.Core");
            var rx = new Regex("\"(GB\\.[A-Z0-9_]+\\.[A-Z0-9_]+)\"");
            foreach (var cs in Directory.GetFiles(coreDir, "*.cs", SearchOption.AllDirectories))
            {
                foreach (Match m in rx.Matches(File.ReadAllText(cs)))
                    expectedIds.Add(m.Groups[1].Value);
            }

            foreach (var lang in new[] { "en", "en-XA" })
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(stringsDir, lang, "rules.json")));
                var rulesObj = doc.RootElement.GetProperty("rules");
                foreach (var id in expectedIds.OrderBy(x => x))
                {
                    Assert.That(rulesObj.TryGetProperty(id, out var card), Is.True, $"[{lang}] Missing rules.json card for {id}");
                    foreach (var field in new[] { "title", "fault", "why", "tip", "good" })
                    {
                        Assert.That(
                            card.TryGetProperty(field, out var val) && !string.IsNullOrWhiteSpace(val.GetString()),
                            Is.True,
                            $"[{lang}] {id} missing non-empty '{field}'"
                        );
                    }
                }
            }
        }
    }
}
