using System.Collections.Generic;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// Instant feedback (docs/03 §5.1): short colour-coded messages naming the rule,
    /// plus a running tally of faults for this drive. Prototype IMGUI version.
    /// </summary>
    public sealed class FeedbackView : MonoBehaviour
    {
        public float showSeconds = 6f;
        public int maxVisible = 3;

        private readonly List<(RuleEvent evt, float shownAt)> _active = new List<(RuleEvent, float)>();
        private int _good, _minor, _serious, _dangerous;
        private GUIStyle _msg, _src, _tally;

        public void Push(RuleEvent e)
        {
            _active.Add((e, Time.time));
            if (_active.Count > maxVisible) _active.RemoveAt(0);

            if (e.Outcome == RuleOutcome.GoodPractice) _good++;
            else if (e.Severity == Severity.Driving) _minor++;
            else if (e.Severity == Severity.Serious) _serious++;
            else if (e.Severity == Severity.Dangerous) _dangerous++;

#if UNITY_ANDROID || UNITY_IOS
            if (e.Severity >= Severity.Serious) Handheld.Vibrate();
#endif
        }

        /// <summary>The cards on screen now, oldest first.</summary>
        public IReadOnlyList<(RuleEvent evt, float shownAt)> Active => _active;
        public void Dismiss(RuleEvent e) => _active.RemoveAll(a => a.evt == e);

        public void ResetTally()
        {
            _active.Clear();
            _good = _minor = _serious = _dangerous = 0;
        }

        private static Color ColourFor(RuleEvent e) => e.Outcome == RuleOutcome.GoodPractice
            ? new Color(0.16f, 0.55f, 0.30f, 0.95f)
            : e.Severity switch
            {
                Severity.Dangerous => new Color(0.55f, 0.08f, 0.10f, 0.97f),
                Severity.Serious => new Color(0.80f, 0.20f, 0.18f, 0.95f),
                _ => new Color(0.85f, 0.55f, 0.10f, 0.95f),
            };

        private static string LabelFor(RuleEvent e) => e.Outcome == RuleOutcome.GoodPractice
            ? "Good:"
            : e.Severity switch
            {
                Severity.Dangerous => "DANGEROUS",
                Severity.Serious => "SERIOUS",
                _ => "Minor",
            };

        private GUIStyle _tallyWord;

        private void OnGUI()
        {
            float W = Screen.width, H = Screen.height;
            _msg ??= new GUIStyle(GUI.skin.label) { wordWrap = true, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperLeft };
            _src ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperLeft };
            _tally ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleLeft };
            _msg.fontSize = Mathf.RoundToInt(H * 0.034f);
            _src.fontSize = Mathf.RoundToInt(H * 0.024f);
            _tally.fontSize = Mathf.RoundToInt(H * 0.022f);
            _msg.normal.textColor = Color.white;
            _src.normal.textColor = new Color(1f, 1f, 1f, 0.85f);

            _active.RemoveAll(a => Time.time - a.shownAt > showSeconds);

            _active.RemoveAll(a => Time.time - a.shownAt > showSeconds);   // the cards themselves are drawn by DriveGame (DrawFaultCards)
            // Tally for this drive: a small pill under the nearside mirror
            var tb = new Rect(W * HudLayout.SideMargin, H * HudLayout.MirrorTop + W * HudLayout.SideW / HudLayout.SideAspect + H * 0.014f, W * HudLayout.SideW, H * 0.1f);
            _tallyWord ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip };
            _tallyWord.fontSize = Mathf.RoundToInt(H * 0.021f); _tallyWord.wordWrap = false;
            string[] words = { "Good", "Minor", "Serious", "Dangerous" }; int[] nums = { _good, _minor, _serious, _dangerous };
            Color[] cols = { new Color(0.4f, 0.95f, 0.8f), new Color(1f, 0.85f, 0.4f), new Color(1f, 0.65f, 0.35f), new Color(1f, 0.5f, 0.65f) };
            float g = H * 0.008f, bw = (tb.width - g) / 2f, bh = (tb.height - g) / 2f;
            for (int i = 0; i < 4; i++)
            {
                var r = new Rect(tb.x + (i % 2) * (bw + g), tb.y + (i / 2) * (bh + g), bw, bh);
                GUI.DrawTexture(r, UiArt.Glass((int)(r.width / 2), (int)(r.height / 2), r.height * 0.12f, new Color(0.06f, 0.12f, 0.28f, 0.85f), new Color(0.04f, 0.08f, 0.2f, 0.85f), cols[i] * new Color(1f, 1f, 1f, 0.75f), 1.5f));
                _tallyWord.normal.textColor = cols[i];
                GUI.Label(r, $"{words[i]} {nums[i]}", _tallyWord);
            }
        }
    }
}
