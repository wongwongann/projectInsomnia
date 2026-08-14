using UnityEngine;

namespace ProjectInsomnia.Data
{
    public enum CharacterId
    {
        Strangler,
        Lockie,
        SkullWraith
    }

    public enum EnemyCategory
    {
        Light,
        Medium,
        Heavy,
        Boss
    }

    public enum CardType
    {
        Heal,
        Buff,
        Debuff,
        DPS,
        Special
    }

    public enum CardTag
    {
        None,
        // Tambahkan tag baru ketika desain card sudah membutuhkannya.
    }

    public enum TargetType
    {
        Self,
        SingleAlly,
        AllAllies,
        SingleEnemy,
        AllEnemies,
        AdjacentEnemies,
        AdjacentAllies
    }

    public enum ItemAffinity
    {
        None,
        CharacterSpecific
    }

    public enum StatType
    {
        ATK,
        DEF,
        HP,
        ActionCount,
        CardStrength
    }
}