namespace BrickFlow
{
    [BrickStaticUnload]
    public static class BrickConsentData
    {
        public static bool IsConsentGiven { get; private set; } = false;
        public static BrickFlow.BrickAuthorizationTrackingStatus ATTStatus { get; private set; } = BrickFlow.BrickAuthorizationTrackingStatus.NOT_DETERMINED;

        public static void SetATTStatus(BrickFlow.BrickAuthorizationTrackingStatus status)
        {
            ATTStatus = status;
        }

        public static void SetConsentGiven(bool consentGiven)
        {
            IsConsentGiven = consentGiven;
        }

        private static void UnloadStatic()
        {
            IsConsentGiven = false;
            ATTStatus = BrickFlow.BrickAuthorizationTrackingStatus.NOT_DETERMINED;
        }
    }
}
