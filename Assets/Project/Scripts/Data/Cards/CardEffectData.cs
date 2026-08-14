using UnityEngine;

namespace ProjectInsomnia.Data
{
    [CreateAssetMenu(
        fileName = "CardEffect_",
        menuName = "Project Insomnia/Card Effect Data"
    )]
    public class CardEffectData : ScriptableObject
    {
        [SerializeField] private string effectName;

        [TextArea]
        [SerializeField] private string description;

        public string EffectName => effectName;
        public string Description => description;
    }
}