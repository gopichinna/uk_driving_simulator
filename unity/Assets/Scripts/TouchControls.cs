using LToLocal.Sim;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// Prototype on-screen controls (landscape):
    ///   bottom-left  – a fixed steering wheel: put a thumb on it and turn it (it springs back to centre)
    ///   above wheel  – the left indicator; above the brake – the right indicator (both drawn by DriveGame)
    ///   bottom-right – two pedals: the wide BRAKE, and the tall GAS beside it
    /// Keyboard fallback for the Unity editor: arrow keys or WASD.
    /// Drawn with IMGUI for now; replaced by the real HUD in the vertical slice.
    /// </summary>
    public sealed class TouchControls : MonoBehaviour
    {
        [Tooltip("How far (degrees) you turn the wheel for full lock at the default sensitivity.")]
        public float fullLockDegrees = 80f;

        /// <summary>
        /// Steering sensitivity, 0.3–1.5 (1 = original). Default 0.6 after play-testing (steering felt too fast).
        /// Saved on the device; a Settings screen will expose it.
        /// </summary>
        public static float SteeringSensitivity
        {
            get => PlayerPrefs.GetFloat("steering_sensitivity", 0.6f);
            set { PlayerPrefs.SetFloat("steering_sensitivity", Mathf.Clamp(value, 0.3f, 1.5f)); PlayerPrefs.Save(); }
        }

        /// <summary>Steer with two buttons (hold left or right) instead of the wheel. On by default; Settings can switch back to the wheel.</summary>
        public static bool SteerWithButtons
        {
            get => PlayerPrefs.GetInt("steer_buttons", 1) == 1;
            set { PlayerPrefs.SetInt("steer_buttons", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        /// <summary>Left-handed layout (as GRID's Mirrored Mode): steering on the right, pedals and indicators on the left.</summary>
        public static bool LeftHanded
        {
            get => PlayerPrefs.GetInt("left_handed", 0) == 1;
            set { PlayerPrefs.SetInt("left_handed", value ? 1 : 0); PlayerPrefs.Save(); }
        }
        private static Rect Flip(Rect r) => LeftHanded ? new Rect(Screen.width - r.xMax, r.y, r.width, r.height) : r;

        [Tooltip("With the steering buttons: how fast the wheel turns while a button is held (full lock per second).")]
        public float buttonSteerRate = 1.7f;

        /// <summary>Free look: swipe anywhere that is not a control and the view turns that way; let go and it swings back ahead.</summary>
        public float LookYawDeg { get; private set; }
        public float LookPitchDeg { get; private set; }
        public bool FreeLooking => _lookFingerId >= 0;
        private int _lookFingerId = -1;
        private Vector2 _lookLast;
        /// <summary>The bar of HUD buttons at the top (set by DriveGame each frame) so a tap there is not taken as a swipe.</summary>
        public static Rect HudBarRect;
        public static Rect HudRowRect;
        /// <summary>Other small HUD panels (fault cards, the sign card) where a touch is a tap, not the start of a look swipe. Cleared each frame by the driving screen.</summary>
        public static readonly System.Collections.Generic.List<Rect> HudRects = new System.Collections.Generic.List<Rect>();
        private static bool InHudRects(Vector2 p) { foreach (var r in HudRects) if (r.Contains(p)) return true; return false; }   // the dashboard row and the menu under the top bar
        public float lookDegreesPerScreenWidth = 260f, lookReturnRate = 7f, maxLookYaw = 140f;

        [Tooltip("How fast steering returns to centre when you let go (per second).")]
        public float selfCentreRate = 3f;

        private int _steerFingerId = -1;
        private float _grabAngle, _wheelDeg;
        private float _steer;
        private static Texture2D s_wheel;
        private bool _go, _brake;
        private int _look; // -1 over left shoulder, +1 over right shoulder, 0 ahead

        /// <summary>How much the steering help is adding right now (smoothed), for the on-screen "Assist" marker.</summary>
        public float AssistAmount;

        public CarControls Read() => new CarControls(_steer, _go ? 1 : 0, _brake ? 1 : 0);

        /// <summary>Shoulder check being held: -1 left, +1 right, 0 none.</summary>
        public int Look => _look;

        // Under each door mirror (mirrors are drawn by MirrorRig at the top corners).
        private static float MirrorBottom => Screen.height * HudLayout.MirrorTop + Screen.width * 0.136f / 1.55f;
        public static Rect LookLeftRect => new Rect(Screen.width * 0.015f, MirrorBottom + Screen.height * 0.025f, Screen.width * 0.17f, Screen.height * 0.11f);
        public static Rect LookRightRect => new Rect(Screen.width * 0.815f, MirrorBottom + Screen.height * 0.025f, Screen.width * 0.17f, Screen.height * 0.11f);

        // The wheel never moves: lower left, a little in from the edge. The left indicator sits right above it.
        public static Vector2 WheelCentre => new Vector2(LeftHanded ? Screen.width * 0.80f : Screen.width * 0.20f, Screen.height * 0.79f);  // GUI coordinates (y down)
        public static float WheelRadius => Screen.height * 0.15f;
        // Both indicators sit above the brake, side by side, where the right thumb already is.
        public static Rect IndicatorLeftRect => LeftHanded ? Flip(new Rect(Screen.width * 0.908f, Screen.height * 0.45f, Screen.width * 0.07f, Screen.height * 0.12f)) : new Rect(Screen.width * 0.82f, Screen.height * 0.45f, Screen.width * 0.07f, Screen.height * 0.12f);   // both signals sit on top of the gas pedal

        // Steering buttons (bottom left, where the wheel was): hold to steer, let go to centre.
        // At least 56 dp wide (Android asks for 48 dp), about 8.5% of the screen on a normal phone.
        private static float SteerW => Mathf.Max(Screen.width * 0.085f, UiScale.Dp(56f));
        public static Rect SteerLeftRect => Flip(new Rect(Screen.width * 0.03f, Screen.height * 0.70f, SteerW, Screen.height * 0.145f));   // level with the middle of the pedals, where the thumb rests
        public static Rect SteerRightRect => Flip(new Rect(Screen.width * 0.03f + SteerW + UiScale.Dp(4f), Screen.height * 0.70f, SteerW, Screen.height * 0.145f));

        // Pedals, like a real car: the wide brake on the left, the tall gas on the right, a gap between them.
        // The right indicator sits right above the brake.
        private static Rect GasRect => Flip(new Rect(Screen.width * 0.892f, Screen.height * 0.59f, Screen.width * 0.088f, Screen.height * 0.36f));   // gas and brake are the same size
        private static Rect BrakeRect => Flip(new Rect(Screen.width * 0.792f, Screen.height * 0.59f, Screen.width * 0.088f, Screen.height * 0.36f));
        public static Rect IndicatorRightRect => LeftHanded ? Flip(new Rect(Screen.width * 0.82f, Screen.height * 0.45f, Screen.width * 0.07f, Screen.height * 0.12f)) : new Rect(Screen.width * 0.908f, Screen.height * 0.45f, Screen.width * 0.07f, Screen.height * 0.12f);

        private int _indicatorTap;
        /// <summary>A tap on an indicator button since last asked: -1 left, +1 right, 0 none. Read from the raw touches so a tap works while the other thumb is steering.</summary>
        public int ConsumeIndicatorTap() { int t = _indicatorTap; _indicatorTap = 0; return t; }

        /// <summary>Is this point on a control (pedals, indicators, steering, the HUD button bar), so not the start of a look swipe?</summary>
        private static bool OverAControl(Vector2 gui, bool buttons) =>
            GasRect.Contains(gui) || BrakeRect.Contains(gui) || IndicatorLeftRect.Contains(gui) || IndicatorRightRect.Contains(gui) || HudBarRect.Contains(gui) || HudRowRect.Contains(gui) || InHudRects(gui)
            || (buttons ? (SteerLeftRect.Contains(gui) || SteerRightRect.Contains(gui)) : Vector2.Distance(gui, WheelCentre) <= WheelRadius * 1.3f);

        private static float AngleAround(Vector2 centre, Vector2 p) => Mathf.Atan2(p.x - centre.x, -(p.y - centre.y)) * Mathf.Rad2Deg; // 0 = straight up, + = clockwise
        private static float SensitivityFactor => Mathf.Clamp(SteeringSensitivity / 0.6f, 0.5f, 2.5f);

        private void Update()
        {
            bool steering = false;
            _go = false;
            _brake = false;
            _look = 0;
            int buttonDir = 0;
            bool buttons = SteerWithButtons;
            bool lookHeld = false;

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                Vector2 gui = new Vector2(t.position.x, Screen.height - t.position.y); // IMGUI has y pointing down

                if (t.phase == TouchPhase.Began)
                {
                    if (IndicatorLeftRect.Contains(gui)) { _indicatorTap = -1; continue; }
                    if (IndicatorRightRect.Contains(gui)) { _indicatorTap = 1; continue; }
                }
                if (GasRect.Contains(gui)) { _go = true; continue; }
                if (BrakeRect.Contains(gui)) { _brake = true; continue; }
                if (buttons && SteerLeftRect.Contains(gui)) { buttonDir -= 1; continue; }
                if (buttons && SteerRightRect.Contains(gui)) { buttonDir += 1; continue; }

                // Free look: a finger that starts on empty screen turns the view as it moves.
                if (t.phase == TouchPhase.Began && _lookFingerId < 0 && _steerFingerId != t.fingerId && !OverAControl(gui, buttons))
                {
                    _lookFingerId = t.fingerId;
                    _lookLast = t.position;
                    Diagnostics.FreeLookUsed();
                }
                if (t.fingerId == _lookFingerId)
                {
                    if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) { _lookFingerId = -1; continue; }
                    Vector2 d = t.position - _lookLast;
                    _lookLast = t.position;
                    LookYawDeg = Mathf.Clamp(LookYawDeg - d.x / Screen.width * lookDegreesPerScreenWidth, -maxLookYaw, maxLookYaw);   // swipe right: look right
                    LookPitchDeg = Mathf.Clamp(LookPitchDeg + d.y / Screen.height * 90f, -12f, 30f);
                    lookHeld = true;
                    continue;
                }

                // Steering wheel: a finger that lands on the wheel grabs it, and turning it steers.
                Vector2 centre = WheelCentre;
                if (!buttons && t.phase == TouchPhase.Began && _steerFingerId < 0 && Vector2.Distance(gui, centre) <= WheelRadius * 1.3f)
                {
                    _steerFingerId = t.fingerId;
                    _grabAngle = AngleAround(centre, gui);
                    _wheelDeg = 0f;
                }

                if (t.fingerId == _steerFingerId)
                {
                    if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                    {
                        _steerFingerId = -1;
                    }
                    else
                    {
                        if (Vector2.Distance(gui, centre) > WheelRadius * 0.2f)   // near the hub the angle is jumpy: hold the last one
                            _wheelDeg = Mathf.Clamp(Mathf.DeltaAngle(_grabAngle, AngleAround(centre, gui)), -fullLockDegrees, fullLockDegrees);
                        _steer = Mathf.Clamp(_wheelDeg / fullLockDegrees * SensitivityFactor, -1f, 1f);
                        steering = true;
                    }
                }
            }

            if (buttons)
            {
                if (buttonDir != 0) { _steer = Mathf.MoveTowards(_steer, buttonDir, buttonSteerRate * SensitivityFactor * Time.deltaTime); steering = true; }
            }
            if (!lookHeld)   // let go: the view swings back to straight ahead
            {
                _lookFingerId = -1;
                LookYawDeg = Mathf.MoveTowards(LookYawDeg, 0f, Mathf.Max(30f, Mathf.Abs(LookYawDeg) * lookReturnRate) * Time.deltaTime);
                LookPitchDeg = Mathf.MoveTowards(LookPitchDeg, 0f, Mathf.Max(20f, Mathf.Abs(LookPitchDeg) * lookReturnRate) * Time.deltaTime);
            }

            if (Input.touchCount == 0 && Input.GetMouseButtonDown(0))   // mouse, in the editor
            {
                var m = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
                if (IndicatorLeftRect.Contains(m)) _indicatorTap = -1;
                else if (IndicatorRightRect.Contains(m)) _indicatorTap = 1;
            }

            // Keyboard (editor / desktop testing)
            float key = 0;
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) key -= 1;
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) key += 1;
            if (key != 0) { _steer = Mathf.MoveTowards(_steer, key, 3f * SteeringSensitivity * Time.deltaTime); steering = true; }
            if (Input.GetKey(KeyCode.Q)) _look = -1;
            if (Input.GetKey(KeyCode.E)) _look = 1;
            if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) _go = true;
            if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.Space)) _brake = true;

            if (!steering) _steer = Mathf.MoveTowards(_steer, 0f, selfCentreRate * Time.deltaTime);
        }

        private GUIStyle _padStyle, _tagStyle;

        private void OnGUI()
        {
            // Styles are made once: building new ones on every draw (twice a frame) made garbage that the phone had to collect, which shows as a stutter.
            _padStyle ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            _padStyle.fontSize = Mathf.RoundToInt(Screen.height * 0.045f);
            _padStyle.normal.textColor = Color.white;
            _padStyle.normal.background = null; _padStyle.hover.background = null; _padStyle.active.background = null; _padStyle.focused.background = null;   // the glass shapes are drawn separately: no grey box behind them
            var style = _padStyle;

            if (SteerWithButtons)
            {
                DrawSteerButton(SteerLeftRect, "<", _steer < -0.02f, style);
                DrawSteerButton(SteerRightRect, ">", _steer > 0.02f, style);
            }

            DrawPedal(GasRect, "GAS", _go, new Color(0.35f, 0.85f, 0.45f), style);
            DrawPedal(BrakeRect, "BRAKE", _brake, new Color(0.95f, 0.4f, 0.4f), style);

            // The wheel (when steering with the wheel instead of the buttons): fixed in place, turning with your thumb.
            if (s_wheel == null) s_wheel = MakeWheelTexture();
            Vector2 c = WheelCentre;
            float r = WheelRadius;
            if (!SteerWithButtons)
            {
                GUI.color = _steerFingerId >= 0 ? new Color(1f, 1f, 1f, 0.95f) : new Color(1f, 1f, 1f, 0.8f);
                Matrix4x4 old = GUI.matrix;
                GUIUtility.RotateAroundPivot(_steer / SensitivityFactor * fullLockDegrees, c);   // your wheel, as you turn it
                GUI.DrawTexture(new Rect(c.x - r, c.y - r, r * 2, r * 2), s_wheel);
                GUI.matrix = old;
            }

            // "Assist" marker beside the wheel: lights up while the game is helping hold your line.
            float glow = Mathf.Clamp01(AssistAmount * 6f);
            if (glow > 0.05f)
            {
                _tagStyle ??= new GUIStyle(style);
                _tagStyle.fontSize = Mathf.RoundToInt(Screen.height * 0.034f);
                var tag = _tagStyle;
                GUI.color = new Color(0.4f, 1f, 0.5f, 0.35f + 0.65f * glow);
                GUI.Box(SteerWithButtons ? Flip(new Rect(Screen.width * 0.03f, Screen.height * 0.64f, Screen.width * 0.1f, Screen.height * 0.05f)) : new Rect(c.x - r - Screen.width * 0.115f, c.y - Screen.height * 0.03f, Screen.width * 0.1f, Screen.height * 0.06f), "ASSIST", tag);
            }
            GUI.color = Color.white;
        }

        private static Texture2D s_pedal;

        /// <summary>A steering button: dark green glass with a white rim and a white arrow; it lights up while held.</summary>
        private static void DrawSteerButton(Rect r, string label, bool pressed, GUIStyle style)
        {
            var fill = pressed ? new Color(0.2f, 0.6f, 0.5f, 0.95f) : new Color(0.07f, 0.22f, 0.2f, 0.85f);
            GUI.DrawTexture(r, UiArt.Glass((int)(r.width / 2), (int)(r.height / 2), r.width * 0.13f, fill, fill * 0.8f, new Color(1f, 1f, 1f, pressed ? 1f : 0.85f), 1.5f));
            GUI.color = Color.white;
            GUI.Label(r, label, style);
        }

        /// <summary>A pedal: a rounded rubber pad with ridges across it; it sinks and lights up while pressed.</summary>
        private static void DrawPedal(Rect r, string label, bool pressed, Color tint, GUIStyle style)
        {
            if (s_pedal == null) s_pedal = MakePedalTexture();
            if (pressed) r = new Rect(r.x + r.width * 0.03f, r.y + r.height * 0.02f, r.width * 0.94f, r.height * 0.96f);
            GUI.color = pressed ? tint : Color.Lerp(Color.white, tint, 0.72f) * new Color(1f, 1f, 1f, 0.92f);
            GUI.DrawTexture(r, s_pedal);
            GUI.color = Color.white;
            GUI.DrawTexture(r, UiArt.Glass((int)(r.width / 2), (int)(r.height / 2), r.width * 0.11f, Color.clear, Color.clear, new Color(1f, 1f, 1f, pressed ? 0.95f : 0.7f), 1.5f));   // a light rim
            GUI.color = Color.white;
            GUI.Label(r, label, style);
        }

        private static Texture2D MakePedalTexture()
        {
            const int W = 128, H = 256;
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[W * H];
            const float corner = 28f;
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float cx = Mathf.Max(corner - x, 0f, x - (W - 1 - corner)), cy = Mathf.Max(corner - y, 0f, y - (H - 1 - corner));
                    float d = Mathf.Sqrt(cx * cx + cy * cy);
                    if (d > corner) { px[y * W + x] = new Color32(0, 0, 0, 0); continue; }
                    float edge = Mathf.Clamp01((corner - d) / 3f);                     // soft rounded edge
                    float ridge = (y % 22) < 5 ? 0.78f : 1f;                              // anti-slip ridges
                    float shade = (0.78f + 0.22f * (x / (float)W)) * ridge;               // light from the left
                    px[y * W + x] = new Color(shade, shade, shade, edge);
                }
            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }

        /// <summary>A steering wheel picture: dark rim, three spokes, a hub and a yellow mark at the top so you can see it turn.</summary>
        private static Texture2D MakeWheelTexture()
        {
            const int N = 256;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float nx = (x + 0.5f) / N * 2f - 1f, ny = (y + 0.5f) / N * 2f - 1f;   // ny up
                    float d = Mathf.Sqrt(nx * nx + ny * ny);
                    float a = 0f; Color col = new Color(0.12f, 0.12f, 0.14f);
                    bool rim = d > 0.80f && d < 0.99f;
                    bool hub = d < 0.20f;
                    bool spoke = d < 0.85f && ((Mathf.Abs(ny) < 0.07f) || (nx > -0.07f && nx < 0.07f && ny < 0f));   // left, right and bottom spokes
                    if (rim || hub || spoke) a = 0.92f;
                    if (d > 0.97f && d < 0.99f) a *= 0.6f;                                        // soft outer edge
                    if (rim && ny > 0f && Mathf.Abs(nx) < 0.07f) col = new Color(1f, 0.85f, 0.2f);   // top marker
                    px[y * N + x] = new Color(col.r, col.g, col.b, a);
                }
            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }
    }
}
