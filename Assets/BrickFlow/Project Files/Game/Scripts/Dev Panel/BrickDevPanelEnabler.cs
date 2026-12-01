namespace BrickFlow
{
    [BrickStaticUnload]
    public static class BrickDevPanelEnabler
    {
        private static BrickDevPanelSettings settings;
        public static bool IsActive { get; private set; }

        public static SimpleBoolCallback StateChanged;

        static BrickDevPanelEnabler()
        {
            if(settings != null)
            {
                IsActive = settings.IsEnabled;
            }
            else
            {
                IsActive = false;
            }
        }

        public static void LinkSettings(BrickDevPanelSettings settings)
        {
            BrickDevPanelEnabler.settings = settings;

            if (settings != null)
            {
                IsActive = settings.IsEnabled;
            }
            else
            {
                IsActive = false;
            }
        }

        public static void UpdateState()
        {
            if (settings == null) return;

            if (IsActive != settings.IsEnabled)
            {
                IsActive = settings.IsEnabled;

                StateChanged?.Invoke(IsActive);
            }
        }

        private static void UnloadStatic()
        {
            IsActive = false;

            settings = null;
            StateChanged = null;
        }
    }
}