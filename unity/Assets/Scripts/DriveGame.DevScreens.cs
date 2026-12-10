using UnityEngine;
using LToLocal.Rules;

namespace LToLocal.Game
{
    /// <summary>
    /// Test builds only: open a screen straight away, so a screenshot of any screen can be taken from a computer without tapping through the app.
    ///   adb shell am start -n com.ltolocal.app/com.unity3d.player.UnityPlayerGameActivity --es screen history
    /// Optional: --es tab 2 (the Progress tab) and --es scroll 0.6 (how far to scroll a page, as a fraction of the screen height). Release builds ignore it.
    /// </summary>
    public sealed partial class DriveGame
    {
        private static string DevExtra(string key)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var intent = activity.Call<AndroidJavaObject>("getIntent"))
                    return intent.Call<string>("getStringExtra", key) ?? "";
            }
            catch (System.Exception) { return ""; }
#else
            return "";
#endif
        }

        private static bool s_devDone;

        private void OpenDevScreen()
        {
            if (!Debug.isDebugBuild || s_devDone) return;
            s_devDone = true;   // only once: starting a drive reloads the scene, and the shortcut must not fire again
            string screen = DevExtra("screen");
            if (screen.Length == 0) return;
            if (int.TryParse(DevExtra("tab"), out int tab)) _progressTab = tab;
            switch (screen)
            {
                case "firstrun": StartFirstRun(); _firstRunStep = int.TryParse(DevExtra("n"), out int fs) ? fs : 0; break;
                case "home": OpenHome(); break;
                case "help": _helpPage = 0; _helpFromDrive = false; SetMode(Mode.Help); break;
                case "fault":
                    StartFreeDrive();
                    if (feedback != null)
                    {
                        feedback.Push(new RuleEvent("GB.SPD.OVER_LIMIT", RuleOutcome.GoodPractice, Severity.None, 1, "You checked your mirrors before you moved off. That is the safe habit.", "Highway Code rule 159"));
                        feedback.Push(new RuleEvent("GB.VRU.PASS_CYCLIST", RuleOutcome.Violation, Severity.Driving, 2, "35 mph in a 30 mph limit. The speed limit is a maximum, not a target.", "Highway Code rule 124"));
                        feedback.Push(new RuleEvent("GB.OBS.LANE_CHANGE", RuleOutcome.Violation, Severity.Dangerous, 3, "You pulled out in front of another car. Wait for a safe gap.", "Highway Code rule 170"));
                    }
                    feedback.showSeconds = 40f; _subText = "35 mph in a 30 mph limit. The speed limit is a maximum, not a target."; _subUntil = Time.time + 40f;
                    ShowSignToast("GB.SIGN.STOP");
                    break;
                case "theoryq": StartTheory(1); break;
                case "theoryres": StartTheory(1); FinishTheory(); break;
                case "theoryquick": StartQuick(); if (_theory != null) _theory.Choose(1); break;
                case "theoryrev": StartTheory(1); if (_theory != null) { _theory.Choose(0); _theory.Next(); _theory.Choose(2); _theory.ToggleFlag(); _theory.Next(); } SetMode(Mode.TheoryReview); break;
                case "theorywrong": StartTheory(1); if (_theory != null) { _theory.Choose(0); FinishTheory(); _theoryWrongIndex = 0; _theoryReviewAll = true; SetMode(Mode.TheoryWrong); } break;
                case "hazardguide": OpenHazardGuide(); break;
                case "hazardtype": OpenHazardGuide(); _guideInIntro = false; if (Guide.Types.Count > 0) _guideType = Guide.Types[0]; break;
                case "hazardtypes": OpenHazardGuide(); _guideInIntro = false; break;
                case "hazardplay": if (HazardClips.Count > 0) StartHazardClip(HazardClips[0]); break;
                case "hazardres":
                    if (HazardClips.Count > 0)
                    {
                        _hazClip = HazardClips[0]; _hazResults = new System.Collections.Generic.List<HazardResult>();
                        int k = 0; foreach (var hz in _hazClip.Hazards) _hazResults.Add(new HazardResult { HazardId = hz.Id, Points = k++ == 0 ? 4 : 0, Note = k == 1 ? "Good: you spotted it early" : "You did not tap in time" });
                        _hazScroll = Vector2.zero; SetMode(Mode.HazardResult);
                    }
                    break;
                case "hazardtestres":
                    HazardSession.EndTest();
                    for (int k = 0; k < Mathf.Min(6, HazardClips.Count); k++) HazardSession.TestScores.Add((HazardClips[k], k % 3 == 0 ? 5 : k % 3 == 1 ? 2 : 0));
                    _hazScroll = Vector2.zero; SetMode(Mode.HazardTestResult);
                    break;
                case "mocktest": LessonSession.BeginMockTest(); break;
                case "freedrive": StartFreeDrive(); break;
                case "plan": OpenToday(); break;
                case "progress": OpenMyProgress(); break;
                case "history": OpenHistory(); break;
                case "achievements": OpenAchievements(); break;
                case "settings": OpenSettings(); break;
                case "lessons": OpenLessonMenu(); break;
                case "signdrives": OpenSignDrives(); break;
                case "glossary": OpenGlossary(); break;
                case "theory": OpenTheoryMenu(); break;
                case "hazard": OpenHazardMenu(); break;
                case "signs": OpenSigns(); break;
                case "rules": OpenRulesList(); break;
                case "paywall": OpenPaywall(); break;
                case "drive": case "code": case "signs_cat": case "theory_cat": case "hazard_cat":
                    OpenCategory(screen == "signs_cat" ? "signs" : screen == "theory_cat" ? "theory" : screen == "hazard_cat" ? "hazard" : screen); break;
                case "lesson":
                {
                    var all = LessonsByStage();
                    if (all.Count > 0) { LessonSession.Begin(all[Mathf.Clamp(int.TryParse(DevExtra("n"), out int n) ? n : 0, 0, all.Count - 1)]); SetMode(Mode.LearnCard); }
                    break;
                }
            }
            if (float.TryParse(DevExtra("scroll"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float sc))
            {
                var v = new Vector2(0, Screen.height * sc);
                _settingsScroll = v; _historyScroll = v; _achScroll = v; _progressScroll = v; _todayScroll = v; _menuScroll = v; _categoryScroll = v;
            }
        }
    }
}
