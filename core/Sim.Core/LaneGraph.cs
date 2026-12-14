using System;
using System.Collections.Generic;

namespace LToLocal.Sim
{
    public enum SegmentKind { Lane, Connector }

    /// <summary>Turn through a junction, country-independent: near = the kerb side (left in the UK), far = across traffic.</summary>
    public enum TurnKind { Ahead, Near, Far }

    /// <summary>What controls the end of a lane where it meets a junction.</summary>
    public enum LineControl { None, GiveWay, Signals, Stop }

    /// <summary>A point where a connector crosses or merges with another connector at the same junction.</summary>
    public readonly struct ConflictPoint
    {
        public ConflictPoint(int other, double s, double otherS, bool merge)
        {
            Other = other;
            S = s;
            OtherS = otherS;
            Merge = merge;
        }

        public int Other { get; }
        /// <summary>Distance along this connector.</summary>
        public double S { get; }
        /// <summary>Distance along the other connector.</summary>
        public double OtherS { get; }
        /// <summary>Both connectors end in the same lane.</summary>
        public bool Merge { get; }
    }

    /// <summary>
    /// A drivable path: a lane between junctions, or a connector through a junction.
    /// Lanes end at the junction mouth (the give-way line, or the advanced stop line at signals).
    /// </summary>
    public sealed class Segment
    {
        public int Id;
        public SegmentKind Kind;
        public string Name = "";
        public PathPolyline Path = null!;
        public double SpeedLimitMph = 30;
        /// <summary>How sure the source data is about this lane's control and direction (0–1). Rules only judge ≥ 0.7.</summary>
        public double Confidence = 1.0;
        /// <summary>Source link id (road packs), for debugging and routes.</summary>
        public string SourceId = "";
        /// <summary>Lanes side by side going the same way share a group (you can change lane between them); -1 = none.</summary>
        public int Group = -1;
        public readonly List<int> Next = new List<int>();
        public readonly List<int> Prev = new List<int>();

        // Lanes: what happens at the end.
        public LineControl EndControl;
        public int SignalGroup = -1;
        /// <summary>Where motor vehicles stop (before an advanced stop line box), as distance along the lane.</summary>
        public double StopLineS;
        public int EndNode = -1;

        // Connectors.
        public int Node = -1;
        public TurnKind Turn;
        public int FromLane = -1, ToLane = -1;
        public readonly List<ConflictPoint> Conflicts = new List<ConflictPoint>();

        /// <summary>Pedestrian crossings this segment passes through: crossing id and the distance range along the path.</summary>
        public readonly List<(int crossing, double sFrom, double sTo)> Crossings = new List<(int, double, double)>();

        public double Length => Path.Length;
        public bool HasAdvancedStopLine => EndControl == LineControl.Signals && StopLineS < Path.Length - 0.5;
    }

    public sealed class JunctionNode
    {
        public int Id;
        public string Name = "";
        public Vec2 Centre;
        public bool Signalised;
        /// <summary>Yellow box junction area, or null.</summary>
        public Vec2[]? Box;
    }

    public enum CrossingKind
    {
        Zebra,
        /// <summary>Pedestrians crossing the mouth of a side road (Highway Code rule H2).</summary>
        JunctionMouth,
        /// <summary>Other crossings (pelican, puffin, toucan, uncontrolled): traffic stops for someone on it, not for someone waiting.</summary>
        Other,
    }

    public sealed class CrossingArea
    {
        public int Id;
        public CrossingKind Kind;
        public string Name = "";
        /// <summary>Area on the road surface people walk across.</summary>
        public Vec2[] Polygon = Array.Empty<Vec2>();
    }

    /// <summary>
    /// Lane-level road network: lanes, connectors through junctions, junction nodes, crossings and the
    /// conflict points between connectors. Built by hand (town course) or from a road pack.
    /// </summary>
    public sealed class LaneGraph
    {
        public LaneGraph(bool leftHandTraffic = true) => LeftHandTraffic = leftHandTraffic;

        public bool LeftHandTraffic { get; }

