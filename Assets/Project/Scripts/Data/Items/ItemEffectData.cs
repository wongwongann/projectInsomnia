using UnityEngine;

namespace ProjectInsomnia.Data
{
    [CreateAssetMenu(
        fileName = "ItemEffect_",
        menuName = "Project Insomnia/Item Effect Data"
    )]
    public class ItemEffectData : ScriptableObject
    {
        [SerializeField] private string effectName;

        [TextArea(2, 5)]
        [SerializeField] private string description;

        public string EffectName => effectName;
        public string Description => description;
    }
}