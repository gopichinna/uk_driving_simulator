using System.Text;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>A scrollable page of plain text: the revision sheet for a topic, or "What's new" (the changelog). Light Markdown only: headings, bullets, links stripped.</summary>
    public sealed partial class DriveGame
    {
        private Vector2 _pageScroll;
        private string _pageTitle = "", _pageBody = "";
        private Mode _pageReturn = Mode.Settings;

        private void OpenTextPage(string title, string markdown, Mode back)
        {
            _pageTitle = title;
            _pageBody = System.Text.RegularExpressions.Regex.Replace(PlainFromMarkdown(markdown), @"GB\.[A-Z0-9]+\.[A-Z0-9_]+", m => { var t = Rules.For(m.Value)?.Title; return string.IsNullOrEmpty(t) ? ReadableRuleId(m.Value) : t; });   // rule codes become plain names
            _pageReturn = back;
            _pageScroll = Vector2.zero;
            SetMode(Mode.TextPage);
        }

        private static string PlainFromMarkdown(string md)
        {
            var sb = new StringBuilder();
            foreach (var raw in md.Replace("\r", "").Split('\n'))
            {
                string line = raw.TrimEnd();
                if (line.StartsWith("# ")) continue; // the title is shown above
                if (line.StartsWith("## ")) { sb.Append('\n').Append(line.Substring(3).ToUpperInvariant()).Append('\n'); continue; }
                if (line.StartsWith("- ")) line = "•  " + line.Substring(2);
                // [text](url) -> text ; `code` -> code ; **bold** -> bold
                line = System.Text.RegularExpressions.Regex.Replace(line, @"\[([^\]]+)\]\([^)]*\)", "$1");
                line = line.Replace("`", "").Replace("**", "");
                sb.Append(line).Append('\n');
            }
            return sb.ToString().Trim();
        }

        private static string ResourceText(string path)
        {
            var a = Resources.Load<TextAsset>(path);
            return a != null ? a.text : "";
        }
    }
}
