#nullable enable
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>Highway Code rule 126 stopping distances (content/countries/gb/stopping_distances.json), for the speed-slider screen.</summary>
    public sealed class StoppingDistances
    {
        public sealed class Row { public int Mph; public double ThinkingM, BrakingM, TotalM; public int CarLengths; }

        public double CarLengthM = 4;
        public List<Row> Speeds = new List<Row>();
        public double WetFactor = 2, IceFactor = 10;
        public List<string> ThinkingFactors = new List<string>(), SliderFacts = new List<string>();

        /// <summary>Distances at a speed: thinking distance does not change with the road, braking distance is multiplied (wet 2x, ice and snow up to 10x).</summary>
        public (double thinkingM, double brakingM, double totalM, int carLengths) At(int rowIndex, double brakingFactor)
        {
            var r = Speeds[System.Math.Clamp(rowIndex, 0, Speeds.Count - 1)];
            double b = r.BrakingM * brakingFactor;
            double total = r.ThinkingM + b;
            return (r.ThinkingM, b, total, (int)System.Math.Round(total / CarLengthM));
        }

        public static StoppingDistances FromJson(string json)
        {
            var o = MiniJson.Obj(MiniJson.Parse(json));
            var s = new StoppingDistances { CarLengthM = o.Get("carLengthM") is double c ? c : 4 };
            if (o.Get("weatherMultipliers") is Dictionary<string, object?> w)
            {
                if (w.Get("wet") is double wet) s.WetFactor = wet;
                if (w.Get("iceAndSnowMax") is double ice) s.IceFactor = ice;
            }
            if (o.Get("speeds") is List<object?> list)
                foreach (var x in list)
                    if (x is Dictionary<string, object?> d)
                        s.Speeds.Add(new Row { Mph = d.Get("mph") is double m ? (int)m : 0, ThinkingM = d.Get("thinkingM") is double t ? t : 0, BrakingM = d.Get("brakingM") is double b ? b : 0, TotalM = d.Get("totalM") is double tt ? tt : 0, CarLengths = d.Get("carLengths") is double cl ? (int)cl : 0 });
            if (o.Get("thinkingFactors") is List<object?> tf) foreach (var x in tf) if (x is string t) s.ThinkingFactors.Add(t);
            if (o.Get("sliderFacts") is List<object?> sf) foreach (var x in sf) if (x is string t) s.SliderFacts.Add(t);
            return s;
        }
    }
}
