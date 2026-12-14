#nullable enable
namespace LToLocal.Rules
{
    /// <summary>
    /// What is free and what needs the "Full Licence" one-off purchase (docs/01-product-spec.md section 6, decided again 2026-12-08). Free: the controls tutorial, the first 3 lessons,
    /// the first 3 theory tests, 3 sign groups (with their quizzes and 3 sign drives), 3 rule topics, the first 3 hazard clips, a 3-minute free drive each day, and the light learning aids
    /// (flash-cards, stopping distances, puzzles, glossary, Highway Code reading). Full Licence: every lesson and stage, the mock driving test, all theory tests, all sign groups and
    /// rule topics, all hazard clips and the hazard test, and unlimited free drive. The numbers are fields so they can be changed without code changes.
    /// </summary>
    public sealed class Entitlements
    {
        public int FreeTheorySets = 3;
        public int FreeSignGroups = 3, FreeSignDrives = 3, FreeRuleTopics = 3;
        /// <summary>Free driving outside lessons: this many seconds a day (the Full Licence has no limit).</summary>
        public int FreeDriveSecondsPerDay = 180;
        public int FreeHazardClips = 3;
        public string PriceText = "£14.99";

        /// <summary>The learner bought the Full Licence (or restored it).</summary>
        public bool Purchased;
        /// <summary>The beta switch: everything is open while the app is being tested.</summary>
        public bool BetaUnlockAll;

        public bool Everything => Purchased || BetaUnlockAll;

        /// <summary>The first lessons (marked free in the content) are always open; the rest need the Full Licence.</summary>
        public bool CanPlayLesson(bool lessonIsFree) => Everything || lessonIsFree;

        public bool CanTakeTheorySet(int setNumber) => Everything || setNumber <= FreeTheorySets;

        /// <summary><paramref name="clipIndex"/> counts from 0 in the order the clips are listed.</summary>
        public bool CanPlayHazardClip(int clipIndex) => Everything || clipIndex < FreeHazardClips;

        /// <summary>Counts from 0 in the order the groups, topics and drives are listed.</summary>
        public bool CanOpenSignGroup(int index) => Everything || index < FreeSignGroups;
        public bool CanPlaySignDrive(int index) => Everything || index < FreeSignDrives;
        public bool CanOpenRuleTopic(int index) => Everything || index < FreeRuleTopics;

        public bool CanTakeHazardTest => Everything;
        public bool CanTakeMockDrivingTest => Everything;
    }

    /// <summary>
    /// The free-drive allowance: free players may drive freely (outside a lesson) for a few minutes a day. It counts the seconds driven today; a new day starts again from zero.
    /// Saved as "day:seconds" (day = days since 2020-01-01).
    /// </summary>
    public sealed class FreeDriveAllowance
    {
        public int Day, UsedS;
        public int AllowanceS = 180;

        public int Remaining(int today) => Day == today ? System.Math.Max(0, AllowanceS - UsedS) : AllowanceS;
        public bool Available(int today) => Remaining(today) > 0;

        public void Add(int today, double seconds)
        {
            if (Day != today) { Day = today; UsedS = 0; }
            UsedS = System.Math.Min(AllowanceS, UsedS + (int)System.Math.Round(System.Math.Max(0, seconds)));
        }

        public string Serialize() => $"{Day}:{UsedS}";

        public static FreeDriveAllowance Parse(string text, int allowanceS = 180)
        {
            var a = new FreeDriveAllowance { AllowanceS = allowanceS };
            var p = (text ?? "").Split(':');
            if (p.Length == 2 && int.TryParse(p[0], out int d) && int.TryParse(p[1], out int u) && d >= 0 && u >= 0) { a.Day = d; a.UsedS = u; }
            return a;
        }
    }
}
