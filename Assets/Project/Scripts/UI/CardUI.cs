using System;
using ProjectInsomnia.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectInsomnia.UI
{
    public class CardUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField]
        private TMP_Text cardNameText;

        [SerializeField]
        private TMP_Text descriptionText;

        [SerializeField]
        private TMP_Text costText;

        [SerializeField]
        private TMP_Text powerText;

        [Header("Interaction")]
        [SerializeField]
        private Button cardButton;

        private CardRuntime card;

        private Action<CardRuntime> onCardClicked;

        public CardRuntime Card => card;

        public void SetCard(CardRuntime runtime)
        {
            if (runtime == null)
            {
                Debug.LogWarning("CardUI: CardRuntime is null.");

                return;
            }

            card = runtime;

            if (cardNameText != null)
            {
                cardNameText.text = runtime.Data.CardName;
            }

            if (descriptionText != null)
            {
                descriptionText.text = runtime.Data.Description;
            }

            if (costText != null)
            {
                costText.text = $"Cost: {runtime.Data.Cost}";
            }

            if (powerText != null)
            {
                powerText.text = $"Power: {runtime.Data.CardPower}";
            }
        }

        public void SetClickCallback(Action<CardRuntime> callback)
        {
            onCardClicked = callback;

            if (cardButton == null)
            {
                Debug.LogWarning("CardUI: Card Button is not assigned.");

                return;
            }

            cardButton.onClick.RemoveAllListeners();

            cardButton.onClick.AddListener(HandleClick);
        }

        private void HandleClick()
        {
            if (card == null)
            {
                Debug.LogWarning("CardUI: Cannot click null card.");

                return;
            }

            Debug.Log($"CARD UI CLICKED → {card.Data.CardName}");

            onCardClicked?.Invoke(card);
        }
    }
}
