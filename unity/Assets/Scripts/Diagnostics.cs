using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LToLocal.Game
{
    /// <summary>
    /// What a bug report needs to diagnose a problem without a video: the recent errors and exceptions (message, first lines of the stack, how many times),
    /// and how smoothly the game has been running. Nothing personal is kept. Starts by itself when the app starts.
    /// </summary>
    public static class Diagnostics
    {
        private sealed class Entry
        {
            public string Message = "", Stack = "", Type = "";
            public int Count;
            public float LastAt;
        }

        private static readonly List<Entry> s_errors = new List<Entry>();
        private static int s_totalErrors;
        private static readonly Queue<float> s_frames = new Queue<float>();   // frame times (s) over roughly the last 10 s
        private static float s_frameSum;
        private static int s_freeLookSwipes;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            Application.logMessageReceived -= OnLog;
            Application.logMessageReceived += OnLog;
        }

        private static void OnLog(string message, string stack, LogType type)
        {
            if (type != LogType.Exception && type != LogType.Error && type != LogType.Assert) return;
            s_totalErrors++;
            string head = message.Length > 160 ? message.Substring(0, 160) : message;
            foreach (var e in s_errors)
                if (e.Message == head) { e.Count++; e.LastAt = Time.realtimeSinceStartup; return; }   // the same error again: count it, do not store it twice
            var entry = new Entry { Message = head, Type = type.ToString(), Count = 1, LastAt = Time.realtimeSinceStartup, Stack = FirstLines(stack, 3) };
            s_errors.Add(entry);
            if (s_errors.Count > 10) s_errors.RemoveAt(0);
            Persist(entry);
        }

        private static string FirstLines(string stack, int n)
        {
            if (string.IsNullOrEmpty(stack)) return "";
            var sb = new StringBuilder();
            int lines = 0;
            foreach (var l in stack.Split('\n'))
            {
                if (l.Length == 0) continue;
                sb.Append("      ").Append(l.Trim().Length > 140 ? l.Trim().Substring(0, 140) : l.Trim()).Append('\n');
                if (++lines >= n) break;
            }
            return sb.ToString();
        }

        /// <summary>Call every frame with the unscaled frame time.</summary>
        public static void Frame(float dt)
        {
            s_frames.Enqueue(dt);
            s_frameSum += dt;
            while (s_frameSum > 10f && s_frames.Count > 1) s_frameSum -= s_frames.Dequeue();
        }

        public static void FreeLookUsed() => s_freeLookSwipes++;

        private static string LogPath => System.IO.Path.Combine(Application.persistentDataPath, "errors.log");

        /// <summary>Keeps each new kind of error in a small file on the phone, so a report sent after a crash or restart still shows what happened (the file is capped at about 60 KB).</summary>
        private static void Persist(Entry e)
        {
            try
            {
                var fi = new System.IO.FileInfo(LogPath);
                if (fi.Exists && fi.Length > 60000) { var tail = System.IO.File.ReadAllLines(LogPath); System.IO.File.WriteAllLines(LogPath, tail.Skip(tail.Length / 2).ToArray()); }
                System.IO.File.AppendAllText(LogPath, $"{System.DateTime.Now:yyyy-MM-dd HH:mm} [{e.Type}] {SceneManager.GetActiveScene().name}: {e.Message.Replace('\n', ' ')}\n");
            }
            catch (System.Exception) { /* a full disk must never cause another error */ }
        }

        /// <summary>The last lines saved by earlier runs of the app (empty if none).</summary>
        private static string Earlier()
        {
            try
            {
                if (!System.IO.File.Exists(LogPath)) return "";
                var lines = System.IO.File.ReadAllLines(LogPath);
                return string.Join("\n", lines.Skip(System.Math.Max(0, lines.Length - 15)).ToArray()) + "\n";
            }
            catch (System.Exception) { return ""; }
        }

        public static string Report()
        {
            var sb = new StringBuilder();
            if (s_frames.Count > 0)
            {
                float worst = 0; int slow = 0;
                foreach (var f in s_frames) { worst = Mathf.Max(worst, f); if (f > 0.05f) slow++; }
                sb.AppendLine($"Frame rate (last ~10 s): {s_frames.Count / Mathf.Max(0.001f, s_frameSum):0} fps, worst frame {worst * 1000f:0} ms, {slow} frames over 50 ms");
            }
            sb.AppendLine($"Scene: {SceneManager.GetActiveScene().name}; memory: {SystemInfo.systemMemorySize} MB system, {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / (1024 * 1024)} MB allocated");
            sb.AppendLine($"Controls: {(TouchControls.SteerWithButtons ? "steering buttons" : "wheel")}, free look used {s_freeLookSwipes} times");
            sb.AppendLine($"Errors since the app started: {s_totalErrors} ({s_errors.Count} different)");
            foreach (var e in s_errors)
            {
                sb.AppendLine($"  [{e.Type}] x{e.Count}: {e.Message}");
                if (e.Stack.Length > 0) sb.Append(e.Stack);
            }
            string earlier = Earlier();
            if (earlier.Length > 0) { sb.AppendLine("Saved from earlier runs (newest last):"); sb.Append(earlier); }
            return sb.ToString();
        }
    }
}
