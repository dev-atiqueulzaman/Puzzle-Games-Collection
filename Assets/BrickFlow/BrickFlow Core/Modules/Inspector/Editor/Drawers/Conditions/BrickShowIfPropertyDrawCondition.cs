using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace BrickFlow
{
    [BrickPropertyCondition(typeof(BrickShowIfAttribute))]
    public class BrickShowIfPropertyDrawCondition : BrickPropertyCondition
    {
        public override bool CanBeDrawn(BrickCustomInspector editor, FieldInfo fieldInfo, object targetObject, List<Type> nestedTypes)
        {
            BrickShowIfAttribute showIfAttribute = BrickPropertyUtility.GetAttribute<BrickShowIfAttribute>(fieldInfo);

            foreach (Type type in nestedTypes)
            {
                FieldInfo conditionField = type.GetField(showIfAttribute.ConditionName, BrickReflectionUtils.FLAGS_INSTANCE);
                if (conditionField != null && conditionField.FieldType == BrickPropertyUtility.TYPE_BOOL)
                {
                    return (bool)conditionField.GetValue(targetObject);
                }

                PropertyInfo propertyInfo = type.GetProperty(showIfAttribute.ConditionName, BrickReflectionUtils.FLAGS_INSTANCE);
                if (propertyInfo != null && propertyInfo.PropertyType == BrickPropertyUtility.TYPE_BOOL)
                {
                    return (bool)propertyInfo.GetValue(targetObject);
                }

                MethodInfo conditionMethod = type.GetMethod(showIfAttribute.ConditionName, BrickReflectionUtils.FLAGS_INSTANCE);
                if (conditionMethod != null && conditionMethod.ReturnType == BrickPropertyUtility.TYPE_BOOL && conditionMethod.GetParameters().Length == 0)
                {
                    return (bool)conditionMethod.Invoke(targetObject, null);
                }
            }

            return true;
        }
    }
}