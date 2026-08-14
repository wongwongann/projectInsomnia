using System.Collections.Generic;
using UnityEngine;
using ProjectInsomnia.Runtime;

namespace ProjectInsomnia.Combat
{
    public class EnemyTurnController
    {
        private readonly BattleState battleState;

        public EnemyTurnController(BattleState battleState)
        {
            this.battleState = battleState;
        }

        public void ExecuteEnemyTurn()
        {
            if (battleState.Phase != BattlePhase.EnemyTurn)
            {
                Debug.LogWarning(
                    "Cannot execute Enemy Turn."
                );

                return;
            }

            Debug.Log("----- ENEMY TURN -----");

            foreach (EnemyRuntime enemy in battleState.Enemies)
            {
                if (enemy == null || enemy.IsDead)
                    continue;

                ShowIntent(enemy);

                ExecuteAttack(enemy);

                if (AreAllCharactersDead())
                {
                    battleState.SetDefeat();
                    Debug.Log("=== DEFEAT ===");
                    return;
                }
            }

            CheckBattleEnd();
        }

        private void ShowIntent(EnemyRuntime enemy)
        {
            Debug.Log(
                $"Enemy Intent: {enemy.Data.EnemyName} " +
                $"will attack."
            );
        }

        private void ExecuteAttack(EnemyRuntime enemy)
        {
            if (enemy == null)
                return;

            if (enemy.IsDead)
                return;

            CharacterRuntime target =
                GetRandomLivingCharacter();

            if (target == null)
            {
                Debug.Log(
                    "ENEMY ATTACK CANCELLED → No living character."
                );

                return;
            }

            int damage = enemy.ATK;

            Debug.Log(
                $"{enemy.Data.EnemyName} attacks " +
                $"{target.Data.CharacterName} " +
                $"for {damage} damage."
            );

            target.TakeDamage(damage);
        }

        private CharacterRuntime GetRandomLivingCharacter()
        {
            List<CharacterRuntime> livingCharacters =
                new List<CharacterRuntime>();

            foreach (CharacterRuntime character
                in battleState.PlayerCharacters)
            {
                if (character == null)
                    continue;

                if (character.IsDead)
                    continue;

                livingCharacters.Add(character);
            }

            if (livingCharacters.Count == 0)
                return null;

            int index =
                Random.Range(0, livingCharacters.Count);

            return livingCharacters[index];
        }

        private bool AreAllCharactersDead()
        {
            foreach (
                CharacterRuntime character
                in battleState.PlayerCharacters)
            {
                if (character == null)
                    continue;

                if (!character.IsDead)
                    return false;
            }

            return true;
        }

        private void CheckBattleEnd()
        {
            bool allCharactersDead = true;

            foreach (CharacterRuntime character
                     in battleState.PlayerCharacters)
            {
                if (!character.IsDead)
                {
                    allCharactersDead = false;
                    break;
                }
            }

            if (allCharactersDead)
            {
                battleState.SetDefeat();
                Debug.Log("BATTLE DEFEAT");
                return;
            }

            bool allEnemiesDead = true;

            foreach (EnemyRuntime enemy in battleState.Enemies)
            {
                if (!enemy.IsDead)
                {
                    allEnemiesDead = false;
                    break;
                }
            }

            if (allEnemiesDead)
            {
                battleState.SetVictory();
                Debug.Log("BATTLE VICTORY");
            }
        }
    }
}