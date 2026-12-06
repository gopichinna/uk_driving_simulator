#nullable enable
using System.Collections.Generic;
using System.Linq;

namespace LToLocal.Rules
{
    /// <summary>The nine dashboard controls of docs/specs/car-controls-panel.md.</summary>
    public enum DashControl { WashWipe, FrontDemister, RearDemister, DippedHeadlights, MainBeam, RearFog, HazardLights, Horn, Handbrake }

    public static class DashControls
    {
        public static readonly DashControl[] All = (DashControl[])System.Enum.GetValues(typeof(DashControl));

        public static string Label(DashControl c) => c switch
        {
            DashControl.WashWipe => "Wash/Wipe", DashControl.FrontDemister => "Front demist", DashControl.RearDemister => "Rear demist", DashControl.DippedHeadlights => "Dipped",
            DashControl.MainBeam => "Main beam", DashControl.RearFog => "Rear fog", DashControl.HazardLights => "Hazards", DashControl.Horn => "Horn", _ => "Handbrake",
        };

        /// <summary>File name (no extension) of the control's icon in content/ui/icons/car.</summary>
        public static string IconName(DashControl c) => c switch
        {
            DashControl.WashWipe => "wash_wipe", DashControl.FrontDemister => "front_demister", DashControl.RearDemister => "rear_demister", DashControl.DippedHeadlights => "dipped_headlights",
            DashControl.MainBeam => "main_beam", DashControl.RearFog => "rear_fog", DashControl.HazardLights => "hazard_lights", DashControl.Horn => "horn", _ => "handbrake",
        };

        /// <summary>A push-and-let-go control (spray, horn) rather than a switch that stays on.</summary>
        public static bool IsMomentary(DashControl c) => c == DashControl.WashWipe || c == DashControl.Horn;

        /// <summary>The control a "show me" question is about (by question id), or null if the question is not about a dashboard control.</summary>
        public static DashControl? ForShowMeQuestion(string questionId)
        {
            string id = questionId.ToLowerInvariant();
            if (id.Contains("wash_wipe")) return DashControl.WashWipe;
            if (id.Contains("front_demister")) return DashControl.FrontDemister;
            if (id.Contains("rear_demister")) return DashControl.RearDemister;
            if (id.Contains("dipped")) return DashControl.DippedHeadlights;
            if (id.Contains("horn")) return DashControl.Horn;
            if (id.Contains("main_beam")) return DashControl.MainBeam;
            return null;
        }
    }

    /// <summary>The state of the panel: which switches are on. Pressing a momentary control does not change it.</summary>
    public sealed class DashPanel
    {
        private readonly HashSet<DashControl> _on = new HashSet<DashControl>();
        public bool IsOn(DashControl c) => _on.Contains(c);

        public void Press(DashControl c)
        {
            if (DashControls.IsMomentary(c)) return;
            if (!_on.Remove(c)) _on.Add(c);
            if (c == DashControl.DippedHeadlights && IsOn(DashControl.DippedHeadlights)) _on.Remove(DashControl.MainBeam);       // main beam and dipped beam are one lever
            if (c == DashControl.MainBeam && IsOn(DashControl.MainBeam)) _on.Remove(DashControl.DippedHeadlights);
        }
    }

    /// <summary>One "show me" prompt during the drive: the examiner asks for a control and the learner has <see cref="WindowS"/> seconds to operate it.</summary>
    public sealed class ShowMeCheck
    {
        public const double WindowS = 8;
        public enum Result { Waiting, Passed, Missed }

        public DashControl Wanted { get; private set; }
        public string Question { get; private set; } = "";
        public double StartedAt { get; private set; }
        public Result Outcome { get; private set; } = Result.Waiting;
        public DashControl? WrongPressed { get; private set; }
        public bool Active => Outcome == Result.Waiting;

        public ShowMeCheck(DashControl wanted, string question, double nowS) { Wanted = wanted; Question = question; StartedAt = nowS; }

        public double TimeLeft(double nowS) => System.Math.Max(0, WindowS - (nowS - StartedAt));

        public void Press(DashControl c, double nowS)
        {
            if (!Active) return;
            if (c == Wanted) Outcome = nowS - StartedAt <= WindowS ? Result.Passed : Result.Missed;
            else WrongPressed = c;
        }

        /// <summary>Call every step: after the time is up with no right press, the prompt is missed.</summary>
        public void Update(double nowS) { if (Active && nowS - StartedAt > WindowS) Outcome = Result.Missed; }
    }
}
