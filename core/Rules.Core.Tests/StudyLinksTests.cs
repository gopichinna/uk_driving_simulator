using System.IO;
using System.Linq;
using LToLocal.Rules;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class StudyLinksTests
    {
        private static string Content()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return Path.Combine(dir!.FullName, "content");
        }

        [Test]
        public void TheRealStudyMapAndFeedbackLinesLoadAndTheFilesTheyNameExist()
        {
            string study = Path.Combine(Content(), "countries", "gb", "fault_to_study.json"), fb = Path.Combine(Content(), "virtual_test", "feedback_templates.json");
            if (!File.Exists(study) || !File.Exists(fb)) Assert.Ignore("not in this branch");
            var map = FaultToStudy.FromJson(File.ReadAllText(study));
            Assert.That(map.Rules.Count, Is.GreaterThan(30));
            foreach (var e in map.Rules.Values)
            {
                if (e.RevisionName.Length > 0) Assert.That(File.Exists(Path.Combine(Content(), "revision", e.RevisionName + ".md")), Is.True, e.RevisionName);
                foreach (var n in e.TheorySetNames) Assert.That(File.Exists(Path.Combine(Content(), "theory", n + ".json")), Is.True, n);
            }
            var feedback = ExaminerFeedback.FromJson(File.ReadAllText(fb));
            Assert.That(feedback.For("awareness_planning", Severity.Driving, 0), Is.Not.Empty);
            Assert.That(feedback.For("awareness_planning", Severity.Serious, 1), Is.Not.Empty);
            Assert.That(feedback.For("no_such_category", Severity.Driving, 0), Is.Empty);
        }
    }
}
