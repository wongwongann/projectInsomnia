using System.Collections.Generic;
using UnityEngine;
using ProjectInsomnia.Combat;

namespace ProjectInsomnia.Runtime
{
    public class CardDeckRuntime
    {
        public const int MAX_HAND_CAPACITY = 8;

        public List<CardRuntime> Hand { get; }
        public List<CardRuntime> DrawPile { get; }
        public List<CardRuntime> DiscardPile { get; }

        public CardDeckRuntime()
        {
            Hand = new List<CardRuntime>();
            DrawPile = new List<CardRuntime>();
            DiscardPile = new List<CardRuntime>();
        }

        public void AddToHand(CardRuntime card)
        {
            if (card == null)
                return;

            Hand.Add(card);
        }

        public void Discard(CardRuntime card, DiscardReason reason)
        {
            if (card == null)
                return;

            if (Hand.Contains(card))
                Hand.Remove(card);

            card.MarkDiscarded();

            DiscardPile.Add(card);

            Debug.Log($"Discard → {card.Data.CardName} | " + $"Reason: {reason}");
        }

        public void ClearHandToDiscard()
        {
            for (int i = Hand.Count - 1; i >= 0; i--)
            {
                CardRuntime card = Hand[i];

                Hand.RemoveAt(i);

                card.MarkDiscarded();

                DiscardPile.Add(card);
            }
        }
    }
}
