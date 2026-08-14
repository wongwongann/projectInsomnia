using UnityEngine;

namespace ProjectInsomnia.Data
{
    [CreateAssetMenu(
        fileName = "EnemyTrait_",
        menuName = "Project Insomnia/Enemy Trait Data"
    )]
    public class EnemyTraitData : ScriptableObject
    {
        [SerializeField] private string traitName;

        [TextArea(2, 5)]
        [SerializeField] private string description;

        public string TraitName => traitName;
        public string Description => description;
    }
}