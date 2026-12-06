using System;
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// GB.TEST.EMERGENCY_STOP: the examiner says "stop" and you stop as quickly and safely as you can, straight, without leaving your lane. Call <see cref="Signal"/> when
    /// the instruction is given. Judged by how soon you react (speed falling), how far you travel against what a good stop needs at that speed (thinking time plus braking at
    /// about 6.5 m/s², the figures behind the Highway Code's stopping distances, rule 126), and how straight you stay. The thresholds are PLACEHOLDERS until the
    /// emergency stop spec from the content branch (R79.7) fixes them; all are public so they can be set from it.
    /// </summary>
    public sealed class EmergencyStopRule
    {
        public const string RuleId = "GB.TEST.EMERGENCY_STOP";
        private const string Source = "Practical test: emergency stop";

        public double ThinkingS = 0.7, BrakeMps2 = 6.5;                 // what a good stop looks like
        public double ReactMinorS = 1.5, ReactSeriousS = 2.5;          // time from the word to the car slowing
        public double DistanceMinorFactor = 1.5, DistanceSeriousFactor = 2.0, GoodFactor = 1.25;
        public double VeerMinorM = 1.0, VeerSeriousM = 1.8;
        public double NoStopAfterS = 7, MinSpeedMps = 3;

        private bool _active;
        private double _t0, _speed0, _reactedAt = double.NaN, _maxVeer;
        private Vec2 _p0, _dir0;

        public bool Active => _active;

        /// <summary>The expected distance (m) a good emergency stop takes from this speed.</summary>
        public double ExpectedDistanceM(double speedMps) => speedMps * ThinkingS + speedMps * speedMps / (2 * BrakeMps2);

        public void Reset() => _active = false;

        /// <summary>The examiner gives the signal now.</summary>
        public void Signal(in DriverFrame f)
        {
            _active = f.Ego.SpeedMps >= MinSpeedMps;
            _t0 = f.Time; _speed0 = f.Ego.SpeedMps; _reactedAt = double.NaN; _maxVeer = 0;
            _p0 = new Vec2(f.Ego.X, f.Ego.Z);
            _dir0 = Vec2.FromHeading(f.Ego.Heading);
        }

        public void OnFrame(in DriverFrame f, List<RuleEvent> output)
        {
            if (!_active) return;
            var p = new Vec2(f.Ego.X, f.Ego.Z);
            _maxVeer = Math.Max(_maxVeer, Math.Abs((p - _p0).Dot(_dir0.LeftNormal)));
            if (double.IsNaN(_reactedAt) && f.Ego.SpeedMps < _speed0 - 1.0) _reactedAt = f.Time;

            if (f.Ego.SpeedMps < 0.3)
            {
                _active = false;
                Judge(f, (p - _p0).Dot(_dir0));
            }
            else if (f.Time - _t0 > NoStopAfterS)
            {
                _active = false;
                output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Dangerous, f.Time,
                    "You did not stop when the examiner asked. In an emergency stop, brake firmly and keep the car straight until it is stopped.", Source));
            }
            if (!_active && _pending != null) { output.Add(_pending); _pending = null; }
        }

        private RuleEvent? _pending;

        private void Judge(in DriverFrame f, double travelled)
        {
            double react = double.IsNaN(_reactedAt) ? 0 : _reactedAt - _t0;
            double expected = ExpectedDistanceM(_speed0);
            double ratio = travelled / Math.Max(1, expected);

            Severity s = Severity.None;
            string why = "";
            if (react > ReactSeriousS) { s = Severity.Serious; why = "You were slow to react to the examiner's signal."; }
            else if (react > ReactMinorS) { s = Severity.Driving; why = "You were a little slow to react to the examiner's signal."; }
            if (ratio > DistanceSeriousFactor) { s = Severity.Serious; why = "The car took much too long to stop. Brake firmly and squeeze the brake harder as you slow."; }
            else if (ratio > DistanceMinorFactor && s < Severity.Driving) { s = Severity.Driving; why = "The stop took longer than it should. Brake firmly straight away."; }
            if (_maxVeer > VeerSeriousM && s < Severity.Serious) { s = Severity.Serious; why = "The car swerved during the stop. Keep both hands on the wheel and the car straight."; }
            else if (_maxVeer > VeerMinorM && s < Severity.Driving) { s = Severity.Driving; why = "The car drifted sideways during the stop. Keep it straight."; }

            _pending = s == Severity.None
                ? (ratio <= GoodFactor ? new RuleEvent(RuleId, RuleOutcome.GoodPractice, Severity.None, f.Time, "Good emergency stop: quick, straight and under control.", Source) : null)
                : new RuleEvent(RuleId, RuleOutcome.Violation, s, f.Time, why, Source);
        }
    }
}
