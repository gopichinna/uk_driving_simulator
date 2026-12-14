using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>The player's car colour (a setting). Traffic keeps its own colours.</summary>
    public static class CarPaint
    {
        public static readonly string[] Names = { "Blue", "Red", "Silver", "Black", "White", "Green" };
        public static readonly Color[] Colours =
        {
            new Color(0.18f, 0.44f, 0.87f), new Color(0.85f, 0.18f, 0.16f), new Color(0.74f, 0.77f, 0.80f),
            new Color(0.10f, 0.11f, 0.13f), new Color(0.93f, 0.94f, 0.95f), new Color(0.15f, 0.52f, 0.34f),
        };
        public static int Index
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt("car_colour", 0), 0, Names.Length - 1);
            set { PlayerPrefs.SetInt("car_colour", value); PlayerPrefs.Save(); }
        }

        /// <summary>Recolours every body-paint part of the car (parts built with the "CarBlue" material).</summary>
        public static void Apply(Transform? car)
        {
            if (car == null) return;
            var set = car.GetComponent<CarPaintSet>();
            if (set != null && set.Variants != null && set.Variants.Length > 0)
            {
                var v = set.Variants[Mathf.Clamp(Index, 0, set.Variants.Length - 1)];
                foreach (var r in car.GetComponentsInChildren<Renderer>(true))
                    if (r.CompareTag("Untagged") && r.name.StartsWith("KBody")) r.sharedMaterial = v;
                return;
            }
            var c = Colours[Index];
            foreach (var r in car.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null || !mats[i].name.StartsWith("CarBlue")) continue;
                    var inst = r.materials; // instance copies, so other scenes and traffic keep their colours
                    inst[i].color = c;
                    if (inst[i].HasProperty("_BaseColor")) inst[i].SetColor("_BaseColor", c);
                    r.materials = inst;
                    break;
                }
            }
        }
    }
}
