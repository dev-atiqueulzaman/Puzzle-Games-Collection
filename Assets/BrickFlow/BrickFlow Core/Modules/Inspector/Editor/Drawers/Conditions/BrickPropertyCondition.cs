using System.Collections.Generic;
using System.Reflection;
using System;

namespace BrickFlow
{
    public abstract class BrickPropertyCondition
    {
        public abstract bool CanBeDrawn(BrickCustomInspector editor, FieldInfo fieldInfo, object targetObject, List<Type> nestedTypes);
    }
}
