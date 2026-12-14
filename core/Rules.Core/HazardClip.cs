#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// A hazard awareness clip: a short scripted drive, watched from the driver's seat, in which one or more hazards develop. The path of the player and of everyone else
    /// is given as keyframes in the world coordinates of a map (the same x and z as the road packs), and the hazard windows say when to tap.
    /// Format (hazard clip v0.1): id, title, course, introText, durationS, player[{t,x,z,headingDeg,speedMps}], actors[{id,kind,keyframes[...]}], hazards[{id,windowStartS,windowEndS,explanation}].
    /// <see cref="BuildRecorder"/> turns it into recorded frames, so the game's replay machinery plays it.
    /// </summary>
    public sealed class HazardClip
    {
        public struct Key { public double T, X, Z, HeadingRad, SpeedMps; public int Indicator; }

        public sealed class Actor
        {
            public string Id = "", Kind = "car";
            public List<Key> Keys = new List<Key>();
            public ActorKind PoseKind => Kind switch { "pedestrian" => ActorKind.Pedestrian, "cyclist" => ActorKind.Cyclist, "van" => ActorKind.Van, "bus" => ActorKind.Bus, "lorry" or "truck" or "hgv" => ActorKind.Lorry, _ => ActorKind.Car };
        }

        public string Id = "", Title = "", Course = "", IntroText = "";
        /// <summary>"tutorial" for the guide's short example clips (played with the hazard circled, no scoring), otherwise empty.</summary>
        public string Kind = "";
        public bool IsTutorial => Kind == "tutorial";
        /// <summary>Light and weather for the clip ("day", "dusk" or "night"; "dry", "rain" or "fog"), from the optional "conditions" field.</summary>
        public string TimeOfDay = "day", Weather = "dry";
        /// <summary>How far you can see: short in fog, a bit short in rain.</summary>
        public double VisibilityM => Weather == "fog" ? 70 : Weather == "rain" ? 200 : 1000;
        public double DurationS;
        /// <summary>False if the scripted player path loops back on itself (a generator fault): such a clip cannot be played sensibly.</summary>
        public bool PathIsUsable = true;
        public List<Key> Player = new List<Key>();
        public List<Actor> Actors = new List<Actor>();
        public List<HazardWindow> Hazards = new List<HazardWindow>();

        public static HazardClip FromJson(string json, bool carefulDriver = true, bool? realWorldSpeeds = null)
        {
            var o = MiniJson.Obj(MiniJson.Parse(json));
            var c = new HazardClip { Id = S(o, "id"), Title = S(o, "title"), Course = S(o, "course"), IntroText = S(o, "introText"), DurationS = N(o, "durationS"), Kind = S(o, "kind") };
            c.Player = Keys(o.Get("player"));
            if (o.Get("conditions") is Dictionary<string, object?> cond)
            {
                if (cond.Get("timeOfDay") is string tod && tod.Length > 0) c.TimeOfDay = tod;
                if (cond.Get("weather") is string wx && wx.Length > 0) c.Weather = wx;
            }
            if (o.Get("actors") is List<object?> al)
                foreach (var a in al)
                    if (a is Dictionary<string, object?> ad) c.Actors.Add(new Actor { Id = S(ad, "id"), Kind = S(ad, "kind").Length > 0 ? S(ad, "kind") : "car", Keys = Keys(ad.Get("keyframes")) });
            if (o.Get("hazards") is List<object?> hl)
                foreach (var h in hl)
                    if (h is Dictionary<string, object?> hd) c.Hazards.Add(new HazardWindow { Id = S(hd, "id"), WindowStartS = N(hd, "windowStartS"), WindowEndS = N(hd, "windowEndS"), Explanation = S(hd, "explanation"), Hint = S(hd, "hint"), ActorId = S(hd, "actorId") });
            if (c.DurationS <= 0 && c.Player.Count > 0) c.DurationS = c.Player[c.Player.Count - 1].T;
            c.PathIsUsable = HazardSafeDriver.PathIsUsable(c.Player);
            if (realWorldSpeeds ?? carefulDriver) c.ApplyRealWorldSpeeds();   // nobody sprints at 12 mph: see below
            if (carefulDriver) c.Player = HazardSafeDriver.Careful(c);   // the filmed driver is careful: see HazardSafeDriver
            return c;
        }

        private static string S(Dictionary<string, object?> d, string k) => d.Get(k) as string ?? "";
        private static double N(Dictionary<string, object?> d, string k) => d.Get(k) is double v ? v : 0;

        private static List<Key> Keys(object? arr)
        {
            var list = new List<Key>();
            if (arr is List<object?> l)
                foreach (var o in l)
                    if (o is Dictionary<string, object?> d)
                        list.Add(new Key
                        {
                            T = N(d, "t"), X = N(d, "x"), Z = N(d, "z"), HeadingRad = N(d, "headingDeg") * Math.PI / 180, SpeedMps = N(d, "speedMps"),
                            Indicator = S(d, "indicator") == "left" ? -1 : S(d, "indicator") == "right" ? 1 : 0,
                        });
            return list.OrderBy(k => k.T).ToList();
        }

        /// <summary>The position between keyframes at a time (before the first or after the last, the end keyframe).</summary>
        public static Key At(IReadOnlyList<Key> keys, double t)
        {
            if (keys.Count == 0) return default;
            if (t <= keys[0].T) return keys[0];
            if (t >= keys[keys.Count - 1].T) return keys[keys.Count - 1];
            int i = 1;
            while (keys[i].T < t) i++;
            Key a = keys[i - 1], b = keys[i];
            double f = (t - a.T) / Math.Max(1e-9, b.T - a.T);
            return new Key
            {
                T = t, X = a.X + (b.X - a.X) * f, Z = a.Z + (b.Z - a.Z) * f, SpeedMps = a.SpeedMps + (b.SpeedMps - a.SpeedMps) * f,
                HeadingRad = a.HeadingRad + LaneGraph.Angle(b.HeadingRad - a.HeadingRad) * f, Indicator = a.Indicator,
            };
        }

        /// <summary>The fastest speed (m/s) any road user in a clip may move at: a person walks at about 1.4 and hurries at 2, a cyclist rides at up to 7, a vehicle at up to 15 (33 mph) in these street scenes.</summary>
        public static double MaxSpeedFor(ActorKind kind) => kind == ActorKind.Pedestrian ? 2.0 : kind == ActorKind.Cyclist ? 7.0 : 15.0;

        /// <summary>
        /// Some clips squeeze a whole crossing into a couple of seconds, so a pedestrian moves at 5 m/s (a sprint). This slows such road users to a real speed by stretching their movement
        /// in time around the moment they come closest to the car, so they still meet it at the same moment but start earlier (and the hazard's scoring window moves with them).
        /// </summary>
        public void ApplyRealWorldSpeeds()
        {
            foreach (var a in Actors)
            {
                if (a.Keys.Count < 2) continue;
                double vmax = 0;
                for (int i = 1; i < a.Keys.Count; i++)
                {
                    double dt = a.Keys[i].T - a.Keys[i - 1].T;
                    if (dt <= 1e-6) continue;
                    vmax = Math.Max(vmax, Math.Sqrt((a.Keys[i].X - a.Keys[i - 1].X) * (a.Keys[i].X - a.Keys[i - 1].X) + (a.Keys[i].Z - a.Keys[i - 1].Z) * (a.Keys[i].Z - a.Keys[i - 1].Z)) / dt);
                }
                double cap = MaxSpeedFor(a.PoseKind);
                if (vmax <= cap + 1e-6) continue;
                double k = vmax / cap;
                // The moment the road user is closest to the car: that moment stays where it is.
                double tc = a.Keys[0].T, best = double.MaxValue;
                for (double t = a.Keys[0].T; t <= a.Keys[a.Keys.Count - 1].T + 1e-9; t += 0.1)
                {
                    var p = At(Player, t); var q = At(a.Keys, t);
                    double d = (p.X - q.X) * (p.X - q.X) + (p.Z - q.Z) * (p.Z - q.Z);
                    if (d < best) { best = d; tc = t; }
                }
                double Map(double t) => tc + (t - tc) * k;
                for (int i = 0; i < a.Keys.Count; i++) { var key = a.Keys[i]; key.T = Map(key.T); key.SpeedMps /= k; a.Keys[i] = key; }
                foreach (var h in Hazards)
                    if (h.ActorId == a.Id) { h.WindowStartS = Math.Max(0, Map(h.WindowStartS)); h.WindowEndS = Math.Min(DurationS > 0 ? DurationS : double.MaxValue, Map(h.WindowEndS)); }
            }
        }

        public CarState PlayerAt(double t)
        {
            var k = At(Player, t);
            return new CarState { X = k.X, Z = k.Z, Heading = k.HeadingRad, SpeedMps = k.SpeedMps };
        }

        public List<ActorPose> ActorsAt(double t)
        {
            var list = new List<ActorPose>();
            for (int i = 0; i < Actors.Count; i++)
            {
                var a = Actors[i];
                if (a.Keys.Count == 0) continue;
                var k = At(a.Keys, t);
                list.Add(new ActorPose { Id = i + 1, Kind = a.PoseKind, X = (float)k.X, Z = (float)k.Z, Heading = (float)k.HeadingRad, Indicator = (sbyte)k.Indicator, Colour = a.PoseKind == ActorKind.Bus ? (byte)0 : a.PoseKind == ActorKind.Van ? (byte)1 : a.PoseKind == ActorKind.Lorry ? (byte)2 : (byte)(Math.Abs(a.Id.GetHashCode()) % 6) });
            }
            return list;
        }

        /// <summary>Where the clip starts playing: five seconds before the first hazard begins to develop (or the very start), so nobody waits through a long drive first.</summary>
        public double PlayFromS(double beforeS = 5.0) => Hazards.Count == 0 ? 0 : Math.Max(0, Hazards.Min(h => h.WindowStartS) - beforeS);

        /// <summary>
        /// When the clip should stop: <paramref name="afterS"/> seconds after the last hazard is over. A hazard is over when its window ends or when you have driven past the road user
        /// who is the hazard, whichever comes first (the clip's scripted path can run on for a long time after that).
        /// </summary>
        public double PlayUntilS(double afterS = 3.0)
        {
            if (Hazards.Count == 0) return DurationS;
            double lastOver = 0;
            foreach (var h in Hazards)
            {
                double over = h.WindowEndS;
                int pose = HazardPoseId(h);
                if (pose > 0)
                    for (double t = h.WindowStartS; t < h.WindowEndS; t += 0.1)
                    {
                        var p = At(Player, t); var a = At(Actors[pose - 1].Keys, t);
                        double along = (a.X - p.X) * Math.Sin(p.HeadingRad) + (a.Z - p.Z) * Math.Cos(p.HeadingRad);   // metres ahead of the car (negative once passed)
                        if (along <= -1.0) { over = t; break; }
                    }
                lastOver = Math.Max(lastOver, over);
            }
            return Math.Min(DurationS, lastOver + afterS);
        }

        /// <summary>
        /// The pose id (as in <see cref="ActorsAt"/>) of the road user that is the hazard: the actor named in the hazard if there is one, otherwise the one that moves furthest
        /// during the hazard window (a parked van does not move; the child stepping out does). 0 if there is none.
        /// </summary>
        public int HazardPoseId(HazardWindow h)
        {
            if (h.ActorId.Length > 0)
            {
                int named = Actors.FindIndex(a => a.Id == h.ActorId);
                if (named >= 0) return named + 1;
            }
            int best = 0; double bestMove = 0.5;
            for (int i = 0; i < Actors.Count; i++)
            {
                if (Actors[i].Keys.Count == 0) continue;
                var a = At(Actors[i].Keys, h.WindowStartS - 1.5); var b = At(Actors[i].Keys, h.WindowEndS);
                double move = Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Z - a.Z) * (b.Z - a.Z));
                if (move > bestMove) { bestMove = move; best = i + 1; }
            }
            return best;
        }

        /// <summary>The whole clip as recorded frames (10 per second) for the replay machinery.</summary>
        public DriveRecorder BuildRecorder(double stepS = 0.1)
        {
            var rec = new DriveRecorder { IntervalS = stepS, MaxSeconds = DurationS + 10 };
            for (double t = 0; t <= DurationS + 1e-9; t += stepS)
                rec.Record(t, PlayerAt(t), At(Player, t).Indicator, ActorsAt(t));
            return rec;
        }
    }
}
