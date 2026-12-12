using System;
using LToLocal.Rules;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LToLocal.Game
{
    /// <summary>
    /// Three live mirrors on the player's car: interior rear-view, nearside (left) and offside (right) door mirrors.
    /// Each is a low-resolution camera rendering into a texture, drawn mirror-flipped on the HUD.
    /// The door mirrors use a narrow field of view, so a car alongside disappears from them:
    /// a realistic blind spot that the shoulder check (later milestone) will teach.
    /// </summary>
    public sealed class MirrorRig : MonoBehaviour
    {
        [Tooltip("The player's car. Mirror cameras are attached to it.")]
        public Transform car;

        public bool showMirrors = true;

        /// <summary>The player's switch in Settings: mirrors off saves a lot of drawing on a slow phone. On by default.</summary>
        public static bool MirrorsOn
        {
            get => PlayerPrefs.GetInt("mirrors_on", 1) == 1;
            set { PlayerPrefs.SetInt("mirrors_on", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        [Tooltip("Off by default: play-testing showed tapping mirrors to 'check' them felt like a chore. "
               + "Lane changes are judged by what actually happened instead (LaneChangeRule).")]
        public bool tapToCheck = false;

        /// <summary>Raised when the player taps a mirror to check it (the observation mechanic, docs/03 §4).</summary>
        public event Action<ObservationKind> Glanced;

        private readonly float[] _glanceUntil = new float[3]; // left, rear, right

        private Camera _rear, _left, _right;
        private RenderTexture _rearTex, _leftTex, _rightTex;

        private void Start()
        {
            _rear = MakeMirrorCamera("RearViewMirrorCam", new Vector3(0f, 1.15f, -2.15f), new Vector3(4f, 180f, 0f), 13f, 832, 219, out _rearTex);   // at the tail: from inside the cabin it would see the roof and rear window
            // Door mirrors look back and slightly outward. Yaw > 180 turns toward the car's left.
            _left = MakeMirrorCamera("NearsideMirrorCam", new Vector3(-1.04f, 1.0f, 0.78f), new Vector3(3f, 191f, 0f), 19f, 512, 264, out _leftTex);
            _right = MakeMirrorCamera("OffsideMirrorCam", new Vector3(1.04f, 1.0f, 0.78f), new Vector3(3f, 169f, 0f), 19f, 512, 264, out _rightTex);
            _rear.Render(); _left.Render(); _right.Render();   // fill them once so they are never blank
        }

        private int _nextMirror;

        /// <summary>
        /// The mirror cameras draw the whole scene again, so three of them cost as much as three more frames. They take turns instead: one mirror per
        /// frame (each updates about 20 times a second, plenty for a mirror), which roughly halves the extra drawing.
        /// </summary>
        private void LateUpdate()
        {
            if (!showMirrors || !MirrorsOn || _rear == null) return;
            _nextMirror = (_nextMirror + 1) % 3;
            (_nextMirror == 0 ? _rear : _nextMirror == 1 ? _left : _right).Render();
        }

        private Camera MakeMirrorCamera(string name, Vector3 localPos, Vector3 localEuler, float verticalFov, int w, int h, out RenderTexture tex)
        {
            tex = new RenderTexture(w, h, 16) { name = name + "Tex", antiAliasing = 1 };
            var go = new GameObject(name);
            go.transform.SetParent(car, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = localEuler;

            var cam = go.AddComponent<Camera>();
            cam.fieldOfView = verticalFov;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 160f;
            cam.enabled = false;   // rendered by hand, one per frame (LateUpdate)
            cam.targetTexture = tex;
            cam.depth = -10;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = RenderSettings.fogColor;

            var urp = cam.GetUniversalAdditionalCameraData();
            urp.renderShadows = false;
            urp.renderPostProcessing = false;
            return cam;
        }

        public void SetVisible(bool visible)
        {
            showMirrors = visible;

        }

        private void OnGUI()
        {
            if (!showMirrors || !MirrorsOn || _rearTex == null) return;
            float W = Screen.width, H = Screen.height;

            float sideW = W * HudLayout.SideW, sideH = sideW / HudLayout.SideAspect;
            // UK car: left = nearside, right = offside (driver's side)
            float top = H * HudLayout.MirrorTop;
            Mirror(0, new Rect(W * HudLayout.SideMargin, top, sideW, sideH), _leftTex, 14f, ObservationKind.MirrorNearside);
            Mirror(2, new Rect(W * (1f - HudLayout.SideMargin) - sideW, top, sideW, sideH), _rightTex, 14f, ObservationKind.MirrorOffside);

            float rearW = W * HudLayout.RearW, rearH = rearW / HudLayout.RearAspect;
            Mirror(1, new Rect((W - rearW) / 2f, top, rearW, rearH), _rearTex, 10f, ObservationKind.MirrorInterior);
        }

        private void Mirror(int index, Rect r, Texture tex, float frame, ObservationKind kind)
        {
            bool glancing = Time.time < _glanceUntil[index];
            if (glancing) // briefly enlarge the mirror you're looking at
            {
                float grow = 0.12f;
                r = new Rect(r.x - r.width * grow / 2, r.y, r.width * (1 + grow), r.height * (1 + grow));
            }
            DrawMirror(r, tex, frame, glancing, index == 1);
            if (tapToCheck && GUI.Button(r, GUIContent.none, GUIStyle.none))
            {
                _glanceUntil[index] = Time.time + 0.7f;
                Glanced?.Invoke(kind);
            }
        }

        private static void DrawMirror(Rect r, Texture tex, float frame, bool highlight, bool rear)
        {
            // Flip horizontally: a mirror shows the world reversed left-to-right.
            GUI.DrawTextureWithTexCoords(r, tex, new Rect(1f, 0f, -1f, 1f));
            float t = frame * 0.7f;
            var fr = new Rect(r.x - t, r.y - t, r.width + 2 * t, r.height + 2 * t);
            if (rear)   // the interior mirror: a glossy black housing with a thin bright lip, like the real thing
                GUI.DrawTexture(fr, UiArt.MirrorFrame((int)(fr.width / 2), (int)(fr.height / 2), t * 0.7f, t * 0.62f, highlight ? new Color(1f, 0.8f, 0.2f) : new Color(0.42f, 0.45f, 0.52f, 0.95f), new Color(0.03f, 0.035f, 0.045f, 1f)));
            else
                GUI.DrawTexture(fr, UiArt.MirrorFrame((int)(fr.width / 2), (int)(fr.height / 2), t * 0.5f, t * 0.5f, highlight ? new Color(1f, 0.8f, 0.2f) : new Color(0.45f, 0.78f, 1f, 0.95f)));
        }

        private void OnDestroy()
        {
            if (_rearTex != null) _rearTex.Release();
            if (_leftTex != null) _leftTex.Release();
            if (_rightTex != null) _rightTex.Release();
        }
    }
}
