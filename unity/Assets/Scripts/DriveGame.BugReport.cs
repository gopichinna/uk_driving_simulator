using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>"Copy bug report" in Settings: puts a short plain-text report on the clipboard (to paste into a message) and saves it as a file.</summary>
    public sealed partial class DriveGame
    {
        private string _bugReportStatus = "";

        private void CopyBugReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine(Ui.Get("bugreport.l_to_local_bug_report", "L to Local bug report"));
            sb.AppendLine($"Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"App: {Application.version}, Unity {Application.unityVersion}, {(Debug.isDebugBuild ? "development" : "release")} build");
            sb.AppendLine($"Device: {SystemInfo.deviceModel}, {SystemInfo.operatingSystem}, screen {Screen.width}x{Screen.height}");
            sb.AppendLine($"Map: {_course?.DisplayName}");
            sb.AppendLine($"Lesson: {(LessonSession.Lesson != null ? LessonSession.Lesson.Id + " scenario " + (LessonSession.ScenarioIndex + 1) : LessonSession.MockTest ? "mock test" : "none (free drive)")}");
            sb.AppendLine($"Car: x {_curr.X:0.0}, z {_curr.Z:0.0}, heading {_curr.Heading * Mathf.Rad2Deg:0}°, speed {_curr.SpeedMph:0.0} mph, limit {_course?.SpeedLimitMph(_curr):0} mph, indicator {_indicator}");
            sb.AppendLine($"Settings: steering help {AssistSetting}, unlock all lessons {LessonSession.UnlockAll}");
            sb.Append(Diagnostics.Report());
            sb.AppendLine("Last faults and good points this drive (newest last):");
            foreach (var e in _driveEvents.Skip(Math.Max(0, _driveEvents.Count - 25))) sb.AppendLine("  " + e);
            if (_driveEvents.Count == 0) sb.AppendLine("  (none)");
            string text = sb.ToString();
            GUIUtility.systemCopyBuffer = text;
            try
            {
                string path = Path.Combine(Application.persistentDataPath, $"bug_report_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
                File.WriteAllText(path, text);
                _bugReportStatus = Ui.Get("bugreport.copied_paste_it_into_your_messag", "Copied. Paste it into your message. Also saved as a file.");
            }
            catch (Exception) { _bugReportStatus = Ui.Get("bugreport.copied_paste_it_into_your_messag", "Copied. Paste it into your message."); }
        }
    }
}
