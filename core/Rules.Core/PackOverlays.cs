#nullable enable
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>Per-link road markings and signals from the pack files added in Round 58 (signalled_crossings, bus_lanes, cycle_lanes, speed_zones).</summary>
    public sealed class SignalledCrossing
    {
        public string Id = "", Kind = "", LinkId = "";
        public List<(double x, double z, double headingDeg)> StopLines = new List<(double, double, double)>();
        public double VehicleGreenS, AmberS, RedS, FlashingAmberS, PedestrianGreenS;
        public bool DefaultTiming;
        /// <summary>One full turn of the lights for traffic: green, amber, red (people cross during the red), then flashing amber on a pelican.</summary>
        public double CycleS => VehicleGreenS + AmberS + RedS + FlashingAmberS;

        public static List<SignalledCrossing> ListFromJson(string json)
        {
            var list = new List<SignalledCrossing>();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("crossings") is List<object?> arr)
                foreach (var o in arr)
                {
                    if (!(o is Dictionary<string, object?> d)) continue;
                    var c = new SignalledCrossing { Id = d.Get("crossingId") as string ?? "", Kind = d.Get("kind") as string ?? "", LinkId = d.Get("linkId") as string ?? "" };
                    if (d.Get("stopLine") is List<object?> sl)
                        foreach (var s in sl) if (s is Dictionary<string, object?> e) c.StopLines.Add((N(e, "x"), N(e, "z"), N(e, "headingDeg")));
                    if (d.Get("cycle") is Dictionary<string, object?> cy)
                    {
                        c.VehicleGreenS = N(cy, "vehicleGreenS"); c.AmberS = N(cy, "amberS"); c.RedS = N(cy, "redS");
                        c.FlashingAmberS = N(cy, "flashingAmberS"); c.PedestrianGreenS = N(cy, "pedestrianGreenS");
                        c.DefaultTiming = (cy.Get("source") as string) == "default";
                    }
                    list.Add(c);
                }
            return list;
        }

        internal static double N(Dictionary<string, object?> d, string k) => d.Get(k) is double v ? v : 0;
    }

    /// <summary>A bus lane or cycle lane on one side of a link.</summary>
    public sealed class LaneRestriction
    {
        public string LinkId = "", Side = "", Kind = "", Hours = "";
        public double WidthM;
        public bool IsBus;
        public bool AlwaysOn => Hours.Length == 0;

        public static List<LaneRestriction> ListFromJson(string json, bool bus)
        {
            var list = new List<LaneRestriction>();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("lanes") is List<object?> arr)
                foreach (var o in arr)
                    if (o is Dictionary<string, object?> d)
                        list.Add(new LaneRestriction { LinkId = d.Get("linkId") as string ?? "", Side = d.Get("side") as string ?? "", Kind = d.Get("kind") as string ?? "", Hours = d.Get("hours") as string ?? "", WidthM = SignalledCrossing.N(d, "widthM"), IsBus = bus });
            return list;
        }
    }

    /// <summary>A stretch of road with its own speed limit.</summary>
    public sealed class SpeedZone
    {
        public string Id = "";
        public HashSet<string> LinkIds = new HashSet<string>();
        public double Mph;
        public bool Signed, School20, Temporary;

        public static List<SpeedZone> ListFromJson(string json)
        {
            var list = new List<SpeedZone>();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("zones") is List<object?> arr)
                foreach (var o in arr)
                {
                    if (!(o is Dictionary<string, object?> d)) continue;
                    var z = new SpeedZone { Id = d.Get("zoneId") as string ?? "", Mph = SignalledCrossing.N(d, "mph"), Signed = d.Get("signed") is bool a && a, School20 = d.Get("school20") is bool b && b, Temporary = d.Get("temporary") is bool c && c };
                    if (d.Get("linkIds") is List<object?> ids) foreach (var x in ids) if (x is string s) z.LinkIds.Add(s);
                    list.Add(z);
                }
            return list;
        }
    }
}
