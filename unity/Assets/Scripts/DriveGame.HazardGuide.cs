using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The hazard guide: five cards on what a developing hazard is, then twelve types of hazard, each with what it looks like, the early signs, what to do, and a short example clip
    /// played with the hazard circled (no scoring).
    /// </summary>
    public sealed partial class DriveGame
    {
        private HazardGuide _hazGuide;
        private List<HazardClip> _tutClips;
        private int _guideCard;                 // 0..intro cards - 1 while reading the intro; then the list of types
        private bool _guideInIntro = true;
        private HazardGuide.HazardType _guideType;
        private Vector2 _guideScroll;
        private HazardGuide Guide => _hazGuide ??= Load("Content/hazard_types", HazardGuide.FromJson, new HazardGuide());

        private List<HazardClip> TutorialClips
        {
            get
            {
                if (_tutClips != null) return _tutClips;
                _tutClips = new List<HazardClip>();
                foreach (var a in Resources.LoadAll<TextAsset>("Content/hazard_tut"))
                    try { var c = HazardClip.FromJson(a.text); if (c.IsTutorial && c.Player.Count > 1 && c.Hazards.Count > 0) _tutClips.Add(c); }
                    catch (System.Exception e) { Debug.LogWarning($"[LToLocal] Tutorial clip {a.name}: {e.Message}"); }
                return _tutClips;
            }
        }

        private readonly Dictionary<string, Texture2D> _guidePictures = new Dictionary<string, Texture2D>();
        private Texture2D GuidePicture(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (!_guidePictures.TryGetValue(name, out var t)) _guidePictures[name] = t = Resources.Load<Texture2D>("Content/hazard_guide/" + name);
            return t;
        }

        private System.Action _guideBack;
        private void OpenHazardGuide() { _guideBack = _mode == Mode.Category ? (() => OpenCategory("hazard")) : _mode == Mode.HazardMenu ? (System.Action)OpenHazardMenu : _guideBack; _guideCard = 0; _guideInIntro = Guide.IntroCards.Count > 0; _guideScroll = Vector2.zero; SetMode(Mode.HazardGuide); }

    }
}
