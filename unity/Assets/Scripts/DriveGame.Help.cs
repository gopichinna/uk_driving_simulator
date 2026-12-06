using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>"How to play": the short help pages (strings/en/help.json), opened from Settings.</summary>
    public sealed partial class DriveGame
    {
        private int _helpPage;

        private void DrawHelp(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.96f));
            var pages = new System.Collections.Generic.List<LToLocal.Rules.HelpPages.Page>(Help.Pages);
            pages.AddRange(Judging.Pages); // how you are judged: minor, serious and dangerous faults, stars, the mock test
            float x = W * 0.1f, w = W * 0.8f, y = H * 0.05f;
            if (pages.Count == 0)
            {
                GUI.Label(new Rect(x, y, w, H * 0.1f), Ui.Get("help.no_help_pages_found", "No help pages found."), _textStyle);
            }
            else
            {
                _helpPage = Mathf.Clamp(_helpPage, 0, pages.Count - 1);
                var p = pages[_helpPage];
                GUI.Label(new Rect(x, y, w, H * 0.09f), p.Title, _bigStyle);
                y += H * 0.11f;
                float bh = _textStyle.CalcHeight(new GUIContent(p.Body), w);
                GUI.Label(new Rect(x, y, w, bh), p.Body, _textStyle);
                GUI.Label(new Rect(x, H * 0.76f, w, H * 0.05f), $"Page {_helpPage + 1} of {pages.Count}", _smallStyle);
            }
            float bw = W * 0.2f, bth = H * 0.09f, by = H - bth - H * 0.03f;
            GUI.enabled = _helpPage > 0;
            if (GUI.Button(new Rect(x, by, bw, bth), Ui.Get("nav.previous", "Previous"), _buttonStyle)) _helpPage--;
            GUI.enabled = pages.Count > 0 && _helpPage < pages.Count - 1;
            if (GUI.Button(new Rect(x + w - bw, by, bw, bth), Ui.Get("nav.next", "Next"), _buttonStyle)) _helpPage++;
            GUI.enabled = true;
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, by, bw, bth), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(Mode.Settings);
            if (GUI.Button(new Rect(W * 0.5f - bw * 0.8f, by - bth * 1.15f, bw * 1.6f, bth * 0.9f), Ui.Get("settings.show_welcome", "Show welcome again"), _buttonStyle)) { PlayerPrefs.SetInt(FirstRunKey, 0); StartFirstRun(); }
        }
    }
}
