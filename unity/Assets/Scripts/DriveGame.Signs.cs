using System.Linq;
using System.Collections.Generic;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// "Signs and markings": every sign, marking and signal in the Highway Code, with its picture, what it means and what to do. A home screen of themed groups (or
    /// categories), a grid of pictures, a card for each sign, and a quiz made from the signs in a group. Data: Content/signs.json and sign_groups.json.
    /// </summary>
    public sealed partial class DriveGame
    {
        private SignCatalogue _signs;
        private Vector2 _signsScroll, _signListScroll;
        private string _signGroupTitle = "";
        private List<SignInfo> _signList = new List<SignInfo>();
        private SignInfo _signOpen;
        private Mode _signCardReturn = Mode.SignList;
        private string _signSearch = "";

        private SignCatalogue Signs
        {
            get
            {
                if (_signs != null) return _signs;
                string json = ResourceText("Content/signs");
                _signs = json.Length == 0 ? SignCatalogue.Empty : SignCatalogue.FromJson(json, ResourceText("Content/sign_groups"));
                try
                {
                    var keys = LToLocal.Sim.MiniJson.Obj(LToLocal.Sim.MiniJson.Parse(ResourceText("Content/sign_image_keys")));
                    foreach (var sg in _signs.Signs) if (keys.TryGetValue(sg.Image, out var k) && k is string ks) sg.ImageKey = ks;
                }
                catch (System.Exception) { /* without fingerprints, signs that use the same picture file are still kept apart */ }
                return _signs;
            }
        }

        /// <summary>Search results: everyone sees the signs of the free groups; the Full Licence searches all 307.</summary>
        private List<SignInfo> SearchableSigns(SignCatalogue cat, string query)
        {
            var found = cat.Search(query);
            if (Ent.Everything) return found;
            var free = new HashSet<string>();
            for (int i = 0; i < cat.Groups.Count; i++) if (Ent.CanOpenSignGroup(i)) foreach (var id in cat.Groups[i].SignIds) free.Add(id);
            return found.Where(sg => free.Contains(sg.Id)).ToList();
        }

        private void OpenSigns()
        {
            _signsScroll = Vector2.zero;
            _signStudyView = false;
            _signFindView = false;
            SetMode(Mode.SignsHome);
        }

        /// <summary>Road Signs tile "Study path": the 12 ordered groups.</summary>
        private void OpenSignStudy()
        {
            _signsScroll = Vector2.zero;
            _signStudyView = true;
            _signFindView = false;
            SetMode(Mode.SignsHome);
        }

        /// <summary>Road Signs tile "Find a sign": a search page, not the group list.</summary>
        private void OpenSignFind()
        {
            _signsScroll = Vector2.zero;
            _signStudyView = false;
            _signFindView = true;
            SetMode(Mode.SignsHome);
        }

        /// <summary>Road Signs tile "Look-alike signs": straight to the signs that are easy to mix up.</summary>
        private void OpenLookAlikeSigns()
        {
            var lookalikes = Signs.Signs.Where(sg => sg.ConfusedWith.Count > 0).ToList();
            _signStudyView = false;
            _signFindView = false;
            OpenSignList("Look-alike signs", lookalikes, -1);
            _signListBackAction = () => OpenCategory("signs");
        }

        private System.Action _signListBackAction;   // where Back goes from a sign list opened from a Road Signs tile (null: the group list)
        private bool _signFindView;   // the Signs home is showing the search page

        private void OpenSignList(string title, List<SignInfo> list)
        {
            _signGroupTitle = title;
            _studyGroup = null;
            _signList = list;
            _signListScroll = Vector2.zero;
            SetMode(Mode.SignList);
        }

        private string _signQuizGroup = "";
        private SignMastery _signMastery;
        private const string MasteryKey = "sign_mastery";
        private SignMastery Mastery => _signMastery ??= SignMastery.Parse(PlayerPrefs.GetString(MasteryKey, ""));
        private void SaveMastery() { PlayerPrefs.SetString(MasteryKey, Mastery.Serialize()); PlayerPrefs.Save(); }

        /// <summary>A small badge on a sign: a green tick (known), an amber dot (learning), or a grey ring (not seen yet).</summary>
        private void DrawMasteryBadge(Rect cell, string signId)
        {
            var st = Mastery.State(signId);
            float r = Mathf.Min(cell.width, cell.height) * 0.16f;
            var at = new Rect(cell.xMax - r * 1.3f, cell.y + r * 0.3f, r, r);
            var old = GUI.color;
            GUI.color = st == MasteryState.Known ? new Color(0.35f, 0.9f, 0.5f) : st == MasteryState.Learning ? new Color(1f, 0.75f, 0.25f) : new Color(0.7f, 0.7f, 0.7f, 0.6f);
            GUI.DrawTexture(at, RingTexture());
            if (st != MasteryState.NotSeen) GUI.DrawTexture(new Rect(at.x + r * 0.25f, at.y + r * 0.25f, r * 0.5f, r * 0.5f), Texture2D.whiteTexture);
            GUI.color = old;
        }

        /// <summary>A ten-question quiz made from the signs in a list (pictures and meanings), run like any short theory test.</summary>
        private void StartSignQuiz(List<SignInfo> from)
        {
            _signQuizGroup = _signGroupTitle;   // remembered so a pass can count towards the "sign quizzes passed" achievements
            var set = Signs.MakeQuiz(from, 10, System.Environment.TickCount);
            if (set.Questions.Count == 0) return;
            _theoryLeave = () => { if (_signList.Count > 0) SetMode(Mode.SignList); else OpenSigns(); }; _theoryLeaveLabel = "Signs"; _theoryAgain = () => StartSignQuiz(from);
            _theorySetNumber = 0;
            _theoryIsCustom = true;
            _theory = new TheoryTestSession(set, System.Environment.TickCount);
            _theoryConfirmFinish = _theoryConfirmExit = false;
            SetMode(Mode.Theory);
        }
    }
}
