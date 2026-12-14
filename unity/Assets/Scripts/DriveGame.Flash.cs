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

    }
}
