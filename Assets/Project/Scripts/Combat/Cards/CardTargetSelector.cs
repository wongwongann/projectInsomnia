using UnityEngine;
using ProjectInsomnia.Runtime;

namespace ProjectInsomnia.Combat
{
    public class CardTargetSelector
    {
        private readonly BattleState battleState;

        private CardRuntime selectedCard;

        public bool IsSelectingTarget => selectedCard != null;

        public CardRuntime SelectedCard => selectedCard;

        public CardTargetSelector(BattleState battleState)
        {
            this.battleState = battleState;
        }

        public void StartTargetSelection(CardRuntime card)
        {
            if (card == null)
            {
                Debug.LogWarning(
                    "Cannot start target selection with null card."
                );

                return;
            }

            selectedCard = card;

            Debug.Log(
                $"TARGET SELECTION START → {card.Data.CardName}"
            );
        }

        public EnemyRuntime SelectTarget(EnemyRuntime target)
        {
            if (!IsSelectingTarget)
            {
                Debug.LogWarning(
                    "Target selection is not active."
                );

                return null;
            }

            if (target == null)
            {
                Debug.LogWarning(
                    "Cannot select null target."
                );

                return null;
            }

            if (target.IsDead)
            {
                Debug.LogWarning(
                    $"Cannot target dead enemy → " +
                    $"{target.Data.EnemyName}"
                );

                return null;
            }

            Debug.Log(
                $"TARGET SELECTED → {target.Data.EnemyName}"
            );

            selectedCard = null;

            return target;
        }

        public void CancelTargetSelection()
        {
            if (!IsSelectingTarget)
                return;

            Debug.Log(
                $"TARGET SELECTION CANCELLED → " +
                $"{selectedCard.Data.CardName}"
            );

            selectedCard = null;
        }
    }
}