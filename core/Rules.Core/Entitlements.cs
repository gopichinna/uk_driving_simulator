#nullable enable
namespace LToLocal.Rules
{
    /// <summary>
    /// What is free and what needs the "Full Licence" one-off purchase (docs/01-product-spec.md section 6). Free: the controls tutorial, the first 3 lessons, all the learning aids
    /// (signs, Highway Code, flash-cards, stopping distances, puzzles), two theory tests and the first three hazard clips. Full Licence: every lesson and stage, the mock driving test,
    /// all theory tests, all hazard clips and the hazard test. The numbers are fields so they can be changed without code changes.
    /// </summary>
    public sealed class Entitlements
    {
        public int FreeTheorySets = 2;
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

        public bool CanTakeHazardTest => Everything;
        public bool CanTakeMockDrivingTest => Everything;
    }
}
