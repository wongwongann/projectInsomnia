using UnityEngine;
using ProjectInsomnia.Data;

namespace ProjectInsomnia.Validation
{
    public class DataValidationTest : MonoBehaviour
    {
        [Header("Characters")]
        [SerializeField] private CharacterData[] characters;

        [Header("Enemies")]
        [SerializeField] private EnemyData[] enemies;

        [Header("Items")]
        [SerializeField] private ItemData[] items;

        private void Start()
        {
            ValidateCharacters();
            ValidateEnemies();
            ValidateItems();

            Debug.Log("=================================");
            Debug.Log("PROJECT INSOMNIA DATA VALIDATION");
            Debug.Log("Validation finished.");
            Debug.Log("=================================");
        }

        private void ValidateCharacters()
        {
            Debug.Log("----- CHARACTER DATA -----");

            if (characters == null || characters.Length == 0)
            {
                Debug.LogWarning("No CharacterData assigned.");
                return;
            }

            foreach (CharacterData character in characters)
            {
                if (character == null)
                {
                    Debug.LogWarning("Character slot contains NULL.");
                    continue;
                }

                Debug.Log(
                    $"Character: {character.CharacterName} | " +
                    $"ATK: {character.BaseATK} | " +
                    $"DEF: {character.BaseDEF} | " +
                    $"HP: {character.BaseHP} | " +
                    $"Action Count: {character.BaseActionCount} | " +
                    $"Card Strength: {character.BaseCardStrength}"
                );

                ValidateCharacterCards(character);
            }
        }

        private void ValidateCharacterCards(CharacterData character)
        {
            CardData[] cards = character.StartingCards;

            if (cards == null || cards.Length == 0)
            {
                Debug.LogWarning(
                    $"{character.CharacterName} has no starting cards."
                );

                return;
            }

            foreach (CardData card in cards)
            {
                if (card == null)
                {
                    Debug.LogWarning(
                        $"{character.CharacterName} contains a NULL card reference."
                    );

                    continue;
                }

                Debug.Log(
                    $"    Card: {card.CardName} | " +
                    $"Cost: {card.Cost} | " +
                    $"Power: {card.CardPower}"
                );
            }
        }

        private void ValidateEnemies()
        {
            Debug.Log("----- ENEMY DATA -----");

            if (enemies == null || enemies.Length == 0)
            {
                Debug.LogWarning("No EnemyData assigned.");
                return;
            }

            foreach (EnemyData enemy in enemies)
            {
                if (enemy == null)
                {
                    Debug.LogWarning("Enemy slot contains NULL.");
                    continue;
                }

                Debug.Log(
                    $"Enemy: {enemy.EnemyName} | " +
                    $"Category: {enemy.Category} | " +
                    $"HP: {enemy.BaseHP} | " +
                    $"ATK: {enemy.BaseATK} | " +
                    $"DEF: {enemy.BaseDEF}"
                );
            }
        }

        private void ValidateItems()
        {
            Debug.Log("----- ITEM DATA -----");

            if (items == null || items.Length == 0)
            {
                Debug.LogWarning("No ItemData assigned.");
                return;
            }

            foreach (ItemData item in items)
            {
                if (item == null)
                {
                    Debug.LogWarning("Item slot contains NULL.");
                    continue;
                }

                Debug.Log(
                    $"Item: {item.ItemName} | " +
                    $"Affinity: {item.Affinity}"
                );

                ValidateItemModifiers(item);
            }
        }

        private void ValidateItemModifiers(ItemData item)
        {
            StatModifierData[] modifiers = item.StatModifiers;

            if (modifiers == null || modifiers.Length == 0)
            {
                Debug.Log($"    {item.ItemName} has no stat modifiers.");
                return;
            }

            foreach (StatModifierData modifier in modifiers)
            {
                Debug.Log(
                    $"    Modifier: {modifier.stat} " +
                    $"{modifier.flatValue:+#;-#;0}"
                );
            }
        }
    }
}