        /// <summary>
        /// Mini-roundabouts (centre and diameter of the painted disc). A connector at a junction centred on one goes round the disc in the
        /// direction of traffic instead of straight across it.
        /// </summary>
        public readonly List<(Vec2 centre, double diameterM)> MiniDiscs = new List<(Vec2, double)>();
        public List<Segment> Segments { get; } = new List<Segment>();
        public List<JunctionNode> Nodes { get; } = new List<JunctionNode>();
        public List<CrossingArea> CrossingAreas { get; } = new List<CrossingArea>();
        /// <summary>Zig-zag areas on the approaches to zebra crossings.</summary>
        public List<Vec2[]> ZigZags { get; } = new List<Vec2[]>();

        public int AddNode(string name, Vec2 centre, bool signalised = false, Vec2[]? box = null)
        {
            Nodes.Add(new JunctionNode { Id = Nodes.Count, Name = name, Centre = centre, Signalised = signalised, Box = box });
            return Nodes.Count - 1;
        }

        public int AddLane(string name, IReadOnlyList<Vec2> points, double speedLimitMph,
            int endNode = -1, LineControl control = LineControl.None, int signalGroup = -1, double advancedBoxDepth = 0)
        {
            var path = new PathPolyline(points);
            var seg = new Segment
            {
                Id = Segments.Count, Kind = SegmentKind.Lane, Name = name, Path = path, SpeedLimitMph = speedLimitMph,
                EndNode = endNode, EndControl = control, SignalGroup = signalGroup,
                StopLineS = Math.Max(0, path.Length - advancedBoxDepth),
            };
            Segments.Add(seg);
            return seg.Id;
        }

        /// <summary>Curved connector from the end of one lane to the start of another, through a junction.</summary>
        /// <summary>A path from one lane end to another that goes round a mini-roundabout's disc the way the traffic goes (clockwise in the UK).</summary>
        private List<Vec2> RoundDisc(Vec2 from, Vec2 to, Vec2 centre, double radius)
        {
            double Bearing(Vec2 p) => Math.Atan2(p.X - centre.X, p.Z - centre.Z); // clockwise from +Z, like headings
            double a0 = Bearing(from), a1 = Bearing(to);
            double sweep = LeftHandTraffic ? a1 - a0 : a0 - a1;                     // clockwise in the UK, anticlockwise elsewhere
            sweep %= 2 * Math.PI;
            if (sweep < 0) sweep += 2 * Math.PI;
            if (sweep > 1.75 * Math.PI) sweep = 0.05;                              // leaving by the arm you came in: a tiny hop
            Vec2 OnCircle(double a) => centre + new Vec2(Math.Sin(a), Math.Cos(a)) * radius;
            var pts = new List<Vec2> { from, OnCircle(a0) };
            int steps = Math.Max(1, (int)Math.Ceiling(sweep / (Math.PI / 12)));
            for (int i = 1; i <= steps; i++)
            {
                double a = LeftHandTraffic ? a0 + sweep * i / steps : a0 - sweep * i / steps;
                pts.Add(OnCircle(a));
            }
            pts.Add(to);
            return pts;
        }

        public int AddConnector(int fromLane, int toLane, int node)
        {
            Segment a = Segments[fromLane], b = Segments[toLane];
            var (p0, h0) = a.Path.Sample(a.Length);
            var (p3, _) = b.Path.Sample(0);
            var (p3b, h3) = b.Path.Sample(Math.Min(1.0, b.Length));
            h3 = (p3b - p3).Length > 1e-6 ? (p3b - p3).Heading : h3;
            double k = (p3 - p0).Length * 0.45;
            var pts = PathPolyline.Bezier(p0, p0 + Vec2.FromHeading(h0) * k, p3 - Vec2.FromHeading(h3) * k, p3, 16);
            if (node >= 0 && node < Nodes.Count)
                foreach (var (centre, dia) in MiniDiscs)
                    if ((Nodes[node].Centre - centre).Length < 6 && !ReferenceEquals(a, b))
                    {
                        pts = RoundDisc(p0, p3, centre, dia / 2 + 1.2);
                        break;
                    }

            double turn = Angle(h3 - h0);
            TurnKind kind = Math.Abs(turn) < 0.5 ? TurnKind.Ahead
                : (turn < 0) == LeftHandTraffic ? TurnKind.Near : TurnKind.Far; // heading is clockwise-positive: left turn < 0

            var seg = new Segment
            {
                Id = Segments.Count, Kind = SegmentKind.Connector, Name = $"{a.Name}→{b.Name}", Path = new PathPolyline(pts),
                SpeedLimitMph = b.SpeedLimitMph, Node = node, Turn = kind, FromLane = fromLane, ToLane = toLane,
            };
            Segments.Add(seg);
            a.Next.Add(seg.Id);
            seg.Prev.Add(fromLane);
            seg.Next.Add(toLane);
            b.Prev.Add(seg.Id);
            return seg.Id;
        }

