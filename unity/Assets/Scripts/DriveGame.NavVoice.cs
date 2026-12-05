using LToLocal.Sim;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>Speaks the sat-nav instructions in independent driving, using the recorded lines (satnav.* in the coach voice folder). One line per step (300 m, 200 m, 100 m, 50 m, now).</summary>
    public sealed partial class DriveGame
    {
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
