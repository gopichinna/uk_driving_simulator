using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>"You are passing a sign": when you first come up to a sign in the world, a small card shows its picture, its name and what to do. Each sign is shown at most twice ever, so it teaches without nagging.</summary>
    public sealed partial class DriveGame
    {
        private SignInfo _toastSign;
        private float _toastUntil;
        private const int ToastsPerSign = 3;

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
            string key = "sign_toast3_" + id;   // v3: counts start again, so every sign shows its card again
            int seen = PlayerPrefs.GetInt(key, 0);
            if (seen >= ToastsPerSign && !(seen < 8 && Mastery.State(id) != MasteryState.Known)) return;   // 3 showings, and up to 8 while you do not yet know the sign
            PlayerPrefs.SetInt(key, seen + 1);
            _toastSign = sign;
            _toastUntil = Time.time + 6f;
        }

        private GUIStyle _toastHead, _toastTitle, _toastLine;

        /// <summary>The height a wrapped text needs at this width. If it would be taller than maxH the font shrinks a step at a time (down to 70 per cent) until it fits, so no line is cut off. The style's fontSize is left at the size used.</summary>
        private static float FitText(GUIStyle style, string text, float width, float maxH)
        {
            var content = new GUIContent(text);
            int baseSize = style.fontSize;
            float h = Mathf.Ceil(style.CalcHeight(content, width)) + 2f;
            for (int step = 1; step <= 4 && h > maxH; step++)
            {
                style.fontSize = Mathf.Max(8, Mathf.RoundToInt(baseSize * (1f - 0.075f * step)));
                h = Mathf.Ceil(style.CalcHeight(content, width)) + 2f;
            }
            return Mathf.Max(h, 0f);
        }

        /// <summary>"You are passing a sign": a compact glass card on the left with the sign picture, its name and what to do.</summary>
        private void DrawSignToast(float W, float H)
        {
            if (_toastSign == null || Time.time > _toastUntil) return;
            HudStyles(H);
            _toastHead ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperLeft, clipping = TextClipping.Clip };
            _toastTitle ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperLeft, wordWrap = true, clipping = TextClipping.Clip };
            _toastLine ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperLeft, wordWrap = true, clipping = TextClipping.Clip };
            _toastHead.fontSize = Mathf.RoundToInt(H * 0.022f); _toastHead.normal.textColor = new Color(0.55f, 0.8f, 1f);
            _toastTitle.fontSize = Mathf.RoundToInt(H * 0.03f); _toastTitle.normal.textColor = Color.white;
            _toastLine.fontSize = Mathf.RoundToInt(H * 0.024f); _toastLine.normal.textColor = new Color(1f, 1f, 1f, 0.85f);
            float chipsBottom = H * HudLayout.MirrorTop + W * HudLayout.SideW / HudLayout.SideAspect + H * 0.014f + H * 0.1f;   // below the mirror and the Good/Minor/Serious/Dangerous chips, so it never covers them
            float x = W * 0.015f, y = chipsBottom + H * 0.012f, w = W * 0.27f, pad = H * 0.014f, img = H * 0.12f;
            float tx = x + img + pad * 2.4f, tw = w - img - pad * 3.6f;
            string line = _toastSign.WhatToDo.Length > 0 ? _toastSign.WhatToDo : _toastSign.Meaning;
            float titleH = FitText(_toastTitle, _toastSign.Title, tw, H * 0.12f);
            float lineH = FitText(_toastLine, line, tw, H * 0.3f);
            float h = Mathf.Max(img + pad * 2, pad * 2 + H * 0.03f + titleH + lineH);
            float fade = Mathf.Clamp01((_toastUntil - Time.time) / 0.4f);
            var r = new Rect(x, y, w, h);
            GUI.color = new Color(1f, 1f, 1f, fade);
            GUI.DrawTexture(r, UiArt.Glass((int)(w / 2), (int)(h / 2), h * 0.13f, new Color(0.06f, 0.14f, 0.32f, 0.9f), new Color(0.04f, 0.09f, 0.22f, 0.9f), new Color(0.45f, 0.72f, 1f, 0.9f), 2f));
            var tex = SignTexture(_toastSign.Image);
            if (tex != null) GUI.DrawTexture(new Rect(x + pad, y + (h - img) / 2f, img, img), tex, ScaleMode.ScaleToFit);
            float ty = y + pad * 0.8f;
            GUI.Label(new Rect(tx, ty, tw, H * 0.03f), "Passing a sign", _toastHead); ty += H * 0.03f;
            GUI.Label(new Rect(tx, ty, tw, titleH), _toastSign.Title, _toastTitle); ty += titleH;
            GUI.Label(new Rect(tx, ty, tw, lineH), line, _toastLine);
            GUI.color = Color.white;
            TouchControls.HudRects.Add(r);
        }
    }
}