        /// <summary>Joins two lanes end to start with no junction (a bend or a change of speed limit).</summary>
        public void Link(int fromLane, int toLane)
        {
            Segments[fromLane].Next.Add(toLane);
            Segments[toLane].Prev.Add(fromLane);
        }

        public int AddCrossing(CrossingKind kind, string name, Vec2[] polygon)
        {
            CrossingAreas.Add(new CrossingArea { Id = CrossingAreas.Count, Kind = kind, Name = name, Polygon = polygon });
            return CrossingAreas.Count - 1;
        }

        private const double Cell = 30.0;
        private readonly Dictionary<long, List<int>> _index = new Dictionary<long, List<int>>();
        private readonly List<int> _scratch = new List<int>();
        private int[] _seen = Array.Empty<int>();
        private int _stamp;

        private static long Key(int cx, int cz) => ((long)cx << 32) ^ (uint)cz;

        private void BuildIndex()
        {
            _index.Clear();
            foreach (var s in Segments)
            {
                double minX = double.MaxValue, minZ = double.MaxValue, maxX = double.MinValue, maxZ = double.MinValue;
                foreach (var p in s.Path.Points) { minX = Math.Min(minX, p.X); maxX = Math.Max(maxX, p.X); minZ = Math.Min(minZ, p.Z); maxZ = Math.Max(maxZ, p.Z); }
                for (int cx = (int)Math.Floor((minX - 4) / Cell); cx <= (int)Math.Floor((maxX + 4) / Cell); cx++)
                    for (int cz = (int)Math.Floor((minZ - 4) / Cell); cz <= (int)Math.Floor((maxZ + 4) / Cell); cz++)
                    {
                        if (!_index.TryGetValue(Key(cx, cz), out var l)) _index[Key(cx, cz)] = l = new List<int>();
                        l.Add(s.Id);
                    }
            }
            _seen = new int[Segments.Count];
        }

        /// <summary>Segments whose path may come within <paramref name="radius"/> of a point (a superset).</summary>
        public void Near(Vec2 p, double radius, List<Segment> into)
        {
            into.Clear();
            if (_index.Count == 0) { into.AddRange(Segments); return; }
            _stamp++;
            for (int cx = (int)Math.Floor((p.X - radius) / Cell); cx <= (int)Math.Floor((p.X + radius) / Cell); cx++)
                for (int cz = (int)Math.Floor((p.Z - radius) / Cell); cz <= (int)Math.Floor((p.Z + radius) / Cell); cz++)
                    if (_index.TryGetValue(Key(cx, cz), out var l))
                        foreach (int id in l)
                            if (_seen[id] != _stamp) { _seen[id] = _stamp; into.Add(Segments[id]); }
        }

