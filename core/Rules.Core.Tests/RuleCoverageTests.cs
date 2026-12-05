using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using LToLocal.Rules;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    /// <summary>
    /// Every rule the game judges should come with what the player sees and hears: an explainer card, a topic, voice lines and a revision-sheet mention
    /// (and a practice drive for spaced review). Gaps are reported as warnings (most rules must have a card) so content gaps show up without
    /// stopping the build. The gaps are Hydrogen's to fill (docs/tasks/hydrogen-roadmap.md, R65.1).
    /// </summary>
    public class RuleCoverageTests
    {
        private static string Content()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return Path.Combine(dir!.FullName, "content");
        }

        /// <summary>The ids of every rule class in the core: constants named RuleId, SolidId or BrokenId.</summary>
        public static List<string> ImplementedRules()
        {
            var ids = new SortedSet<string>();
            foreach (var t in typeof(SpeedRule).Assembly.GetTypes())
                foreach (var f in t.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
                    if (f.IsLiteral && f.FieldType == typeof(string) && (f.Name == "RuleId" || f.Name == "SolidId" || f.Name == "BrokenId") && ((string?)f.GetRawConstantValue() ?? "").StartsWith("GB."))
                        ids.Add((string)f.GetRawConstantValue()!);
            return ids.ToList();
        }

        private static string Text(params string[] parts) => File.ReadAllText(Path.Combine(new[] { Content() }.Concat(parts).ToArray()));

        [Test]
        public void EveryImplementedRuleHasACardAndATopic()
        {
            var rules = ImplementedRules();
            Assert.That(rules.Count, Is.GreaterThan(12), string.Join(", ", rules));
            var cards = RuleExplainers.FromJson(Text("countries", "gb", "strings", "en", "explainers.json"));
            var topics = RuleTopics.FromJson(Text("countries", "gb", "strings", "en", "rule_topics.json"));
            var noCard = rules.Where(r => cards.For(r) == null).ToList();
            var noTopic = rules.Where(r => topics.Of(r) == null).ToList();
            if (noCard.Count > 0) Assert.Warn("rules with no explainer card: " + string.Join(", ", noCard));
            if (noTopic.Count > 0) Assert.Warn("rules in no topic: " + string.Join(", ", noTopic));
            Assert.That(rules.Count - noCard.Count, Is.GreaterThan(rules.Count * 0.8), "most rules should have a card");
        }

        [Test]
        public void VoiceLinesRevisionSheetsAndPracticeDrivesAreReportedAsWarnings()
        {
            var voiceDir = Path.Combine(Content(), "audio", "voice", "en");
            var sheets = Directory.GetFiles(Path.Combine(Content(), "revision"), "*.md").Select(File.ReadAllText).ToList();
            string index = File.ReadAllText(Path.Combine(Content(), "lessons", "gb", "rule_index.json"));
            var noFault = new List<string>(); var noTip = new List<string>(); var noSheet = new List<string>(); var noPractice = new List<string>();
            foreach (var r in ImplementedRules())
            {
                if (!File.Exists(Path.Combine(voiceDir, $"voice.{r}.fault.wav"))) noFault.Add(r);
                if (!File.Exists(Path.Combine(voiceDir, $"voice.{r}.tip.wav"))) noTip.Add(r);
                if (!sheets.Any(s => s.Contains(r))) noSheet.Add(r);
                if (!index.Contains($"\"{r}\"")) noPractice.Add(r);
            }
            if (noFault.Count > 0) Assert.Warn("no coach voice line: " + string.Join(", ", noFault));
            if (noTip.Count > 0) Assert.Warn("no tip voice line: " + string.Join(", ", noTip));
            if (noSheet.Count > 0) Assert.Warn("in no revision sheet: " + string.Join(", ", noSheet));
            if (noPractice.Count > 0) Assert.Warn("no practice drive in rule_index.json: " + string.Join(", ", noPractice));
            Assert.Pass($"{noFault.Count} without voice, {noTip.Count} without tip, {noSheet.Count} not in a sheet, {noPractice.Count} without a practice drive");
        }
    }
}
