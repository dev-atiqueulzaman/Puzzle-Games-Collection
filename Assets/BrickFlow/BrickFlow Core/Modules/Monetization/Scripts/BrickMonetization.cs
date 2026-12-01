namespace BrickFlow
{
    public static class BrickMonetization
    {
        public static bool IsActive { get; private set; }
        public static bool DebugMode { get; private set; }
        public static bool BrickVerboseLogging { get; private set; }

        public static BrickMonetizationSettings Settings { get; private set; }

        public static BrickAdsSettings BrickAdsSettings => Settings.BrickAdsSettings;
        public static BrickIAPSettings BrickIAPSettings => Settings.BrickIAPSettings;

        public static void Init(BrickMonetizationSettings settings)
        {
            Settings = settings;

            UpdateData(settings);
        }

        public static void UpdateData(BrickMonetizationSettings settings)
        {
            IsActive = settings.IsModuleActive;
            DebugMode = settings.DebugMode;
            BrickVerboseLogging = settings.BrickVerboseLogging;
        }
    }
}
