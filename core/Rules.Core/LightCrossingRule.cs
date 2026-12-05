using System;
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    public enum CrossingPhase { Green, Amber, Red, FlashingAmber }

    /// <summary>The lights of one signalled crossing as a repeating cycle (green, amber, red, flashing amber on a pelican), shifted by an offset so crossings are not all in step.</summary>
    public sealed class CrossingSignalCycle
    {
        private readonly double _green, _amber, _red, _flash, _offset;
        public CrossingSignalCycle(SignalledCrossing c, double offsetS)
        {
            _green = c.VehicleGreenS; _amber = c.AmberS; _red = c.RedS; _flash = c.FlashingAmberS; _offset = offsetS;
            if (_green + _amber + _red + _flash < 5) { _green = 24; _amber = 3; _red = 10; _flash = 0; }
        }

        public double CycleS => _green + _amber + _red + _flash;

        public CrossingPhase At(double timeS)
        {
            double t = (timeS + _offset) % CycleS;
            if (t < 0) t += CycleS;
            if (t < _green) return CrossingPhase.Green;
            if (t < _green + _amber) return CrossingPhase.Amber;
            if (t < _green + _amber + _red) return CrossingPhase.Red;
            return CrossingPhase.FlashingAmber;
        }

        /// <summary>A repeatable offset from the crossing's id, so each crossing has its own place in the cycle.</summary>
        public static double OffsetFor(string id, double cycleS)
        {
            int h = 17;
            foreach (char ch in id) h = h * 31 + ch;
            return (h & 0x7fffffff) % Math.Max(1, (int)cycleS);
        }
    }

    /// <summary>
    /// GB.XNG.LIGHT_CROSSINGS (rules 196 to 198): stop at the line when the crossing lights are red. Judged when the car's front crosses the stop line on a
    /// red light: creeping over it slowly (under 2 m/s) is a minor fault, going over it is serious, and going over it at 3 m/s or more with a person
    /// on the crossing is dangerous. On a flashing amber light (pelican) you must give way to anyone on the crossing: driving over the line with someone there is serious, and dangerous if fast and within 1.5 m. Steady amber: going through when you could have stopped comfortably (braking under 4.5 m/s² from where it turned amber) is serious. Stopping still on the crossing for 2 s is minor, 4 s serious. ASSUMPTIONs pending ADI review (docs/specs/r60-rule-specs.md).
    /// </summary>
    public sealed class LightCrossingRule
    {
        public const string RuleId = "GB.XNG.LIGHT_CROSSINGS";
        private const string Source = "Highway Code rules 196 to 198";
        public double CreepMps = 2.0, DangerMps = 3.0, PersonRadiusM = 4.0, CrossingCentreM = 2.0;

        private readonly IReadOnlyList<LaneLine> _lines;
        private readonly IReadOnlyList<double> _headings;
        private readonly Func<int, double, CrossingPhase> _phaseAt;
        private Vec2 _prevFront;
        private bool _hasPrev;
        // For each stop line: the distance and speed when its light turned amber, and how long the car has sat still on its crossing.
        private readonly Dictionary<int, (double distance, double speed)> _amberOnset = new Dictionary<int, (double, double)>();
        private readonly Dictionary<int, CrossingPhase> _lastPhase = new Dictionary<int, CrossingPhase>();
        private readonly Dictionary<int, double> _stillSince = new Dictionary<int, double>();
        private readonly HashSet<int> _blockReported = new HashSet<int>();
        public double AmberDecelMps2 = 4.5, DeckM = 4.0, BlockMinorS = 2.0, BlockSeriousS = 4.0;
        /// <summary>True from the first frame the car is in the lane until it leaves it (for the HUD hint).</summary>

        public LightCrossingRule(IReadOnlyList<LaneLine> stopLines, IReadOnlyList<double> headings, Func<int, double, CrossingPhase> phaseAt)
        {
            _lines = stopLines; _headings = headings; _phaseAt = phaseAt;
        }

        public void Reset()
        {
            _hasPrev = false; _amberOnset.Clear(); _lastPhase.Clear(); _stillSince.Clear(); _blockReported.Clear();
        }

        public void OnFrame(in DriverFrame f, IReadOnlyList<Pedestrian> people, List<RuleEvent> output)
        {
            Vec2 front = CarBody.Front(f.Ego);
            for (int i = 0; i < _lines.Count; i++)
            {
                var fwd = Vec2.FromHeading(_headings[i]);
                double ahead = (_lines[i].Mid - front).Dot(fwd);       // metres to the line (negative once over it)
                bool facing = Math.Abs(LaneGraph.Angle(f.Ego.Heading - _headings[i])) <= 0.8;
                var now = _phaseAt(i, f.Time);
                if (_lastPhase.TryGetValue(i, out var before) && before != CrossingPhase.Amber && now == CrossingPhase.Amber && facing && ahead > 0 && ahead < 60)
                    _amberOnset[i] = (ahead, f.Ego.SpeedMps);
                _lastPhase[i] = now;

                // Sitting still on the crossing itself (between the line and 4 m beyond it) blocks it.
                double lateral = Math.Abs((front - _lines[i].Mid).Dot(fwd.LeftNormal));
                bool onDeck = facing && ahead <= 0 && ahead > -DeckM && lateral < 5;
                if (onDeck && f.Ego.SpeedMps < 0.3)
                {
                    if (!_stillSince.ContainsKey(i)) _stillSince[i] = f.Time;
                    double still = f.Time - _stillSince[i];
                    if (still >= BlockSeriousS && _blockReported.Add(i + 100000))
                        output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Serious, f.Time,
                            "You stopped on the crossing for several seconds. Keep it clear: stop behind the line if you cannot get across.", Source));
                    else if (still >= BlockMinorS && still < BlockSeriousS && _blockReported.Add(i))
                        output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Driving, f.Time,
                            "You stopped on the crossing. Keep it clear: stop behind the line if you cannot get across.", Source));
                }
                else { _stillSince.Remove(i); _blockReported.Remove(i); _blockReported.Remove(i + 100000); }
            }
            if (_hasPrev)
                for (int i = 0; i < _lines.Count; i++)
                {
                    if (!_lines[i].CrossedBy(_prevFront, front)) continue;
                    if (Math.Abs(LaneGraph.Angle(f.Ego.Heading - _headings[i])) > 0.8) continue;   // not driving the way the line faces
                    var phase = _phaseAt(i, f.Time);
                    if (phase == CrossingPhase.Amber)
                    {
                        // Steady amber means stop unless you are so close that stopping would be unsafe (more than 4.5 m/s² of braking).
                        if (_amberOnset.TryGetValue(i, out var on) && on.distance >= on.speed * on.speed / (2 * AmberDecelMps2) && on.speed > 3)
                            output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Serious, f.Time,
                                "The crossing lights turned amber when you could have stopped, and you went through. Amber means stop if you safely can.", Source));
                        continue;
                    }
                    if (phase != CrossingPhase.Red && phase != CrossingPhase.FlashingAmber) continue;
                    double v = f.Ego.SpeedMps;
                    var centre = front + Vec2.FromHeading(_headings[i]) * CrossingCentreM;
                    bool person = false;
                    double nearest = double.MaxValue;
                    foreach (var p in people) { double d = (p.Position - centre).Length; nearest = Math.Min(nearest, d); if (d <= PersonRadiusM) person = true; }
                    if (phase == CrossingPhase.FlashingAmber)
                    {
                        // Flashing amber (pelican): you may go on if the crossing is clear, but you must give way to anyone on it.
                        if (!person) continue;
                        output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, v >= DangerMps && nearest <= 1.5 ? Severity.Dangerous : Severity.Serious, f.Time,
                            "The crossing lights were flashing amber and someone was on the crossing. Give way to people on the crossing until it is clear.", Source));
                        continue;
                    }
                    Severity s = v >= DangerMps && person ? Severity.Dangerous : v < CreepMps ? Severity.Driving : Severity.Serious;
                    output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, s, f.Time,
                        person ? "You went through the crossing on a red light with someone on it. Stop at the line when the lights are red."
                               : "You crossed the stop line while the crossing lights were red. Stop behind the line until they change.", Source));
                }
            _prevFront = front;
            _hasPrev = true;
        }
    }
}

