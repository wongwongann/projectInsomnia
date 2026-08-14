using System.Collections.Generic;
using UnityEngine;
using ProjectInsomnia.Data;

namespace ProjectInsomnia.Runtime
{
    public class CardPoolRuntime
    {
        private readonly List<CardData> cards =
            new List<CardData>();

        public int Count => cards.Count;

        public void AddCard(CardData card)
        {
            if (card == null)
                return;

            if (cards.Contains(card))
                return;

            cards.Add(card);
        }

        public CardData GetRandomCard()
        {
            if (cards.Count == 0)
                return null;

            int index = Random.Range(0, cards.Count);

            return cards[index];
        }

        public IReadOnlyList<CardData> GetCards()
        {
            return cards;
        }
    }
}