using System.Collections.Generic;
using LToLocal.Rules;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LToLocal.Game
{
    /// <summary>A clip waiting to play once the right map scene has loaded.</summary>
    public static class HazardSession
    {
        public static HazardClip Pending;
    }

    /// <summary>
    /// Hazard awareness practice: watch a short scripted drive from the driver's seat and tap anywhere when you see a hazard start to develop. The earlier you tap, the more you
    /// score; tapping all the time scores nothing. The clips are the original scripts in Content/hazard (format: docs/specs/hazard-awareness.md); scoring is <see cref="HazardScoring"/>.
    /// </summary>
    public sealed partial class DriveGame
    {
        private List<HazardClip> _hazardClips;
        private HazardClip _hazClip;
        private LToLocal.Sim.DriveRecorder _hazRec;
        private double _hazTime;
        private readonly List<double> _hazTaps = new List<double>();
        private float _hazFlash;
        private List<HazardResult> _hazResults = new List<HazardResult>();
        private Vector2 _hazScroll;

        private List<HazardClip> HazardClips
        {
            get
            {
                if (_hazardClips != null) return _hazardClips;
                _hazardClips = new List<HazardClip>();
                foreach (var a in Resources.LoadAll<TextAsset>("Content/hazard"))
                {
                    try { var c = HazardClip.FromJson(a.text); if (c.Player.Count > 1 && c.Hazards.Count > 0) _hazardClips.Add(c); }
                    catch (System.Exception e) { Debug.LogWarning($"[LToLocal] Hazard clip {a.name}: {e.Message}"); }
                }
                _hazardClips.Sort((x, y) => string.CompareOrdinal(x.Id, y.Id));
                return _hazardClips;
            }
        }

        private static string HazardBestKey(string id) => "hazard_best_" + id;

        private void OpenHazardMenu()
        {
            _hazScroll = Vector2.zero;
            SetMode(Mode.HazardMenu);
        }

        /// <summary>Plays a clip: on this map if it is the one loaded, otherwise loads the map first and plays when it is ready.</summary>
        private void StartHazardClip(HazardClip clip)
        {
            string scene = LessonSession.SceneFor(clip.Course);
            if (SceneManager.GetActiveScene().name != scene && Application.CanStreamedLevelBeLoaded(scene))
            {
                HazardSession.Pending = clip;
                SceneManager.LoadScene(scene);
                return;
            }
            BeginHazardClip(clip);
        }

        private void BeginHazardClip(HazardClip clip)
        {
            _hazClip = clip;
            _hazRec = clip.BuildRecorder();
            _hazTime = -1.5;   // a moment to settle in the seat before it starts
            _hazTaps.Clear();
            _hazFlash = 0;
            SetMode(Mode.HazardPlay);
        }

        private bool TapThisFrame()
        {
            for (int i = 0; i < Input.touchCount; i++) if (Input.GetTouch(i).phase == TouchPhase.Began) return true;
            return Input.touchCount == 0 && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space));
        }

        private Rect HazardExitRect => new Rect(Screen.width * 0.02f, Screen.height * 0.03f, Screen.width * 0.12f, Screen.height * 0.09f);

        private void UpdateHazardPlay()
        {
            _hazTime += Time.deltaTime;
            _hazFlash = Mathf.Max(0, _hazFlash - Time.deltaTime);
            if (TapThisFrame() && _hazTime >= 0)
            {
                Vector2 p = Input.touchCount > 0 ? Input.GetTouch(0).position : (Vector2)Input.mousePosition;
                var gui = new Vector2(p.x, Screen.height - p.y);
                if (!HazardExitRect.Contains(gui)) { _hazTaps.Add(_hazTime); _hazFlash = 0.35f; }
            }
            var f = _hazRec.SampleAt(System.Math.Max(0, System.Math.Min(_hazTime, _hazClip.DurationS)));
            if (f != null)
            {
                car.SetPositionAndRotation(new Vector3((float)f.Player.X, 0f, (float)f.Player.Z), Quaternion.Euler(0f, (float)(f.Player.Heading * Mathf.Rad2Deg), 0f));
                bool blink = Mathf.Repeat(Time.time, 0.8f) < 0.4f;
                foreach (var l in playerIndicatorLeft) l.SetActive(f.PlayerIndicator < 0 && blink);
                foreach (var l in playerIndicatorRight) l.SetActive(f.PlayerIndicator > 0 && blink);
                _course.ShowRecorded(f, blink);
            }
            if (_hazTime > _hazClip.DurationS + 1.0) FinishHazardClip();
        }

        private void FinishHazardClip()
        {
            _hazResults = HazardScoring.ScoreClip(_hazClip.Hazards, _hazTaps);
            int points = HazardScoring.Total(_hazResults);
            if (points > PlayerPrefs.GetInt(HazardBestKey(_hazClip.Id), -1)) { PlayerPrefs.SetInt(HazardBestKey(_hazClip.Id), points); PlayerPrefs.Save(); }
            _hazScroll = Vector2.zero;
            SetMode(Mode.HazardResult);
        }

        private void HazardCamera()
        {
            foreach (var h in _mirrorHousings) h.SetActive(false);
            if (_interior != null && !_interior.activeSelf) _interior.SetActive(true);
            chaseCamera.nearClipPlane = 0.05f;
            chaseCamera.fieldOfView = cockpitFov;
            chaseCamera.transform.SetPositionAndRotation(car.TransformPoint(cockpitOffset), car.rotation * Quaternion.Euler(cockpitPitch, 0f, 0f));
        }

        // ---------------- drawing ----------------

        private void DrawHazardMenu(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.1f, w = W * 0.8f, y = H * 0.04f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), "Hazard awareness", _bigStyle);
            y += H * 0.09f;
            GUI.Label(new Rect(x, y, w, H * 0.1f), "Watch a short drive. Tap anywhere as soon as you see something start to develop that could make you slow down, stop or change direction. Tap early for more points. Tapping all the time scores nothing.", _smallStyle);
            y += H * 0.12f;
            var clips = HazardClips;
            float rowH = H * 0.09f;
            var view = new Rect(x, y, w, H * 0.86f - y);
            _touchScrollRect = view;
            _hazScroll = GUI.BeginScrollView(view, _hazScroll, new Rect(0, 0, w - 30, System.Math.Max(1, clips.Count) * (rowH + 6)));
            if (clips.Count == 0) GUI.Label(new Rect(0, 0, w - 30, rowH), "No clips yet. They are on their way.", _textStyle);
            for (int i = 0; i < clips.Count; i++)
            {
                int best = PlayerPrefs.GetInt(HazardBestKey(clips[i].Id), -1);
                int possible = clips[i].Hazards.Count * HazardScoring.MaxPoints;
                string result = best < 0 ? "Not tried" : $"Best {best}/{possible}";
                if (GUI.Button(new Rect(0, i * (rowH + 6), w - 30, rowH), $"{clips[i].Title}     {result}", _rowStyle) && !_scrollBlock) StartHazardClip(clips[i]);
            }
            GUI.EndScrollView();
            float bw = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenTheoryMenu();
        }

        private void DrawHazardPlay(float W, float H)
        {
            if (_hazFlash > 0) { GUI.color = new Color(1f, 0.85f, 0.2f, _hazFlash * 1.2f); GUI.DrawTexture(new Rect(0, 0, W, H * 0.02f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(0, H * 0.98f, W, H * 0.02f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(0, 0, W * 0.01f, H), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(W * 0.99f, 0, W * 0.01f, H), Texture2D.whiteTexture); GUI.color = Color.white; }
            if (GUI.Button(HazardExitRect, "Exit", _buttonStyle)) { OpenHazardMenu(); return; }
            if (_hazTime < 0)
            {
                GUI.Box(new Rect(W * 0.25f, H * 0.4f, W * 0.5f, H * 0.14f), _hazClip.IntroText.Length > 0 ? _hazClip.IntroText : "Get ready. Tap when you see a hazard developing.", _hudStyle);
            }
            else
            {
                GUI.color = new Color(1f, 1f, 1f, 0.8f);
                GUI.Label(new Rect(W * 0.3f, H * 0.9f, W * 0.4f, H * 0.06f), "Tap anywhere when you see a hazard", _smallStyle);
                float p = Mathf.Clamp01((float)(_hazTime / System.Math.Max(1, _hazClip.DurationS)));
                GUI.DrawTexture(new Rect(W * 0.2f, H * 0.975f, W * 0.6f * p, H * 0.01f), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }
        }

        private void DrawHazardResult(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            int points = HazardScoring.Total(_hazResults), possible = _hazClip.Hazards.Count * HazardScoring.MaxPoints;
            GUI.Label(new Rect(x, y, w * 0.65f, H * 0.08f), _hazClip.Title, _bigStyle);
            GUI.color = HazardScoring.Passed(points, possible) ? new Color(0.4f, 1f, 0.7f) : new Color(1f, 0.65f, 0.3f);
            GUI.Label(new Rect(x + w * 0.65f, y, w * 0.35f, H * 0.08f), $"{points} / {possible}", _bigStyle);
            GUI.color = Color.white;
            y += H * 0.09f;
            var view = new Rect(x, y, w, H * 0.8f - y);
            _touchScrollRect = view;
            float blockH = H * 0.24f;
            _hazScroll = GUI.BeginScrollView(view, _hazScroll, new Rect(0, 0, w - 30, _hazResults.Count * (blockH + 8)));
            for (int i = 0; i < _hazResults.Count; i++)
            {
                var r = _hazResults[i];
                var h = _hazClip.Hazards.Find(z => z.Id == r.HazardId);
                float by = i * (blockH + 8);
                GUI.color = r.Points >= 4 ? new Color(0.4f, 1f, 0.7f) : r.Points > 0 ? new Color(1f, 0.85f, 0.4f) : new Color(1f, 0.55f, 0.45f);
                GUI.Label(new Rect(0, by, w - 30, H * 0.06f), $"Hazard {i + 1}: {r.Points} of {HazardScoring.MaxPoints}  ·  {r.Note}", _textStyle);
                GUI.color = Color.white;
                if (h != null) GUI.Label(new Rect(0, by + H * 0.065f, w - 30, blockH - H * 0.07f), h.Explanation, _smallStyle);
            }
            GUI.EndScrollView();
            float bw = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw * 1.1f, H - bh - H * 0.03f, bw, bh), "Watch again", _buttonStyle)) BeginHazardClip(_hazClip);
            if (GUI.Button(new Rect(W * 0.5f + bw * 0.1f, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenHazardMenu();
        }
    }
}
