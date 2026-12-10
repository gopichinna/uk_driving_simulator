using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// Flash-cards: a short question, tap to turn it over for the answer and the Highway Code rule, then say whether you knew it. Cards you did not know come back
    /// (1, 3, 7, 14, 30 days, like the theory review); cards you knew are set aside until the whole deck has been through. Opened from the Rules screen.
    /// </summary>
    public sealed partial class DriveGame
    {
        private const string FlashReviewKey = "flash_review", FlashKnownKey = "flash_known";
        private FlashCardDeck _deck;
        private QuestionReview _flashReview;
        private HashSet<string> _flashKnown;
        private List<FlashCard> _flashSession = new List<FlashCard>();
        private int _flashIndex, _flashKnew;
        private bool _flashFlipped;

        private FlashCardDeck Deck => _deck ??= Load("Content/flashcards", FlashCardDeck.FromJson, FlashCardDeck.Empty);
        private QuestionReview FlashReview => _flashReview ??= QuestionReview.Parse(PlayerPrefs.GetString(FlashReviewKey, ""));
        private HashSet<string> FlashKnown => _flashKnown ??= new HashSet<string>(PlayerPrefs.GetString(FlashKnownKey, "").Split(new[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries));

        private void StartFlashCards()
        {
            var due = FlashReview.Due(LessonSession.Today, 5);
            _flashSession = Deck.Session(due, FlashKnown, 10, System.Environment.TickCount);
            _flashIndex = 0; _flashKnew = 0; _flashFlipped = false;
            SetMode(Mode.Flash);
        }

        private void FlashAnswer(bool knew)
        {
            var card = _flashSession[_flashIndex];
            FlashReview.Record(card.Id, knew, LessonSession.Today);
            if (knew && Counters.AddToSet("flashcards_known", card.Id)) CheckAchievements();
            if (!knew) FlashKnown.Remove(card.Id);
            if (knew) { FlashKnown.Add(card.Id); _flashKnew++; }
            if (FlashKnown.Count >= Deck.Cards.Count) FlashKnown.Clear();   // the whole deck is known: start again
            PlayerPrefs.SetString(FlashReviewKey, FlashReview.Serialize());
            PlayerPrefs.SetString(FlashKnownKey, string.Join(";", FlashKnown));
            PlayerPrefs.Save();
            _flashIndex++;
            _flashFlipped = false;
        }

        private void DrawFlash(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.1f, w = W * 0.8f, y = H * 0.04f;
            if (_flashSession.Count == 0)
            {
                GUI.Label(new Rect(x, y, w, H * 0.2f), "No flash-cards found.", _textStyle);
            }
            else if (_flashIndex >= _flashSession.Count)
            {
                GUI.Label(new Rect(x, y, w, H * 0.1f), "Done", _bigStyle);
                GUI.Label(new Rect(x, y + H * 0.12f, w, H * 0.2f), $"You knew {_flashKnew} of {_flashSession.Count}. The ones you did not know will come back.", _textStyle);
                float bw2 = W * 0.26f, bh2 = H * 0.1f;
                if (GUI.Button(new Rect(W * 0.5f - bw2 * 1.1f, H * 0.7f, bw2, bh2), "Another 10", _buttonStyle)) StartFlashCards();
                if (GUI.Button(new Rect(W * 0.5f + bw2 * 0.1f, H * 0.7f, bw2, bh2), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenRulesList();
                return;
            }
            else
            {
                var card = _flashSession[_flashIndex];
                GUI.Label(new Rect(Mathf.Max(x, W * 0.2f), y, w, H * 0.06f), $"Card {_flashIndex + 1} of {_flashSession.Count}", _smallStyle);   // clear of the Exit button
                var cardRect = new Rect(x, y + H * 0.08f, w, H * 0.5f);
                // Tap the card to turn it over.
                GUI.color = _flashFlipped ? new Color(0.75f, 0.9f, 1f) : Color.white;
                if (GUI.Button(cardRect, GUIContent.none, _rowStyle)) _flashFlipped = true;
                GUI.color = Color.white;
                string text = _flashFlipped ? card.Back : card.Front;
                var big = new GUIStyle(_bigStyle) { wordWrap = true, alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.06f) };
                GUI.Label(new Rect(cardRect.x + 20, cardRect.y + 10, cardRect.width - 40, cardRect.height - 20), text, big);
                if (!_flashFlipped) GUI.Label(new Rect(x, cardRect.yMax + 6, w, H * 0.05f), "Tap the card to see the answer", _smallStyle);
                else if (card.HighwayCode.Length > 0) GUI.Label(new Rect(x, cardRect.yMax + 6, w, H * 0.05f), "Highway Code rule " + card.HighwayCode, _smallStyle);

                float bw = W * 0.26f, bh = H * 0.1f, by = H * 0.8f;
                GUI.enabled = _flashFlipped;
                if (GUI.Button(new Rect(W * 0.5f - bw * 1.1f, by, bw, bh), "Knew it", _buttonStyle)) FlashAnswer(true);
                if (GUI.Button(new Rect(W * 0.5f + bw * 0.1f, by, bw, bh), "Not yet", _buttonStyle)) FlashAnswer(false);
                GUI.enabled = true;
            }
            float bw3 = W * 0.16f, bh3 = H * 0.08f;
            if (GUI.Button(new Rect(W * 0.02f, H * 0.03f, bw3, bh3), "Exit", _buttonStyle)) OpenRulesList();
        }
    }
}
