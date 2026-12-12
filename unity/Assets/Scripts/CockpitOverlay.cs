using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>Draws the inside of the car behind every button and mirror (a higher GUI depth is drawn first).</summary>
    public sealed class CockpitOverlay : MonoBehaviour
    {
        public DriveGame Game;

        private void OnGUI()
        {
            GUI.depth = 100;
            if (Game == null || !Game.ShowCockpit) return;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), CockpitArt.Texture, ScaleMode.StretchToFill, true);
        }
    }
}
