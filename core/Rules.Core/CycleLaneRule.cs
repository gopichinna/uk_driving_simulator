using System;
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// Cycle lanes (rule 140). Two rules share this class:
    /// GB.VRU.CYCLE_LANE_SOLID (mandatory, solid line): do not drive in it. Any part of the car in the lane for 0.3 s is a minor fault, 2.5 s is
    /// serious, and a cyclist within 15 m while you are in it is dangerous. Not judged while signalling left (turning across it at a gap).
    /// GB.VRU.CYCLE_LANE_BROKEN (advisory, broken line): avoid it where you can. Cruising in it for 3 s is a minor fault; being in it with a
    /// cyclist within 15 m is serious. A short move into it to pass a parked vehicle is fine.
    /// The map decides what "in the lane" means: it supplies how far into the lane the car's body is (0 = clear). ASSUMPTIONs pending ADI review.
    /// </summary>
    public sealed class CycleLaneRule
    {
        public const string SolidId = "GB.VRU.CYCLE_LANE_SOLID", BrokenId = "GB.VRU.CYCLE_LANE_BROKEN";
        private const string Source = "Highway Code rule 140";
        public double SolidMinorAfterS = 0.3, SolidSeriousAfterS = 2.5, BrokenMinorAfterS = 3.0, CyclistM = 15;

        private readonly bool _mandatory;
        private readonly Func<CarState, double> _intrusion;
        private double _since = double.NaN;
        private Severity _reported = Severity.None;

        public CycleLaneRule(bool mandatory, Func<CarState, double> intrusionM)
        {
            _mandatory = mandatory;
            _intrusion = intrusionM;
        }

        /// <summary>True while any part of the car is in the cycle lane (for the HUD hint).</summary>
        public bool Inside { get; private set; }

        public string RuleId => _mandatory ? SolidId : BrokenId;

        public void Reset()
        {
            _since = double.NaN; _reported = Severity.None;
        }

        public void OnFrame(in DriverFrame f, IReadOnlyList<RoadUser> users, List<RuleEvent> output)
        {
            Inside = _intrusion(f.Ego) > 0;
            bool inside = Inside && !(_mandatory && f.Indicator < 0);
            if (!inside) { _since = double.NaN; _reported = Severity.None; return; }
            if (double.IsNaN(_since)) _since = f.Time;
            double dwell = f.Time - _since;

            var pos = CarBody.Centre(f.Ego);
            bool cyclistNear = false;
            foreach (var u in users)
                if (u.IsCyclist && (u.Position - pos).Length <= CyclistM) cyclistNear = true;

            Severity s = Severity.None;
            string why = "";
            if (_mandatory)
            {
                if (cyclistNear && dwell >= SolidMinorAfterS) { s = Severity.Dangerous; why = "You drove in the cycle lane with a cyclist close by."; }
                else if (dwell >= SolidSeriousAfterS) { s = Severity.Serious; why = "You stayed in the cycle lane."; }
                else if (dwell >= SolidMinorAfterS) { s = Severity.Driving; why = "You clipped the cycle lane."; }
            }
            else
            {
                if (cyclistNear && dwell >= SolidMinorAfterS) { s = Severity.Serious; why = "You moved into the cycle lane with a cyclist close by."; }
                else if (dwell >= BrokenMinorAfterS) { s = Severity.Driving; why = "You drove along in the cycle lane."; }
            }
            if (s <= _reported) return;
            _reported = s;
            output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, s, f.Time,
                why + (_mandatory ? " A solid white line means keep out of the lane while it is in use." : " A broken line means keep out unless you cannot avoid it."), Source));
        }
    }
}
