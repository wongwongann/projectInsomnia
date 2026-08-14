using UnityEngine;
using ProjectInsomnia.Runtime;
using ProjectInsomnia.Data;

namespace ProjectInsomnia.Combat
{
    public class CardDiscardController
    {
        private readonly CardDeckRuntime deck;
        private readonly BattleState battleState;

        public CardDiscardController(CardDeckRuntime deck, BattleState battleState)
        {
            this.deck = deck;
            this.battleState = battleState;
        }

        public bool ManualDiscard(CardRuntime card)
        {
            if (card == null)
            {
                Debug.LogWarning("Manual Discard gagal: Card null.");

                return false;
            }

            if (!deck.Hand.Contains(card))
            {
                Debug.LogWarning(
                    $"Manual Discard gagal: " + $"{card.Data.CardName} " + $"tidak ada di Hand."
                );

                return false;
            }

            int shardBefore = battleState.CurrentShard;

            deck.Discard(card, DiscardReason.Manual);

            if (card.Data.Cost >= 2)
            {
                battleState.AddShard(1);

                Debug.Log(
                    $"Manual Discard Reward → "
                        + $"{card.Data.CardName} | "
                        + $"Cost: {card.Data.Cost} | "
                        + $"Shard: {shardBefore} → "
                        + $"{battleState.CurrentShard}"
                );
            }
            else
            {
                Debug.Log(
                    $"Manual Discard → "
                        + $"{card.Data.CardName} | "
                        + $"Cost: {card.Data.Cost} | "
                        + $"Shard unchanged: "
                        + $"{battleState.CurrentShard}"
                );
            }

            return true;
        }
    }
}
