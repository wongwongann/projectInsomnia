using ProjectInsomnia.Runtime;
using UnityEngine;

namespace ProjectInsomnia.Combat
{
    public class CardPlayController
    {
        private readonly BattleState battleState;
        private readonly CardDeckRuntime deck;
        private readonly CardEffectExecutor effectExecutor;

        public CardPlayController(BattleState battleState, CardDeckRuntime deck)
        {
            this.battleState = battleState;
            this.deck = deck;

            effectExecutor = new CardEffectExecutor(battleState);
        }

        public bool TryPlayCard(CardRuntime card, EnemyRuntime target)
        {
            if (card == null)
            {
                Debug.LogWarning("Cannot play null card.");

                return false;
            }

            if (target == null)
            {
                Debug.LogWarning("Cannot play card without target.");

                return false;
            }

            if (!deck.Hand.Contains(card))
            {
                Debug.LogWarning(
                    $"Cannot play card: " + $"{card.Data.CardName}. " + "Card is not in hand."
                );

                return false;
            }

            if (target.IsDead)
            {
                Debug.LogWarning($"Cannot target dead enemy → " + $"{target.Data.EnemyName}");

                return false;
            }

            int cost = card.Data.Cost;

            if (!battleState.TrySpendShard(cost))
            {
                Debug.Log(
                    $"Cannot play {card.Data.CardName}. "
                        + $"Cost: {cost} | "
                        + $"Current Shard: "
                        + $"{battleState.CurrentShard}"
                );

                return false;
            }

            deck.Discard(card, DiscardReason.Played);

            Debug.Log(
                $"CARD PLAYED → {card.Data.CardName} | "
                    + $"Target: {target.Data.EnemyName} | "
                    + $"Cost: {cost} | "
                    + $"Shard Remaining: "
                    + $"{battleState.CurrentShard}"
            );

            ExecuteCardEffect(card, target);

            return true;
        }

        private void ExecuteCardEffect(CardRuntime card, EnemyRuntime target)
        {
            Debug.Log(
                $"CARD EFFECT → "
                    + $"{card.Data.CardName} | "
                    + $"Type: {card.Data.CardType} | "
                    + $"Target: {target.Data.EnemyName}"
            );

            effectExecutor.Execute(card, target);
        }
    }
}
