using ProjectInsomnia.Runtime;
using UnityEngine;

namespace ProjectInsomnia.Combat
{
    public class PlayerTurnController
    {
        private readonly BattleState battleState;

        public PlayerTurnController(BattleState battleState)
        {
            this.battleState = battleState;
        }

        public bool TryBasicAttack(CharacterRuntime attacker, EnemyRuntime target)
        {
            if (battleState.Phase != BattlePhase.PlayerTurn)
            {
                Debug.LogWarning("Basic Attack can only be performed during Player Turn.");

                return false;
            }

            if (attacker == null)
            {
                Debug.LogWarning("Cannot attack: character is null.");

                return false;
            }

            if (attacker.IsDead)
            {
                Debug.LogWarning($"Cannot attack → {attacker.Data.CharacterName} is dead.");

                return false;
            }

            if (target == null)
            {
                Debug.LogWarning("Cannot attack: target is null.");

                return false;
            }

            if (target.IsDead)
            {
                Debug.LogWarning($"Cannot attack dead enemy → {target.Data.EnemyName}");

                return false;
            }

            if (!attacker.TryUseAction())
            {
                Debug.Log($"{attacker.Data.CharacterName} " + "has no Action Count remaining.");

                return false;
            }

            int damage = attacker.ATK;

            target.TakeDamage(damage);

            Debug.Log(
                $"{attacker.Data.CharacterName} attacks "
                    + $"{target.Data.EnemyName} for {damage} damage."
            );

            return true;
        }
    }
}
