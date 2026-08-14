using ProjectInsomnia.Data;
using UnityEngine;

namespace ProjectInsomnia.Runtime
{
    public class CharacterRuntime
    {
        public CharacterData Data { get; }

        public int MaxHP { get; private set; }
        public int CurrentHP { get; private set; }

        public int ATK { get; private set; }
        public int DEF { get; private set; }

        public int MaxActionCount { get; private set; }
        public int CurrentActionCount { get; private set; }

        public int CardStrength { get; private set; }

        public bool IsDead => CurrentHP <= 0;

        public CharacterRuntime(CharacterData data)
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

            MaxActionCount = Data.BaseActionCount;
            CurrentActionCount = MaxActionCount;

            CardStrength = Data.BaseCardStrength;
        }

        public void TakeDamage(int damage)
        {
            if (IsDead)
                return;

            int finalDamage = damage - DEF;

            if (finalDamage < 0)
                finalDamage = 0;

            int previousHP = CurrentHP;

            CurrentHP -= finalDamage;

            if (CurrentHP < 0)
                CurrentHP = 0;

            Debug.Log(
                $"PLAYER HP → {Data.CharacterName} | " +
                $"{previousHP} → {CurrentHP}"
            );

            if (CurrentHP <= 0 && previousHP > 0)
            {
                Debug.Log(
                    $"CHARACTER DEATH → {Data.CharacterName}"
                );
            }
        }

        public void Heal(int amount)
        {
            if (IsDead)
                return;

            CurrentHP += amount;

            if (CurrentHP > MaxHP)
                CurrentHP = MaxHP;
        }

        public bool TryUseAction()
        {
            if (CurrentActionCount <= 0)
                return false;

            CurrentActionCount--;

            return true;
        }

        public void ResetActionCount()
        {
            CurrentActionCount = MaxActionCount;
        }

        public void FullRecover()
        {
            CurrentHP = MaxHP;
            CurrentActionCount = MaxActionCount;
        }
    }
}