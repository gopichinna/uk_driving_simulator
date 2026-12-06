using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>Stopping distances (Highway Code rule 126): drag the speed, pick the road, and see thinking distance and braking distance as bars, in metres and car lengths.</summary>
    public sealed partial class DriveGame
    {
        private StoppingDistances _stopping;
        private int _stopSpeed = 1;      // index into the speeds list (30 mph to start)
        private int _stopRoad;           // 0 dry, 1 wet, 2 ice or snow
        private string _stopFact = "";
        private int _stopLastSpeed = -1;
        private StoppingDistances Stopping => _stopping ??= Load("Content/stopping_distances", StoppingDistances.FromJson, new StoppingDistances());

        private void OpenStopping() { _stopLastSpeed = -1; SetMode(Mode.Stopping); }

        private void DrawStopping(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            var sd = Stopping;
            GUI.Label(new Rect(x, y, w, H * 0.08f), "Stopping distances", _bigStyle);
            y += H * 0.09f;
            if (sd.Speeds.Count == 0) { GUI.Label(new Rect(x, y, w, H * 0.1f), "Not loaded yet.", _textStyle); }
            else
            {
                float factor = _stopRoad == 0 ? 1f : _stopRoad == 1 ? (float)sd.WetFactor : (float)sd.IceFactor;
                var d = sd.At(_stopSpeed, factor);
                var row = sd.Speeds[_stopSpeed];
                GUI.Label(new Rect(x, y, w, H * 0.07f), $"Speed: {row.Mph} mph", _textStyle);
                y += H * 0.075f;
                float v = GUI.HorizontalSlider(new Rect(x, y, w, H * 0.06f), _stopSpeed, 0, sd.Speeds.Count - 1);
                int idx = Mathf.Clamp(Mathf.RoundToInt(v), 0, sd.Speeds.Count - 1);
                if (idx != _stopSpeed) _stopSpeed = idx;
                y += H * 0.09f;
                string[] roads = { "Dry road", "Wet road (x2)", "Ice or snow (up to x10)" };
                float bw = (w - 2 * W * 0.015f) / 3f;
                for (int i = 0; i < 3; i++)
                {
                    GUI.color = _stopRoad == i ? new Color(0.5f, 0.85f, 1f) : Color.white;
                    if (GUI.Button(new Rect(x + i * (bw + W * 0.015f), y, bw, H * 0.08f), roads[i], _buttonStyle)) _stopRoad = i;
                }
                GUI.color = Color.white;
                y += H * 0.1f;

                // The bars, on one scale for every speed and road so you can compare them: the longest case is 70 mph on ice.
                float maxM = (float)(sd.Speeds[sd.Speeds.Count - 1].ThinkingM + sd.Speeds[sd.Speeds.Count - 1].BrakingM * sd.IceFactor);
                float scale = w * 0.7f / maxM;
                float barH = H * 0.07f;
                GUI.color = new Color(1f, 0.8f, 0.3f);
                GUI.DrawTexture(new Rect(x, y, (float)d.thinkingM * scale, barH), Texture2D.whiteTexture);
                GUI.color = new Color(1f, 0.4f, 0.35f);
                GUI.DrawTexture(new Rect(x + (float)d.thinkingM * scale, y, (float)d.brakingM * scale, barH), Texture2D.whiteTexture);
                GUI.color = Color.white;
                y += barH + H * 0.01f;
                GUI.Label(new Rect(x, y, w, H * 0.05f), $"Thinking {d.thinkingM:0} m (yellow)   +   braking {d.brakingM:0} m (red)", _smallStyle);
                y += H * 0.055f;
                GUI.Label(new Rect(x, y, w, H * 0.09f), $"Total: {d.totalM:0} metres, about {d.carLengths} car lengths", _bigStyle);
                y += H * 0.1f;
                if (_stopLastSpeed != _stopSpeed && sd.SliderFacts.Count > 0) { _stopLastSpeed = _stopSpeed; _stopFact = sd.SliderFacts[_stopSpeed % sd.SliderFacts.Count]; }
                GUI.Label(new Rect(x, y, w, H * 0.13f), _stopFact, _textStyle);
                y += H * 0.12f;
                if (sd.ThinkingFactors.Count > 0) GUI.Label(new Rect(x, y, w, H * 0.12f), sd.ThinkingFactors[0], _smallStyle);
            }
            float b2 = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - b2 / 2, H - bh - H * 0.03f, b2, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(Mode.HcHome);
        }
    }
}
