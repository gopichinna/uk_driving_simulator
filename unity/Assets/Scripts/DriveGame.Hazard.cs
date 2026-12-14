using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LToLocal.Game
{
    /// <summary>A clip waiting to play once the right map scene has loaded.</summary>
    public static class HazardSession
    {
        public static HazardClip Pending;

        // The real-test-style hazard test: clips back to back, no hints and no feedback until the end. Static, because each clip may be on a different map and a new map is a new scene.
        public static List<HazardClip> TestQueue;
        public static int TestIndex;
        public static readonly List<(HazardClip clip, int points)> TestScores = new List<(HazardClip, int)>();
        public static bool TestActive => TestQueue != null;
        public static void EndTest() { TestQueue = null; TestIndex = 0; TestScores.Clear(); }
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
        private static bool _hazChaseView = true;          // watch from behind the car (the default) or from the driver's seat; static so it survives the scene load a clip on another map needs
        private double _hazStart;                          // where the clip starts: 5 s before the first hazard begins to develop
        private double _hazEnd;                            // when the clip stops: shortly after the last hazard has played out
        private bool _hazHintUsed;
        private float _hazHintUntil;
        private string _hazHintText = "";
        private HazardWindow _hazShowing;                  // "show me" replay of one hazard (slow, with the hazard circled)
        private Texture2D _ringTexture;
        private LToLocal.Sim.RecordedFrame _hazFrame;

        private List<HazardClip> HazardClips
        {
            get
            {
                if (_hazardClips != null) return _hazardClips;
                _hazardClips = new List<HazardClip>();
                foreach (var a in Resources.LoadAll<TextAsset>("Content/hazard"))
                {
                    try
                    {
                        var c = HazardClip.FromJson(a.text);
                        // Only clips that can be played properly: a sane path, and a map that is in this build (a clip played on the wrong map has nothing around it).
                        string scene = LessonSession.SceneFor(c.Course);
                        bool mapHere = SceneManager.GetActiveScene().name == scene || Application.CanStreamedLevelBeLoaded(scene);
                        if (c.Player.Count > 1 && c.Hazards.Count > 0 && c.PathIsUsable && mapHere && !c.IsTutorial) _hazardClips.Add(c);
                    }
                    catch (System.Exception e) { Debug.LogWarning($"[LToLocal] Hazard clip {a.name}: {e.Message}"); }
                }
                _hazardClips.Sort((x, y) => string.CompareOrdinal(x.Id, y.Id));
                return _hazardClips;
            }
        }

        private static string HazardBestKey(string id) => "hazard_best_" + id;

        private void OpenHazardMenu()
        {
            ApplyConditions("day", "dry", 1000);   // back to normal light after a night or fog clip
            _hazScroll = Vector2.zero;
            _hzPopup = false;   // OpenHazardClips turns the first-time pop-up on after this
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
            ApplyConditions(clip.TimeOfDay, clip.Weather, clip.VisibilityM);   // night, dusk, rain or fog if the clip says so
            _hazRec = clip.BuildRecorder();
            _hazEnd = clip.PlayUntilS();
            _hazStart = clip.IsTutorial ? 0 : clip.PlayFromS();
            _chasePos = Vector3.zero;
            _hazShowing = null;
            _hazHintUsed = false; _hazHintUntil = 0;
            _hazTime = _hazStart - 1.5;   // a moment to settle before it starts
            _hazTaps.Clear();
            _hazFlash = 0;
            SetMode(Mode.HazardPlay);
        }

        private void StartHazardTest()
        {
            var rng = new System.Random();
            // Like the real test: 14 clips with 15 hazards in all (one clip has two), so 75 points and a pass mark of 44. With fewer clips available the test is shorter.
            var shuffled = HazardClips.OrderBy(_ => rng.Next()).ToList();
            var singles = shuffled.Where(c => c.Hazards.Count == 1).Take(13).ToList();
            var doubles = shuffled.Where(c => c.Hazards.Count == 2).Take(1).ToList();
            var pool = doubles.Concat(singles).OrderBy(_ => rng.Next()).ToList();
            if (pool.Count < 3) return;
            HazardSession.EndTest();
            HazardSession.TestQueue = pool;
            HazardSession.TestIndex = 0;
            StartHazardClip(pool[0]);
        }

        private bool TapThisFrame()
        {
            for (int i = 0; i < Input.touchCount; i++) if (Input.GetTouch(i).phase == TouchPhase.Began) return true;
            return Input.touchCount == 0 && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space));
        }

        // Large buttons: easy to hit with a thumb while watching the road.
        private Rect HazardExitRect => new Rect(Screen.width * 0.02f, Screen.height * 0.03f, Screen.width * 0.17f, Screen.height * 0.14f);
        private Rect HazardViewRect => new Rect(Screen.width - Screen.width * 0.02f - Screen.width * 0.2f, Screen.height * 0.03f, Screen.width * 0.2f, Screen.height * 0.14f);
        private Rect HazardHintRect => new Rect(Screen.width - Screen.width * 0.02f - Screen.width * 0.2f, Screen.height * 0.19f, Screen.width * 0.2f, Screen.height * 0.14f);
        private GUIStyle _hazButton;
        private GUIStyle HazButton() { _hazButton ??= new GUIStyle(_buttonStyle); _hazButton.fontSize = UiScale.Font(Screen.height, 0.05f); return _hazButton; }

        private void UpdateHazardPlay()
        {
            // "Show me": the same moment again, slowly, with the hazard circled; no scoring.
            _hazTime += Time.deltaTime * (_hazShowing != null ? 0.5f : 1f);
            _hazFlash = Mathf.Max(0, _hazFlash - Time.deltaTime);
            if (_hazShowing == null && !_hazClip.IsTutorial && TapThisFrame() && _hazTime >= _hazStart)
            {
                Vector2 p = Input.touchCount > 0 ? Input.GetTouch(0).position : (Vector2)Input.mousePosition;
                var gui = new Vector2(p.x, Screen.height - p.y);
                // A tap on one of the buttons is not a hazard tap.
                if (!HazardExitRect.Contains(gui) && !HazardViewRect.Contains(gui) && !HazardHintRect.Contains(gui)) { _hazTaps.Add(_hazTime); _hazFlash = 0.35f; Haptic.Tick(); }
            }
            var f = _hazRec.SampleAt(System.Math.Max(_hazStart, System.Math.Min(_hazTime, _hazClip.DurationS)));
            _hazFrame = f;
            if (f != null)
            {
                car.SetPositionAndRotation(new Vector3((float)f.Player.X, 0f, (float)f.Player.Z), Quaternion.Euler(0f, (float)(f.Player.Heading * Mathf.Rad2Deg), 0f));
                bool blink = Mathf.Repeat(Time.time, 0.8f) < 0.4f;
                foreach (var l in playerIndicatorLeft) l.SetActive(f.PlayerIndicator < 0 && blink);
                foreach (var l in playerIndicatorRight) l.SetActive(f.PlayerIndicator > 0 && blink);
                _course.ShowRecorded(f, blink);
            }
            if (_hazShowing != null) { if (_hazTime > _hazShowing.WindowEndS + 1.5) { _hazShowing = null; SetMode(Mode.HazardResult); } }
            else if (_hazTime > _hazEnd + 0.5) FinishHazardClip();
        }

        private void FinishHazardClip()
        {
            if (_hazClip.IsTutorial) { OpenHazardGuide(); return; }   // an example clip: nothing to score
            _hazResults = HazardScoring.ScoreClip(_hazClip.Hazards, _hazTaps);
            if (_hazHintUsed)   // a hint was used: spotting it still counts, but for at most 3 of 5
                foreach (var r in _hazResults) if (r.Points > 3) { r.Points = 3; r.Note += " (hint used)"; }
            int points = HazardScoring.Total(_hazResults);
            if (!HazardSession.TestActive) LogActivity("hazard", _hazClip.Title, $"{points}/{_hazResults.Count * HazardScoring.MaxPoints}");
            if (points > PlayerPrefs.GetInt(HazardBestKey(_hazClip.Id), -1)) { PlayerPrefs.SetInt(HazardBestKey(_hazClip.Id), points); PlayerPrefs.Save(); }
            _hazScroll = Vector2.zero;
            CheckAchievements();
            if (HazardSession.TestActive)
            {
                // Like the real test: no feedback after each clip, straight on to the next.
                HazardSession.TestScores.Add((_hazClip, points));
                HazardSession.TestIndex++;
                if (HazardSession.TestIndex < HazardSession.TestQueue.Count) StartHazardClip(HazardSession.TestQueue[HazardSession.TestIndex]);
                else { int testPoints = HazardSession.TestScores.Sum(s => s.points); int testPossible = HazardSession.TestQueue.Sum(c => c.Hazards.Count * HazardScoring.MaxPoints); Counters.SetMax("best_hazard_score", testPoints); LogActivity("hazardtest", $"{HazardSession.TestQueue.Count} clips", $"{testPoints}/{testPossible}", testPoints * 75 >= testPossible * 44 ? 1 : 0); CheckAchievements(); SetMode(Mode.HazardTestResult); }
                return;
            }
            SetMode(Mode.HazardResult);
        }

        private void HazardCamera()
        {
            // Same set-up as the two driving views (LateUpdate), minus free look: LateUpdate returns before its own
            // body hiding in this mode, so the body has to be shown or hidden here too.
            if (!_hazChaseView)
            {
                foreach (var h in _mirrorHousings) h.SetActive(false);
                if (_interior != null && !_interior.activeSelf) _interior.SetActive(true);
                SetBodyHidden(true);   // the Kenney body's bonnet and pillars would otherwise fill the windscreen
                chaseCamera.nearClipPlane = 0.05f;
                chaseCamera.fieldOfView = Mathf.Min(cockpitFov, 40f);
                chaseCamera.transform.SetPositionAndRotation(car.TransformPoint(cockpitOffset), car.rotation * Quaternion.Euler(cockpitPitch, 0f, 0f));
                return;
            }
            // Chase view: behind and above the car, as when driving.
            foreach (var h in _mirrorHousings) h.SetActive(true);
            if (_interior != null && _interior.activeSelf) _interior.SetActive(false);
            SetBodyHidden(false);   // the drive before may have been in the seat view, which hid it
            chaseCamera.nearClipPlane = 0.5f;
            chaseCamera.fieldOfView = 60f;
            Vector3 fwd = car.forward;
            Vector3 target = car.position - fwd * camDistance + Vector3.up * camHeight;
            _chasePos = _chasePos == Vector3.zero ? target : Vector3.Lerp(_chasePos, target, 1f - Mathf.Exp(-8f * Time.deltaTime));
            chaseCamera.transform.SetPositionAndRotation(_chasePos, Quaternion.LookRotation(car.position + fwd * camLookAhead + Vector3.up * 1.0f - _chasePos));
        }

        // ---------------- drawing ----------------

        private void ShowHazardHint()
        {
            _hazHintUsed = true;
            _hazHintUntil = Time.time + 7f;
            // The next hazard that has not played out yet: its own tip, or a general one.
            var next = _hazClip.Hazards.OrderBy(h => h.WindowStartS).FirstOrDefault(h => _hazTime <= h.WindowEndS);
            _hazHintText = next != null && next.Hint.Length > 0 ? next.Hint
                : "Look ahead for anything that could make you slow down, stop or change direction: people near parked vehicles, side roads, a cyclist or bus pulling out.";
        }

        private Texture2D RingTexture()
        {
            if (_ringTexture != null) return _ringTexture;
            const int N = 128;
            _ringTexture = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float d = Mathf.Sqrt((x - N / 2f) * (x - N / 2f) + (y - N / 2f) * (y - N / 2f)) / (N / 2f);
                    float a = Mathf.Clamp01(1f - Mathf.Abs(d - 0.88f) / 0.07f);
                    px[y * N + x] = new Color(1f, 0.85f, 0.15f, a);
                }
            _ringTexture.SetPixels32(px);
            _ringTexture.Apply();
            return _ringTexture;
        }

        /// <summary>A pulsing ring round the hazard (the road user that is the hazard), with a caption.</summary>
        private void DrawHazardRing(HazardWindow h, string caption, float W, float H)
        {
            if (_hazFrame == null || chaseCamera == null) return;
            int pose = _hazClip.HazardPoseId(h);
            if (pose == 0) return;
            foreach (var a in _hazFrame.Actors)
            {
                if (a.Id != pose) continue;
                var sp = chaseCamera.WorldToScreenPoint(new Vector3(a.X, 1.0f, a.Z));
                if (sp.z <= 0) return;
                float size = H * (0.16f + 0.03f * Mathf.Sin(Time.time * 6f));
                var c = new Vector2(sp.x, Screen.height - sp.y);
                GUI.DrawTexture(new Rect(c.x - size / 2, c.y - size / 2, size, size), RingTexture());
                if (caption.Length > 0) GUI.Label(new Rect(c.x - W * 0.1f, c.y + size / 2, W * 0.2f, H * 0.06f), caption, _smallStyle);
                return;
            }
        }

        private GUIStyle _smallBox;
        private GUIStyle _smallBoxStyle() => _smallBox ??= new GUIStyle(GUI.skin.box) { wordWrap = true, alignment = TextAnchor.MiddleLeft, fontSize = Mathf.RoundToInt(Screen.height * 0.035f) };

        private void StartHazardShow(HazardWindow h)
        {
            _hazShowing = h;
            _chasePos = Vector3.zero;
            _hazTime = System.Math.Max(0, h.WindowStartS - 3.5);
            SetMode(Mode.HazardPlay);
        }

    }
}
