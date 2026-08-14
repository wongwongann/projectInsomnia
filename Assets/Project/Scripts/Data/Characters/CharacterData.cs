using UnityEngine;

namespace ProjectInsomnia.Data
{
    [CreateAssetMenu(fileName = "Character_", menuName = "Project Insomnia/Character Data")]
    public class CharacterData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField]
        private CharacterId characterId;

        [SerializeField]
        private string characterName;

        [TextArea]
        [SerializeField]
        private string description;

        [Header("Base Stats")]
        [SerializeField]
        private int baseATK;

        [SerializeField]
        private int baseDEF;

        [SerializeField]
        private int baseHP;

        [SerializeField]
        private int baseActionCount;

        [SerializeField]
        private int baseCardStrength;

        [Header("Cards")]
        [SerializeField]
        private CardData[] startingCards;

        [Header("Talent")]
        [SerializeField]
        private TalentData talent;

        [Header("Equipment")]
        [SerializeField]
        private ItemData[] dedicatedItems;

        public CharacterId CharacterId => characterId;
        public string CharacterName =>
            string.IsNullOrWhiteSpace(characterName) ? name : characterName;
        public string Description => description;

        public int BaseATK => baseATK;
        public int BaseDEF => baseDEF;
        public int BaseHP => baseHP;
        public int BaseActionCount => baseActionCount;
        public int BaseCardStrength => baseCardStrength;

        public CardData[] StartingCards => startingCards;
        public TalentData Talent => talent;
        public ItemData[] DedicatedItems => dedicatedItems;
    }
}
