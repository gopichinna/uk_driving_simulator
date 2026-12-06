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
        }

        private string _lastNavKey = "";
        private int _lastNavReplans;

        private void NavVoice(Manoeuvre what, double distanceM)
        {
            if (!VoiceOn || _nav == null) return;
            string key = SatNav.VoiceKey(what, distanceM);
            if (_nav.Replans != _lastNavReplans) { _lastNavReplans = _nav.Replans; key = "satnav.replanning"; }
            if (key == null || key == _lastNavKey || _voice.isPlaying) return;   // wait for the coach to finish, then say it
            if (!_voiceClips.TryGetValue(key, out var clip)) { clip = Resources.Load<AudioClip>($"Content/audio/voice/{key}"); _voiceClips[key] = clip; }
            _lastNavKey = key;
            if (clip == null) return;
            _voice.clip = clip;
            _voice.Play();
            _nextVoiceAt = Time.time + clip.length + 2f;
        }
    }
}
