using System.Collections.Generic;
using UnityEngine;
using ProjectInsomnia.Data;
using ProjectInsomnia.Runtime;

namespace ProjectInsomnia.Validation
{
    public class RuntimeValidationTest : MonoBehaviour
    {
        [Header("Test Character")]
        [SerializeField] private CharacterData characterData;

        [Header("Test Enemy")]
        [SerializeField] private EnemyData enemyData;

        private void Start()
        {
            ValidateCharacterRuntime();
            ValidateEnemyRuntime();

            Debug.Log("=================================");
            Debug.Log("PROJECT INSOMNIA RUNTIME VALIDATION");
            Debug.Log("Runtime validation finished.");
            Debug.Log("=================================");
        }

        private void ValidateCharacterRuntime()
        {
            if (characterData == null)
            {
                Debug.LogError("CharacterData is not assigned.");
                return;
            }

            CharacterRuntime character =
                new CharacterRuntime(characterData);

            Debug.Log(
                $"Character Runtime Created: " +
                $"{character.Data.CharacterName}"
            );

            Debug.Log(
                $"HP: {character.CurrentHP}/{character.MaxHP}"
            );

            Debug.Log(
                $"Action Count: " +
                $"{character.CurrentActionCount}/" +
                $"{character.MaxActionCount}"
            );

            bool actionUsed = character.TryUseAction();

            Debug.Log(
                $"Basic Attack Action Test: {actionUsed}"
            );

            Debug.Log(
                $"Action Count After Attack: " +
                $"{character.CurrentActionCount}"
            );

            character.FullRecover();

            Debug.Log(
                $"After Full Recover: " +
                $"{character.CurrentHP}/{character.MaxHP}"
            );

            Debug.Log(
                $"Action Count After Recovery: " +
                $"{character.CurrentActionCount}"
            );
        }

        private void ValidateEnemyRuntime()
        {
            if (enemyData == null)
            {
                Debug.LogError("EnemyData is not assigned.");
                return;
            }

            EnemyRuntime enemy =
                new EnemyRuntime(enemyData);

            Debug.Log(
                $"Enemy Runtime Created: " +
                $"{enemy.Data.EnemyName}"
            );

            Debug.Log(
                $"HP: {enemy.CurrentHP}/{enemy.MaxHP}"
            );
        }
    }
}