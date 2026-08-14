using UnityEngine;

namespace ProjectInsomnia.Data
{
    [CreateAssetMenu(fileName = "Enemy_", menuName = "Project Insomnia/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField]
        private string enemyId;

        [SerializeField]
        private string enemyName;

        [TextArea]
        [SerializeField]
        private string description;

        [Header("Category")]
        [SerializeField]
        private EnemyCategory category;

        [Header("Base Stats")]
        [SerializeField]
        private int baseHP;

        [SerializeField]
        private int baseATK;

        [SerializeField]
        private int baseDEF;

        [Header("Traits")]
        [SerializeField]
        private EnemyTraitData[] traits;

        public string EnemyId => enemyId;
        public string EnemyName => string.IsNullOrWhiteSpace(enemyName) ? name : enemyName;
        public string Description => description;

        public EnemyCategory Category => category;

        public int BaseHP => baseHP;
        public int BaseATK => baseATK;
        public int BaseDEF => baseDEF;

        public EnemyTraitData[] Traits => traits;
    }
}
