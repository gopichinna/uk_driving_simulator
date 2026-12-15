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
                {
                    // Parked vehicles along the kerbs: the puzzle's optional "parked" list, else two parked cars. Side is relative to the blue car's direction of travel.
                    float pkU = road * 0.38f * 1.5f;
                    var pkList = p.Parked;
                    if (pkList == null || pkList.Count == 0) pkList = new List<WgfParked> { new WgfParked { Side = "left", Kind = "car", Along = 0.55 }, new WgfParked { Side = "right", Kind = "car", Along = 0.35 } };
                    bool pkFlip = false;
                    foreach (var pkA in p.Actors) if (pkA.Id.StartsWith("blue") && pkA.Arm == "north") pkFlip = true;   // the blue car drives down the screen
                    for (int pkI = 0; pkI < pkList.Count; pkI++)
                    {
                        var pkP = pkList[pkI];
                        double pkAlong = pkP.Along >= 0 ? pkP.Along : (pkI + 1.0) / (pkList.Count + 1.0);
                        bool pkLeft = (pkP.Side != "right") != pkFlip;                 // on the left edge of the screen road
                        float pkFrac = 0.28f + 0.5f * (float)(pkFlip ? 1.0 - pkAlong : pkAlong);   // up from the bottom of the box
                        Vector2 pkSz = TdSize(pkP.Kind, pkU);
                        float pkX = pkLeft ? cx - road / 2 + pkSz.x / 2 : cx + road / 2 - pkSz.x / 2;
                        float pkY = box.yMax - pkFrac * s;
                        var pkBox = new Rect(pkX - pkU / 2, pkY - pkU / 2, pkU, pkU);
                        DrawTopDownVehicle(pkBox, pkP.Kind, TdParkedColour(pkI), pkLeft ? new Vector2(0, -1) : new Vector2(0, 1), true, "");
                    }
                    break;
                }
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
                float back = dist + n * big * 2.2f;                           // a second vehicle on the same arm queues behind
                Vector2 ahead = a.Arm == "south" ? new Vector2(0, -1) : a.Arm == "north" ? new Vector2(0, 1) : a.Arm == "east" ? new Vector2(-1, 0) : new Vector2(1, 0);
                Vector2 outward = -ahead;                                     // from the centre out along the arm
                Vector2 left = new Vector2(ahead.y, -ahead.x);                // the vehicle's own left, on screen
                float side = a.Lane == "right" ? -off : a.Lane == "pavement" ? road * 0.7f : off;
                Vector2 pos = new Vector2(cx, cy) + outward * back + left * side;
                string kind = a.Type;
                var col = WgfColour(a.Id);
                if (col == WgfColour("")) col = TdKindColour(kind);                // no colour in the id (e.g. "bus", "lorry"): a colour that suits the kind
                Vector2 hd = WgfHeading(a.Arm, a.Travel);
                if (a.Travel == "left" || a.Travel == "right") hd = (ahead + hd * 0.8f).normalized;   // waiting to turn: nose angled towards the turn, still on its own arm
                else if (a.Travel == "cross") hd = left;                           // crossing the road
                float u = big * 1.5f;
                Vector2 vsz = TdSize(kind, u);
                var vbox = new Rect(pos.x - u / 2, pos.y - u / 2, u, u);
                string who = a.Id.Replace('_', ' '); if (who.Length > 0) who = char.ToUpperInvariant(who[0]) + who.Substring(1);   // "blue_car" -> "Blue car", so the answers can be matched to the picture
                _tdBounds = box;
                DrawTopDownVehicle(vbox, kind, col, hd, false, who);
                Vector2 vleft = new Vector2(hd.y, -hd.x);                          // the vehicle's own left, on screen
                if (a.Signal == "left" || a.Signal == "right")
                {
                    Vector2 sd = a.Signal == "left" ? vleft : -vleft;               // an amber blinker at the front corner on the signalled side
                    Vector2 bp = pos + sd * (vsz.x / 2) + hd * (vsz.y / 2 - u * 0.1f);
                    Fill(new Rect(bp.x - 4, bp.y - 4, 8, 8), new Color(1f, 0.7f, 0.1f));
                }
                if (a.Signal == "blue_lights")
                    foreach (float bs in new[] { -0.3f, 0.3f })
                    {
                        Vector2 bq = pos + vleft * (vsz.x * bs) + hd * (vsz.y * 0.2f);
                        Fill(new Rect(bq.x - 4, bq.y - 4, 8, 8), new Color(0.3f, 0.5f, 1f));
                    }
            }
        }
    }
}
