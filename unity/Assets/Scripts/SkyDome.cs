using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>A painted sky (gradient and clouds) on a big upside-down ball that follows the camera, so the horizon never moves closer.</summary>
    public sealed class SkyDome : MonoBehaviour
    {
        private void LateUpdate()
        {
            var cam = Camera.main;
            if (cam != null) transform.position = cam.transform.position;
        }
    }
}
