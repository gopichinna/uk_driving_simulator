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
        private bool _hazChaseView = true;                 // watch from behind the car (the default) or from the driver's seat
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
            if (!_hazChaseView)
            {
                foreach (var h in _mirrorHousings) h.SetActive(false);
                if (_interior != null && !_interior.activeSelf) _interior.SetActive(true);
                chaseCamera.nearClipPlane = 0.05f;
                chaseCamera.fieldOfView = cockpitFov;
                chaseCamera.transform.SetPositionAndRotation(car.TransformPoint(cockpitOffset), car.rotation * Quaternion.Euler(cockpitPitch, 0f, 0f));
                return;
            }
            // Chase view: behind and above the car, so you can see the car, the road beside it and everyone near it.
            foreach (var h in _mirrorHousings) h.SetActive(true);
            if (_interior != null && _interior.activeSelf) _interior.SetActive(false);
            chaseCamera.nearClipPlane = 0.3f;
            chaseCamera.fieldOfView = 62f;
            Vector3 fwd = car.forward;
            Vector3 target = car.position - fwd * (camDistance + 1.5f) + Vector3.up * (camHeight + 1.2f);
            _chasePos = _chasePos == Vector3.zero ? target : Vector3.Lerp(_chasePos, target, 1f - Mathf.Exp(-10f * Time.deltaTime));
            chaseCamera.transform.SetPositionAndRotation(_chasePos, Quaternion.LookRotation(car.position + fwd * (camLookAhead + 6f) + Vector3.up * 1.0f - _chasePos));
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

        /// <summary>Help on screen: the hint text and ring after a tap on Hint, or the whole "show me" overlay in the replay of a hazard.</summary>
        private void DrawHazardHelp(float W, float H)
        {
            if (_hazClip.IsTutorial && _hazShowing == null)
            {
                // An example: the hazard is circled as soon as it starts to develop, with what to do about it.
                var th = _hazClip.Hazards[0];
                if (_hazTime >= th.WindowStartS - 1.0)
                {
                    GUI.Box(new Rect(W * 0.15f, H * 0.03f, W * 0.55f, H * 0.2f), th.Hint + "\n" + th.Explanation, _smallBoxStyle());
                    DrawHazardRing(th, "Here", W, H);
                }
                return;
            }
            if (_hazShowing != null)
            {
                GUI.Box(new Rect(W * 0.15f, H * 0.03f, W * 0.55f, H * 0.2f), "Here is the hazard, slowed down.\n" + _hazShowing.Explanation, _smallBoxStyle());
                DrawHazardRing(_hazShowing, "Watch here", W, H);
                return;
            }
            if (Time.time < _hazHintUntil)
            {
                GUI.Box(new Rect(W * 0.15f, H * 0.03f, W * 0.55f, H * 0.14f), _hazHintText, _smallBoxStyle());
                var next = _hazClip.Hazards.OrderBy(h => h.WindowStartS).FirstOrDefault(h => _hazTime <= h.WindowEndS);
                if (next != null && _hazTime >= next.WindowStartS - 1.0) DrawHazardRing(next, "", W, H);   // once it starts to develop, show where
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
                bool locked = !Ent.CanPlayHazardClip(i);
                if (GUI.Button(new Rect(0, i * (rowH + 6), w - 30, rowH), $"{clips[i].Title}     {(locked ? "Full Licence" : result)}", _rowStyle) && !_scrollBlock) { if (locked) OpenPaywall(); else StartHazardClip(clips[i]); }
            }
            GUI.EndScrollView();
            float bw = W * 0.22f, bh = H * 0.09f;
            if (Guide.Types.Count > 0 && GUI.Button(new Rect(W * 0.05f, H - bh - H * 0.03f, W * 0.26f, bh), "Hazard guide", _buttonStyle)) OpenHazardGuide();
            if (clips.Count >= 3 && GUI.Button(new Rect(W * 0.33f, H - bh - H * 0.03f, W * 0.34f, bh), $"Hazard test ({System.Math.Min(14, clips.Count)} clips)", _buttonStyle)) { if (Ent.CanTakeHazardTest) StartHazardTest(); else OpenPaywall(); }
            if (GUI.Button(new Rect(W * 0.7f, H - bh - H * 0.03f, W * 0.22f, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenTheoryMenu();
        }

        private void DrawHazardPlay(float W, float H)
        {
            if (_hazFlash > 0) { GUI.color = new Color(1f, 0.85f, 0.2f, _hazFlash * 1.2f); GUI.DrawTexture(new Rect(0, 0, W, H * 0.02f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(0, H * 0.98f, W, H * 0.02f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(0, 0, W * 0.01f, H), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(W * 0.99f, 0, W * 0.01f, H), Texture2D.whiteTexture); GUI.color = Color.white; }
            if (GUI.Button(HazardExitRect, _hazShowing != null ? "Results" : "Exit", HazButton())) { if (_hazShowing != null) { _hazShowing = null; SetMode(Mode.HazardResult); } else { HazardSession.EndTest(); if (_hazClip.IsTutorial) OpenHazardGuide(); else OpenHazardMenu(); } return; }
            if (_hazShowing == null)
            {
                if (GUI.Button(HazardViewRect, _hazChaseView ? "View: chase" : "View: seat", HazButton())) { _hazChaseView = !_hazChaseView; _chasePos = Vector3.zero; }
                if (_hazTime >= _hazStart && !HazardSession.TestActive && !_hazClip.IsTutorial && GUI.Button(HazardHintRect, "Hint", HazButton())) ShowHazardHint();
            }
            DrawHazardHelp(W, H);
            if (_hazTime < _hazStart)
            {
                var intro = new GUIStyle(_smallBoxStyle()) { fontSize = Mathf.RoundToInt(H * 0.05f), alignment = TextAnchor.MiddleCenter };
                GUI.Box(new Rect(W * 0.2f, H * 0.33f, W * 0.6f, H * 0.3f), (HazardSession.TestActive ? $"Clip {HazardSession.TestIndex + 1} of {HazardSession.TestQueue.Count}\n\n" : "") + (_hazClip.IntroText.Length > 0 ? _hazClip.IntroText : "Get ready.") + "\n\nTap anywhere when you see a hazard start to develop.", intro);
            }
            else
            {
                var tip = new GUIStyle(_smallBoxStyle()) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.045f) };
                GUI.Box(new Rect(W * 0.3f, H * 0.86f, W * 0.4f, H * 0.08f), "Tap anywhere when you see a hazard", tip);
                if (HazardSession.TestActive)
                    GUI.Box(new Rect(W * 0.4f, H * 0.03f, W * 0.2f, H * 0.075f), $"Clip {HazardSession.TestIndex + 1} of {HazardSession.TestQueue.Count}", tip);
                float p = Mathf.Clamp01((float)((_hazTime - _hazStart) / System.Math.Max(1, _hazEnd - _hazStart)));
                GUI.color = new Color(1f, 1f, 1f, 0.9f);
                GUI.DrawTexture(new Rect(W * 0.2f, H * 0.96f, W * 0.6f * p, H * 0.018f), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }
        }

        private void DrawHazardTestResult(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            var scores = HazardSession.TestScores;
            int points = scores.Sum(s => s.points), possible = scores.Sum(s => s.clip.Hazards.Count) * HazardScoring.MaxPoints;
            bool pass = HazardScoring.Passed(points, possible);
            GUI.Label(new Rect(x, y, w * 0.6f, H * 0.08f), "Hazard test result", _bigStyle);
            GUI.color = pass ? new Color(0.4f, 1f, 0.7f) : new Color(1f, 0.65f, 0.3f);
            GUI.Label(new Rect(x + w * 0.6f, y, w * 0.4f, H * 0.08f), $"{points} / {possible}   {(pass ? "PASS" : "not yet")}", _bigStyle);
            GUI.color = Color.white;
            y += H * 0.09f;
            GUI.Label(new Rect(x, y, w, H * 0.06f), "Like the real test, you were not told how you did until the end. Tap a clip to practise it with help.", _smallStyle);
            y += H * 0.07f;
            var view = new Rect(x, y, w, H * 0.86f - y);
            _touchScrollRect = view;
            float rowH = H * 0.09f;
            _hazScroll = GUI.BeginScrollView(view, _hazScroll, new Rect(0, 0, w - 30, scores.Count * (rowH + 6)));
            for (int i = 0; i < scores.Count; i++)
            {
                var (clip, pts) = scores[i];
                int max = clip.Hazards.Count * HazardScoring.MaxPoints;
                GUI.color = pts >= max - 1 ? new Color(0.4f, 1f, 0.7f) : pts > 0 ? new Color(1f, 0.85f, 0.4f) : new Color(1f, 0.55f, 0.45f);
                if (GUI.Button(new Rect(0, i * (rowH + 6), w - 30, rowH), $"{i + 1}. {clip.Title}     {pts} / {max}", _rowStyle) && !_scrollBlock) { HazardSession.EndTest(); StartHazardClip(clip); }
                GUI.color = Color.white;
            }
            GUI.EndScrollView();
            float bw = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw * 1.1f, H - bh - H * 0.03f, bw, bh), "Take another", _buttonStyle)) StartHazardTest();
            if (GUI.Button(new Rect(W * 0.5f + bw * 0.1f, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) { HazardSession.EndTest(); OpenHazardMenu(); }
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
                if (h != null) GUI.Label(new Rect(0, by + H * 0.065f, w - 30 - W * 0.2f, blockH - H * 0.07f), h.Explanation, _smallStyle);
                if (h != null && GUI.Button(new Rect(w - 30 - W * 0.18f, by + H * 0.08f, W * 0.18f, H * 0.09f), r.Points == 0 ? "Show me" : "Show again", _buttonStyle) && !_scrollBlock) StartHazardShow(h);
            }
            GUI.EndScrollView();
            float bw = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw * 1.1f, H - bh - H * 0.03f, bw, bh), "Watch again", _buttonStyle)) BeginHazardClip(_hazClip);
            if (GUI.Button(new Rect(W * 0.5f + bw * 0.1f, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenHazardMenu();
        }
    }
}
