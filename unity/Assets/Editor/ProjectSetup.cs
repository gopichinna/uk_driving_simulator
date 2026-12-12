#nullable enable
using System.Collections.Generic;
using System.IO;
using LToLocal.Game;
using LToLocal.Sim;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace LToLocal.EditorTools
{
    /// <summary>
    /// Reproducible project setup, runnable from the menu or from the command line:
    ///   Unity -batchmode -projectPath unity -executeMethod LToLocal.EditorTools.ProjectSetup.SetupAll -quit
    ///   Unity -batchmode -projectPath unity -buildTarget Android -executeMethod LToLocal.EditorTools.ProjectSetup.BuildAndroid -quit
    /// Every scene is generated from code, so the scenes never drift from the simulation's geometry.
    /// </summary>
    public static partial class ProjectSetup
    {
        private const string SettingsDir = "Assets/Settings";
        private const string MaterialsDir = "Assets/Materials";
        private const string GeneratedDir = "Assets/Generated";
        public const string TwoLaneRoundaboutScene = "Assets/Scenes/TwoLaneRoundabout.unity";
        public const string RoundaboutScene = "Assets/Scenes/Roundabout.unity";
        public const string DualCarriagewayScene = "Assets/Scenes/DualCarriageway.unity";
        public const string ApkPath = "Builds/Android/LToLocal.apk";

        /// <summary>Build order = order of the "Course" button. The first one opens when the app starts.</summary>
        private static readonly string[] Scenes = { TownScene, WolverhamptonScene, TestAreaScene, MotorwayScene, TwoLaneRoundaboutScene, RoundaboutScene, DualCarriagewayScene, SuburbScene, RuralScene, RingRoadScene, CoventryScene, QueslettScene };

        [MenuItem("L to Local/Setup Project (player settings, URP, all scenes)")]
        public static void SetupAll()
        {
            CopyContent();
            ConfigurePlayer();
            ConfigureUrp();
            BuildDualCarriagewayScene();
            BuildRoundaboutScene();
            BuildTwoLaneRoundaboutScene();
            BuildTownScene();
            BuildWolverhamptonScene();
            BuildTestAreaScene();
            BuildMotorwayScene();
            BuildSuburbScene();
            BuildRuralScene();
            BuildRingRoadScene();
            BuildCoventryScene();
            BuildQueslettScene();
            if (File.Exists("Assets/Scenes/HelloCar.unity")) AssetDatabase.DeleteAsset("Assets/Scenes/HelloCar.unity");
            var list = new List<EditorBuildSettingsScene>();
            foreach (var s in Scenes) list.Add(new EditorBuildSettingsScene(s, true));
            EditorBuildSettings.scenes = list.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("[LToLocal] Setup complete.");
        }

        /// <summary>Rebuilds only the Town scene (faster than <see cref="SetupAll"/> when only that map changed).</summary>
        public static void SetupTownOnly()
        {
            CopyContent();
            BuildTownScene();
            AssetDatabase.SaveAssets();
            Debug.Log("[LToLocal] Town scene rebuilt.");
        }

        /// <summary>Rebuilds only the country-roads scene.</summary>
        public static void SetupRuralOnly()
        {
            CopyContent();
            BuildRuralScene();
            AssetDatabase.SaveAssets();
            Debug.Log("[LToLocal] Rural scene rebuilt.");
        }

        [MenuItem("L to Local/Build Android APK")]
        public static void BuildAndroid()
        {
            CopyContent();
            ConfigureAppIcon();
            PlayerSettings.Android.optimizedFramePacing = true;   // even frame pacing on 90 and 120 Hz phones (uneven pacing shows as stutter on moving cars)
            EditorUserBuildSettings.buildAppBundle = false;
            Directory.CreateDirectory(Path.GetDirectoryName(ApkPath)!);
            var options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = ApkPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.Development,
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[LToLocal] Android build: {report.summary.result}, {report.summary.totalSize / (1024 * 1024)} MB, {report.summary.totalErrors} errors");
            if (Application.isBatchMode && report.summary.result != BuildResult.Succeeded)
                EditorApplication.Exit(1);
        }

        /// <summary>
        /// Copies the content files the app reads at runtime (owned by the content pipeline, see docs/08) into
        /// Resources, so builds always ship the current text and test marking.
        /// </summary>
        /// <summary>City packs that exist as data but are not part of the app (the first release teaches with the maps below; more maps add size, not teaching).</summary>
        private static readonly System.Collections.Generic.HashSet<string> NotInTheApp = new System.Collections.Generic.HashSet<string> { "birmingham-centre", "leeds-centre" };

        private static void CopyContent()
        {
            const string dest = "Assets/Resources/Content";
            Directory.CreateDirectory(dest);
            var files = new (string from, string to)[]
            {
                ("../content/countries/gb/strings/en/ui.json", "ui.json"),
                ("../content/countries/gb/strings/en/rules.json", "rules.json"),
                ("../content/countries/gb/strings/en/explainers.json", "explainers.json"),
                ("../content/countries/gb/strings/en/rule_topics.json", "rule_topics.json"),
                ("../content/countries/gb/strings/en/help.json", "help.json"),
                ("../content/countries/gb/strings/en/flashcards.json", "flashcards.json"),
                ("../content/countries/gb/sign_drives.json", "sign_drives.json"),
                ("../content/diagrams/rules/manifest.json", "diagrams_manifest.json"),
                ("../content/hazard/guide/hazard_types.json", "hazard_types.json"),
                ("../content/progress/achievements.json", "achievements.json"),
                ("../content/countries/gb/stopping_distances.json", "stopping_distances.json"),
                ("../content/puzzles/who_goes_first.json", "who_goes_first.json"),
                ("../content/countries/gb/sign_order.json", "sign_order.json"),
                ("../content/countries/gb/glossary.json", "glossary.json"),   // optional until the content exists
                ("../content/audio/voice/en/manifest.json", "voice_manifest.json"),   // the words of every voice line, for subtitles
                ("../content/virtual_test/test_centre_starts.json", "test_centre_starts.json"),
                ("../content/progress/daily_plan_days.json", "daily_plan_days.json"),
                ("../content/virtual_test/feedback_templates.json", "feedback_templates.json"),
                ("../content/countries/gb/fault_to_study.json", "fault_to_study.json"),
                ("../content/countries/gb/hc_rules.json", "hc_rules.json"),
                ("../content/countries/gb/strings/en/knowledge_cards.json", "knowledge_cards.json"),
                ("../content/countries/gb/strings/en/credits.json", "credits.json"),
                ("../docs/CHANGELOG.md", "changelog.txt"),
                ("../content/countries/gb/strings/en/judging.json", "judging.json"),
                ("../content/countries/gb/test_marking.yaml", "test_marking.txt"),
                ("../content/cities/wolverhampton/roadpack.json", "wolverhampton_roadpack.json"),
                ("../content/cities/wolverhampton/pois.json", "wolverhampton_pois.json"),
                ("../content/cities/wolverhampton/pedestrians.json", "wolverhampton_pedestrians.json"),
                ("../content/cities/wolverhampton-test-area/pedestrians.json", "wolverhampton_test_area_pedestrians.json"),
                ("../content/cities/wolverhampton-test-area/roadpack.json", "wolverhampton_test_area_roadpack.json"),
                ("../content/cities/wolverhampton-test-area/pois.json", "wolverhampton_test_area_pois.json"),
                ("../content/cities/wolverhampton/warning_signs.json", "wolverhampton_warning_signs.json"),
                ("../content/cities/wolverhampton-test-area/warning_signs.json", "wolverhampton_test_area_warning_signs.json"),
                ("../content/cities/m54-j2/roadpack.json", "m54_j2_roadpack.json"),
                ("../content/cities/m54-j2/pois.json", "m54_j2_pois.json"),
                ("../content/cities/coventry/zebra_crossings.json", "coventry_zebra_crossings.json"),
                ("../content/cities/m54-j2/zebra_crossings.json", "m54_j2_zebra_crossings.json"),
                ("../content/cities/queslett_roundabout/zebra_crossings.json", "queslett_roundabout_zebra_crossings.json"),
                ("../content/cities/ring_road_practice/zebra_crossings.json", "ring_road_practice_zebra_crossings.json"),
                ("../content/cities/rural_practice/zebra_crossings.json", "rural_practice_zebra_crossings.json"),
                ("../content/cities/suburb_practice/zebra_crossings.json", "suburb_practice_zebra_crossings.json"),
                ("../content/cities/wolverhampton/zebra_crossings.json", "wolverhampton_zebra_crossings.json"),
                ("../content/cities/wolverhampton-test-area/zebra_crossings.json", "wolverhampton_test_area_zebra_crossings.json"),
                ("../content/cities/coventry/signalled_crossings.json", "coventry_signalled_crossings.json"),
                ("../content/cities/m54-j2/signalled_crossings.json", "m54_j2_signalled_crossings.json"),
                ("../content/cities/queslett_roundabout/signalled_crossings.json", "queslett_roundabout_signalled_crossings.json"),
                ("../content/cities/ring_road_practice/signalled_crossings.json", "ring_road_practice_signalled_crossings.json"),
                ("../content/cities/rural_practice/signalled_crossings.json", "rural_practice_signalled_crossings.json"),
                ("../content/cities/suburb_practice/signalled_crossings.json", "suburb_practice_signalled_crossings.json"),
                ("../content/cities/wolverhampton/signalled_crossings.json", "wolverhampton_signalled_crossings.json"),
                ("../content/cities/wolverhampton-test-area/signalled_crossings.json", "wolverhampton_test_area_signalled_crossings.json"),
                ("../content/cities/coventry/cycle_lanes.json", "coventry_cycle_lanes.json"),
                ("../content/cities/m54-j2/cycle_lanes.json", "m54_j2_cycle_lanes.json"),
                ("../content/cities/queslett_roundabout/cycle_lanes.json", "queslett_roundabout_cycle_lanes.json"),
                ("../content/cities/ring_road_practice/cycle_lanes.json", "ring_road_practice_cycle_lanes.json"),
                ("../content/cities/rural_practice/cycle_lanes.json", "rural_practice_cycle_lanes.json"),
                ("../content/cities/suburb_practice/cycle_lanes.json", "suburb_practice_cycle_lanes.json"),
                ("../content/cities/wolverhampton/cycle_lanes.json", "wolverhampton_cycle_lanes.json"),
                ("../content/cities/wolverhampton-test-area/cycle_lanes.json", "wolverhampton_test_area_cycle_lanes.json"),
                ("../content/cities/coventry/bus_lanes.json", "coventry_bus_lanes.json"),
                ("../content/cities/m54-j2/bus_lanes.json", "m54_j2_bus_lanes.json"),
                ("../content/cities/queslett_roundabout/bus_lanes.json", "queslett_roundabout_bus_lanes.json"),
                ("../content/cities/ring_road_practice/bus_lanes.json", "ring_road_practice_bus_lanes.json"),
                ("../content/cities/rural_practice/bus_lanes.json", "rural_practice_bus_lanes.json"),
                ("../content/cities/suburb_practice/bus_lanes.json", "suburb_practice_bus_lanes.json"),
                ("../content/cities/wolverhampton/bus_lanes.json", "wolverhampton_bus_lanes.json"),
                ("../content/cities/wolverhampton-test-area/bus_lanes.json", "wolverhampton_test_area_bus_lanes.json"),
                ("../content/cities/coventry/dual_carriageways.json", "coventry_dual_carriageways.json"),
                ("../content/cities/m54-j2/dual_carriageways.json", "m54_j2_dual_carriageways.json"),
                ("../content/cities/queslett_roundabout/dual_carriageways.json", "queslett_roundabout_dual_carriageways.json"),
                ("../content/cities/ring_road_practice/dual_carriageways.json", "ring_road_practice_dual_carriageways.json"),
                ("../content/cities/rural_practice/dual_carriageways.json", "rural_practice_dual_carriageways.json"),
                ("../content/cities/suburb_practice/dual_carriageways.json", "suburb_practice_dual_carriageways.json"),
                ("../content/cities/wolverhampton/dual_carriageways.json", "wolverhampton_dual_carriageways.json"),
                ("../content/cities/wolverhampton-test-area/dual_carriageways.json", "wolverhampton_test_area_dual_carriageways.json"),
                ("../content/cities/coventry/mini_roundabouts.json", "coventry_mini_roundabouts.json"),
                ("../content/cities/m54-j2/mini_roundabouts.json", "m54_j2_mini_roundabouts.json"),
                ("../content/cities/queslett_roundabout/mini_roundabouts.json", "queslett_roundabout_mini_roundabouts.json"),
                ("../content/cities/ring_road_practice/mini_roundabouts.json", "ring_road_practice_mini_roundabouts.json"),
                ("../content/cities/rural_practice/mini_roundabouts.json", "rural_practice_mini_roundabouts.json"),
                ("../content/cities/suburb_practice/mini_roundabouts.json", "suburb_practice_mini_roundabouts.json"),
                ("../content/cities/wolverhampton/mini_roundabouts.json", "wolverhampton_mini_roundabouts.json"),
                ("../content/cities/wolverhampton-test-area/mini_roundabouts.json", "wolverhampton_test_area_mini_roundabouts.json"),
                ("../content/cities/coventry/roundabout_lanes.json", "coventry_roundabout_lanes.json"),
                ("../content/cities/m54-j2/roundabout_lanes.json", "m54_j2_roundabout_lanes.json"),
                ("../content/cities/queslett_roundabout/roundabout_lanes.json", "queslett_roundabout_roundabout_lanes.json"),
                ("../content/cities/ring_road_practice/roundabout_lanes.json", "ring_road_practice_roundabout_lanes.json"),
                ("../content/cities/rural_practice/roundabout_lanes.json", "rural_practice_roundabout_lanes.json"),
                ("../content/cities/suburb_practice/roundabout_lanes.json", "suburb_practice_roundabout_lanes.json"),
                ("../content/cities/wolverhampton/roundabout_lanes.json", "wolverhampton_roundabout_lanes.json"),
                ("../content/cities/wolverhampton-test-area/roundabout_lanes.json", "wolverhampton_test_area_roundabout_lanes.json"),
                ("../content/cities/suburb_practice/roadpack.json", "suburb_practice_roadpack.json"),
                ("../content/cities/suburb_practice/pois.json", "suburb_practice_pois.json"),
                ("../content/cities/suburb_practice/warning_signs.json", "suburb_practice_warning_signs.json"),
                ("../content/cities/suburb_practice/pedestrian_routes.json", "suburb_practice_pedestrians.json"),
                ("../content/cities/rural_practice/roadpack.json", "rural_practice_roadpack.json"),
                ("../content/cities/rural_practice/pois.json", "rural_practice_pois.json"),
                ("../content/cities/rural_practice/warning_signs.json", "rural_practice_warning_signs.json"),
                ("../content/cities/rural_practice/pedestrian_routes.json", "rural_practice_pedestrians.json"),
                ("../content/cities/ring_road_practice/roadpack.json", "ring_road_practice_roadpack.json"),
                ("../content/cities/ring_road_practice/pois.json", "ring_road_practice_pois.json"),
                ("../content/cities/ring_road_practice/warning_signs.json", "ring_road_practice_warning_signs.json"),
                ("../content/cities/ring_road_practice/pedestrian_routes.json", "ring_road_practice_pedestrians.json"),
                ("../content/cities/coventry/roadpack.json", "coventry_roadpack.json"),
                ("../content/cities/coventry/pois.json", "coventry_pois.json"),
                ("../content/cities/coventry/warning_signs.json", "coventry_warning_signs.json"),
                ("../content/cities/coventry/pedestrian_routes.json", "coventry_pedestrians.json"),
                ("../content/cities/queslett_roundabout/roadpack.json", "queslett_roundabout_roadpack.json"),
                ("../content/cities/queslett_roundabout/pois.json", "queslett_roundabout_pois.json"),
                ("../content/cities/queslett_roundabout/warning_signs.json", "queslett_roundabout_warning_signs.json"),
                ("../content/cities/queslett_roundabout/pedestrian_routes.json", "queslett_roundabout_pedestrians.json"),
                ("../content/lessons/gb/progression.json", "progression.json"),
                ("../content/lessons/gb/rule_index.json", "rule_index.json"),
            };
            Directory.CreateDirectory(dest + "/revision");
            foreach (var md in Directory.GetFiles("../content/revision", "*.md")) // the short revision sheets, one per topic
                File.Copy(md, $"{dest}/revision/{Path.GetFileNameWithoutExtension(md)}.txt", true);
            // Every city pack's runtime files, not only those listed above (a new pack needs no edit here).
            var all = new System.Collections.Generic.List<(string from, string to)>(files);
            foreach (var dir in Directory.GetDirectories("../content/cities"))
            {
                string pack = Path.GetFileName(dir), prefix = pack.Replace('-', '_');
                if (NotInTheApp.Contains(pack)) continue;   // data kept in the repo, but not shipped: see docs/specs/product-focus-plan.md
                foreach (var (name, target) in new[] { ("roadpack.json", "roadpack.json"), ("pois.json", "pois.json"), ("pedestrian_routes.json", "pedestrians.json"), ("warning_signs.json", "warning_signs.json"),
                    ("zebra_crossings.json", "zebra_crossings.json"), ("signalled_crossings.json", "signalled_crossings.json"), ("cycle_lanes.json", "cycle_lanes.json"), ("bus_lanes.json", "bus_lanes.json"),
                    ("dual_carriageways.json", "dual_carriageways.json"), ("mini_roundabouts.json", "mini_roundabouts.json"), ("roundabout_lanes.json", "roundabout_lanes.json"), ("speed_signs.json", "speed_signs.json") })
                {
                    string to = $"{prefix}_{target}";
                    if (File.Exists(Path.Combine(dir, name)) && !all.Exists(x => x.to == to)) all.Add((Path.Combine(dir, name).Replace('\\', '/'), to));
                }
            }
            foreach (var (from, to) in all)
            {
                if (!File.Exists(from)) { Debug.Log($"[LToLocal] Optional content file not present: {from}"); continue; }
                File.Copy(from, $"{dest}/{to}", overwrite: true);
            }
            // Lessons (numbered files only), their scenarios and quizzes, and the learn-card diagrams.
            CopyDir("../content/lessons/gb", $"{dest}/lessons", "*.json", f => char.IsDigit(Path.GetFileName(f)[0]));
            CopyDir("../content/scenarios/gb", $"{dest}/scenarios", "*.json", _ => true);
            CopyDir("../content/lessons/gb/quiz", $"{dest}/quiz", "*.json", _ => true);
            CopyDir("../content/quizzes/gb/tests", $"{dest}/theory", "set-*.json", _ => true); // mock theory test sets
            CopyDir("../content/theory", $"{dest}/theory_topics", "*.json", _ => true);        // short tests by topic
            CopyDir("../content/hazard", $"{dest}/hazard", "*.json", _ => true);
            CopyDir("../content/hazard/guide", $"{dest}/hazard_tut", "tut_*.json", _ => true);                 // the guide's short example clips
            CopyDir("../content/hazard/guide/diagrams", $"{dest}/hazard_guide", "*.png", _ => true);            // pictures for the guide cards
            CopyDir("../content/virtual_test/routes", $"{dest}/routes", "*.json", _ => true);       // mock driving test routes
            CopyDir("../content/ui/icons/car", $"{dest}/icons_car", "*.png", _ => true);
            CopyDir("../content/ui/icons/achievements", $"{dest}/icons_ach", "*.png", _ => true);           // achievement badges                 // the dashboard control icons
            CopyDir("../content/diagrams/rules", $"{dest}/diagrams", "*.png", _ => true);               // rule pictures for the Highway Code screens
            CopyDir("../content/virtual_test/diagrams", $"{dest}/smtm", "*.png", _ => true);         // pictures for the show me, tell me answers                // hazard awareness clips
            Directory.CreateDirectory(dest);
            foreach (var (src, name) in new[] { ("../content/virtual_test/show_me_tell_me.json", "show_me_tell_me.json"), ("../content/virtual_test/examiner.json", "examiner.json"), ("../content/coach/prompts.json", "coach_prompts.json") })
                if (File.Exists(src)) File.Copy(src, $"{dest}/{name}", true);
            CopySigns($"{dest}/signs");                                                         // sign pictures for the signs screens and picture questions
            CopyDir("../content/lessons/gb/diagrams", $"{dest}/diagrams", "*.png", f => !Path.GetFileName(f).StartsWith("_"));
            // Audio arrives as Ogg Opus, which Unity can't import (it only reads Ogg Vorbis), so convert to WAV;
            // Unity then compresses it for each platform. The synthetic engine loop isn't shipped.
            ConvertAudioDir("../content/audio/sfx", $"{dest}/audio/sfx", _ => true); // free CC0 recordings (owner chose free sounds only)
            ConvertAudioDir("../content/audio/voice/en", $"{dest}/audio/voice", _ => true);
            AssetDatabase.Refresh();
            ApplyAudioCompression();
        }

        private static void ConvertAudioDir(string from, string to, System.Func<string, bool> keep)
        {
            if (!Directory.Exists(from)) return;
            if (Directory.Exists(to)) foreach (var old in Directory.GetFiles(to)) File.Delete(old);
            Directory.CreateDirectory(to);
            string ffmpeg = File.Exists("/opt/homebrew/bin/ffmpeg") ? "/opt/homebrew/bin/ffmpeg" : File.Exists("/usr/local/bin/ffmpeg") ? "/usr/local/bin/ffmpeg" : "ffmpeg";
            int ok = 0, failed = 0;
            foreach (var f in Directory.GetFiles(from))
            {
                if (!keep(f)) continue;
                string outPath = Path.Combine(to, Path.GetFileNameWithoutExtension(f) + ".wav");
                if (f.EndsWith(".wav")) { File.Copy(f, outPath, overwrite: true); ok++; continue; } // already Unity-friendly
                if (f.EndsWith(".mp3")) { File.Copy(f, Path.ChangeExtension(outPath, ".mp3"), overwrite: true); ok++; continue; } // Unity imports MP3 directly
                if (!f.EndsWith(".ogg")) continue;
                var psi = new System.Diagnostics.ProcessStartInfo(ffmpeg, $"-y -loglevel error -i \"{Path.GetFullPath(f)}\" -ar 44100 -ac 1 -c:a pcm_s16le \"{Path.GetFullPath(outPath)}\"")
                { UseShellExecute = false, RedirectStandardError = true, CreateNoWindow = true };
                try
                {
                    using var p = System.Diagnostics.Process.Start(psi);
                    p.WaitForExit(20000);
                    if (p.ExitCode == 0 && File.Exists(outPath)) ok++; else failed++;
                }
                catch (System.Exception e) { failed++; Debug.LogWarning($"[LToLocal] ffmpeg not available ({e.Message}); audio skipped."); break; }
            }
            Debug.Log($"[LToLocal] Audio converted to WAV: {ok} ok, {failed} failed ({from}).");
        }

        /// <summary>The sign pictures (JPG and PNG; the SVG sources stay in the repo) from content/countries/gb/signs, and the catalogue and groups.</summary>
        private static void CopySigns(string to)
        {
            const string from = "../content/countries/gb/signs";
            if (!Directory.Exists(from)) return;
            if (Directory.Exists(to)) foreach (var old in Directory.GetFiles(to)) File.Delete(old);
            Directory.CreateDirectory(to);
            var keys = new System.Text.StringBuilder("{");
            using (var md5 = System.Security.Cryptography.MD5.Create())
                foreach (var f in Directory.GetFiles(from))
                {
                    string ext = Path.GetExtension(f).ToLowerInvariant();
                    if (ext != ".png" && ext != ".jpg" && ext != ".jpeg") continue;
                    File.Copy(f, Path.Combine(to, Path.GetFileName(f)), true);
                    // A fingerprint of each picture: signs that share one picture are never offered together in a quiz question.
                    keys.Append(keys.Length > 1 ? "," : "").Append('"').Append(Path.GetFileName(f)).Append("\":\"").Append(System.BitConverter.ToString(md5.ComputeHash(File.ReadAllBytes(f))).Replace("-", "")).Append('"');
                }
            File.WriteAllText("Assets/Resources/Content/sign_image_keys.json", keys.Append('}').ToString());
            foreach (var name in new[] { "signs.json", "sign_groups.json" })
            {
                string src = Path.Combine("../content/countries/gb", name);
                if (File.Exists(src)) File.Copy(src, $"Assets/Resources/Content/{Path.GetFileNameWithoutExtension(name)}.json", true);
            }
        }

        private static void CopyDir(string from, string to, string pattern, System.Func<string, bool> keep)
        {
            if (!Directory.Exists(from)) { Debug.LogWarning($"[LToLocal] Content folder missing: {from}"); return; }
            if (Directory.Exists(to)) foreach (var old in Directory.GetFiles(to)) File.Delete(old);
            Directory.CreateDirectory(to);
            foreach (var f in Directory.GetFiles(from, pattern))
                if (keep(f)) File.Copy(f, Path.Combine(to, Path.GetFileName(f)), overwrite: true);
        }

        // =====================================================================
        // Project settings
        // =====================================================================

        private static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "L to Local";
            PlayerSettings.productName = "L to Local";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.ltolocal.app");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.ltolocal.app");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        }

        private static void ConfigureUrp()
        {
            Directory.CreateDirectory(SettingsDir);
            string assetPath = $"{SettingsDir}/URP_Mobile.asset";
            var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(assetPath);
            if (urp == null)
            {
                var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, $"{SettingsDir}/URP_Mobile_Renderer.asset");
                urp = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(urp, assetPath);
            }

            urp.renderScale = 1f;
            urp.msaaSampleCount = 2;
            urp.shadowDistance = 60f;
            EditorUtility.SetDirty(urp);

            GraphicsSettings.defaultRenderPipeline = urp;
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = urp;
            }
        }

        // =====================================================================
        // Shared building blocks
        // =====================================================================

        private static Material Mat(string name, Color color)
        {
            Directory.CreateDirectory(MaterialsDir);
            string path = $"{MaterialsDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", 0.1f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, Vector3? euler = null)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>()); // simulation does its own maths; no PhysX
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (euler.HasValue) go.transform.localEulerAngles = euler.Value;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        private sealed class Palette
        {
            public Material Grass = null!, Verge = null!, Road = null!, White = null!, Barrier = null!, Trunk = null!, Leaves = null!,
                Kerb = null!, SignBlue = null!, SignRed = null!, Pole = null!;
            public Material[] Buildings = null!;
            public CarParts Parts = null!;
            public Material[] CarColours = null!;
            public Material PlayerBlue = null!;

            /// <summary>Glossy paint and glass: a higher smoothness than the flat world materials.</summary>
            public Palette WithShine()
            {
                foreach (var c in CarColours) c.SetFloat("_Smoothness", 0.6f);
                PlayerBlue.SetFloat("_Smoothness", 0.6f);
                Parts.Glass.SetFloat("_Smoothness", 0.85f);
                return this;
            }

            public static Palette Create() => new Palette
            {
                Grass = Mat("Grass", new Color(0.55f, 0.75f, 0.42f)),
                Verge = Mat("Verge", new Color(0.47f, 0.66f, 0.36f)),
                Road = Mat("Road", new Color(0.36f, 0.37f, 0.40f)),
                White = Mat("LineWhite", new Color(0.95f, 0.95f, 0.95f)),
                Barrier = Mat("Barrier", new Color(0.72f, 0.74f, 0.76f)),
                Kerb = Mat("Kerb", new Color(0.80f, 0.80f, 0.78f)),
                Trunk = Mat("Trunk", new Color(0.48f, 0.35f, 0.23f)),
                Leaves = Mat("Leaves", new Color(0.37f, 0.60f, 0.27f)),
                SignBlue = Mat("SignBlue", new Color(0.10f, 0.35f, 0.75f)),
                SignRed = Mat("SignRed", new Color(0.80f, 0.12f, 0.12f)),
                Pole = Mat("Pole", new Color(0.45f, 0.46f, 0.48f)),
                Buildings = new[]
                {
                    Mat("BuildingSand", new Color(0.85f, 0.78f, 0.65f)),
                    Mat("BuildingBrick", new Color(0.64f, 0.36f, 0.29f)),
                    Mat("BuildingGrey", new Color(0.81f, 0.84f, 0.87f)),
                    Mat("BuildingCream", new Color(0.93f, 0.90f, 0.82f)),
                },
                Parts = new CarParts
                {
                    Glass = Mat("Glass", new Color(0.16f, 0.18f, 0.23f)),
                    Tyre = Mat("Tyre", new Color(0.08f, 0.08f, 0.08f)),
                    PlateYellow = Mat("PlateYellow", new Color(0.97f, 0.83f, 0.09f)),
                    PlateWhite = Mat("PlateWhite", new Color(0.96f, 0.96f, 0.96f)),
                    TailLight = Mat("LightRed", new Color(0.89f, 0.23f, 0.23f)),
                    HeadLight = Mat("HeadLight", new Color(1f, 0.97f, 0.85f)),
                    Indicator = Mat("IndicatorAmber", new Color(1f, 0.62f, 0.05f)),
                    MirrorHousing = Mat("MirrorHousing", new Color(0.12f, 0.12f, 0.14f)),
                },
                CarColours = new[]
                {
                    Mat("CarRed", new Color(0.84f, 0.27f, 0.27f)),
                    Mat("CarSilver", new Color(0.76f, 0.78f, 0.80f)),
                    Mat("CarBlack", new Color(0.15f, 0.16f, 0.18f)),
                    Mat("CarWhite", new Color(0.93f, 0.93f, 0.93f)),
                    Mat("CarGreen", new Color(0.22f, 0.50f, 0.36f)),
                    Mat("CarYellow", new Color(0.93f, 0.75f, 0.20f)),
                },
                PlayerBlue = Mat("CarBlue", new Color(0.18f, 0.44f, 0.87f)),
            }.WithShine();
        }

        private sealed class CarParts
        {
            public Material Glass = null!, Tyre = null!, PlateYellow = null!, PlateWhite = null!,
                TailLight = null!, HeadLight = null!, Indicator = null!, MirrorHousing = null!;
        }

        /// <summary>
        /// Lighting, camera, the player's car, the traffic pool and the Game object with the shared components.
        /// The caller adds the course component and wires <c>trafficView</c>.
        /// </summary>
        private static (GameObject game, TrafficView trafficView) BuildCommon(Palette m, Vector3 carStart, float carYawDeg)
        {
            var light = GameObject.Find("Directional Light");
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            AddSkyDome();
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 150f;
            RenderSettings.fogEndDistance = 650f;
            RenderSettings.fogColor = new Color(0.80f, 0.89f, 0.98f);

            var cam = Camera.main!;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.80f, 0.89f, 0.98f);
            cam.fieldOfView = 60f;
            cam.farClipPlane = 700f;

            var car = BuildCar("Car", null, m.PlayerBlue, m.Parts, withMirrors: true).transform;
            car.SetPositionAndRotation(carStart, Quaternion.Euler(0, carYawDeg, 0));
            BuildInterior(car, Mat("InteriorDark", new Color(0.26f, 0.27f, 0.30f)), Mat("InteriorTrim", new Color(0.45f, 0.46f, 0.49f)));
            cam.transform.position = car.TransformPoint(new Vector3(0, 3.2f, -7.5f));

            var traffic = new GameObject("Traffic");
            for (int colour = 0; colour < m.CarColours.Length; colour++)
                for (int i = 0; i < 4; i++)
                    BuildCar($"TrafficCar{i}_c{colour}", traffic.transform, m.CarColours[colour], m.Parts, withMirrors: true);
            var jerseys = new[] { Mat("JerseyOrange", new Color(1f, 0.5f, 0.1f)), Mat("JerseyYellow", new Color(0.95f, 0.9f, 0.2f)), Mat("JerseyPink", new Color(0.9f, 0.3f, 0.6f)) };
            for (int i = 0; i < 6; i++)
                BuildCyclist($"Cyclist{i}", traffic.transform, jerseys[i % jerseys.Length], m);
            for (int i = 0; i < 4; i++) BuildHorse($"Horse{i}", traffic.transform, jerseys[i % jerseys.Length], m);
            var trafficView = traffic.AddComponent<TrafficView>();

            var game = new GameObject("Game");
            game.AddComponent<TouchControls>();
            var mirrors = game.AddComponent<MirrorRig>();
            mirrors.car = car;
            var feedback = game.AddComponent<FeedbackView>();
            var drive = game.AddComponent<DriveGame>();
            drive.car = car;
            drive.chaseCamera = cam;
            drive.mirrors = mirrors;
            drive.feedback = feedback;
            drive.playerIndicatorLeft = FindChildren(car, "IndL");
            drive.playerIndicatorRight = FindChildren(car, "IndR");
            return (game, trafficView);
        }

        /// <summary>Low-poly placeholder car, forward = +Z. UK plates: white front, yellow rear.</summary>
        private static GameObject BuildCar(string name, Transform? parent, Material paint, CarParts m, bool withMirrors)
        {
            var root = new GameObject(name);
            if (parent != null) root.transform.SetParent(parent, false);
            var t = root.transform;
            AddMeshPart(t, "Body", CarShellMesh(), new[] { paint });
            AddMeshPart(t, "Cabin", CarCabinMesh(), new[] { m.Glass, paint });   // glass all round, a painted roof
            Prim(PrimitiveType.Cube, "Grille", t, new Vector3(0, 0.46f, 2.06f), new Vector3(0.8f, 0.12f, 0.02f), m.MirrorHousing);
            Prim(PrimitiveType.Cube, "RearPlate", t, new Vector3(0, 0.55f, -2.1f), new Vector3(0.5f, 0.12f, 0.02f), m.PlateYellow);
            Prim(PrimitiveType.Cube, "FrontPlate", t, new Vector3(0, 0.34f, 2.1f), new Vector3(0.5f, 0.12f, 0.02f), m.PlateWhite);
            Prim(PrimitiveType.Cube, "TailLightL", t, new Vector3(-0.66f, 0.68f, -2.07f), new Vector3(0.3f, 0.12f, 0.03f), m.TailLight);
            Prim(PrimitiveType.Cube, "TailLightR", t, new Vector3(0.66f, 0.68f, -2.07f), new Vector3(0.3f, 0.12f, 0.03f), m.TailLight);
            Prim(PrimitiveType.Cube, "HeadLightL", t, new Vector3(-0.58f, 0.52f, 2.0f), new Vector3(0.3f, 0.1f, 0.03f), m.HeadLight);
            Prim(PrimitiveType.Cube, "HeadLightR", t, new Vector3(0.58f, 0.52f, 2.0f), new Vector3(0.3f, 0.1f, 0.03f), m.HeadLight);
            foreach (var (side, x) in new[] { ("L", -1f), ("R", 1f) })
            {
                Prim(PrimitiveType.Cube, $"Ind{side}Rear", t, new Vector3(x * 0.8f, 0.7f, -2.03f), new Vector3(0.14f, 0.12f, 0.03f), m.Indicator).SetActive(false);
                Prim(PrimitiveType.Cube, $"Ind{side}Front", t, new Vector3(x * 0.72f, 0.5f, 2.0f), new Vector3(0.14f, 0.1f, 0.03f), m.Indicator).SetActive(false);
                Prim(PrimitiveType.Cube, $"Ind{side}Side", t, new Vector3(x * 0.91f, 0.75f, 1.5f), new Vector3(0.03f, 0.08f, 0.2f), m.Indicator).SetActive(false);
                if (withMirrors)
                    Prim(PrimitiveType.Cube, $"Mirror{side}", t, new Vector3(x * 1.0f, 0.98f, 0.92f), new Vector3(0.18f, 0.14f, 0.1f), m.MirrorHousing);
            }
            foreach (var (x, z) in new[] { (-0.8f, 1.35f), (0.8f, 1.35f), (-0.8f, -1.35f), (0.8f, -1.35f) })
            {
                Prim(PrimitiveType.Cylinder, "WheelArch", t, new Vector3(x * 1.12f, 0.34f, z), new Vector3(0.78f, 0.01f, 0.78f), m.MirrorHousing, new Vector3(0, 0, 90));
                Prim(PrimitiveType.Cylinder, "Wheel", t, new Vector3(x, 0.34f, z), new Vector3(0.66f, 0.12f, 0.66f), m.Tyre, new Vector3(0, 0, 90));
                Prim(PrimitiveType.Cylinder, "Hub", t, new Vector3(x * 1.16f, 0.34f, z), new Vector3(0.36f, 0.011f, 0.36f), Mat("Hub", new Color(0.72f, 0.74f, 0.78f)), new Vector3(0, 0, 90));
            }
            return root;
        }

        // ---------------- the car body: a smooth shell lofted from cross-sections ----------------

        private static Mesh? s_carShell, s_carCabin;

        private static void AddMeshPart(Transform parent, string name, Mesh mesh, Material[] mats)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterials = mats;
        }

        /// <summary>Lofts a rounded cross-section (a squarish ellipse) along the car: for each station z, the bottom and top heights and the half-width.</summary>
        private static Mesh LoftCar(string name, float[] zs, float[] bottoms, float[] tops, float[] halfWidths, float exponent, bool capEnds, bool roofSubmesh)
        {
            const int ring = 20;
            var v = new List<Vector3>(); var shell = new List<int>(); var roof = new List<int>();
            var centres = new List<Vector3>();
            int n = zs.Length;
            for (int s = 0; s < n; s++)
            {
                float cy = (bottoms[s] + tops[s]) / 2f, hh = (tops[s] - bottoms[s]) / 2f, hw = halfWidths[s];
                centres.Add(new Vector3(0, cy, zs[s]));
                for (int k = 0; k < ring; k++)
                {
                    float th = 2f * Mathf.PI * k / ring, c = Mathf.Cos(th), sn = Mathf.Sin(th);
                    float x = Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), 2f / exponent) * hw, y = Mathf.Sign(sn) * Mathf.Pow(Mathf.Abs(sn), 2f / exponent) * hh;
                    v.Add(new Vector3(x, cy + y, zs[s]));
                }
            }
            void Tri(int a, int b, int c, Vector3 centre)
            {
                Vector3 p0 = v[a], p1 = v[b], p2 = v[c], nrm = Vector3.Cross(p1 - p0, p2 - p0), mid = (p0 + p1 + p2) / 3f - centre;
                if (Vector3.Dot(nrm, mid) > 0) { int tmp = b; b = c; c = tmp; nrm = -nrm; }   // Unity draws clockwise faces
                if (roofSubmesh && nrm.normalized.y > 0.62f) { roof.Add(a); roof.Add(b); roof.Add(c); } else { shell.Add(a); shell.Add(b); shell.Add(c); }
            }
            for (int s = 0; s < n - 1; s++)
                for (int k = 0; k < ring; k++)
                {
                    int a = s * ring + k, b = s * ring + (k + 1) % ring, c = (s + 1) * ring + k, d = (s + 1) * ring + (k + 1) % ring;
                    Vector3 centre = (centres[s] + centres[s + 1]) / 2f;
                    Tri(a, c, b, centre); Tri(b, c, d, centre);
                }
            if (capEnds)
                foreach (int s in new[] { 0, n - 1 })
                {
                    int centreIndex = v.Count; v.Add(centres[s] + new Vector3(0, 0, s == 0 ? -0.04f : 0.04f));
                    for (int k = 0; k < ring; k++) Tri(centreIndex, s * ring + k, s * ring + (k + 1) % ring, centres[s]);
                }
            var mesh = new Mesh { name = name };
            mesh.SetVertices(v);
            mesh.subMeshCount = roofSubmesh ? 2 : 1;
            mesh.SetTriangles(shell, 0);
            if (roofSubmesh) mesh.SetTriangles(roof, 1);
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            Directory.CreateDirectory(GeneratedDir);
            string path = $"{GeneratedDir}/{name}.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static Mesh CarShellMesh() => s_carShell != null ? s_carShell : (s_carShell = LoftCar("CarShell",
            new[] { -2.12f, -2.04f, -1.8f, -1.4f, -0.9f, -0.3f, 0.3f, 0.8f, 1.2f, 1.6f, 1.9f, 2.06f, 2.14f },
            new[] { 0.32f, 0.29f, 0.28f, 0.28f, 0.28f, 0.28f, 0.28f, 0.28f, 0.28f, 0.29f, 0.30f, 0.33f, 0.40f },
            new[] { 0.62f, 0.74f, 0.84f, 0.87f, 0.86f, 0.86f, 0.86f, 0.86f, 0.84f, 0.78f, 0.68f, 0.58f, 0.48f },
            new[] { 0.50f, 0.74f, 0.86f, 0.90f, 0.90f, 0.90f, 0.90f, 0.90f, 0.89f, 0.86f, 0.78f, 0.66f, 0.44f },
            3.2f, true, false));

        private static Mesh CarCabinMesh() => s_carCabin != null ? s_carCabin : (s_carCabin = LoftCar("CarCabin",
            new[] { -1.32f, -1.08f, -0.78f, -0.4f, 0.05f, 0.4f, 0.66f, 0.86f },
            new[] { 0.80f, 0.80f, 0.80f, 0.80f, 0.80f, 0.80f, 0.80f, 0.80f },
            new[] { 0.88f, 1.12f, 1.29f, 1.36f, 1.36f, 1.30f, 1.14f, 0.90f },
            new[] { 0.70f, 0.69f, 0.68f, 0.68f, 0.68f, 0.69f, 0.72f, 0.76f },
            3.0f, true, true));

        /// <summary>Low-poly horse and rider (rider in a hi-vis tabard), forward = +Z, about 2.6 m long.</summary>
        private static void BuildHorse(string name, Transform parent, Material coat, Palette m)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            var brown = Mat("HorseBrown", new Color(0.40f, 0.25f, 0.14f));
            var dark = Mat("HorseDark", new Color(0.12f, 0.09f, 0.07f));
            var hivis = Mat("HiVis", new Color(0.95f, 0.85f, 0.10f));
            Prim(PrimitiveType.Cube, "Body", root, new Vector3(0, 1.15f, 0), new Vector3(0.55f, 0.65f, 1.5f), brown);
            Prim(PrimitiveType.Cube, "Neck", root, new Vector3(0, 1.55f, 0.85f), new Vector3(0.28f, 0.75f, 0.35f), brown, new Vector3(-30, 0, 0));
            Prim(PrimitiveType.Cube, "Head", root, new Vector3(0, 1.8f, 1.25f), new Vector3(0.22f, 0.3f, 0.6f), brown, new Vector3(35, 0, 0));
            Prim(PrimitiveType.Cube, "Mane", root, new Vector3(0, 1.75f, 0.68f), new Vector3(0.08f, 0.6f, 0.2f), dark, new Vector3(-30, 0, 0));
            Prim(PrimitiveType.Cube, "Tail", root, new Vector3(0, 1.0f, -0.88f), new Vector3(0.1f, 0.7f, 0.14f), dark, new Vector3(10, 0, 0));
            foreach (var (x, z) in new[] { (-0.18f, 0.6f), (0.18f, 0.6f), (-0.18f, -0.6f), (0.18f, -0.6f) })
                Prim(PrimitiveType.Cube, "Leg", root, new Vector3(x, 0.45f, z), new Vector3(0.12f, 0.9f, 0.12f), brown);
            Prim(PrimitiveType.Cube, "Saddle", root, new Vector3(0, 1.5f, -0.05f), new Vector3(0.5f, 0.08f, 0.5f), dark);
            Prim(PrimitiveType.Cube, "Rider", root, new Vector3(0, 2.0f, -0.08f), new Vector3(0.4f, 0.65f, 0.28f), hivis);
            Prim(PrimitiveType.Cube, "Legs", root, new Vector3(0, 1.58f, -0.05f), new Vector3(0.52f, 0.3f, 0.3f), m.Parts.Glass);
            Prim(PrimitiveType.Sphere, "Head2", root, new Vector3(0, 2.5f, -0.05f), new Vector3(0.24f, 0.26f, 0.26f), Mat("Skin", new Color(0.85f, 0.65f, 0.55f)));
            Prim(PrimitiveType.Sphere, "Hat", root, new Vector3(0, 2.62f, -0.05f), new Vector3(0.3f, 0.18f, 0.3f), coat);
        }

        /// <summary>Low-poly bicycle and rider, forward = +Z, about 1.8 m long.</summary>
        private static void BuildCyclist(string name, Transform parent, Material jersey, Palette m)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            foreach (float z in new[] { -0.55f, 0.55f })
                Prim(PrimitiveType.Cylinder, "Wheel", root, new Vector3(0, 0.34f, z), new Vector3(0.68f, 0.02f, 0.68f), m.Parts.Tyre, new Vector3(0, 0, 90));
            Prim(PrimitiveType.Cube, "Frame", root, new Vector3(0, 0.6f, 0), new Vector3(0.05f, 0.05f, 1.0f), m.Pole);
            Prim(PrimitiveType.Cube, "Legs", root, new Vector3(0, 0.75f, -0.05f), new Vector3(0.3f, 0.5f, 0.2f), m.Parts.Glass);
            Prim(PrimitiveType.Cube, "Body", root, new Vector3(0, 1.25f, 0.05f), new Vector3(0.4f, 0.55f, 0.3f), jersey, new Vector3(25, 0, 0));
            Prim(PrimitiveType.Sphere, "Helmet", root, new Vector3(0, 1.62f, 0.2f), new Vector3(0.26f, 0.24f, 0.3f), m.White);
            Prim(PrimitiveType.Cube, "RearLight", root, new Vector3(0, 0.75f, -0.62f), new Vector3(0.06f, 0.06f, 0.02f), m.Parts.TailLight);
        }

        /// <summary>Dashboard edge and door lines for the driver's-seat view (a proper interior asset replaces this later).</summary>
        private static void BuildInterior(Transform car, Material dark, Material trim)
        {
            var interior = new GameObject("Interior").transform;
            interior.SetParent(car, false);
            Prim(PrimitiveType.Cube, "Floor", interior, new Vector3(0, 0.93f, -0.45f), new Vector3(1.6f, 0.02f, 2.0f), dark);
            foreach (float side in new[] { -1f, 1f })
                Prim(PrimitiveType.Cube, "DoorTrim", interior, new Vector3(side * 0.76f, 0.96f, -0.35f), new Vector3(0.04f, 0.08f, 2.0f), trim);
            interior.gameObject.SetActive(false);
        }

        private static GameObject[] FindChildren(Transform root, string prefix)
        {
            var list = new List<GameObject>();
            foreach (Transform c in root) if (c.name.StartsWith(prefix)) list.Add(c.gameObject);
            return list.ToArray();
        }

        private static void Tree(Transform parent, Vector3 at, Palette m)
        {
            var rnd = new System.Random((int)(at.x * 31f + at.z * 17f) + 5);
            float s = 0.85f + (float)rnd.NextDouble() * 0.4f;
            var dark = Mat("LeavesDark", new Color(0.18f, 0.40f, 0.18f));
            var light = Mat("LeavesLight", new Color(0.30f, 0.62f, 0.28f));
            Prim(PrimitiveType.Cylinder, "TreeTrunk", parent, at + new Vector3(0, 1.4f * s, 0), new Vector3(0.32f * s, 1.4f * s, 0.32f * s), m.Trunk);
            float a = (float)rnd.NextDouble() * 6.28f;
            Prim(PrimitiveType.Sphere, "TreeTop", parent, at + new Vector3(0, 3.7f * s, 0), new Vector3(3.2f, 2.7f, 3.2f) * s, m.Leaves);
            Prim(PrimitiveType.Sphere, "TreeSide", parent, at + new Vector3(Mathf.Sin(a) * 1.0f * s, 3.1f * s, Mathf.Cos(a) * 1.0f * s), new Vector3(2.5f, 2.2f, 2.5f) * s, dark);
            Prim(PrimitiveType.Sphere, "TreeSide", parent, at + new Vector3(Mathf.Sin(a + 2.5f) * 0.9f * s, 3.4f * s, Mathf.Cos(a + 2.5f) * 0.9f * s), new Vector3(2.2f, 2.0f, 2.2f) * s, dark);
            Prim(PrimitiveType.Sphere, "TreeCrown", parent, at + new Vector3(0.2f * s, 4.7f * s, -0.1f * s), new Vector3(2.2f, 1.8f, 2.2f) * s, light);
        }

        /// <summary>A cloudy sky painted on an upside-down ball around the camera (see <see cref="LToLocal.Game.SkyDome"/>).</summary>
        private static void AddSkyDome()
        {
            var tex = LoadWorldTexture("sky");
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (tex == null || shader == null) return;
            Directory.CreateDirectory(MaterialsDir);
            string matPath = $"{MaterialsDir}/Sky.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null) { mat = new Material(shader); AssetDatabase.CreateAsset(mat, matPath); }
            mat.shader = shader;
            mat.SetTexture("_BaseMap", tex); mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Cull", (float)UnityEngine.Rendering.CullMode.Off);   // both sides: we look at the inside of the ball
            mat.SetFloat("_ZWrite", 0f);
            mat.renderQueue = 1000;
            EditorUtility.SetDirty(mat);
            const int rings = 24, segs = 48;
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tris = new List<int>();
            for (int r = 0; r <= rings; r++)
            {
                float phi = Mathf.PI * r / rings;
                for (int s = 0; s <= segs; s++)
                {
                    float th = 2 * Mathf.PI * s / segs;
                    v.Add(new Vector3(Mathf.Sin(phi) * Mathf.Sin(th), Mathf.Cos(phi), Mathf.Sin(phi) * Mathf.Cos(th)));
                    uv.Add(new Vector2((float)s / segs, 1f - (float)r / rings));
                }
            }
            for (int r = 0; r < rings; r++)
                for (int s = 0; s < segs; s++)
                {
                    int a = r * (segs + 1) + s, b = a + segs + 1;
                    tris.AddRange(new[] { a, a + 1, b, a + 1, b + 1, b });
                }
            var mesh = new Mesh { name = "SkyDome" };
            mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetTriangles(tris, 0); mesh.RecalculateBounds();
            Directory.CreateDirectory(GeneratedDir);
            string meshPath = $"{GeneratedDir}/SkyDome.asset";
            AssetDatabase.DeleteAsset(meshPath);
            AssetDatabase.CreateAsset(mesh, meshPath);
            var go = new GameObject("SkyDome");
            go.transform.localScale = Vector3.one * 300f;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            go.AddComponent<LToLocal.Game.SkyDome>();
        }

        private static void SaveScene(UnityEngine.SceneManagement.Scene scene, string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            ApplyWorldTextures(scene);
            EditorSceneManager.SaveScene(scene, path);
        }

        // =====================================================================
        // Course: dual carriageway
        // =====================================================================

        private static void BuildDualCarriagewayScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var m = Palette.Create();

            // Ours: x -3.65..3.65 (lanes at -1.825 / +1.825). Central reservation: 3.65..6.65. Oncoming: 6.65..13.95.
            const float length = 2200f, midZ = 950f;
            var world = new GameObject("World").transform;
            Prim(PrimitiveType.Plane, "Ground", world, new Vector3(0, 0, midZ), new Vector3(240, 1, 240), m.Grass);
            Prim(PrimitiveType.Cube, "CarriagewayNorth", world, new Vector3(0, 0.01f, midZ), new Vector3(7.3f, 0.02f, length), m.Road);
            Prim(PrimitiveType.Cube, "CarriagewaySouth", world, new Vector3(10.3f, 0.01f, midZ), new Vector3(7.3f, 0.02f, length), m.Road);
            Prim(PrimitiveType.Cube, "CentralReservation", world, new Vector3(5.15f, 0.05f, midZ), new Vector3(3f, 0.1f, length), m.Verge);
            Prim(PrimitiveType.Cube, "Barrier", world, new Vector3(5.15f, 0.45f, midZ), new Vector3(0.12f, 0.35f, length), m.Barrier);
            foreach (float x in new[] { -3.5f, 3.5f, 6.8f, 13.8f })
                Prim(PrimitiveType.Cube, "EdgeLine", world, new Vector3(x, 0.025f, midZ), new Vector3(0.15f, 0.01f, length), m.White);
            var dashes = new GameObject("LaneLines").transform;
            dashes.SetParent(world, false);
            for (float z = midZ - length / 2; z < midZ + length / 2; z += 9f)
            {
                Prim(PrimitiveType.Cube, "LaneDash", dashes, new Vector3(0f, 0.025f, z), new Vector3(0.1f, 0.01f, 3f), m.White);
                Prim(PrimitiveType.Cube, "LaneDash", dashes, new Vector3(10.3f, 0.025f, z), new Vector3(0.1f, 0.01f, 3f), m.White);
            }

            var rng = new System.Random(2026);
            var scenery = new GameObject("Scenery").transform;
            scenery.SetParent(world, false);
            for (float z = -60; z < midZ + length / 2; z += 24f)
            {
                foreach (int side in new[] { -1, 1 })
                {
                    float edge = side < 0 ? -3.65f : 13.95f;
                    if (rng.NextDouble() < 0.6)
                    {
                        float w = 8 + (float)rng.NextDouble() * 10, d = 8 + (float)rng.NextDouble() * 8, h = 6 + (float)rng.NextDouble() * 14;
                        float x = edge + side * (12 + w / 2 + (float)rng.NextDouble() * 8);
                        Prim(PrimitiveType.Cube, "Building", scenery, new Vector3(x, h / 2, z), new Vector3(w, h, d), m.Buildings[rng.Next(m.Buildings.Length)]);
                    }
                    else
                    {
                        Tree(scenery, new Vector3(edge + side * (5 + (float)rng.NextDouble() * 5), 0, z), m);
                    }
                }
            }

            var (game, trafficView) = BuildCommon(m, new Vector3(-1.825f, 0, 0), 0f);
            game.AddComponent<DualCarriagewayCourse>().trafficView = trafficView;
            SaveScene(scene, DualCarriagewayScene);
        }

        // =====================================================================
        // Course: roundabout (built from the same RoundaboutGeometry the simulation uses)
        // =====================================================================

        private static void BuildRoundaboutScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var m = Palette.Create();
            var g = new RoundaboutGeometry(RoundaboutCourse.Centre);
            var world = new GameObject("World").transform;
            float R = (float)g.RingRadius;
            Vector3 C = V(g.Centre, 0);

            Prim(PrimitiveType.Plane, "Ground", world, C, new Vector3(50, 1, 50), m.Grass);

            // Circulatory carriageway and entry/exit lanes: meshes along the lane centrelines.
            AddStrip(world, "Ring", g.Ring.Points, (float)RoundaboutGeometry.RingHalfWidthM * 2 + 0.4f, closed: true, y: 0.012f, m.Road);
            for (int k = 0; k < g.ArmCount; k++)
            {
                AddStrip(world, $"Entry{k}", g.Entry[k].Points, 4.6f, closed: false, y: 0.014f, m.Road);
                AddStrip(world, $"Exit{k}", g.Exit[k].Points, 4.6f, closed: false, y: 0.014f, m.Road);
            }

            // Central island with a kerb ring and a couple of trees
            Prim(PrimitiveType.Cylinder, "IslandKerb", world, C + Vector3.up * 0.05f, new Vector3((R - 2.6f) * 2, 0.05f, (R - 2.6f) * 2), m.Kerb);
            Prim(PrimitiveType.Cylinder, "Island", world, C + Vector3.up * 0.12f, new Vector3((R - 3.0f) * 2, 0.08f, (R - 3.0f) * 2), m.Verge);
            Tree(world, C + new Vector3(2.5f, 0.2f, 1.5f), m);
            Tree(world, C + new Vector3(-2.5f, 0.2f, -2f), m);

            for (int k = 0; k < g.ArmCount; k++)
            {
                float b = (float)RoundaboutGeometry.ArmBearingsDeg[k];
                var arm = new GameObject($"Arm{k}").transform;
                arm.SetParent(world, false);
                arm.SetPositionAndRotation(C, Quaternion.Euler(0, b, 0)); // local +Z points out along the arm
                float start = R + 3.0f, end = (float)g.ArmLength + 10f, mid = (start + end) / 2;

                Prim(PrimitiveType.Cube, "Carriageway", arm, new Vector3(0, 0.01f, mid), new Vector3(7.3f, 0.02f, end - start), m.Road);
                // Edge lines and centre line (dashed), stopping short of the splitter island
                foreach (float x in new[] { -3.5f, 3.5f })
                    Prim(PrimitiveType.Cube, "EdgeLine", arm, new Vector3(x, 0.025f, (R + 9f + end) / 2), new Vector3(0.15f, 0.01f, end - (R + 9f)), m.White);
                for (float z = R + 14f; z < end; z += 9f)
                    Prim(PrimitiveType.Cube, "CentreDash", arm, new Vector3(0, 0.025f, z), new Vector3(0.12f, 0.01f, 3f), m.White);
                // Splitter island between the entry and exit lanes
                Prim(PrimitiveType.Cube, "Splitter", arm, new Vector3(0, 0.08f, R + 7.5f), new Vector3(1.1f, 0.16f, 8f), m.Kerb);

                // Blue "roundabout" sign on the approach's left verge. Inbound traffic drives toward the centre
                // (local -Z), so its left-hand side is local +X.
                Prim(PrimitiveType.Cylinder, "SignPole", arm, new Vector3(5.0f, 1.1f, R + 45f), new Vector3(0.1f, 1.1f, 0.1f), m.Pole);
                Prim(PrimitiveType.Cylinder, "RoundaboutSign", arm, new Vector3(5.0f, 2.5f, R + 44.95f), new Vector3(1.1f, 0.03f, 1.1f), m.SignBlue, new Vector3(90, 0, 0));
            }

            // Give-way markings: double broken white lines across each entry lane
            for (int k = 0; k < g.ArmCount; k++)
            {
                var (p, h) = g.Entry[k].Sample(g.GiveWayS[k]);
                var lines = new GameObject($"GiveWay{k}").transform;
                lines.SetParent(world, false);
                lines.SetPositionAndRotation(V(p, 0.03f), Quaternion.Euler(0, (float)(h * Mathf.Rad2Deg), 0));
                foreach (float dz in new[] { 0f, -0.45f })
                    for (float x = -1.6f; x <= 1.61f; x += 0.8f)
                        Prim(PrimitiveType.Cube, "Dash", lines, new Vector3(x, 0, dz), new Vector3(0.5f, 0.01f, 0.2f), m.White);
            }

            // Buildings and trees in the four quadrants, away from the roads
            var rng = new System.Random(7);
            var scenery = new GameObject("Scenery").transform;
            scenery.SetParent(world, false);
            for (int i = 0; i < 140; i++)
            {
                float x = (float)(rng.NextDouble() * 320 - 160), z = (float)(rng.NextDouble() * 320 - 160);
                if (Mathf.Abs(x) < 16 || Mathf.Abs(z) < 16 || x * x + z * z < 40 * 40) continue; // keep clear of arms and ring
                if (rng.NextDouble() < 0.55)
                {
                    float w = 8 + (float)rng.NextDouble() * 10, d = 8 + (float)rng.NextDouble() * 10, h = 5 + (float)rng.NextDouble() * 12;
                    if (Mathf.Abs(x) - w / 2 < 14 || Mathf.Abs(z) - d / 2 < 14) continue;
                    Prim(PrimitiveType.Cube, "Building", scenery, C + new Vector3(x, h / 2, z), new Vector3(w, h, d), m.Buildings[rng.Next(m.Buildings.Length)]);
                }
                else
                {
                    Tree(scenery, C + new Vector3(x, 0, z), m);
                }
            }

            var (startPos, startHeading) = g.Entry[RoundaboutCourse.StartArm].Sample(25);
            var (game, trafficView) = BuildCommon(m, V(startPos, 0), (float)(startHeading * Mathf.Rad2Deg));
            game.AddComponent<RoundaboutCourse>().trafficView = trafficView;
            SaveScene(scene, RoundaboutScene);
        }

        // =====================================================================
        // Course: two-lane roundabout with lane arrows (built from TwoLaneRoundaboutGeometry)
        // =====================================================================

        private static void BuildTwoLaneRoundaboutScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var m = Palette.Create();
            var g = new TwoLaneRoundaboutGeometry(TwoLaneRoundaboutCourse.Centre);
            var world = new GameObject("World").transform;
            Vector3 C = V(g.Centre, 0);
            const float GW = (float)TwoLaneRoundaboutGeometry.GiveWayDistanceM;

            Prim(PrimitiveType.Plane, "Ground", world, C, new Vector3(50, 1, 50), m.Grass);

            // Circulatory carriageway (two lanes) and lane surfaces
            float ringWidth = (float)(TwoLaneRoundaboutGeometry.OuterEdgeR - TwoLaneRoundaboutGeometry.IslandR) + 0.4f;
            AddStrip(world, "TL_Ring", Circle(g, TwoLaneRoundaboutGeometry.DividerR - 0.05, 160), ringWidth, true, 0.012f, m.Road);
            for (int k = 0; k < g.ArmCount; k++)
            {
                for (int l = 0; l < 2; l++)
                {
                    AddStrip(world, $"TL_Entry{k}_{l}", g.Entry[k, l].Points, 3.9f, false, 0.014f, m.Road);
                    AddStrip(world, $"TL_Exit{k}_{l}", g.Exit[k, l].Points, 3.9f, false, 0.014f, m.Road);
                }
            }

            // Dashed lane line around the ring (between the inner and outer lanes)
            var divider = new GameObject("RingLaneLine").transform;
            divider.SetParent(world, false);
            double rDiv = TwoLaneRoundaboutGeometry.DividerR, circ = 2 * System.Math.PI * rDiv;
            for (double d = 0; d < circ; d += 5.5)
            {
                double b = d / rDiv;
                var p = g.RingPoint(b, rDiv);
                Prim(PrimitiveType.Cube, "Dash", divider, V(p, 0.03f), new Vector3(0.12f, 0.01f, 2.2f), m.White, new Vector3(0, (float)((b + System.Math.PI / 2) * Mathf.Rad2Deg), 0));
            }
            // Outer edge line
            var edge = new GameObject("RingEdgeLine").transform;
            edge.SetParent(world, false);
            double rEdge = TwoLaneRoundaboutGeometry.OuterEdgeR - 0.15;
            for (double d = 0; d < 2 * System.Math.PI * rEdge; d += 1.0)
            {
                double b = d / rEdge;
                Prim(PrimitiveType.Cube, "Edge", edge, V(g.RingPoint(b, rEdge), 0.028f), new Vector3(0.12f, 0.01f, 1.05f), m.White, new Vector3(0, (float)((b + System.Math.PI / 2) * Mathf.Rad2Deg), 0));
            }

            // Central island
            float isl = (float)TwoLaneRoundaboutGeometry.IslandR;
            Prim(PrimitiveType.Cylinder, "IslandKerb", world, C + Vector3.up * 0.05f, new Vector3(isl * 2, 0.05f, isl * 2), m.Kerb);
            Prim(PrimitiveType.Cylinder, "Island", world, C + Vector3.up * 0.12f, new Vector3((isl - 0.4f) * 2, 0.08f, (isl - 0.4f) * 2), m.Verge);
            Tree(world, C + new Vector3(3f, 0.2f, 2f), m);
            Tree(world, C + new Vector3(-3f, 0.2f, -2.5f), m);
            Tree(world, C + new Vector3(1f, 0.2f, -4f), m);

            for (int k = 0; k < g.ArmCount; k++)
            {
                float b = (float)TwoLaneRoundaboutGeometry.ArmBearingsDeg[k];
                var arm = new GameObject($"Arm{k}").transform;
                arm.SetParent(world, false);
                arm.SetPositionAndRotation(C, Quaternion.Euler(0, b, 0));
                // Local frame: +Z out along the arm. Inbound traffic drives toward -Z, so its left is +X:
                // inbound lanes at x = +5.25 (left / lane 0) and +1.75 (right / lane 1);
                // outbound lanes at x = -5.25 (left / lane 0) and -1.75 (right / lane 1).
                float start = GW - 2f, end = (float)g.ArmLength + 10f, mid = (start + end) / 2;
                Prim(PrimitiveType.Cube, "Carriageway", arm, new Vector3(0, 0.01f, mid), new Vector3(14.0f, 0.02f, end - start), m.Road);

                // Edge lines
                Prim(PrimitiveType.Cube, "EdgeIn", arm, new Vector3(6.85f, 0.025f, (GW + 1 + end) / 2), new Vector3(0.15f, 0.01f, end - GW - 1), m.White);
                Prim(PrimitiveType.Cube, "EdgeOut", arm, new Vector3(-6.85f, 0.025f, (GW + 1 + end) / 2), new Vector3(0.15f, 0.01f, end - GW - 1), m.White);
                // Lane lines between the two lanes in each direction (dashed; longer dashes near the junction)
                for (float z = GW + 3f; z < end; z += 6f)
                    foreach (float x in new[] { 3.5f, -3.5f })
                        Prim(PrimitiveType.Cube, "LaneDash", arm, new Vector3(x, 0.025f, z), new Vector3(0.12f, 0.01f, z < GW + 40 ? 4f : 2.5f), m.White);
                // Centre line between directions, from the splitter island outward
                for (float z = GW + 12f; z < end; z += 9f)
                    Prim(PrimitiveType.Cube, "CentreDash", arm, new Vector3(0, 0.025f, z), new Vector3(0.12f, 0.01f, 3f), m.White);
                Prim(PrimitiveType.Cube, "Splitter", arm, new Vector3(0, 0.08f, GW + 4f), new Vector3(1.2f, 0.16f, 10f), m.Kerb);

                // Give-way: double broken lines across both approach lanes
                foreach (float dz in new[] { 0f, 0.45f })
                    for (float x = 0.4f; x < 6.9f; x += 0.8f)
                        Prim(PrimitiveType.Cube, "GiveWayDash", arm, new Vector3(x, 0.03f, GW + dz), new Vector3(0.5f, 0.01f, 0.2f), m.White);

                // Lane arrows (pointing toward the roundabout): left lane = left + ahead, right lane = right
                foreach (float z in new[] { GW + 12f, GW + 32f })
                {
                    LaneArrow(arm, new Vector3(5.25f, 0.03f, z), straight: true, turn: -1, m.White);
                    LaneArrow(arm, new Vector3(1.75f, 0.03f, z), straight: false, turn: +1, m.White);
                }

                // Blue roundabout sign on the approach's left verge
                Prim(PrimitiveType.Cylinder, "SignPole", arm, new Vector3(8.6f, 1.1f, GW + 50f), new Vector3(0.1f, 1.1f, 0.1f), m.Pole);
                Prim(PrimitiveType.Cylinder, "RoundaboutSign", arm, new Vector3(8.6f, 2.5f, GW + 49.95f), new Vector3(1.1f, 0.03f, 1.1f), m.SignBlue, new Vector3(90, 0, 0));
            }

            // Scenery in the quadrants
            var rng = new System.Random(11);
            var scenery = new GameObject("Scenery").transform;
            scenery.SetParent(world, false);
            for (int i = 0; i < 150; i++)
            {
                float x = (float)(rng.NextDouble() * 320 - 160), z = (float)(rng.NextDouble() * 320 - 160);
                if (Mathf.Abs(x) < 20 || Mathf.Abs(z) < 20 || x * x + z * z < 45 * 45) continue;
                if (rng.NextDouble() < 0.55)
                {
                    float w = 8 + (float)rng.NextDouble() * 10, d = 8 + (float)rng.NextDouble() * 10, h = 5 + (float)rng.NextDouble() * 12;
                    if (Mathf.Abs(x) - w / 2 < 16 || Mathf.Abs(z) - d / 2 < 16) continue;
                    Prim(PrimitiveType.Cube, "Building", scenery, C + new Vector3(x, h / 2, z), new Vector3(w, h, d), m.Buildings[rng.Next(m.Buildings.Length)]);
                }
                else Tree(scenery, C + new Vector3(x, 0, z), m);
            }

            var (startPos, startHeading) = g.Entry[TwoLaneRoundaboutCourse.StartArm, 0].Sample(25);
            var (game, trafficView) = BuildCommon(m, V(startPos, 0), (float)(startHeading * Mathf.Rad2Deg));
            game.AddComponent<TwoLaneRoundaboutCourse>().trafficView = trafficView;
            SaveScene(scene, TwoLaneRoundaboutScene);
        }

        private static List<Vec2> Circle(TwoLaneRoundaboutGeometry g, double r, int steps)
        {
            var pts = new List<Vec2>(steps);
            for (int i = 0; i < steps; i++) pts.Add(g.RingPoint(2 * System.Math.PI * i / steps, r));
            return pts;
        }

        /// <summary>
        /// Painted lane arrow in an arm's local frame. Inbound traffic travels toward local -Z, so the arrow points
        /// that way; from the driver's point of view their left is local +X. turn: -1 = left branch, +1 = right branch.
        /// </summary>
        private static void LaneArrow(Transform arm, Vector3 at, bool straight, int turn, Material paint)
        {
            var a = new GameObject("LaneArrow").transform;
            a.SetParent(arm, false);
            a.localPosition = at;
            a.localRotation = Quaternion.Euler(0, 180, 0); // arrow frame: +Z = direction of travel, +X = driver's right
            Prim(PrimitiveType.Cube, "Shaft", a, new Vector3(0, 0, -1.2f), new Vector3(0.22f, 0.01f, 3.0f), paint);
            if (straight)
            {
                Prim(PrimitiveType.Cube, "HeadL", a, new Vector3(-0.28f, 0, 0.55f), new Vector3(0.22f, 0.01f, 0.9f), paint, new Vector3(0, 35, 0));
                Prim(PrimitiveType.Cube, "HeadR", a, new Vector3(0.28f, 0, 0.55f), new Vector3(0.22f, 0.01f, 0.9f), paint, new Vector3(0, -35, 0));
            }
            if (turn != 0)
            {
                float s = turn; // +1 right, -1 left (driver's view)
                Prim(PrimitiveType.Cube, "Branch", a, new Vector3(s * 0.55f, 0, -0.2f), new Vector3(0.22f, 0.01f, 1.4f), paint, new Vector3(0, s * 50, 0));
                Prim(PrimitiveType.Cube, "BranchHeadA", a, new Vector3(s * 1.15f, 0, 0.45f), new Vector3(0.22f, 0.01f, 0.75f), paint, new Vector3(0, s * 95, 0));
                Prim(PrimitiveType.Cube, "BranchHeadB", a, new Vector3(s * 1.05f, 0, 0.05f), new Vector3(0.22f, 0.01f, 0.75f), paint, new Vector3(0, s * 5, 0));
            }
        }

        private static Vector3 V(Vec2 p, float y) => new Vector3((float)p.X, y, (float)p.Z);

        /// <summary>Flat road surface following a centreline polyline (saved as a mesh asset).</summary>
        private static void AddStrip(Transform parent, string name, IReadOnlyList<Vec2> pts, float width, bool closed, float y, Material mat)
        {
            int n = pts.Count;
            var verts = new Vector3[n * 2];
            var uvs = new Vector2[n * 2];
            for (int i = 0; i < n; i++)
            {
                Vec2 prev = pts[Mathf.Max(0, i - 1)], next = pts[Mathf.Min(n - 1, i + 1)];
                if (closed) { prev = pts[(i - 1 + n) % n]; next = pts[(i + 1) % n]; }
                Vec2 dir = next - prev;
                double len = dir.Length;
                Vec2 left = len > 1e-6 ? new Vec2(-dir.Z / len, dir.X / len) : new Vec2(-1, 0);
                verts[i * 2] = V(pts[i] + left * (width / 2), y);
                verts[i * 2 + 1] = V(pts[i] - left * (width / 2), y);
                uvs[i * 2] = new Vector2(0, i);
                uvs[i * 2 + 1] = new Vector2(1, i);
            }

            var tris = new List<int>();
            int segs = closed ? n : n - 1;
            for (int i = 0; i < segs; i++)
            {
                int a = i * 2, b = ((i + 1) % n) * 2;
                // Two triangles, wound so the top faces up (+Y)
                tris.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 });
            }

            var mesh = new Mesh { name = name, vertices = verts, uv = uvs, triangles = tris.ToArray() };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            // Ensure the surface faces up; flip winding if needed
            if (mesh.normals.Length > 0 && mesh.normals[0].y < 0)
            {
                for (int i = 0; i < tris.Count; i += 3) (tris[i + 1], tris[i + 2]) = (tris[i + 2], tris[i + 1]);
                mesh.triangles = tris.ToArray();
                mesh.RecalculateNormals();
            }

            Directory.CreateDirectory(GeneratedDir);
            string path = $"{GeneratedDir}/{name}.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mesh, path);

            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }
    }
}
