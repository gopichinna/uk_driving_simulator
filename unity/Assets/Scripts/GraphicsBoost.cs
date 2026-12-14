using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace LToLocal.Game
{
    /// <summary>
    /// The "Realistic graphics" look: richer colour and contrast (tone mapping), a touch of glow on bright things, a soft vignette,
    /// a warmer sun and softer shadows. One setting turns it all off again for slower phones.
    /// </summary>
    public static class GraphicsBoost
    {
        private const string Key = "gfx_real";
        private static Volume s_volume;

        public static bool Enabled
        {
            get => PlayerPrefs.GetInt(Key, 1) == 1;
            set { PlayerPrefs.SetInt(Key, value ? 1 : 0); PlayerPrefs.Save(); Refresh(); }
        }

        private static Camera s_camera;

        public static void Setup(Camera camera)
        {
            s_camera = camera;
            if (s_volume == null)
            {
                var go = new GameObject("RealisticLook");
                s_volume = go.AddComponent<Volume>();
                s_volume.isGlobal = true;
                s_volume.priority = 10;
                var p = ScriptableObject.CreateInstance<VolumeProfile>();
                var tm = p.Add<Tonemapping>(true); tm.mode.Override(TonemappingMode.Neutral);
                var bl = p.Add<Bloom>(true); bl.threshold.Override(0.9f); bl.intensity.Override(0.35f); bl.scatter.Override(0.55f);
                var ca = p.Add<ColorAdjustments>(true); ca.postExposure.Override(0.15f); ca.contrast.Override(16f); ca.saturation.Override(14f);
                var vg = p.Add<Vignette>(true); vg.intensity.Override(0.26f); vg.smoothness.Override(0.55f);
                s_volume.sharedProfile = p;
            }
            var sun = RenderSettings.sun != null ? RenderSettings.sun : Object.FindFirstObjectByType<Light>();
            if (sun != null && sun.type == LightType.Directional)
            {
                sun.shadows = LightShadows.Soft;
                sun.shadowStrength = 0.85f;
                sun.color = new Color(1f, 0.96f, 0.88f);
            }
            Refresh();
        }

        public static void Refresh()
        {
            if (s_volume != null) s_volume.enabled = Enabled;
            if (s_camera != null)
            {
                var data = s_camera.GetUniversalAdditionalCameraData();
                data.renderPostProcessing = Enabled;
                Debug.Log($"[LToLocal] Graphics: realistic={Enabled} post={data.renderPostProcessing} volume={(s_volume != null && s_volume.enabled)} pipeline={(UniversalRenderPipeline.asset != null ? UniversalRenderPipeline.asset.name : "none")} cam={s_camera.name} hdr={s_camera.allowHDR}");
            }
        }
    }
}