namespace LToLocal.Rules
{
    /// <summary>The signalled crossings of a map as the rule and the drawn lights both see them: one entry per stop line (one per direction of traffic).</summary>
    public sealed class LightCrossingSet
    {
        public List<LaneLine> Lines { get; } = new List<LaneLine>();
        public List<double> Headings { get; } = new List<double>();
        public List<Vec2> Points { get; } = new List<Vec2>();
        public List<CrossingSignalCycle> Cycles { get; } = new List<CrossingSignalCycle>();
        public List<string> Kinds { get; } = new List<string>();

        public LightCrossingSet(IEnumerable<SignalledCrossing> crossings)
        {
            foreach (var c in crossings)
            {
                var cycle = new CrossingSignalCycle(c, 0);
                var shifted = new CrossingSignalCycle(c, CrossingSignalCycle.OffsetFor(c.Id, cycle.CycleS));
                foreach (var (x, z, headingDeg) in c.StopLines)
                {
                    double h = headingDeg * Math.PI / 180;
                    var p = new Vec2(x, z);
                    Lines.Add(LaneLine.Across(p, h)); Headings.Add(h); Points.Add(p); Cycles.Add(shifted); Kinds.Add(c.Kind);
                }
            }
        }

        public int Count => Lines.Count;

        /// <summary>A short hint when you are coming up to a signalled crossing you face (within 40 m), or null: what the lights say and what to do.</summary>
        public string? HintFor(in CarState car, double timeS)
        {
            var front = CarBody.Front(car);
            for (int i = 0; i < Count; i++)
            {
                if (Math.Abs(LaneGraph.Angle(car.Heading - Headings[i])) > 0.8) continue;
                var rel = Points[i] - front;
                var fwd = Vec2.FromHeading(Headings[i]);
                double ahead = rel.Dot(fwd), side = Math.Abs(rel.Dot(fwd.LeftNormal));
                if (ahead < -1 || ahead > 40 || side > 7) continue;
                return Phase(i, timeS) switch
                {
                    CrossingPhase.Red => "Crossing lights red: stop at the line",
                    CrossingPhase.Amber => "Crossing lights amber: stop if you safely can",
                    CrossingPhase.FlashingAmber => "Flashing amber: give way to people on the crossing",
                    _ => "Crossing lights green: check the crossing is clear",
                };
            }
            return null;
        }
        public CrossingPhase Phase(int i, double timeS) => Cycles[i].At(timeS);
    }
}
