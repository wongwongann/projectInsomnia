using System.Collections.Generic;
using ProjectInsomnia.Data;
using ProjectInsomnia.Runtime;
using UnityEngine;

namespace ProjectInsomnia.Combat
{
    public class CardDrawController
    {
        private readonly CardPoolRuntime cardPool;
        private readonly CardDeckRuntime deck;

        public CardDrawController(CardPoolRuntime cardPool, CardDeckRuntime deck)
        {
            this.cardPool = cardPool;
            this.deck = deck;
        }

        public List<CardRuntime> Draw(int amount)
        {
            List<CardRuntime> drawnCards = new List<CardRuntime>();

            if (amount <= 0)
                return drawnCards;

            for (int i = 0; i < amount; i++)
            {
                CardData cardData = cardPool.GetRandomCard();

                if (cardData == null)
                {
                    Debug.LogWarning("Card Pool is empty.");

                    break;
                }

                CardRuntime card = new CardRuntime(cardData);

                drawnCards.Add(card);
            }

            ResolveDrawToHand(drawnCards);

            return drawnCards;
        }

        private void ResolveDrawToHand(List<CardRuntime> drawnCards)
        {
            int availableSlots = CardDeckRuntime.MAX_HAND_CAPACITY - deck.Hand.Count;

            for (int i = 0; i < drawnCards.Count; i++)
            {
                CardRuntime card = drawnCards[i];

                if (availableSlots > 0)
                {
                    deck.AddToHand(card);
                    availableSlots--;
                }
                else
                {
                    deck.Discard(card, DiscardReason.HandOverflow);

                    Debug.Log($"Auto Discard → " + $"{card.Data.CardName}");
                }
            }
        }
    }
}
