using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BrickFlow
{
    public static class BrickEditorEffectsHelper
    {
#if UNITY_EDITOR
        private static Dictionary<BrickBlockEffectType, int> blockEffectsMap = new Dictionary<BrickBlockEffectType, int>();
#endif

        public static int GetSortingOrder(BrickBlockEffectType effectType)
        {
            int sortingOrder = 0;

#if UNITY_EDITOR
            blockEffectsMap.TryGetValue(effectType, out sortingOrder);
#endif

            return sortingOrder;
        }

#if UNITY_EDITOR
        [InitializeOnLoadMethod]
        public static void Init()
        {
            BrickLevelDatabase levelDatabase = BrickEditorUtils.GetAsset<BrickLevelDatabase>();
            if (levelDatabase == null) return;

            BrickLevelBlockEffectData[] effects = levelDatabase.Effects;
            if (effects.IsNullOrEmpty()) return;

            blockEffectsMap = new Dictionary<BrickBlockEffectType, int>();
            foreach (BrickLevelBlockEffectData effect in effects)
            {
                blockEffectsMap.Add(effect.Type, effect.Behavior.EffectSortingOrder);
            }
        }
#endif
    }
}
