#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>A mock driving test route (content/virtual_test/routes/*.json): the links to drive in order, the examiner's instruction at each decision, which parts follow the sat-nav, and where the emergency stop can happen.</summary>
    public sealed class VirtualRoute
    {
        public sealed class Step { public string LinkId = ""; public bool Forward = true; }
        public sealed class Instruction { public int Step; public string NodeId = "", LineId = "", Source = ""; }
        public sealed class Section { public string Kind = ""; public int From, To; }

        public string Id = "", PackId = "";
        public double EstimatedMinutes;
        public List<Step> Steps = new List<Step>();
        public List<Instruction> Instructions = new List<Instruction>();
        public List<Section> Sections = new List<Section>();
        /// <summary>The examiner's first lines as you leave the test centre (test_centre_starts.json): "leave the test centre" on step 0, "join the road" on step 1.</summary>
        public List<(int step, string lineId)> StartLines = new List<(int, string)>();
        public string EstopLinkId = ""; public int EstopStep = -1; public double EstopOffsetM;

        /// <summary>Adds the test-centre start lines for this route from test_centre_starts.json (routes by id), keeping only the first two steps (the rest are the normal instructions).</summary>
        public void AddStartLines(string startsJson)
        {
            if (MiniJson.Obj(MiniJson.Parse(startsJson)).Get("routes") is Dictionary<string, object?> routes && routes.Get(Id) is Dictionary<string, object?> r && r.Get("sequence") is List<object?> seq)
                foreach (var o in seq)
                    if (o is Dictionary<string, object?> d && d.Get("stepIndex") is double si && si <= 1 && d.Get("lineId") is string line && line.StartsWith("examiner.start."))
                        StartLines.Add(((int)si, line));
        }

        public static VirtualRoute FromJson(string json)
        {
            var o = MiniJson.Obj(MiniJson.Parse(json));
            var r = new VirtualRoute { Id = o.Get("id") as string ?? "", PackId = o.Get("packId") as string ?? "", EstimatedMinutes = o.Get("estimatedMinutes") is double m ? m : 0 };
            if (o.Get("links") is List<object?> ls)
                foreach (var x in ls) if (x is Dictionary<string, object?> d) r.Steps.Add(new Step { LinkId = d.Get("linkId") as string ?? "", Forward = (d.Get("direction") as string ?? "forward") != "backward" });
            if (o.Get("instructions") is List<object?> il)
                foreach (var x in il)
                    if (x is Dictionary<string, object?> d)
                        r.Instructions.Add(new Instruction { Step = d.Get("stepIndex") is double s ? (int)s : 0, NodeId = d.Get("nodeId") as string ?? "", LineId = d.Get("lineId") as string ?? "", Source = d.Get("source") as string ?? "" });
            if (o.Get("sections") is List<object?> sl)
                foreach (var x in sl)
                    if (x is Dictionary<string, object?> d)
                        r.Sections.Add(new Section { Kind = d.Get("kind") as string ?? "", From = d.Get("fromStep") is double f ? (int)f : 0, To = d.Get("toStep") is double t ? (int)t : 0 });
            if (o.Get("emergencyStop") is Dictionary<string, object?> e)
            {
                r.EstopLinkId = e.Get("linkId") as string ?? ""; r.EstopStep = e.Get("stepIndex") is double si ? (int)si : -1; r.EstopOffsetM = e.Get("offsetM") is double eo ? eo : 0;
            }
            return r;
        }
    }

    /// <summary>
    /// Follows a player along a <see cref="VirtualRoute"/>: knows which link of the route you are on, says the examiner's instruction (<see cref="TakeSay"/>) about 100 m before each decision,
    /// announces the start and end of the sat-nav section, tells you when the emergency stop is due, and notices when you have left the route.
    /// </summary>
    public sealed class ExaminerRouteGuide
    {
        private readonly VirtualRoute _route;
        private readonly LaneGraph _g;
        private readonly List<HashSet<int>> _stepLanes = new List<HashSet<int>>();
        private readonly HashSet<int> _said = new HashSet<int>();
        private readonly HashSet<int> _startSaid = new HashSet<int>();
        private readonly Queue<string> _say = new Queue<string>();
        private int _at = -1;
        private double _offSince = double.NaN;
        private bool _estopDone;
        private int _announcedSection = -1;

        public double SayWithinM = 100, OffRouteAfterS = 15;

        public ExaminerRouteGuide(VirtualRoute route, RoadPackGraph built)
        {
            _route = route; _g = built.Graph;
            foreach (var st in route.Steps)
            {
                var set = new HashSet<int>();
                if (built.LinkLanes.TryGetValue(st.LinkId, out var ll)) foreach (int id in st.Forward ? ll.forward : ll.backward) set.Add(id);
                _stepLanes.Add(set);
            }
        }

        public int StepIndex => _at;
        public bool Finished { get; private set; }
        /// <summary>True when you have been off the route for a while (the game falls back to the sat-nav).</summary>
        public bool OffRoute { get; private set; }
        public bool EstopDue { get; private set; }
        /// <summary>True while the current part of the route is the sat-nav (independent driving) section.</summary>
        public bool InSatNavSection { get; private set; }

        public string? TakeSay() => _say.Count > 0 ? _say.Dequeue() : null;

        /// <summary>Where to put the car at the start: the first lane of the first step, 6 m in, and its heading.</summary>
        public (Vec2 pos, double heading)? StartPose()
        {
            if (_stepLanes.Count == 0 || _stepLanes[0].Count == 0) return null;
            var seg = _g.Segments[_stepLanes[0].OrderBy(i => i).First()];
            var (p, h) = seg.Path.Sample(Math.Min(6, seg.Length * 0.2));
            return (p, h);
        }

        /// <summary>The position of the end of the last step of a section (for the sat-nav destination).</summary>
        public Vec2? SectionEnd(int toStep)
        {
            if (toStep < 0 || toStep >= _stepLanes.Count || _stepLanes[toStep].Count == 0) return null;
            var seg = _g.Segments[_stepLanes[toStep].OrderBy(i => i).First()];
            return seg.Path.Sample(seg.Length).pos;
        }

        public VirtualRoute.Section? SatNavSection => _route.Sections.FirstOrDefault(s => s.Kind == "satnav");

        public void Update(in CarState player, double time, double speedMps)
        {
            if (Finished) return;
            var pos = new Vec2(player.X, player.Z);
            var seg = _g.Nearest(pos, out double s, out double d, lanesOnly: true);
            int onStep = -1;
            if (seg != null && d < 4)
                for (int i = Math.Max(0, _at); i < Math.Min(_stepLanes.Count, Math.Max(0, _at) + 4); i++)
                    if (_stepLanes[i].Contains(seg.Id)) { onStep = i; break; }
            if (onStep < 0)
            {
                if (double.IsNaN(_offSince)) _offSince = time;
                else if (time - _offSince > OffRouteAfterS) OffRoute = true;
                return;
            }
            _offSince = double.NaN; OffRoute = false;
            if (onStep > _at) _at = onStep;
            if (_at != onStep) return;

            double remaining = seg!.Length - s;
            InSatNavSection = _route.Sections.Any(x => x.Kind == "satnav" && _at >= x.From && _at <= x.To);

            // The opening lines as you set off from the test centre (steps 0 and 1).
            for (int k = 0; k < _route.StartLines.Count; k++)
                if (_route.StartLines[k].step == _at && _startSaid.Add(k)) _say.Enqueue(_route.StartLines[k].lineId);

            // Section changes: say when the independent driving starts.
            for (int k = 0; k < _route.Sections.Count; k++)
                if (_route.Sections[k].Kind == "satnav" && _at >= _route.Sections[k].From && _announcedSection < k) { _announcedSection = k; _say.Enqueue("examiner.brief.independent"); }

            // The examiner's instruction for the decision at the end of this link, about 100 m before it (not in the sat-nav section).
            if (!InSatNavSection && remaining <= SayWithinM && remaining > 8)
                foreach (var ins in _route.Instructions)
                    if (ins.Step == _at && ins.Source == "examiner" && ins.LineId.Length > 0 && _said.Add(ins.Step)) _say.Enqueue(ins.LineId);

            if (!_estopDone && _route.EstopStep == _at && s >= _route.EstopOffsetM && speedMps >= 8) { EstopDue = true; _estopDone = true; }

            if (_at >= _stepLanes.Count - 1 && remaining < 25) Finished = true;
        }

        public int EstopStepIndex => _route.EstopStep;

        public bool TakeEstop() { bool b = EstopDue; EstopDue = false; return b; }
    }
}
