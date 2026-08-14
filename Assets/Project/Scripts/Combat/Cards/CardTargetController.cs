using UnityEngine;
using ProjectInsomnia.Runtime;

namespace ProjectInsomnia.Combat
{
    public class CardTargetController
    {
        private readonly BattleState battleState;

        public CardTargetController(BattleState battleState)
        {
            this.battleState = battleState;
        }

        public bool IsValidEnemyTarget(EnemyRuntime enemy)
        {
            if (enemy == null)
            {
                Debug.LogWarning("Target invalid: Enemy is null.");
                return false;
            }

            if (!battleState.Enemies.Contains(enemy))
            {
                Debug.LogWarning(
                    $"Target invalid: {enemy.Data.EnemyName} " +
                    "is not part of current battle."
                );

                return false;
            }

            if (enemy.IsDead)
            {
                Debug.LogWarning(
                    $"Target invalid: {enemy.Data.EnemyName} is dead."
                );

                return false;
            }

            return true;
        }
    }
}