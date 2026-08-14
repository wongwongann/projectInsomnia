using UnityEngine;
using ProjectInsomnia.Runtime;

namespace ProjectInsomnia.Combat
{
    public class TurnManager
    {
        private readonly BattleState battleState;

        private const int SHARD_REGEN_PER_TURN = 2;

        public TurnManager(BattleState battleState)
        {
            this.battleState = battleState;
        }

        public void StartPlayerTurn()
        {
            battleState.StartPlayerTurn();

            battleState.AddShard(SHARD_REGEN_PER_TURN);

            Debug.Log(
                $"PLAYER TURN {battleState.TurnNumber} | " +
                $"Shard: {battleState.CurrentShard}/{battleState.MaxShard}"
            );
        }

        public void EndPlayerTurn()
        {
            if (battleState.Phase != BattlePhase.PlayerTurn)
            {
                Debug.LogWarning(
                    "Cannot end Player Turn because it is not Player Turn."
                );

                return;
            }

            battleState.StartEnemyTurn();

            Debug.Log("ENEMY TURN");
        }
    }
}