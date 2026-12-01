// Auto-generated file. Do not edit.
using System;
using System.Collections.Generic;

namespace BrickFlow
{
    public static class BrickRewardsMap
    {
        public static Dictionary<Type, Type> ViewMap { get; } = GetMap();

        public static Dictionary<Type, Type> GetMap()
        {
            Dictionary<Type, Type> map = new Dictionary<Type, Type>();
            map[typeof(BrickFlow.BrickLivesReward)] = typeof(BrickFlow.BrickLivesRewardView);
            map[typeof(BrickFlow.BrickLivesMaxLivesReward)] = typeof(BrickFlow.BrickLivesRewardView);
            map[typeof(BrickFlow.BrickPUReward)] = typeof(BrickFlow.BrickPURewardView);
            map[typeof(BrickFlow.BrickNoAdsReward)] = typeof(BrickFlow.BrickNoAdsRewardView);
            map[typeof(BrickFlow.BrickCurrencyReward)] = typeof(BrickFlow.BrickCurrencyRewardView);
            map[typeof(BrickFlow.BrickSkinReward)] = typeof(BrickFlow.BrickSkinRewardView);
            map[typeof(BrickFlow.BrickLivesInfiniteModeReward)] = typeof(BrickFlow.BrickLivesInfiniteModeRewardView);

            return map;
        }
    }
}