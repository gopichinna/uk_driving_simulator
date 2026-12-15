using LToLocal.Rules;
using LToLocal.Sim;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>Speaks the sat-nav instructions in independent driving, using the recorded lines (satnav.* in the coach voice folder). One line per step (300 m, 200 m, 100 m, 50 m, now).</summary>
    public sealed partial class DriveGame
    {
        private readonly EmergencyStopRule _emergencyStopRule = new EmergencyStopRule();
        private float _stopBannerUntil;

        /// <summary>Plays one line of the examiner (or any voice key: the file name without the extension in the voice folder). Examiner lines are part of the test, so they play if the coach voice is on.</summary>
        private void PlayVoiceKey(string key)
        {
            if (!VoiceOn || string.IsNullOrEmpty(key)) return;
            if (!_voiceClips.TryGetValue(key, out var clip)) { clip = Resources.Load<AudioClip>($"Content/audio/voice/{key}"); _voiceClips[key] = clip; }
            if (clip == null) return;
            _voice.Stop();
            _voice.clip = clip;
            _voice.Play();
            _nextVoiceAt = Time.time + clip.length + 2f;
            ShowSubtitle(key, clip.length);
        }

        // ---- Subtitles: the words of each voice line on screen (accessibility; can be turned off in Settings) ----
        public static bool SubtitlesOn { get => PlayerPrefs.GetInt("subtitles", 1) == 1; set { PlayerPrefs.SetInt("subtitles", value ? 1 : 0); PlayerPrefs.Save(); } }
        private System.Collections.Generic.Dictionary<string, string> _voiceText;
        private string _subText = "";
        private float _subUntil;

        private void ShowSubtitle(string key, float seconds)
        {
            if (_voiceText == null)
            {
                _voiceText = new System.Collections.Generic.Dictionary<string, string>();
                try
                {
                    var root = LToLocal.Sim.MiniJson.Obj(LToLocal.Sim.MiniJson.Parse(ResourceText("Content/voice_manifest")));
                    if (root.TryGetValue("entries", out var eo) && eo is System.Collections.Generic.List<object> list)
                        foreach (var item in list)
                            if (item is System.Collections.Generic.Dictionary<string, object> d && d.TryGetValue("key", out var k) && d.TryGetValue("text", out var t) && k is string ks && t is string ts) _voiceText[ks] = ts;
                }
                catch (System.Exception) { /* no subtitles rather than an error */ }
            }
            if (_voiceText.TryGetValue(key, out var text)) { _subText = text; _subUntil = Time.time + seconds + 0.6f; }
        }

        private GUIStyle _subStyle;

        private void DrawSubtitle(float W, float H)
        {
            if (!SubtitlesOn || Time.time > _subUntil || _subText.Length == 0) return;
            HudStyles(H);
            _subStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, wordWrap = true, clipping = TextClipping.Clip };
            _subStyle.fontSize = Mathf.RoundToInt(H * 0.03f); _subStyle.normal.textColor = Color.white;
            float w = W * 0.46f;
            float textH = FitText(_subStyle, _subText, w - H * 0.06f, H * 0.3f);
            float h = Mathf.Max(textH + H * 0.03f, H * 0.065f);
            var r = new Rect(W * 0.5f - w / 2f, H * 0.845f - h - H * 0.02f, w, h);
            if (ShowCockpit) r.y = Mathf.Min(H * 0.885f, H * 0.99f - h);   // from the driver's seat the speed dials sit mid-screen: put the words below them
            float fade = Mathf.Clamp01((_subUntil - Time.time) / 0.4f);
            GUI.color = new Color(1f, 1f, 1f, fade);
            HudGlassPic(r, 0.3f);
            GUI.Label(new Rect(r.x + H * 0.03f, r.y, r.width - H * 0.06f, r.height), _subText, _subStyle);
            GUI.color = Color.white;
        }

        private string _lastNavKey = "";
        private int _lastNavReplans;

        private void NavVoice(Manoeuvre what, double distanceM)
        {
            if (!VoiceOn || _nav == null) return;
            string key = SatNav.VoiceKey(what, distanceM);
            bool replanned = _nav.Replans != _lastNavReplans;
            if (replanned) key = "satnav.replanning";
            if (key == null || (key == _lastNavKey && !replanned) || _voice.isPlaying) return;   // wait for the coach to finish, then say it (a replan is only marked as said once it is)
            if (replanned) _lastNavReplans = _nav.Replans;
            if (!_voiceClips.TryGetValue(key, out var clip)) { clip = Resources.Load<AudioClip>($"Content/audio/voice/{key}"); _voiceClips[key] = clip; }
            _lastNavKey = key;
            if (clip == null) return;
            _voice.clip = clip;
            _voice.Play();
            _nextVoiceAt = Time.time + clip.length + 2f;
            ShowSubtitle(key, clip.length);
        }
    }
}
