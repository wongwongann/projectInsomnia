using UnityEngine;

namespace ProjectInsomnia.Data
{
    [CreateAssetMenu(fileName = "Item_", menuName = "Project Insomnia/Item Data")]
    public class ItemData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField]
        private string itemId;

        [SerializeField]
        private string itemName;

        [TextArea]
        [SerializeField]
        private string description;

        [Header("Affinity")]
        [SerializeField]
        private ItemAffinity affinity;

        [SerializeField]
        private CharacterId dedicatedCharacter;

        [Header("Stats")]
        [SerializeField]
        private StatModifierData[] statModifiers;

        [Header("Effects")]
        [SerializeField]
        private ItemEffectData[] effects;

        public string ItemId => itemId;
        public string ItemName => string.IsNullOrWhiteSpace(itemName) ? name : itemName;
        public string Description => description;

        public ItemAffinity Affinity => affinity;
        public CharacterId DedicatedCharacter => dedicatedCharacter;

        public StatModifierData[] StatModifiers => statModifiers;
        public ItemEffectData[] Effects => effects;
    }
}
