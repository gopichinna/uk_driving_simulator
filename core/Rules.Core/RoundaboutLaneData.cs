using System;
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// Which exits each entry lane of a roundabout serves, from a pack's roundabout_lanes.json (roundaboutlanes.v0).
    /// Lane 0 is the nearside (left in the UK) lane; exits are counted from the entry arm round the ring, first exit = 1.
    /// </summary>
    public sealed class RoundaboutLaneData
    {
        public sealed class EntryLane
        {
            public int Lane;
            public List<int> ServesExits = new List<int>();
            public string Source = "";
            public bool IsGuess => Source != "osm_turn_lanes";
        }

        public sealed class Arm
        {
            public string LinkId = "";
            public int ExitCount;
            public List<EntryLane> Lanes = new List<EntryLane>();
        }

        private readonly Dictionary<string, Arm> _arms = new Dictionary<string, Arm>();

        public int ArmCount => _arms.Count;

        public Arm? ArmByLink(string linkId) => _arms.TryGetValue(linkId, out var a) ? a : null;

        public static RoundaboutLaneData FromJson(string json)
        {
            var data = new RoundaboutLaneData();
            var root = MiniJson.Obj(MiniJson.Parse(json));
            foreach (var ro in MiniJson.Arr(root["roundabouts"]))
                foreach (var ao in MiniJson.Arr(MiniJson.Obj(ro)["entryArms"]))
                {
                    var a = MiniJson.Obj(ao);
                    var arm = new Arm { LinkId = (string)a["armLinkId"]!, ExitCount = a.Get("exitCount") is double ec ? (int)ec : 0 };
                    foreach (var lo in MiniJson.Arr(a["entryLanes"]))
                    {
                        var l = MiniJson.Obj(lo);
                        var lane = new EntryLane { Lane = (int)MiniJson.Num(l["lane"]), Source = (string?)l.Get("source") ?? "" };
                        foreach (var e in MiniJson.Arr(l["servesExits"])) lane.ServesExits.Add((int)MiniJson.Num(e));
                        arm.Lanes.Add(lane);
                    }
                    data._arms[arm.LinkId] = arm;
                }
            return data;
        }

        /// <summary>The lane to use for this exit number, or -1 if the data does not say.</summary>
        public static int LaneFor(Arm arm, int exit)
        {
            foreach (var l in arm.Lanes) if (l.ServesExits.Contains(exit)) return l.Lane;
            return -1;
        }
    }
}
