using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using LToLocal.Game;

namespace LToLocal.EditorTools
{
    public static partial class ProjectSetup
    {
        /// <summary>The app icon is the logo from the home screen (speedometer arc over a car on navy), drawn by code and set for Android: the legacy, round and adaptive (background and foreground) icons.</summary>
        private static void ConfigureAppIcon()
        {
            const string dir = "Assets/Icons";
            Directory.CreateDirectory(dir);
            Texture2D Save(string name, Texture2D t)
            {
                string path = $"{dir}/{name}.png";
                File.WriteAllBytes(path, t.EncodeToPNG());
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            }
            var full = Save("icon_full", UiArt.AppIcon(512, "full"));
            var round = Save("icon_round", UiArt.AppIcon(512, "round"));
            var back = Save("icon_adaptive_background", UiArt.AppIcon(512, "background"));
            var fore = Save("icon_adaptive_foreground", UiArt.AppIcon(512, "foreground"));
            void Set(PlatformIconKind kind, params Texture2D[] layers)
            {
                var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
                foreach (var icon in icons)
                    for (int i = 0; i < layers.Length && i < icon.maxLayerCount; i++) icon.SetTexture(layers[i], i);
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
            }
            Set(UnityEditor.Android.AndroidPlatformIconKind.Adaptive, back, fore);
            AssetDatabase.SaveAssets();
            Debug.Log("[LToLocal] App icon set (adaptive; Unity makes the older square and round versions from it).");
        }
    }
}
