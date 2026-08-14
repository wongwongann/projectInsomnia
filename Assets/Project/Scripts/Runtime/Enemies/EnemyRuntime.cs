using ProjectInsomnia.Data;

namespace ProjectInsomnia.Runtime
{
    public class EnemyRuntime
    {
        public EnemyData Data { get; }

        public int MaxHP { get; private set; }
        public int CurrentHP { get; private set; }

        public int ATK { get; private set; }
        public int DEF { get; private set; }

        public bool IsDead => CurrentHP <= 0;

        public EnemyRuntime(EnemyData data)
        {
            Data = data;

            InitializeFromData();
        }

        private void InitializeFromData()
        {
            MaxHP = Data.BaseHP;
            CurrentHP = MaxHP;

            ATK = Data.BaseATK;
            DEF = Data.BaseDEF;
        }

        public void TakeDamage(int damage)
        {
            if (IsDead)
                return;

            int finalDamage = damage - DEF;

            if (finalDamage < 0)
                finalDamage = 0;

            CurrentHP -= finalDamage;

            if (CurrentHP < 0)
                CurrentHP = 0;
        }

        public void Heal(int amount)
        {
            if (IsDead)
                return;

            CurrentHP += amount;

            if (CurrentHP > MaxHP)
                CurrentHP = MaxHP;
        }

        public void FullRecover()
        {
            CurrentHP = MaxHP;
        }

        public bool CanBeTargeted()
        {
            return !IsDead;
        }
    }
}
