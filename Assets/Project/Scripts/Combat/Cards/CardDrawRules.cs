using UnityEngine;

namespace ProjectInsomnia.Combat
{
    public static class CardDrawRules
    {
        public const int MIN_DRAW = 2;
        public const int MAX_DRAW = 8;

        public static int CalculateMinimumDraw(
            int mindLevel)
        {
            int halfMindLevel =
                Mathf.CeilToInt(mindLevel / 2f);

            return Mathf.Clamp(
                halfMindLevel,
                MIN_DRAW,
                MAX_DRAW
            );
        }

        public static int CalculateDrawCount(
            int mindLevel)
        {
            int minimumDraw =
                CalculateMinimumDraw(mindLevel);

            return Random.Range(
                minimumDraw,
                MAX_DRAW + 1
            );
        }
    }
}