        /// <summary>Computes conflict points between connectors and which segments pass through which crossings.</summary>
        public void Finalise()
        {
            foreach (var s in Segments) { s.Conflicts.Clear(); s.Crossings.Clear(); }
            BuildIndex();

            var byNode = new Dictionary<int, List<Segment>>();
            foreach (var s in Segments)
                if (s.Kind == SegmentKind.Connector)
                {
                    if (!byNode.TryGetValue(s.Node, out var list)) byNode[s.Node] = list = new List<Segment>();
                    list.Add(s);
                }

            foreach (var list in byNode.Values)
                for (int i = 0; i < list.Count; i++)
                    for (int j = i + 1; j < list.Count; j++)
                    {
                        Segment a = list[i], b = list[j];
                        if (a.FromLane == b.FromLane) continue; // diverging: plain following handles it
                        if (a.ToLane == b.ToLane)
                        {
                            a.Conflicts.Add(new ConflictPoint(b.Id, a.Length, b.Length, true));
                            b.Conflicts.Add(new ConflictPoint(a.Id, b.Length, a.Length, true));
                        }
                        else if (FirstIntersection(a.Path, b.Path, out double sa, out double sb))
                        {
                            a.Conflicts.Add(new ConflictPoint(b.Id, sa, sb, false));
                            b.Conflicts.Add(new ConflictPoint(a.Id, sb, sa, false));
                        }
                    }

            var near = new List<Segment>();
            foreach (var c in CrossingAreas)
            {
                Vec2 centre = new Vec2(0, 0);
                foreach (var v in c.Polygon) centre = centre + v;
                centre = centre * (1.0 / Math.Max(1, c.Polygon.Length));
                Near(centre, 12, near);
                foreach (var s in near)
                {
                    double from = double.NaN, to = double.NaN;
                    for (double d = 0; d <= s.Length; d += 0.25)
                    {
                        var (p, _) = s.Path.Sample(d);
                        if (!Geo2.PointInPolygon(p, c.Polygon)) continue;
                        if (double.IsNaN(from)) from = d;
                        to = d;
                    }
                    if (!double.IsNaN(from)) s.Crossings.Add((c.Id, from, to));
                }
            }
        }

        /// <summary>
        /// Must a vehicle taking connector <paramref name="a"/> give way to one taking <paramref name="b"/> where they meet?
        /// Give-way lines yield to the major road; at signals and on the major road, a far turn (right in the UK)
        /// yields to oncoming traffic going ahead or turning near.
        /// </summary>
        public bool MustYield(Segment a, Segment b)
        {
            Segment la = Segments[a.FromLane], lb = Segments[b.FromLane];
            if (la.EndControl == LineControl.Signals || lb.EndControl == LineControl.Signals)
            {
                if (la.SignalGroup != lb.SignalGroup) return false; // never green together
                return a.Turn == TurnKind.Far && b.Turn != TurnKind.Far;
            }
            bool aMinor = la.EndControl == LineControl.GiveWay || la.EndControl == LineControl.Stop, bMinor = lb.EndControl == LineControl.GiveWay || lb.EndControl == LineControl.Stop;
            if (aMinor != bMinor) return aMinor;
            if (a.Turn == TurnKind.Far && b.Turn != TurnKind.Far) return true;
            if (b.Turn == TurnKind.Far && a.Turn != TurnKind.Far) return false;
            return a.Id > b.Id; // same priority (rare): a fixed order avoids deadlock
        }

        /// <summary>Nearest segment to a point (lanes preferred within a tolerance), with distance along it.</summary>
        public Segment? Nearest(Vec2 p, out double s, out double distance, bool lanesOnly = false)
        {
            Segment? best = null;
            s = 0;
            distance = double.MaxValue;
            Near(p, 25, _nearest);
            if (_nearest.Count == 0) Near(p, 120, _nearest);
            foreach (var seg in _nearest)
            {
                if (lanesOnly && seg.Kind != SegmentKind.Lane) continue;
                var (ss, _, d) = seg.Path.Project(p);
                if (seg.Kind == SegmentKind.Connector) d += 0.3; // prefer lanes where they touch
                if (d < distance) { distance = d; s = ss; best = seg; }
            }
            return best;
        }

        private readonly List<Segment> _nearest = new List<Segment>();

        /// <summary>
        /// Keeps a point on the road: when it is further than <paramref name="maxDistance"/> from every lane and junction path (the grass or open ground beside the road),
        /// <paramref name="clamped"/> is the nearest point that is allowed (on the line from the road to the point, at the limit) and true is returned.
        /// The limit is measured from lane centrelines, so about 2.8 m keeps the car on the carriageway (lane edge plus a little), not on the pavement or grass.
        /// </summary>
        /// <summary>Where to put a car that has strayed off the road: the nearest point on a lane, facing the way traffic goes there.</summary>
        public bool RecoverToRoad(Vec2 p, out Vec2 position, out double heading)
        {
            position = p; heading = 0;
            var seg = Nearest(p, out double s, out _, lanesOnly: true);
            if (seg == null) return false;
            (position, heading) = seg.Path.Sample(s);
            return true;
        }

        /// <summary>Streets drawn as road but not driven by traffic (side streets outside the main network): centreline and half width. Standing on one is on the road.</summary>
        public readonly List<(PathPolyline path, double halfWidth)> ExtraRoads = new List<(PathPolyline, double)>();

