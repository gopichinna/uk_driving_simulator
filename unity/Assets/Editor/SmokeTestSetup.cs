using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace LToLocal.EditorTools
{
    /// <summary>Makes every generated scene loadable by name in a play-mode test (the saved build settings only list a few of them). Run by tools/prebuild-check.sh before the smoke test.</summary>
    public static class SmokeTestSetup
    {
        public static void RegisterAllScenes()
        {
            var list = new List<EditorBuildSettingsScene>();
            foreach (var path in Directory.GetFiles("Assets/Scenes", "*.unity")) list.Add(new EditorBuildSettingsScene(path.Replace('\\', '/'), true));
            EditorBuildSettings.scenes = list.ToArray();
            AssetDatabase.SaveAssets();
            UnityEngine.Debug.Log($"[LToLocal] Registered {list.Count} scenes for the smoke test.");
        }
    }
}
