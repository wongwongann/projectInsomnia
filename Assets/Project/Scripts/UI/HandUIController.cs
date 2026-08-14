using System.Collections.Generic;
using ProjectInsomnia.Runtime;
using ProjectInsomnia.UI;
using UnityEngine;

namespace ProjectInsomnia.Combat
{
    public class HandUIController : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField]
        private Transform handContainer;

        [SerializeField]
        private GameObject cardPrefab;

        [Header("Combat")]
        [SerializeField]
        private BattleManager battleManager;

        [Header("Hand Panel")]
        [SerializeField]
        private CanvasGroup handCanvasGroup;

        private readonly List<ProjectInsomnia.UI.CardUI> spawnedCards =
            new List<ProjectInsomnia.UI.CardUI>();

        private CardRuntime selectedCard;

        public CardRuntime SelectedCard => selectedCard;

        public void SetInteractionEnabled(bool enabled)
        {
            if (handCanvasGroup == null)
                return;

            handCanvasGroup.blocksRaycasts = enabled;
            handCanvasGroup.interactable = enabled;
        }

        public void RefreshHand(List<CardRuntime> hand)
        {
            ClearHand();

            selectedCard = null;

            if (hand == null)
            {
                Debug.LogWarning(
                    "HandUIController: Hand is null."
                );

                return;
            }

            foreach (CardRuntime card in hand)
            {
                if (card == null)
                    continue;

                GameObject cardObject =
                    Instantiate(
                        cardPrefab,
                        handContainer
                    );

                ProjectInsomnia.UI.CardUI cardUI =
                    cardObject.GetComponent<
                        ProjectInsomnia.UI.CardUI>();

                if (cardUI == null)
                {
                    Debug.LogError(
                        "HandUIController: Card prefab " +
                        "does not contain CardUI."
                    );

                    Destroy(cardObject);

                    continue;
                }

                cardUI.SetCard(card);
                cardUI.SetClickCallback(OnCardClicked);

                spawnedCards.Add(cardUI);
            }

            Debug.Log(
                $"HAND UI REFRESH → " +
                $"{spawnedCards.Count} cards"
            );
        }

        private void ClearHand()
        {
            foreach (
                ProjectInsomnia.UI.CardUI cardUI
                in spawnedCards)
            {
                if (cardUI != null)
                    Destroy(cardUI.gameObject);
            }

            spawnedCards.Clear();
        }

        private void OnCardClicked(CardRuntime card)
        {
            if (card == null)
            {
                Debug.LogWarning(
                    "HandUIController: " +
                    "clicked card is null."
                );

                return;
            }

            if (battleManager == null)
            {
                Debug.LogWarning(
                    "HandUIController: " +
                    "BattleManager is not assigned."
                );

                return;
            }

            Debug.Log(
                $"HAND CARD SELECTED → " +
                $"{card.Data.CardName}"
            );

            battleManager.SelectCardFromUI(card);
        }

        public void ClearSelection()
        {
            selectedCard = null;
        }
    }
}
