using System.Collections.Generic;

namespace BrickFlow
{
    public static class BrickChainManager
    {
        private static List<BrickIChainElement> registeredElements;

        public static void Init()
        {
            registeredElements = new List<BrickIChainElement>();
        }

        public static void RegisterElement(BrickIChainElement element)
        {
            registeredElements.Add(element);
        }

        public static void UnregisterElement(BrickIChainElement element)
        {
            registeredElements.Remove(element);
        }

        public static BrickIChainElement GetChainElement()
        {
            BrickIChainElement result = null;
            int minKeysLeft = int.MaxValue;

            foreach (BrickIChainElement element in registeredElements)
            {
                if (element.KeysLeft > 0 && element.KeysLeft < minKeysLeft)
                {
                    minKeysLeft = element.KeysLeft;
                    result = element;
                }
            }

            return result;
        }
    }
}
