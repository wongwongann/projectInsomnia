using System.Collections.Generic;
using ProjectInsomnia.Combat;

namespace ProjectInsomnia.Runtime
{
    public class BattleState
    {
        public List<CharacterRuntime> PlayerCharacters { get; }
        public List<EnemyRuntime> Enemies { get; }

        public int CurrentShard { get; private set; }
        public int MaxShard { get; }

        public int TurnNumber { get; private set; }

        public BattlePhase Phase { get; private set; }

        public bool IsBattleOver => Phase == BattlePhase.Victory || Phase == BattlePhase.Defeat;

        public BattleState(
            List<CharacterRuntime> playerCharacters,
            List<EnemyRuntime> enemies,
            int startingShard,
            int maxShard
        )
        {
            PlayerCharacters = playerCharacters;
            Enemies = enemies;

            CurrentShard = startingShard;
            MaxShard = maxShard;

            TurnNumber = 0;
            Phase = BattlePhase.None;
        }

        public void AddShard(int amount)
        {
            if (amount <= 0)
                return;

            CurrentShard += amount;

            if (CurrentShard > MaxShard)
                CurrentShard = MaxShard;
        }

        public bool TrySpendShard(int amount)
        {
            if (amount < 0)
                return false;

            if (CurrentShard < amount)
                return false;

            CurrentShard -= amount;

            return true;
        }

        public void StartPlayerTurn()
        {
            TurnNumber++;
            Phase = BattlePhase.PlayerTurn;

            foreach (CharacterRuntime character in PlayerCharacters)
            {
                if (character == null)
                    continue;

                if (!character.IsDead)
                    character.ResetActionCount();
            }
        }

        public void StartEnemyTurn()
        {
            Phase = BattlePhase.EnemyTurn;
        }

        public void SetVictory()
        {
            Phase = BattlePhase.Victory;
        }

        public void SetDefeat()
        {
            Phase = BattlePhase.Defeat;
        }

        public bool AreAllEnemiesDead()
        {
            foreach (EnemyRuntime enemy in Enemies)
            {
                if (enemy == null)
                    continue;

                if (!enemy.IsDead)
                    return false;
            }

            return true;
        }
    }
}
