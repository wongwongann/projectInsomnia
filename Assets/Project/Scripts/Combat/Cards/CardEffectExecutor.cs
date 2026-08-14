using UnityEngine;
using ProjectInsomnia.Runtime;
using ProjectInsomnia.Data;

namespace ProjectInsomnia.Combat
{
    public class CardEffectExecutor
    {
        private readonly BattleState battleState;

        public CardEffectExecutor(BattleState battleState)
        {
            this.battleState = battleState;
        }

        public void Execute(CardRuntime card)
        {
            Execute(card, null);
        }

        public void Execute(CardRuntime card, EnemyRuntime target)
        {
            if (card == null)
            {
                Debug.LogWarning("Cannot execute effect: card is null.");
                return;
            }

            switch (card.Data.EffectType)
            {
                case CardEffectType.Damage:
                    ExecuteDamage(card, target);
                    break;

                default:
                    Debug.LogWarning(
                        $"Card effect not implemented: {card.Data.EffectType}"
                    );
                    break;
            }
        }

        private void ExecuteDamage(CardRuntime card, EnemyRuntime target)
        {
            if (target == null)
            {
                Debug.LogWarning($"Damage card has no target: {card.Data.CardName}");
                return;
            }

            if (target.IsDead)
            {
                Debug.LogWarning($"Damage target is dead: {target.Data.EnemyName}");
                return;
            }

            int oldHP = target.CurrentHP;

            target.TakeDamage(card.Data.CardPower);

            Debug.Log(
                $"CARD DAMAGE → {card.Data.CardName} | " +
                $"Target: {target.Data.EnemyName} | " +
                $"Power: {card.Data.CardPower}"
            );

            Debug.Log(
                $"ENEMY HP → {target.Data.EnemyName} | " +
                $"{oldHP} → {target.CurrentHP}"
            );

            if (battleState.AreAllEnemiesDead())
            {
                battleState.SetVictory();

                Debug.Log("=================================");
                Debug.Log("BATTLE VICTORY");
                Debug.Log("=================================");
            }
        }
    }
}