using System.Collections.Generic;
using UnityEngine;
using ProjectInsomnia.UI;
using ProjectInsomnia.Runtime;

namespace ProjectInsomnia.Combat
{
    public class CardHandUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField]
        private Transform cardContainer;

        [SerializeField]
        private GameObject cardPrefab;

        private readonly List<GameObject> spawnedCards =
            new List<GameObject>();

        public void Refresh(
            IReadOnlyList<CardRuntime> hand)
        {
            Clear();

            if (hand == null)
                return;

            foreach (CardRuntime card in hand)
            {
                if (card == null)
                    continue;

                CreateCardUI(card);
            }
        }

        private void CreateCardUI(CardRuntime card)
        {
            if (cardPrefab == null)
            {
                Debug.LogWarning(
                    "CardHandUI: Card Prefab is not assigned."
                );

                return;
            }

            if (cardContainer == null)
            {
                Debug.LogWarning(
                    "CardHandUI: Card Container is not assigned."
                );

                return;
            }

            GameObject cardObject =
                Instantiate(
                    cardPrefab,
                    cardContainer
                );

            spawnedCards.Add(cardObject);

            CardUI cardUI =
                cardObject.GetComponent<CardUI>();

            if (cardUI != null)
            {
                cardUI.SetCard(card);
            }
            else
            {
                Debug.LogWarning(
                    "CardHandUI: Card prefab does not contain CardUI."
                );
            }
        }

        private void Clear()
        {
            foreach (GameObject card in spawnedCards)
            {
                if (card != null)
                    Destroy(card);
            }

            spawnedCards.Clear();
        }
    }
}