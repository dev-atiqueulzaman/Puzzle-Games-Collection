using System;

namespace BrickFlow
{
    public static class BrickRewardsUtils
    {
        public static Type GetViewTypeFor(Type rewardType)
        {
            BrickRewardsMap.ViewMap.TryGetValue(rewardType, out Type viewType);

            return viewType;
        }
    }
}