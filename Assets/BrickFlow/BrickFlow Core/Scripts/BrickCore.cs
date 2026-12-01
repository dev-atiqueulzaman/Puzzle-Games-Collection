namespace BrickFlow
{
    public static class BrickCore
    {
        public static bool IsMonetizationActive()
        {
#if MODULE_MONETIZATION
            return BrickMonetization.IsActive;
#else
            return false;
#endif
        }
    }
}
