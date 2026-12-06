using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>"You are passing a sign": when you first come up to a sign in the world, a small card shows its picture, its name and what to do. Each sign is shown at most twice ever, so it teaches without nagging.</summary>
    public sealed partial class DriveGame
    {
        private SignInfo _toastSign;
        private float _toastUntil;
        private const int ToastsPerSign = 2;

        private void ShowSignToast(string id)
        {
            var sign = Signs.Find(id);
            if (sign == null) return;
            if (Counters.AddToSet("signs_seen_driving", id)) CheckAchievements();
            if (_signDrive != null)   // on a sign drive every sign gets its card, and is counted
            {
                if (!_signDriveSeen.Contains(id)) _signDriveSeen.Add(id);
                _toastSign = sign; _toastUntil = Time.time + 6f;
                return;
            }
            string key = "sign_toast2_" + id;   // v2: the first version counted showings whose text failed to draw
            int seen = PlayerPrefs.GetInt(key, 0);
            if (seen >= ToastsPerSign) return;
            PlayerPrefs.SetInt(key, seen + 1);
            _toastSign = sign;
            _toastUntil = Time.time + 6f;
        }

        private void DrawSignToast(float W, float H)
        {
            if (_toastSign == null || Time.time > _toastUntil) return;
            Styles(H);   // the text styles are otherwise only made by the menu screens, so they are null while driving
            float x = W * 0.11f, y = H * 0.565f, w = W * 0.32f, h = H * 0.22f;   // clear of the speed limit (left), the steering buttons (below) and the pedals
            Fill(new Rect(x, y, w, h), new Color(0.05f, 0.06f, 0.08f, 0.82f));
            var tex = SignTexture(_toastSign.Image);
            if (tex != null) GUI.DrawTexture(new Rect(x + 6, y + 6, h - 12, h - 12), tex, ScaleMode.ScaleToFit);
            float tx = x + h, tw = w - h - 6;
            GUI.Label(new Rect(tx, y + 4, tw, H * 0.05f), "You are passing a sign", _smallStyle);
            GUI.Label(new Rect(tx, y + H * 0.045f, tw, H * 0.05f), _toastSign.Title, _textStyle);
            string line = _toastSign.WhatToDo.Length > 0 ? _toastSign.WhatToDo : _toastSign.Meaning;
            GUI.Label(new Rect(tx, y + H * 0.1f, tw, h - H * 0.1f), line, _smallStyle);
        }
    }
}
