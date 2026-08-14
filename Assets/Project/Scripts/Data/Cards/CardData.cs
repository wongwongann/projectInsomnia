using UnityEngine;

namespace ProjectInsomnia.Data
{
    [CreateAssetMenu(fileName = "Card_", menuName = "Project Insomnia/Card Data")]
    public class CardData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField]
        private string cardId;

        [SerializeField]
        private string cardName;

        [TextArea]
        [SerializeField]
        private string description;

        [Header("Card")]
        [SerializeField]
        private CardType cardType;

        [SerializeField]
        private CardEffectType effectType;

        [SerializeField]
        private CardTargetType targetType;

        [SerializeField]
        private int cost;

        [SerializeField]
        private int cardPower;

        [Header("Tags")]
        [SerializeField]
        private CardTag[] tags;

        [Header("Evolution")]
        [SerializeField]
        private CardEvolutionData ex1;

        [SerializeField]
        private CardEvolutionData ex2;

        public string CardId => cardId;
        public string CardName => string.IsNullOrWhiteSpace(cardName) ? name : cardName;
        public string Description => description;

        public CardType CardType => cardType;
        public CardEffectType EffectType => effectType;
        public CardTargetType TargetType => targetType;
        public int Cost => cost;
        public int CardPower => cardPower;

        public CardTag[] Tags => tags;

        public CardEvolutionData EX1 => ex1;
        public CardEvolutionData EX2 => ex2;
    }
}
