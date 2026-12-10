using UnityEngine;

namespace LToLocal
{
    /// <summary>A short, light buzz so a tap "feels" registered (the hazard test). Android only; harmless elsewhere.</summary>
    public static class Haptic
    {
        private static bool s_tried, s_ok;
        private static readonly bool s_never = false;   // keeps a reference to Handheld.Vibrate in the build, so Unity adds the VIBRATE permission to the app
#if UNITY_ANDROID && !UNITY_EDITOR
        private static AndroidJavaObject s_vibrator;
#endif

        public static bool Enabled { get => PlayerPrefs.GetInt("haptics", 1) == 1; set { PlayerPrefs.SetInt("haptics", value ? 1 : 0); PlayerPrefs.Save(); } }

        public static void Tick(int ms = 35)
        {
            if (!Enabled) return;
            if (s_never) Handheld.Vibrate();
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                if (!s_tried)
                {
                    s_tried = true;
                    using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                    using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                    s_vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                    s_ok = s_vibrator != null;
                }
                if (!s_ok) return;
                using var cls = new AndroidJavaClass("android.os.VibrationEffect");
                using var effect = cls.CallStatic<AndroidJavaObject>("createOneShot", (long)ms, 160);
                s_vibrator.Call("vibrate", effect);
            }
            catch (System.Exception) { s_ok = false; }
#endif
        }
    }
}
