using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using LToLocal.Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LToLocal.Tests
{
    /// <summary>
    /// Opens every scene and every screen of the game in a running Play Mode, lets the UI draw for a few frames, and fails on any error, exception or null reference in the console.
    /// It is the automatic check that catches "a screen that throws when it is drawn" (for example a text style that was never created) before an APK is built.
    /// The game's screens are private, so they are opened by name through reflection: a renamed screen fails the test, which is the point.
    /// </summary>
    public sealed class ScreenSmokeTests
    {
        private const BindingFlags Inst = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        private static readonly string[] Scenes =
        {
            "Wolverhampton", "WolverhamptonTestArea", "Coventry", "RingRoadPractice", "Motorway", "SuburbPractice", "RuralPractice", "Queslett",
            "Roundabout", "TwoLaneRoundabout", "DualCarriageway", "Town",
        };

        private static IEnumerator Load(string scene)
        {
            Assert.That(Application.CanStreamedLevelBeLoaded(scene), Is.True, $"scene {scene} is not in the build settings: run BuildPackScenes first");
            yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
            yield return Frames(5);
        }

        private static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }

        private static DriveGame Game()
        {
            var g = UnityEngine.Object.FindFirstObjectByType<DriveGame>();
            Assert.That(g, Is.Not.Null, "no DriveGame in the scene");
            return g;
        }

        private static object Call(object target, string method, params object[] args)
        {
            var m = target.GetType().GetMethod(method, Inst);
            Assert.That(m, Is.Not.Null, $"DriveGame no longer has a method '{method}' (renamed? update the smoke test)");
            return m.Invoke(target, args);
        }

        private static object Get(object target, string property)
        {
            var p = target.GetType().GetProperty(property, Inst);
            if (p != null) return p.GetValue(target);
            var f = target.GetType().GetField(property, Inst);
            Assert.That(f, Is.Not.Null, $"DriveGame has no '{property}'");
            return f.GetValue(target);
        }

        private static void Set(object target, string field, object value)
        {
            var f = target.GetType().GetField(field, Inst);
            Assert.That(f, Is.Not.Null, $"DriveGame has no field '{field}'");
            f.SetValue(target, value);
        }

        private static IEnumerator Screen(DriveGame g, string name, Action open, int frames = 4)
        {
            int before = DriveGame.GuiCalls;
            open();
            yield return Frames(frames);
            Assert.That(DriveGame.GuiCalls, Is.GreaterThan(before), $"{name}: the UI was not drawn at all (OnGUI never ran): run the smoke test with a graphics device");
        }

        /// <summary>Every scene loads and drives for a second without an error.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator EverySceneLoadsAndRuns()
        {
            foreach (var scene in Scenes)
            {
                yield return Load(scene);
                var g = Game();
                yield return Frames(20);
                Assert.That(g.isActiveAndEnabled, Is.True, scene);
            }
        }

        /// <summary>Every screen draws, on the main city map, without an error.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator EveryScreenDrawsWithoutErrors()
        {
            yield return Load("Wolverhampton");
            var g = Game();
            PlayerPrefs.SetInt("setting_unlock_all", 1);

            // Menus and lists.
            foreach (var (name, method) in new[]
            {
                ("lesson menu", "OpenLessonMenu"), ("today", "OpenToday"), ("my progress", "OpenMyProgress"), ("achievements", "OpenAchievements"), ("paywall", "OpenPaywall"),
                ("signs", "OpenSigns"), ("sign drives", "OpenSignDrives"), ("theory menu", "OpenTheoryMenu"), ("hazard menu", "OpenHazardMenu"), ("hazard guide", "OpenHazardGuide"),
                ("highway code", "OpenHighwayCode"), ("stopping distances", "OpenStopping"), ("who goes first", "OpenWgf"), ("rules list", "OpenRulesList"), ("credits", "OpenCredits"),
                ("flash-cards", "StartFlashCards"),
            })
                yield return Screen(g, name, () => Call(g, method));

            // The 14-day plan as well as the smart plan.
            PlayerPrefs.SetInt("plan_mode", 1);
            yield return Screen(g, "today (14-day plan)", () => Call(g, "OpenToday"));
            PlayerPrefs.SetInt("plan_mode", 0);

            // Settings, help, welcome.
            yield return Screen(g, "settings", () => Call(g, "SetMode", Enum.Parse(g.GetType().GetNestedType("Mode", BindingFlags.NonPublic), "Settings")));
            yield return Screen(g, "help", () => Call(g, "SetMode", Enum.Parse(g.GetType().GetNestedType("Mode", BindingFlags.NonPublic), "Help")));
            yield return Screen(g, "first run", () => Call(g, "StartFirstRun"));

            // The home screen, every category menu, the history and the glossary.
            yield return Screen(g, "home", () => Call(g, "OpenHome"));
            foreach (var cat in new[] { "drive", "theory", "hazard", "code", "signs" })
                yield return Screen(g, "category " + cat, () => Call(g, "OpenCategory", cat));
            yield return Screen(g, "history", () => Call(g, "OpenHistory"));
            yield return Screen(g, "lessons list", () => Call(g, "OpenLessonMenu"));
            yield return Screen(g, "sign drives", () => Call(g, "OpenSignDrives"));
            yield return Screen(g, "mock test intro", () => Call(g, "OpenPreTest"));
            yield return Screen(g, "glossary", () => Call(g, "OpenGlossary"));

            // The lesson screens: the introduction, the quick quiz and the lesson-complete screen.
            var lessons = LToLocal.Game.LessonSession.Lessons;
            if (lessons.Count > 0)
            {
                LToLocal.Game.LessonSession.Begin(lessons[0]);
                yield return Screen(g, "lesson intro", () => Call(g, "SetMode", Enum.Parse(g.GetType().GetNestedType("Mode", BindingFlags.NonPublic), "LearnCard")));
                yield return Screen(g, "lesson quiz", () => Call(g, "StartQuiz"));
                yield return Screen(g, "lesson done", () => Call(g, "FinishLesson", true));
                LToLocal.Game.LessonSession.End();
            }

            // A sign group, a sign card, the stop-and-give-way quiz, and the Highway Code list and rule.
            var catalogue = Get(g, "Signs");
            var groups = (System.Collections.IList)catalogue.GetType().GetProperty("Groups").GetValue(catalogue);
            Assert.That(groups.Count, Is.GreaterThan(0), "no sign groups loaded");
            var firstGroup = groups[0];
            var signIds = (System.Collections.IList)firstGroup.GetType().GetField("SignIds").GetValue(firstGroup);
            var signList = new List<object>();
            var findSign = catalogue.GetType().GetMethod("Find");
            foreach (var id in signIds) signList.Add(findSign.Invoke(catalogue, new[] { id }));
            var signInfoType = signList[0].GetType();
            var typed = (System.Collections.IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(signInfoType));
            foreach (var s in signList) typed.Add(s);
            yield return Screen(g, "sign list", () => Call(g, "OpenSignList", "Test group", typed));
            Set(g, "_signOpen", signList[0]); Set(g, "_signCardReturn", Enum.Parse(g.GetType().GetNestedType("Mode", BindingFlags.NonPublic), "SignList"));
            yield return Screen(g, "sign card", () => Call(g, "SetMode", Enum.Parse(g.GetType().GetNestedType("Mode", BindingFlags.NonPublic), "SignCard")));
            if (typed.Count >= 4) yield return Screen(g, "sign quiz", () => Call(g, "StartSignQuiz", typed));

            var hc = Get(g, "HighwayCode");
            var rules = (System.Collections.IList)hc.GetType().GetProperty("Rules").GetValue(hc);
            Assert.That(rules.Count, Is.GreaterThan(0), "no Highway Code rules loaded");
            var hcListType = typeof(List<>).MakeGenericType(rules[0].GetType());
            var hcList = (System.Collections.IList)Activator.CreateInstance(hcListType); hcList.Add(rules[0]);
            yield return Screen(g, "highway code list", () => Call(g, "OpenHcList", "Test", hcList));
            yield return Screen(g, "highway code rule", () => Call(g, "OpenHcRule", rules[0], Enum.Parse(g.GetType().GetNestedType("Mode", BindingFlags.NonPublic), "HcList")));

            // The hazard guide: a type page.
            var guide = Get(g, "Guide");
            var types = (System.Collections.IList)guide.GetType().GetField("Types").GetValue(guide);
            if (types.Count > 0)
            {
                Set(g, "_guideInIntro", false); Set(g, "_guideType", types[0]);
                yield return Screen(g, "hazard guide type", () => Call(g, "SetMode", Enum.Parse(g.GetType().GetNestedType("Mode", BindingFlags.NonPublic), "HazardGuide")));
            }

            // Theory: a quick test drawn, finished, and its result and wrong answers.
            yield return Screen(g, "theory quick test", () => Call(g, "StartQuick"));
            yield return Screen(g, "theory result", () => Call(g, "FinishTheory"));

            // The paywall locks and unlocks: everything still draws with the beta switch off.
            PlayerPrefs.SetInt("setting_unlock_all", 0);
            foreach (var (name, method) in new[] { ("lesson menu (locked)", "OpenLessonMenu"), ("theory menu (locked)", "OpenTheoryMenu"), ("hazard menu (locked)", "OpenHazardMenu") })
                yield return Screen(g, name, () => Call(g, method));
            PlayerPrefs.SetInt("setting_unlock_all", 1);
        }

        /// <summary>A hazard clip plays, finishes, shows its result and "show me"; a tutorial clip plays too.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator HazardClipsPlayAndScore()
        {
            yield return Load("Wolverhampton");
            var g = Game();
            PlayerPrefs.SetInt("setting_unlock_all", 1);
            var clips = (System.Collections.IList)Get(g, "HazardClips");
            Assert.That(clips.Count, Is.GreaterThan(5), "too few hazard clips are playable");
            var clip = clips[0];
            yield return Screen(g, "hazard intro", () => { Call(g, "BeginHazardClip", clip); }, 6);
            Set(g, "_hazTime", 14.0);                           // jump into the clip
            yield return Frames(30);
            Call(g, "FinishHazardClip");
            yield return Frames(6);                              // the result screen
            var tutorials = (System.Collections.IList)Get(g, "TutorialClips");
            if (tutorials.Count > 0)
            {
                Call(g, "BeginHazardClip", tutorials[0]);
                Set(g, "_hazTime", 5.0);
                yield return Frames(30);
            }
            Assert.That(DriveGame.GuiCalls, Is.GreaterThan(0));
        }

        /// <summary>The driving screen draws with the controls panel open and every control pressed (wipers, headlight, horn, hazard lights).</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator DrivingScreenDrawsWithTheControlsPanelOpen()
        {
            yield return Load("Wolverhampton");
            var g = Game();
            Call(g, "SetMode", Enum.Parse(g.GetType().GetNestedType("Mode", BindingFlags.NonPublic), "Driving"));
            Set(g, "_dashOpen", true);
            // The worst case for text styles: on every frame, forget the shared text styles that only the menu screens create, as if the learner had gone straight to driving.
            for (int i = 0; i < 20; i++)
            {
                foreach (var name in new[] { "_textStyle", "_smallStyle", "_bigStyle", "_rowStyle", "_panelStyle" }) Set(g, name, null);
                yield return null;                                // the car drives, the HUD, the buttons bar and the controls panel draw
            }
            // Then the "Menu" panel (the Controls panel closes), and the sign card on top: each with the shared text styles forgotten, as above.
            Set(g, "_dashOpen", false); Set(g, "_menuOpen", true);
            var signs = Get(g, "Signs"); var all = (System.Collections.IList)signs.GetType().GetProperty("Signs").GetValue(signs);
            if (all.Count > 0) { Set(g, "_toastSign", all[0]); Set(g, "_toastUntil", Time.time + 30f); }
            for (int i = 0; i < 20; i++)
            {
                foreach (var name in new[] { "_textStyle", "_smallStyle", "_bigStyle", "_rowStyle", "_panelStyle" }) Set(g, name, null);
                yield return null;
            }
            Set(g, "_menuOpen", false);
            g.PressAllDashControlsForTest();
            yield return Frames(30);                              // wipers, headlight beam, hazard lights
        }
    }
}
