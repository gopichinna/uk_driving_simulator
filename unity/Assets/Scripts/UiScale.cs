using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// One place for text size, following Android's guidance: text sized as a fraction of the screen height (never below 11 sp) and touch targets at least 48 dp (a dp is 1/160 inch, so pixels = dp * dpi / 160).
    /// The player can choose Normal, Large or Extra large in Settings; every font goes through <see cref="Font"/>.
    /// </summary>
    public static class UiScale
    {
        private static readonly float[] Steps = { 1f, 1.25f, 1.5f };
        private static readonly string[] Names = { "Normal", "Large", "Extra large" };

        public static int Level
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt("text_size", 0), 0, Steps.Length - 1);
            set { PlayerPrefs.SetInt("text_size", Mathf.Clamp(value, 0, Steps.Length - 1)); PlayerPrefs.Save(); }
        }

        public static string LevelName => Names[Level];
        public static void Cycle() => Level = (Level + 1) % Steps.Length;

        private static float Dpi => Screen.dpi > 0 ? Screen.dpi : 160f;

        /// <summary>Pixels for a size in dp.</summary>
        public static float Dp(float dp) => dp * Dpi / 160f;

        /// <summary>A font size: a fraction of the screen height, scaled by the player's choice, never below 11 sp (the layouts are built around the normal size; Large and Extra large are the player's choice).</summary>
        public static int Font(float screenHeight, float fraction) => Mathf.RoundToInt(Mathf.Max(Dp(11f), screenHeight * fraction * Steps[Level]));

        /// <summary>A button height: at least 48 dp.</summary>
        public static float Touch(float wanted) => Mathf.Max(Dp(48f), wanted);
    }
}
