using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// Free drive (driving with no lesson, mock test or sign drive) is limited to a few minutes a day without the Full Licence. A small clock shows what is left; when it runs out a screen
    /// offers the Full Licence or the lessons. A new day starts again from zero. The numbers come from <see cref="Entitlements"/>.
    /// </summary>
    public sealed partial class DriveGame
    {
        private FreeDriveAllowance _freeDrive;
        private float _freeDriveSaveAt;

        private static int TodayNumber => (int)(System.DateTime.Now.Date - new System.DateTime(2020, 1, 1)).TotalDays;

        private FreeDriveAllowance FreeDrive => _freeDrive ??= FreeDriveAllowance.Parse(PlayerPrefs.GetString("free_drive", ""), Ent.FreeDriveSecondsPerDay);

        /// <summary>True when the learner is just driving about (not in a lesson, a mock test or a sign drive) and has no Full Licence: this is the drive that is timed.</summary>
        private bool FreeDriveIsTimed => !Ent.Everything && !LessonSession.Active && _director == null && _nav == null && _signDrive == null;

        private float _freeDriveFrac;

        private void TrackFreeDrive(float dt)
        {
            if (!FreeDriveIsTimed) return;
            _freeDriveFrac += dt;
            if (_freeDriveFrac >= 1f) { int whole = (int)_freeDriveFrac; _freeDriveFrac -= whole; FreeDrive.Add(TodayNumber, whole); }
            if (Time.time > _freeDriveSaveAt) { _freeDriveSaveAt = Time.time + 5f; SaveFreeDrive(); }
            if (!FreeDrive.Available(TodayNumber)) { SaveFreeDrive(); SetMode(Mode.FreeDriveEnded); }
        }

        private void SaveFreeDrive() { PlayerPrefs.SetString("free_drive", FreeDrive.Serialize()); PlayerPrefs.Save(); }

        /// <summary>A small clock beside the Controls button: the free drive time that is left today.</summary>
        private void DrawFreeDriveClock(float W, float H)
        {
            if (!FreeDriveIsTimed) return;
            int left = FreeDrive.Remaining(TodayNumber);
            var old = GUI.color; GUI.color = left <= 30 ? new Color(1f, 0.75f, 0.4f) : Color.white;
            float rearMirrorBottom = H * HudLayout.MirrorTop + W * HudLayout.RearW / HudLayout.RearAspect;
            var cr = new Rect(W * 0.7f, rearMirrorBottom + H * 0.02f, W * 0.14f, H * 0.075f);
            HudGlassPic(cr, 0.4f, false, left <= 30 ? new Color(0.45f, 0.25f, 0.08f, 0.88f) : (Color?)null);
            GUI.Label(cr, $"{left / 60}:{left % 60:00} left", new GUIStyle(_hudPill) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.03f) });
            GUI.color = old;
        }

        private void DrawFreeDriveEnded(float W, float H)
        {
            KitBackground(W, H);
            if (KitTopBar(W, H, "Free drive", "wheel", out _)) OpenCategory("drive");
            float x = W * 0.08f, w = W * 0.84f;
            var card = new Rect(x, H * 0.2f, w, H * 0.46f);
            KitCard(card, H);
            Pic(new Rect(card.x + H * 0.04f, card.y + H * 0.06f, H * 0.3f, H * 0.3f), UiArt.Illustration("car", 160));
            float tx = card.x + H * 0.42f, tw = card.xMax - tx - H * 0.04f;
            GUI.Label(new Rect(tx, card.y + H * 0.04f, tw, H * 0.09f), "That is today's free drive", KitText(H, 0.05f, Color.white, true));
            string text = $"You have used your {Ent.FreeDriveSecondsPerDay / 60} free minutes of driving for today. Come back tomorrow for more, keep learning with your free lessons, or get the Full Licence for unlimited free drive, every lesson and the mock driving test.";
            GUI.Label(new Rect(tx, card.y + H * 0.14f, tw, card.height - H * 0.16f), text, KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.9f), false, TextAnchor.UpperLeft, true));
            float bw = W * 0.3f, bh = H * 0.11f, by = H * 0.74f;
            if (KitButton(new Rect(W * 0.5f - bw - W * 0.01f, by, bw, bh), "Lessons", H, false, "book")) OpenLessonMenu();
            if (KitButton(new Rect(W * 0.5f + W * 0.01f, by, bw, bh), "See Full Licence", H, true, "star")) OpenPaywall();
        }
    }
}
