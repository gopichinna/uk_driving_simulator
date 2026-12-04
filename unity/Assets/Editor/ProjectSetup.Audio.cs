#nullable enable
using System.IO;
using UnityEditor;
using UnityEngine;

namespace LToLocal.EditorTools
{
    /// <summary>
    /// Compresses the copied audio for the phone. The voice lines are about 100 MB of 16-bit WAV, so each is imported as mono Ogg Vorbis
    /// (compressed in memory, loaded in the background); short sounds stay decompressed so they play without delay, and the engine
    /// and ambience loops keep a higher quality so the loop join stays clean. Only clips whose settings differ are reimported, so
    /// repeat builds are quick.
    /// </summary>
    public static partial class ProjectSetup
    {
        private const string AudioRoot = "Assets/Resources/Content/audio";

        [MenuItem("L to Local/Apply audio compression")]
        public static void ApplyAudioCompression()
        {
            if (!Directory.Exists(AudioRoot)) return;
            int changed = 0, total = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { AudioRoot }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!(AssetImporter.GetAtPath(path) is AudioImporter imp)) continue;
                total++;
                bool voice = path.Contains("/voice/");
                bool loop = path.Contains("engine_") || path.Contains("ambience") || path.Contains("_loop") || path.Contains("road_noise");
                var want = new AudioImporterSampleSettings
                {
                    loadType = voice ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad,
                    compressionFormat = AudioCompressionFormat.Vorbis,
                    quality = voice ? 0.45f : loop ? 0.75f : 0.6f,
                    sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate,
                    preloadAudioData = !voice,
                };
                var have = imp.defaultSampleSettings;
                if (have.compressionFormat == want.compressionFormat && have.loadType == want.loadType && Mathf.Approximately(have.quality, want.quality)
                    && imp.forceToMono && imp.loadInBackground == voice) continue;
                imp.defaultSampleSettings = want;
                imp.forceToMono = true;
                imp.loadInBackground = voice;
                imp.SaveAndReimport();
                changed++;
            }
            Debug.Log($"[LToLocal] Audio compression: {changed} of {total} clips updated.");
        }
    }
}
