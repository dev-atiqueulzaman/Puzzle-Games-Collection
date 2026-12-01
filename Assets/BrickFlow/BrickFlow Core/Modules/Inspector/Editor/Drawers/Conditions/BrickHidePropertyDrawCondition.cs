using System.Reflection;
using System;
using System.Collections.Generic;

namespace BrickFlow
{
    [BrickPropertyCondition(typeof(BrickHideAttribute))]
    public class BrickHidePropertyDrawCondition : BrickPropertyCondition
    {
        public override bool CanBeDrawn(BrickCustomInspector editor, FieldInfo fieldInfo, object targetObject, List<Type> nestedTypes)
        {
            return false;
        }
    }
}