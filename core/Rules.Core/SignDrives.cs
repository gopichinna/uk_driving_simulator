#nullable enable
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>A short guided drive that passes signs of one group (content/countries/gb/sign_drives.json): the route as links, and the signs on it.</summary>
    public sealed class SignDrive
    {
        public sealed class Met { public string SignId = "", LinkId = ""; public double X, Z; }

        public string Id = "", GroupId = "", Title = "", Pack = "";
        public double DurationS;
        public List<(string linkId, bool forward)> Links = new List<(string, bool)>();
        public List<Met> SignsMet = new List<Met>();

        /// <summary>The distinct signs on the drive, in the order you meet them.</summary>
        public List<string> DistinctSignIds() => SignsMet.Select(m => m.SignId).Distinct().ToList();

        public static List<SignDrive> ListFromJson(string json)
        {
            var list = new List<SignDrive>();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("drives") is List<object?> ds)
                foreach (var o in ds)
                {
                    if (!(o is Dictionary<string, object?> d)) continue;
                    string S(string k) => d.Get(k) as string ?? "";
                    var drive = new SignDrive { Id = S("id"), GroupId = S("groupId"), Title = S("title"), Pack = S("pack"), DurationS = d.Get("durationS") is double du ? du : 60 };
                    if (d.Get("links") is List<object?> ls) foreach (var x in ls) if (x is Dictionary<string, object?> l) drive.Links.Add((l.Get("linkId") as string ?? "", (l.Get("direction") as string ?? "forward") != "backward"));
                    if (d.Get("signsMet") is List<object?> ms)
                        foreach (var x in ms)
                            if (x is Dictionary<string, object?> m)
                                drive.SignsMet.Add(new SignDrive.Met { SignId = m.Get("signId") as string ?? "", LinkId = m.Get("linkId") as string ?? "", X = m.Get("x") is double mx ? mx : 0, Z = m.Get("z") is double mz ? mz : 0 });
                    if (drive.Id.Length > 0 && drive.Links.Count > 0) list.Add(drive);
                }
            return list;
        }
    }
}
