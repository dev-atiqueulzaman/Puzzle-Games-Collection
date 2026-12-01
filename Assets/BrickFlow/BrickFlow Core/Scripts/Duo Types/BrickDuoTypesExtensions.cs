using UnityEngine;

namespace BrickFlow
{
    public static class BrickDuoTypesExtensions
    {
        public static int Range(this BrickDuoInt duoInt)
        {
            return Random.Range(duoInt.firstValue, duoInt.secondValue);
        }

        public static float Range(this BrickDuoFloat duoFloat)
        {
            return Random.Range(duoFloat.firstValue, duoFloat.secondValue);
        }
    }
}
