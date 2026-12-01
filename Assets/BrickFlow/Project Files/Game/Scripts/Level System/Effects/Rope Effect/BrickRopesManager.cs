using System.Collections.Generic;

namespace BrickFlow
{
    public static class BrickRopesManager
    {
        private static List<BrickRopeEffectBehavior> registeredElements;

        public static void Init()
        {
            registeredElements = new List<BrickRopeEffectBehavior>();
        }

        public static void RegisterElement(BrickRopeEffectBehavior element)
        {
            registeredElements.Add(element);
        }

        public static void UnregisterElement(BrickRopeEffectBehavior element)
        {
            registeredElements.Remove(element);
        }

        public static BrickRopeBehavior GetRopeBehavior(BrickBlockColor color)
        {
            foreach(BrickRopeEffectBehavior element in registeredElements)
            {
                foreach(BrickRopeBehavior rope in element.Ropes)
                {
                    if (!rope.IsCut && rope.RopeColor == color)
                    {
                        return rope;
                    }
                }
            }

            return null;
        }
    }
}
