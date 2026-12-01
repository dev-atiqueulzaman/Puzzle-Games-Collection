using System;
using System.Collections.Generic;
using System.Linq;

namespace BrickFlow
{
    public static class BrickCustomAttributesDatabase
    {
        private static Dictionary<Type, BrickPropertyGrouper> groupersAttributes;
        private static Dictionary<Type, BrickPropertyCondition> conditionAttributes;

        static BrickCustomAttributesDatabase()
        {
            CacheDrawer(out groupersAttributes, typeof(BrickPropertyGrouperAttribute));
            CacheDrawer(out conditionAttributes, typeof(BrickPropertyConditionAttribute));
        }

        public static BrickPropertyGrouper GetGroupAttribute(Type attributeType)
        {
            if (groupersAttributes.TryGetValue(attributeType, out BrickPropertyGrouper grouper)) { return grouper; }

            return null;
        }

        public static BrickPropertyCondition GetConditionAttribute(Type attributeType)
        {
            if (conditionAttributes.TryGetValue(attributeType, out BrickPropertyCondition condition)) { return condition; }

            return null;
        }

        private static void CacheDrawer<T>(out Dictionary<Type, T> dictionary, Type attributeType)
        {
            dictionary = new Dictionary<Type, T>();

            Type drawerType = typeof(T);

            IEnumerable<Type> types = drawerType.Assembly.GetTypes().Where(x => !x.IsAbstract && x.IsSubclassOf(drawerType));
            foreach (Type t in types)
            {
                BrickBaseAttribute attribute = (BrickBaseAttribute)Attribute.GetCustomAttribute(t, attributeType);
                if (attribute != null)
                {
                    dictionary.Add(attribute.TargetAttributeType, (T)Activator.CreateInstance(t));
                }
            }
        }
    }
}

