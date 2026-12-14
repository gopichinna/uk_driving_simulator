using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>The player's car in every paint colour (one material each, built in the editor). Put on the car root.</summary>
    public sealed class CarPaintSet : MonoBehaviour
    {
        public Material[] Variants = new Material[0];
    }
}
