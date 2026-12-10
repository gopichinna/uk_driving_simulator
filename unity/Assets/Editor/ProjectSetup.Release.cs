using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace LToLocal.EditorTools
{
    public static partial class ProjectSetup
    {
        public const string AabPath = "Builds/Android/LToLocal.aab";

        /// <summary>
        /// The Play Store build: an .aab (the format the store requires), not a development build, signed with the owner's own key.
        /// The key and its passwords are never stored in the project. They come from environment variables:
        ///   LTL_KEYSTORE (path to the .keystore file), LTL_KEYSTORE_PASS, LTL_KEY_ALIAS, LTL_KEY_PASS
        /// Optional: LTL_VERSION (e.g. "1.0.3"), LTL_VERSION_CODE (a whole number that goes up with every upload to the store).
        /// Run:  Unity -batchmode -projectPath unity -buildTarget Android -executeMethod LToLocal.EditorTools.ProjectSetup.BuildAndroidRelease -quit
        /// </summary>
        [MenuItem("L to Local/Build Android RELEASE (Play Store .aab)")]
        public static void BuildAndroidRelease()
        {
            string keystore = Environment.GetEnvironmentVariable("LTL_KEYSTORE") ?? "";
            if (keystore.Length == 0 || !File.Exists(keystore))
            {
                Debug.LogError("[LToLocal] Release build needs the signing key. Set LTL_KEYSTORE (path), LTL_KEYSTORE_PASS, LTL_KEY_ALIAS and LTL_KEY_PASS. See docs/RELEASE_BUILD.md.");
                if (Application.isBatchMode) EditorApplication.Exit(2);
                return;
            }

            CopyContent();
            string version = Environment.GetEnvironmentVariable("LTL_VERSION");
            if (!string.IsNullOrEmpty(version)) PlayerSettings.bundleVersion = version;
            if (int.TryParse(Environment.GetEnvironmentVariable("LTL_VERSION_CODE"), out int code) && code > 0) PlayerSettings.Android.bundleVersionCode = code;

            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = keystore;
            PlayerSettings.Android.keystorePass = Environment.GetEnvironmentVariable("LTL_KEYSTORE_PASS") ?? "";
            PlayerSettings.Android.keyaliasName = Environment.GetEnvironmentVariable("LTL_KEY_ALIAS") ?? "";
            PlayerSettings.Android.keyaliasPass = Environment.GetEnvironmentVariable("LTL_KEY_PASS") ?? "";

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Low);
            PlayerSettings.Android.optimizedFramePacing = true;
            EditorUserBuildSettings.buildAppBundle = true;
            EditorUserBuildSettings.development = false;
            EditorUserBuildSettings.androidCreateSymbols = AndroidCreateSymbols.Public;   // lets the store show readable crash reports

            Directory.CreateDirectory(Path.GetDirectoryName(AabPath)!);
            var options = new BuildPlayerOptions
            {
                scenes = Scenes, locationPathName = AabPath, target = BuildTarget.Android, targetGroup = BuildTargetGroup.Android, options = BuildOptions.None,
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[LToLocal] RELEASE build: {report.summary.result}, {report.summary.totalSize / (1024 * 1024)} MB, version {PlayerSettings.bundleVersion} ({PlayerSettings.Android.bundleVersionCode}), {report.summary.totalErrors} errors");
            if (Application.isBatchMode && report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }
    }
}