        private List<List<Vec2>>? _hulls;

        /// <summary>The junction surfaces: the convex hull of the turning paths at each junction with more than two of them, as the road is drawn.</summary>
        private List<List<Vec2>> JunctionHulls()
        {
            if (_hulls != null) return _hulls;
            _hulls = new List<List<Vec2>>();
            var byNode = new Dictionary<int, List<Vec2>>();
            var count = new Dictionary<int, int>();
            foreach (var s in Segments)
            {
                if (s.Kind != SegmentKind.Connector) continue;
                count[s.Node] = count.TryGetValue(s.Node, out int c) ? c + 1 : 1;
                if (!byNode.TryGetValue(s.Node, out var pts)) byNode[s.Node] = pts = new List<Vec2>();
                var path = s.Path;
                for (double d = 0; d <= path.Length + 0.01; d += Math.Max(0.5, path.Length / 6))
                {
                    var (q, h) = path.Sample(d);
                    var left = Vec2.FromHeading(h).LeftNormal * 1.625;
                    pts.Add(q + left); pts.Add(q - left);
                }
            }
            foreach (var kv in byNode)
                if (count[kv.Key] > 2) { var hull = Hull(kv.Value); if (hull.Count >= 3) _hulls.Add(hull); }
            return _hulls;
        }

        private static List<Vec2> Hull(List<Vec2> pts)
        {
            var p = new List<Vec2>(pts);
            p.Sort((a, b) => a.X != b.X ? a.X.CompareTo(b.X) : a.Z.CompareTo(b.Z));
            if (p.Count < 3) return p;
            double Cross(Vec2 o, Vec2 a, Vec2 b) => (a.X - o.X) * (b.Z - o.Z) - (a.Z - o.Z) * (b.X - o.X);
            var hull = new List<Vec2>();
            foreach (var v in p) { while (hull.Count >= 2 && Cross(hull[hull.Count - 2], hull[hull.Count - 1], v) <= 0) hull.RemoveAt(hull.Count - 1); hull.Add(v); }
            int lower = hull.Count + 1;
            for (int i = p.Count - 2; i >= 0; i--) { var v = p[i]; while (hull.Count >= lower && Cross(hull[hull.Count - 2], hull[hull.Count - 1], v) <= 0) hull.RemoveAt(hull.Count - 1); hull.Add(v); }
            hull.RemoveAt(hull.Count - 1);
            return hull;
        }

        /// <summary>Is the point on drawn road that has no lane under it: inside a junction surface, or on a street outside the main network?</summary>
        public bool OnRoadSurface(Vec2 p)
        {
            foreach (var hull in JunctionHulls())
            {
                bool inside = true;
                for (int i = 0; i < hull.Count && inside; i++)
                {
                    var a = hull[i]; var b = hull[(i + 1) % hull.Count];
                    if ((b.X - a.X) * (p.Z - a.Z) - (b.Z - a.Z) * (p.X - a.X) < -0.2) inside = false;   // anticlockwise hull: inside is on the left of every edge
                }
                if (inside) return true;
            }
            foreach (var (path, half) in ExtraRoads)
            {
                var (_, _, d) = path.Project(p);
                if (d <= half + 0.3) return true;
            }
            return false;
        }

        public bool ClampToRoad(Vec2 p, double maxDistance, out Vec2 clamped)
        {
            clamped = p;
            var seg = Nearest(p, out double s, out double d);
            if (seg == null || d <= maxDistance) return false;
            if (OnRoadSurface(p)) return false;   // a junction or a side street: still road, even though no lane runs under the car
            var (q, _) = seg.Path.Sample(s);
            Vec2 away = p - q;
            double len = away.Length;
            if (len < 1e-9) return false;
            clamped = q + away * (maxDistance / len);
            return true;
        }

        public static double Angle(double a)
        {
            const double twoPi = 2 * Math.PI;
            a %= twoPi;
            if (a > Math.PI) a -= twoPi;
            if (a < -Math.PI) a += twoPi;
            return a;
        }

