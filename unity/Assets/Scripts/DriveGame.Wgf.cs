using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>"Who goes first?": a junction drawn with boxes and arrows from the puzzle data, a question, and the rule and reason after you answer. Ten puzzles a round.</summary>
    public sealed partial class DriveGame
    {
        private List<WgfPuzzle> _wgfAll;
        private List<WgfPuzzle> _wgfRound;
        private int _wgfIndex, _wgfScore, _wgfPicked = -1;
        private List<WgfPuzzle> WgfAll => _wgfAll ??= Load("Content/who_goes_first", WgfPuzzle.ListFromJson, new List<WgfPuzzle>());

        private void OpenWgf()
        {
            var rng = new System.Random();
            _wgfRound = WgfAll.OrderBy(_ => rng.Next()).Take(10).Select(p => p.Shuffled(rng)).ToList();
            _wgfIndex = 0; _wgfScore = 0; _wgfPicked = -1;
            SetMode(Mode.Wgf);
        }

        /// <summary>One puzzle by id (from the 14-day plan), then back to where you were.</summary>
        private void OpenWgfOne(string id)
        {
            var p = WgfAll.Find(x => x.Id == id);
            if (p == null) return;
            _wgfRound = new List<WgfPuzzle> { p.Shuffled(new System.Random()) };
            _wgfIndex = 0; _wgfScore = 0; _wgfPicked = -1;
            SetMode(Mode.Wgf);
        }

        private void DrawWgf(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float bw = W * 0.2f, bh = H * 0.085f;
            if (_wgfRound == null || _wgfRound.Count == 0)
            {
                GUI.Label(new Rect(W * 0.08f, H * 0.1f, W * 0.84f, H * 0.2f), "No puzzles yet.", _textStyle);
                if (GUI.Button(new Rect(W * 0.5f - bw / 2, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(Mode.HcHome);
                return;
            }
            if (_wgfIndex >= _wgfRound.Count)
            {
                GUI.Label(new Rect(W * 0.08f, H * 0.12f, W * 0.84f, H * 0.12f), "Round complete", _bigStyle);
                GUI.Label(new Rect(W * 0.08f, H * 0.26f, W * 0.84f, H * 0.12f), $"You got {_wgfScore} of {_wgfRound.Count} right.", _textStyle);
                if (GUI.Button(new Rect(W * 0.3f, H * 0.5f, bw * 1.3f, bh), "Play again", _buttonStyle)) OpenWgf();
                if (GUI.Button(new Rect(W * 0.55f, H * 0.5f, bw * 1.3f, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(Mode.HcHome);
                return;
            }

            var p = _wgfRound[_wgfIndex];
            GUI.Label(new Rect(W * 0.04f, H * 0.015f, W * 0.6f, H * 0.07f), $"Who goes first?   {_wgfIndex + 1} of {_wgfRound.Count}", _bigStyle);
            float side = H * 0.62f, sx = W * 0.04f, sy = H * 0.1f;
            DrawWgfScene(new Rect(sx, sy, side, side), p);
            // Legend under the picture.
            string legend = string.Join("\n", p.Actors.Select(WgfPuzzle.Describe));
            GUI.Label(new Rect(sx, sy + side + H * 0.01f, side + W * 0.1f, H * 0.2f), legend, _smallStyle);

            float rx = sx + side + W * 0.03f, rw = W - rx - W * 0.03f, y = sy;
            GUI.Label(new Rect(rx, y, rw, H * 0.2f), p.Prompt, _textStyle);
            y += H * 0.21f;
            bool answered = _wgfPicked >= 0;
            float oh = H * 0.095f;
            for (int i = 0; i < p.Options.Count; i++)
            {
                if (answered) GUI.color = i == p.AnswerIndex ? new Color(0.5f, 1f, 0.55f) : i == _wgfPicked ? new Color(1f, 0.5f, 0.45f) : new Color(1f, 1f, 1f, 0.6f);
                if (GUI.Button(new Rect(rx, y + i * (oh + 6), rw, oh), p.Options[i], _rowStyle) && !answered)
                {
                    _wgfPicked = i;
                    if (i == p.AnswerIndex) _wgfScore++;
                }
                GUI.color = Color.white;
            }
            y += p.Options.Count * (oh + 6) + H * 0.01f;
            if (answered)
            {
                GUI.Label(new Rect(rx, y, rw, H * 0.17f), (_wgfPicked == p.AnswerIndex ? "Correct. " : "Not quite. ") + p.Reason + (p.HcRule.Length > 0 ? $"  (Highway Code rule {p.HcRule})" : ""), _smallStyle);
                if (GUI.Button(new Rect(W - bw - W * 0.03f, H - bh - H * 0.03f, bw, bh), _wgfIndex + 1 >= _wgfRound.Count ? "Finish" : "Next", _buttonStyle)) { _wgfIndex++; _wgfPicked = -1; }
            }
            if (GUI.Button(new Rect(W * 0.7f, H * 0.015f, W * 0.26f, H * 0.07f), "Exit", _buttonStyle)) SetMode(Mode.HcHome);
        }

        private static Color WgfColour(string id)
        {
            string s = id.ToLowerInvariant();
            if (s.StartsWith("blue")) return new Color(0.25f, 0.5f, 1f);
            if (s.StartsWith("red")) return new Color(0.95f, 0.3f, 0.3f);
            if (s.StartsWith("grey") || s.StartsWith("gray")) return new Color(0.7f, 0.7f, 0.75f);
            if (s.StartsWith("green")) return new Color(0.35f, 0.8f, 0.4f);
            if (s.StartsWith("yellow")) return new Color(1f, 0.85f, 0.25f);
            if (s.StartsWith("white")) return Color.white;
            if (s.StartsWith("black")) return new Color(0.25f, 0.25f, 0.3f);
            if (s.StartsWith("orange")) return new Color(1f, 0.6f, 0.2f);
            return new Color(0.9f, 0.75f, 1f);
        }

        /// <summary>Which way an actor is heading on the screen (dx, dy: y down) given the arm it comes from and what it will do.</summary>
        private static Vector2 WgfHeading(string arm, string travel)
        {
            Vector2 ahead = arm == "south" ? new Vector2(0, -1) : arm == "north" ? new Vector2(0, 1) : arm == "east" ? new Vector2(-1, 0) : new Vector2(1, 0);   // screen y is down: the south arm drives up the screen
            Vector2 left = new Vector2(ahead.y, -ahead.x), right = new Vector2(-ahead.y, ahead.x);   // 90 degrees either side, in screen space
            // On screen (y down) turning left from heading (0,-1) is (-1,0): left = (ahead.y, -ahead.x) gives (-1, 0). Good.
            return travel == "left" ? left : travel == "right" ? right : ahead;
        }

        private void DrawWgfScene(Rect box, WgfPuzzle p)
        {
            Fill(box, new Color(0.35f, 0.7f, 0.35f));                     // grass
            float cx = box.center.x, cy = box.center.y, s = box.width, road = s * 0.22f;
            var tarmac = new Color(0.3f, 0.31f, 0.35f);
            bool vert = true, horiz = true, south = true, north = true;
            switch (p.Layout)
            {
                case "t_junction": case "side_road": north = false; break;
                case "narrow_road_parked_cars": horiz = false; break;
            }
            // Roads
            if (horiz) Fill(new Rect(box.x, cy - road / 2, s, road), tarmac);
            if (vert) Fill(new Rect(cx - road / 2, north ? box.y : cy, road, north ? s : s / 2), tarmac);
            if (p.Layout == "t_junction" || p.Layout == "side_road") { /* the side road comes from the south, drawn above */ }
            // Layout details
            switch (p.Layout)
            {
                case "roundabout": Fill(new Rect(cx - road * 0.9f, cy - road * 0.9f, road * 1.8f, road * 1.8f), tarmac); Fill(new Rect(cx - road * 0.5f, cy - road * 0.5f, road, road), new Color(0.35f, 0.7f, 0.35f)); break;
                case "mini_roundabout": Fill(new Rect(cx - road * 0.25f, cy - road * 0.25f, road * 0.5f, road * 0.5f), Color.white); break;
                case "zebra": for (int i = 0; i < 6; i++) Fill(new Rect(cx - road / 2 + i * road / 6f, cy - road * 1.4f, road / 12f, road * 0.5f), Color.white); break;
                case "narrow_road_parked_cars":
                    Fill(new Rect(cx - road / 2, cy - road * 0.6f, road * 0.3f, road * 0.9f), new Color(0.6f, 0.45f, 0.35f));
                    Fill(new Rect(cx + road * 0.2f, cy + road * 0.5f, road * 0.3f, road * 0.9f), new Color(0.6f, 0.45f, 0.35f)); break;
                case "lights_out_of_order": Fill(new Rect(cx - road * 0.75f, cy - road * 0.75f, road * 0.25f, road * 0.25f), new Color(0.1f, 0.1f, 0.1f)); GUI.Label(new Rect(cx - road * 1.4f, cy - road * 1.2f, road * 2.8f, road * 0.4f), "lights out", _smallStyle); break;
                default: break;
            }
            // Give Way / junction lines on the side-road arm
            if (p.Layout == "t_junction" || p.Layout == "side_road") Fill(new Rect(cx - road / 2, cy + road * 0.6f, road, 3), Color.white);

            // Road users
            float off = road * 0.25f, dist = s * 0.34f, big = road * 0.38f;
            var count = new Dictionary<string, int>();
            foreach (var a in p.Actors)
            {
                count.TryGetValue(a.Arm, out int n); count[a.Arm] = n + 1;
                float back = dist + n * big * 1.3f;                           // a second vehicle on the same arm queues behind
                Vector2 ahead = a.Arm == "south" ? new Vector2(0, -1) : a.Arm == "north" ? new Vector2(0, 1) : a.Arm == "east" ? new Vector2(-1, 0) : new Vector2(1, 0);
                Vector2 outward = -ahead;                                     // from the centre out along the arm
                Vector2 left = new Vector2(ahead.y, -ahead.x);                // the vehicle's own left, on screen
                float side = a.Lane == "right" ? -off : a.Lane == "pavement" ? road * 0.7f : off;
                Vector2 pos = new Vector2(cx, cy) + outward * back + left * side;
                var r = new Rect(pos.x - big / 2, pos.y - big / 2, big, big);
                bool ped = a.Type == "pedestrian";
                var col = ped ? new Color(1f, 0.9f, 0.6f) : WgfColour(a.Id);
                Fill(r, col);
                var arrow = WgfHeading(a.Arm, a.Travel);
                string glyph = a.Travel == "cross" ? "↔" : arrow.y < -0.5f ? "↑" : arrow.y > 0.5f ? "↓" : arrow.x < 0 ? "←" : "→";
                if (a.Travel == "cross" && (a.Arm == "south" || a.Arm == "north")) glyph = "↔";
                var st = new GUIStyle(_buttonStyle) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(big * 0.7f) };
                var oldc = GUI.contentColor; GUI.contentColor = Color.black;
                GUI.Label(r, glyph, st);
                GUI.contentColor = oldc;
                string tag = a.Type == "car" ? "" : a.Type.Substring(0, 1).ToUpperInvariant();
                if (a.Signal == "left" || a.Signal == "right")
                {
                    var bl = new Rect(a.Signal == "left" ? r.x - 5 : r.xMax - 1, r.y, 6, big);   // an amber blinker on the signalled side (screen side)
                    Vector2 sd = a.Signal == "left" ? left : -left;
                    bl = new Rect(pos.x + sd.x * big / 2 - 3 + (sd.x != 0 ? 0 : 0), pos.y + sd.y * big / 2 - 3, sd.x != 0 ? 6 : big, sd.y != 0 ? 6 : big);
                    Fill(bl, new Color(1f, 0.7f, 0.1f));
                }
                if (a.Signal == "blue_lights") Fill(new Rect(r.x, r.y - 6, big, 6), new Color(0.3f, 0.5f, 1f));
                if (tag.Length > 0) GUI.Label(new Rect(r.x + 2, r.y, big, big * 0.5f), tag, _smallStyle);
                string who = a.Id.Replace('_', ' '); if (who.Length > 0) who = char.ToUpperInvariant(who[0]) + who.Substring(1);   // "blue_car" -> "Blue car", so the answers can be matched to the picture
                var nameStyle = new GUIStyle(_smallStyle) { alignment = TextAnchor.UpperCenter, fontSize = Mathf.Max(10, Mathf.RoundToInt(big * 0.32f)), wordWrap = false, fontStyle = FontStyle.Bold };
                var oc = GUI.contentColor; GUI.contentColor = Color.white;
                GUI.Label(new Rect(pos.x - big * 1.4f, r.yMax + 1, big * 2.8f, big * 0.5f), who, nameStyle);
                GUI.contentColor = oc;
            }
        }
    }
}
