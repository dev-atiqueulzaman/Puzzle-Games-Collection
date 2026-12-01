using System;

namespace BrickFlow
{
    [BrickStaticUnload]
    public static partial class BrickAnalyticsModules
    {
        private static BrickBaseAnalyticsModule[] analyticsModules;

        public static void Init()
        {
            analyticsModules = GetAnalyticsModules();
        }

        public static void OnModuleInitialized<T>()
        {
            Type type = typeof(T);

            if(!analyticsModules.IsNullOrEmpty())
            {
                foreach (BrickBaseAnalyticsModule analyticsModule in analyticsModules)
                {
                    if (analyticsModule.GetType() == type)
                        analyticsModule.Init();
                }
            }
        }

        private static void UnloadStatic()
        {
            analyticsModules = null;
        }
    }
}