        private static bool FirstIntersection(PathPolyline a, PathPolyline b, out double sa, out double sb)
        {
            sa = sb = 0;
            var pa = a.Points;
            var pb = b.Points;
            double accA = 0;
            for (int i = 0; i < pa.Count - 1; i++)
            {
                double lenA = (pa[i + 1] - pa[i]).Length;
                double accB = 0;
                for (int j = 0; j < pb.Count - 1; j++)
                {
                    double lenB = (pb[j + 1] - pb[j]).Length;
                    if (Geo2.SegmentIntersect(pa[i], pa[i + 1], pb[j], pb[j + 1], out double ta, out double tb))
                    {
                        sa = accA + ta * lenA;
                        sb = accB + tb * lenB;
                        return true;
                    }
                    accB += lenB;
                }
                accA += lenA;
            }
            return false;
        }
    }

    /// <summary>Small 2D geometry helpers.</summary>
    public static class Geo2
    {
        public static bool PointInPolygon(Vec2 p, IReadOnlyList<Vec2> poly)
        {
            bool inside = false;
            for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
            {
                Vec2 a = poly[i], b = poly[j];
                if ((a.Z > p.Z) != (b.Z > p.Z) && p.X < (b.X - a.X) * (p.Z - a.Z) / (b.Z - a.Z) + a.X) inside = !inside;
            }
            return inside;
        }

        /// <summary>Do segments p1-p2 and q1-q2 cross? Returns the fractions along each.</summary>
        public static bool SegmentIntersect(Vec2 p1, Vec2 p2, Vec2 q1, Vec2 q2, out double t, out double u)
        {
            t = u = 0;
            Vec2 r = p2 - p1, s = q2 - q1;
            double denom = r.X * s.Z - r.Z * s.X;
            if (Math.Abs(denom) < 1e-12) return false;
            Vec2 qp = q1 - p1;
            t = (qp.X * s.Z - qp.Z * s.X) / denom;
            u = (qp.X * r.Z - qp.Z * r.X) / denom;
            return t >= 0 && t <= 1 && u >= 0 && u <= 1;
        }

        /// <summary>Rectangle centred on a point, with half-length along a heading and half-width across it.</summary>
        public static Vec2[] Rect(Vec2 centre, double heading, double halfLength, double halfWidth)
        {
            Vec2 f = Vec2.FromHeading(heading), l = f.LeftNormal;
            return new[]
            {
                centre + f * halfLength + l * halfWidth,
                centre + f * halfLength - l * halfWidth,
                centre - f * halfLength - l * halfWidth,
                centre - f * halfLength + l * halfWidth,
            };
        }

        /// <summary>Offsets a polyline sideways (+ = left of travel) using averaged vertex normals.</summary>
        public static List<Vec2> Offset(IReadOnlyList<Vec2> pts, double offset)
        {
            var result = new List<Vec2>(pts.Count);
            for (int i = 0; i < pts.Count; i++)
            {
                Vec2 dirIn = i > 0 ? Unit(pts[i] - pts[i - 1]) : Unit(pts[1] - pts[0]);
                Vec2 dirOut = i < pts.Count - 1 ? Unit(pts[i + 1] - pts[i]) : dirIn;
                Vec2 avg = Unit(dirIn + dirOut);
                double cos = Math.Max(0.5, avg.Dot(dirOut));
                result.Add(pts[i] + avg.LeftNormal * (offset / cos));
            }
            return result;
        }

        /// <summary>Part of a polyline between two distances along it.</summary>
        public static List<Vec2> Trim(IReadOnlyList<Vec2> pts, double from, double to)
        {
            var path = new PathPolyline(pts);
            to = Math.Min(to, path.Length);
            var list = new List<Vec2> { path.Sample(from).pos };
            double acc = 0;
            for (int i = 1; i < pts.Count; i++)
            {
                acc += (pts[i] - pts[i - 1]).Length;
                if (acc > from + 1e-6 && acc < to - 1e-6) list.Add(pts[i]);
            }
            list.Add(path.Sample(to).pos);
            return list;
        }

        public static List<Vec2> Reverse(IReadOnlyList<Vec2> pts)
        {
            var list = new List<Vec2>(pts);
            list.Reverse();
            return list;
        }

        private static Vec2 Unit(Vec2 v)
        {
            double l = v.Length;
            return l > 1e-9 ? v * (1 / l) : new Vec2(0, 1);
        }
    }
}
