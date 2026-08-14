using UnityEngine;

namespace ProjectInsomnia.Data
{
    [System.Serializable]
    public class CardEvolutionData
    {
        [Header("Evolution")]
        [SerializeField] private string evolutionName;

        [TextArea]
        [SerializeField] private string description;

        [SerializeField] private int cardPower;

        [Header("Effect")]
        [SerializeField] private CardEffectData[] effects;

        public string EvolutionName => evolutionName;
        public string Description => description;
        public int CardPower => cardPower;
        public CardEffectData[] Effects => effects;
    }
}