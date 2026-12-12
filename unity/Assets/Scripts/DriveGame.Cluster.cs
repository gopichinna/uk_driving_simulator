using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>The instrument cluster behind the steering wheel in the driver's-seat view: speed limit, a speed dial with your speed, the gear (Drive or Reverse) and the two indicator lights.</summary>
    public sealed partial class DriveGame
    {
        private GUIStyle _clusterBig, _clusterSmall, _clusterMode;

        private void DrawCluster(float W, float H)
        {
            HudStyles(H);
            _clusterBig ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            _clusterSmall ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Normal, alignment = TextAnchor.MiddleCenter };
            _clusterMode ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };

            double limit = _course.SpeedLimitMph(_curr);
            bool over = _curr.SpeedMph > limit + 0.5;
            float cx = W * 0.5f;
            var panel = new Rect(cx - W * 0.105f, H * 0.715f, W * 0.21f, H * 0.165f);
            GUI.DrawTexture(panel, UiArt.Glass((int)(panel.width / 2), (int)(panel.height / 2), panel.height * 0.2f / 2f, new Color(0.015f, 0.04f, 0.08f, 0.94f), new Color(0.01f, 0.025f, 0.05f, 0.94f), new Color(0.18f, 0.42f, 0.7f, 0.55f), 1.5f));

            // Indicator lights above the cluster: they flash with the indicator, like the real thing.
            bool blink = Mathf.Repeat(Time.time, 0.8f) < 0.4f;
            float ar = H * 0.062f;
            for (int i = 0; i < 2; i++)
            {
                bool on = (i == 0 ? _indicator < 0 : _indicator > 0) || (_dash.IsOn(DashControl.HazardLights));
                on = on && blink;
                var ra = new Rect(cx + (i == 0 ? -1 : 1) * W * 0.05f - ar / 2f, H * 0.648f, ar, ar);
                var old = GUI.matrix;
                if (i == 1) GUIUtility.RotateAroundPivot(180f, ra.center);
                if (on) KitIcon(new Rect(ra.x - ar * 0.12f, ra.y - ar * 0.12f, ar * 1.24f, ar * 1.24f), "back", new Color(0.3f, 1f, 0.45f, 0.35f));   // a soft glow
                KitIcon(ra, "back", on ? new Color(0.35f, 1f, 0.5f) : new Color(0.16f, 0.4f, 0.26f));
                GUI.matrix = old;
            }

            float mid = panel.center.y;
            // Left: the speed limit.
            float ds = H * 0.115f; var sr = new Rect(panel.x + panel.width * 0.06f, mid - ds / 2f, ds, ds);
            GUI.DrawTexture(sr, UiArt.Disc((int)ds, over ? new Color(1f, 0.35f, 0.35f) : new Color(0.9f, 0.1f, 0.12f)));
            GUI.DrawTexture(new Rect(sr.x + ds * 0.13f, sr.y + ds * 0.13f, ds * 0.74f, ds * 0.74f), UiArt.Disc((int)(ds * 0.74f), Color.white));
            _hudSign.fontSize = Mathf.RoundToInt(ds * 0.4f); _hudSign.normal.textColor = Color.black;
            GUI.Label(sr, limit.ToString("0"), _hudSign);

            // Middle: the speed dial.
            float gs = H * 0.155f; var gr = new Rect(cx - gs / 2f, mid - gs / 2f, gs, gs);
            float frac = Mathf.Clamp01((float)_curr.SpeedMph / 70f);
            GUI.DrawTexture(gr, UiArt.ProgressRing((int)gs, frac, over ? new Color(1f, 0.4f, 0.35f) : new Color(0.25f, 0.7f, 1f), new Color(0.1f, 0.2f, 0.32f)));
            _clusterBig.fontSize = Mathf.RoundToInt(gs * 0.38f); _clusterBig.normal.textColor = over ? new Color(1f, 0.6f, 0.55f) : Color.white;
            GUI.Label(new Rect(gr.x, gr.y + gs * 0.16f, gs, gs * 0.42f), $"{_curr.SpeedMph:0}", _clusterBig);
            _clusterSmall.fontSize = Mathf.RoundToInt(gs * 0.15f); _clusterSmall.normal.textColor = new Color(1f, 1f, 1f, 0.85f);
            GUI.Label(new Rect(gr.x, gr.y + gs * 0.56f, gs, gs * 0.2f), "mph", _clusterSmall);

            // Right: the gear. Tap it to switch between Drive and Reverse (only when nearly stopped).
            var mr = new Rect(panel.xMax - panel.width * 0.06f - ds, mid - ds / 2f, ds, ds);
            Color ring = _reverse ? new Color(1f, 0.7f, 0.2f) : new Color(0.25f, 0.7f, 1f);
            GUI.DrawTexture(mr, UiArt.Disc((int)ds, ring));
            GUI.DrawTexture(new Rect(mr.x + ds * 0.06f, mr.y + ds * 0.06f, ds * 0.88f, ds * 0.88f), UiArt.Disc((int)(ds * 0.88f), new Color(0.03f, 0.06f, 0.11f)));
            _clusterMode.fontSize = Mathf.RoundToInt(ds * 0.42f); _clusterMode.normal.textColor = _reverse ? new Color(1f, 0.8f, 0.4f) : Color.white;
            GUI.Label(new Rect(mr.x, mr.y + ds * 0.1f, ds, ds * 0.5f), _reverse ? "R" : "D", _clusterMode);
            _clusterSmall.fontSize = Mathf.RoundToInt(ds * 0.19f); _clusterSmall.normal.textColor = new Color(1f, 1f, 1f, 0.85f);
            GUI.Label(new Rect(mr.x - ds * 0.1f, mr.y + ds * 0.6f, ds * 1.2f, ds * 0.24f), _reverse ? "Reverse" : "Drive", _clusterSmall);
            TouchControls.HudRects.Add(mr);
            if (GUI.Button(mr, GUIContent.none, GUIStyle.none))
            {
                if (_curr.SpeedMps < 0.5) _reverse = !_reverse;
                else { _subText = "Stop the car first, then switch gear."; _subUntil = Time.time + 2f; }
            }
        }
    }
}
