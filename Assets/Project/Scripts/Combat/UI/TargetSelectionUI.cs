using System;
using ProjectInsomnia.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectInsomnia.Combat
{
    public class TargetSelectionUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField]
        private GameObject panel;

        [SerializeField]
        private TMP_Text titleText;

        [Header("Enemy Buttons")]
        [SerializeField]
        private Button[] targetButtons;

        [SerializeField]
        private TMP_Text[] targetTexts;

        private EnemyRuntime[] targets;
        private Action<EnemyRuntime> onTargetSelected;

        public void Initialize()
        {
            Hide();
        }

        public void Show(
            CardRuntime card,
            EnemyRuntime[] availableTargets,
            Action<EnemyRuntime> callback)
        {
            if (card == null)
            {
                Debug.LogWarning(
                    "TargetSelectionUI: Card is null."
                );
                return;
            }

            if (availableTargets == null)
            {
                Debug.LogWarning(
                    "TargetSelectionUI: Targets are null."
                );
                return;
            }

            targets = availableTargets;
            onTargetSelected = callback;

            if (panel != null)
                panel.SetActive(true);

            if (titleText != null)
            {
                titleText.text =
                    $"SELECT TARGET\n{card.Data.CardName}";
            }

            for (int i = 0; i < targetButtons.Length; i++)
            {
                targetButtons[i].onClick.RemoveAllListeners();

                if (i >= targets.Length ||
                    targets[i] == null ||
                    targets[i].IsDead)
                {
                    targetButtons[i].gameObject.SetActive(false);
                    continue;
                }

                targetButtons[i].gameObject.SetActive(true);

                int index = i;

                targetButtons[i].onClick.AddListener(
                    () => OnTargetClicked(index)
                );

                if (i < targetTexts.Length &&
                    targetTexts[i] != null)
                {
                    targetTexts[i].text =
                        targets[i].Data.EnemyName;
                }
            }

            Debug.Log(
                $"TARGET UI SHOW → {card.Data.CardName}"
            );
        }

        private void OnTargetClicked(int index)
        {
            if (targets == null)
            {
                Debug.LogWarning(
                    "TargetSelectionUI: Targets are null."
                );
                return;
            }

            if (index < 0 || index >= targets.Length)
            {
                Debug.LogWarning(
                    $"TargetSelectionUI: Invalid target index {index}."
                );
                return;
            }

            EnemyRuntime target = targets[index];

            if (target == null)
                return;

            if (target.IsDead)
            {
                Debug.LogWarning(
                    $"Cannot target dead enemy → {target.Data.EnemyName}"
                );
                return;
            }

            Debug.Log(
                $"TARGET UI CONFIRMED → {target.Data.EnemyName}"
            );

            Action<EnemyRuntime> callback = onTargetSelected;

            Hide();

            callback?.Invoke(target);
        }

        public void Hide()
        {
            if (panel != null)
                panel.SetActive(false);

            targets = null;
            onTargetSelected = null;
        }
    }
}
