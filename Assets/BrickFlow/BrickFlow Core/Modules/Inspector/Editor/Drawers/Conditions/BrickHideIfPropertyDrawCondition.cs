using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

namespace BrickFlow
{
    [BrickPropertyCondition(typeof(BrickHideIfAttribute))]
    public class BrickHideIfPropertyDrawCondition : BrickPropertyCondition
    {
        public override bool CanBeDrawn(BrickCustomInspector editor, FieldInfo fieldInfo, object targetObject, List<Type> nestedTypes)
        {
            BrickHideIfAttribute hideIfAttribute = BrickPropertyUtility.GetAttribute<BrickHideIfAttribute>(fieldInfo);

            foreach (Type type in nestedTypes)
            {
                FieldInfo conditionField = type.GetField(hideIfAttribute.ConditionName, BrickReflectionUtils.FLAGS_INSTANCE);
                if (conditionField != null && conditionField.FieldType == BrickPropertyUtility.TYPE_BOOL)
                {
                    return !(bool)conditionField.GetValue(targetObject);
                }

                PropertyInfo propertyInfo = type.GetProperty(hideIfAttribute.ConditionName, BrickReflectionUtils.FLAGS_INSTANCE);
                if (propertyInfo != null && propertyInfo.PropertyType == BrickPropertyUtility.TYPE_BOOL)
                {
                    return !(bool)propertyInfo.GetValue(targetObject);
                }

                MethodInfo conditionMethod = type.GetMethod(hideIfAttribute.ConditionName, BrickReflectionUtils.FLAGS_INSTANCE);
                if (conditionMethod != null && conditionMethod.ReturnType == BrickPropertyUtility.TYPE_BOOL && conditionMethod.GetParameters().Length == 0)
                {
                    return !(bool)conditionMethod.Invoke(targetObject, null);
                }
            }

            return true;
        }
    }
}