using System;
using System.Collections.Generic;

namespace LToLocal.Rules
{
    /// <summary>
    /// GB.SPD.ZONE_CHANGE: when the limit drops by 10 mph or more, be at the new limit when you reach it (Highway Code rule 124, MUST).
    /// The change counts once the new limit has held for 0.5 s (so a flicker between parallel roads is ignored); the speed that counts
    /// is the speed at the moment the limit changed. Thresholds follow docs/specs/r60-rule-specs.md, all ASSUMPTIONs pending ADI review.
    /// </summary>
    public sealed class SpeedZoneChangeRule
    {
        public const string RuleId = "GB.SPD.ZONE_CHANGE";
        private const string Source = "Highway Code rule 124";
        public double MinDropMph = 10, ToleranceMph = 1.0, StillOverAfterS = 2.5, DebounceS = 0.5;

        private double _limit = double.NaN;
        private double _candidate = double.NaN, _candidateSince, _candidateSpeed;
        // The zone being judged: its limit, the time it began, and what has been reported for it.
        private double _zoneLimit = double.NaN, _zoneSince;
        private Severity _reported = Severity.None;

        public void Reset()
        {
            _limit = _candidate = _zoneLimit = double.NaN;
            _reported = Severity.None;
        }

        public void OnFrame(in DriverFrame f, double limitMph, List<RuleEvent> output)
        {
            double mph = f.Ego.SpeedMph;
            if (double.IsNaN(_limit)) { _limit = limitMph; return; }

            if (limitMph != _limit)
            {
                if (limitMph != _candidate) { _candidate = limitMph; _candidateSince = f.Time; _candidateSpeed = mph; }
                else if (f.Time - _candidateSince >= DebounceS)
                {
                    double old = _limit;
                    _limit = limitMph; _candidate = double.NaN;
                    if (old - _limit >= MinDropMph) Judge(f, _candidateSpeed, _limit, output);
                    else _zoneLimit = double.NaN;
                }
            }
            else _candidate = double.NaN;

            // Still over the new limit well after the sign: serious.
            if (!double.IsNaN(_zoneLimit) && _reported < Severity.Serious && f.Time - _zoneSince > StillOverAfterS && limitMph == _zoneLimit && mph - _zoneLimit > ToleranceMph)
            {
                _reported = Severity.Serious;
                output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Serious, f.Time,
                    $"The limit dropped to {_zoneLimit:0} mph and you were still doing {Math.Round(mph):0} mph a few seconds later. Slow down before the sign, not after it.", Source));
            }
        }

        private void Judge(in DriverFrame f, double speedAtChange, double newLimit, List<RuleEvent> output)
        {
            _zoneLimit = newLimit; _zoneSince = f.Time - DebounceS; _reported = Severity.None;
            double over = speedAtChange - newLimit;
            Severity s = over >= (newLimit <= 20 ? 10 : 15) ? Severity.Dangerous
                       : over >= 5 ? Severity.Serious
                       : over >= 2 ? Severity.Driving
                       : Severity.None;
            if (s == Severity.None) return;
            _reported = s;
            output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, s, f.Time,
                $"You reached the {newLimit:0} mph sign doing {Math.Round(speedAtChange):0} mph. Be at the new limit when you reach the sign: ease off early.", Source));
        }
    }
}
