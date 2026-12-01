using UnityEditor;
using System;
using System.Reflection;
using System.Collections.Generic;
using System.Linq;

namespace BrickFlow
{
    public static class BrickPropertyUtility
    {
        public static readonly Type TYPE_BOOL = typeof(bool);

        public static BrickGUIRenderer[] GroupRenderers(BrickCustomInspector editor, IEnumerable<BrickGUIRenderer> baseRenderers)
        {
            List<BrickGroupGUIRenderer> groupGUIRenderers = new List<BrickGroupGUIRenderer>();

            IGrouping<BrickGroupAttribute, BrickGUIRenderer>[] groupRenderers = baseRenderers.Where(x => x.BrickGroupAttribute != null).GroupBy(x => x.BrickGroupAttribute).ToArray();
            foreach (IGrouping<BrickGroupAttribute, BrickGUIRenderer> group in groupRenderers)
            {
                groupGUIRenderers.Add(new BrickGroupGUIRenderer(editor, group.Key, group.ToList()));
            }

            Dictionary<string, BrickGroupGUIRenderer> groupsDictionary = groupGUIRenderers.ToDictionary(g => g.GroupID, g => g);

            for (int i = 0; i < groupGUIRenderers.Count; i++)
            {
                BrickGroupGUIRenderer group = groupGUIRenderers[i];
                if (!string.IsNullOrEmpty(group.ParentPath))
                {
                    if (groupsDictionary.TryGetValue(group.ParentPath, out var parentGroup))
                    {
                        parentGroup.AddRenderer(group);
                        groupGUIRenderers.Remove(group);

                        i--;
                    }
                }
            }

            BrickGUIRenderer[] groupedRenderers = groupGUIRenderers.Concat(baseRenderers.Where(x => x.BrickGroupAttribute == null)).OrderBy(x => x.Order).ToArray();

            groupGUIRenderers = null; 
            groupsDictionary = null;

            return groupedRenderers;
        }

        public static T GetAttribute<T>(FieldInfo fieldInfo) where T : Attribute
        {
            if (fieldInfo != null)
                return fieldInfo.GetCustomAttribute<T>();

            return null;
        }

        public static T GetAttribute<T>(PropertyInfo propertyInfo) where T : Attribute
        {
            if (propertyInfo != null)
                return propertyInfo.GetCustomAttribute<T>();

            return null;
        }

        public static T GetAttribute<T>(SerializedProperty property) where T : Attribute
        {
            T[] attributes = GetAttributes<T>(property);
            if (attributes != null && attributes.Length > 0)
                return attributes[0];

            return null;
        }

        public static T[] GetAttributes<T>(SerializedProperty property) where T : Attribute
        {
            Type targetType = property.serializedObject.targetObject.GetType();

            foreach (Type type in GetClassNestedTypes(targetType))
            {
                FieldInfo fieldInfo = type.GetField(property.name, BrickReflectionUtils.FLAGS_INSTANCE);
                if (fieldInfo != null)
                {
                    return (T[])Attribute.GetCustomAttributes(fieldInfo, typeof(T));
                }
            }

            return null;
        }

        public static UnityEngine.Object GetTargetObject(SerializedProperty property)
        {
            return property.serializedObject.targetObject;
        }

        public static string GetSubstringBeforeLastSlash(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            int lastSlashIndex = input.LastIndexOf('/');

            if (lastSlashIndex == -1 || lastSlashIndex == input.Length - 1)
            {
                return string.Empty;
            }

            return input.Substring(0, lastSlashIndex);
        }

        public static List<Type> GetClassNestedTypes(Type type)
        {
            List<Type> typesList = new List<Type> { type };

            Type lastAddedType = type;

            while (lastAddedType.BaseType != null)
            {
                lastAddedType = lastAddedType.BaseType;

                typesList.Add(lastAddedType);
            }

            return typesList;
        }

        public static IEnumerable<SerializedProperty> GetPropertiesByGroup(this SerializedObject serializedObject, string groupName)
        {
            Type targetType = serializedObject.targetObject.GetType();

            IEnumerable<FieldInfo> fieldInfos = targetType.GetFields(BrickReflectionUtils.FLAGS_INSTANCE).Where(x => x.CompareGroupID(groupName));
            foreach (var field in fieldInfos)
            {
                SerializedProperty serializedProperty = serializedObject.FindProperty(field.Name);
                if (serializedProperty != null)
                    yield return serializedProperty;
            }
        }

        public static IEnumerable<SerializedProperty> GetUngroupProperties(this SerializedObject serializedObject)
        {
            Type targetType = serializedObject.targetObject.GetType();

            IEnumerable<FieldInfo> fieldInfos = targetType.GetFields(BrickReflectionUtils.FLAGS_INSTANCE).Where(x => x.GetCustomAttribute<BrickGroupAttribute>() == null && x.GetCustomAttribute<BrickHideAttribute>() == null);
            foreach (var field in fieldInfos)
            {
                SerializedProperty serializedProperty = serializedObject.FindProperty(field.Name);
                if (serializedProperty != null)
                    yield return serializedProperty;
            }
        }

        public static IEnumerable<SerializedProperty> GetPropertiesByGroup(this SerializedProperty serializedProperty, string groupName)
        {
            if (serializedProperty.propertyType == SerializedPropertyType.Generic)
            {
                Type targetType = serializedProperty.boxedValue.GetType();
                IEnumerable<FieldInfo> fieldInfos = targetType.GetFields(BrickReflectionUtils.FLAGS_INSTANCE).Where(x => x.CompareGroupID(groupName));
                foreach (var field in fieldInfos)
                {
                    SerializedProperty subProperty = serializedProperty.FindPropertyRelative(field.Name);
                    if (subProperty != null)
                        yield return subProperty;
                }
            }
        }

        public static IEnumerable<SerializedProperty> GetUngroupProperties(this SerializedProperty serializedProperty)
        {
            if (serializedProperty.propertyType == SerializedPropertyType.Generic)
            {
                Type targetType = serializedProperty.boxedValue.GetType();
                IEnumerable<FieldInfo> fieldInfos = targetType.GetFields(BrickReflectionUtils.FLAGS_INSTANCE).Where(x => x.GetCustomAttribute<BrickGroupAttribute>() == null);
                foreach (var field in fieldInfos)
                {
                    SerializedProperty subProperty = serializedProperty.FindPropertyRelative(field.Name);
                    if (subProperty != null)
                        yield return subProperty;
                }
            }
        }

        public static bool CompareGroupID(this FieldInfo fieldInfo, string groupID)
        {
            Attribute attribute = fieldInfo.GetCustomAttribute(typeof(BrickGroupAttribute), false);
            if (attribute != null)
            {
                BrickGroupAttribute groupAttribute = (BrickGroupAttribute)attribute;
                if (groupAttribute != null)
                {
                    return groupAttribute.ID == groupID;
                }
            }

            return false;
        }

        public static IEnumerable<SerializedProperty> GetPropertiesByGroup(this BrickCustomInspector editor, string groupName)
        {
            List<Type> nestedTypes = editor.NestedClassTypes;
            foreach (Type type in nestedTypes)
            {
                IEnumerable<FieldInfo> fieldInfos = type.GetFields(BrickReflectionUtils.FLAGS_INSTANCE).Where(x => x.CompareGroupID(groupName));
                foreach (FieldInfo field in fieldInfos)
                {
                    SerializedProperty serializedProperty = editor.serializedObject.FindProperty(field.Name);
                    if (serializedProperty != null)
                        yield return serializedProperty;
                }
            }
        }

        public static IEnumerable<SerializedProperty> GetUngroupProperties(this BrickCustomInspector editor)
        {
            List<Type> nestedTypes = editor.NestedClassTypes;
            foreach (Type type in nestedTypes)
            {
                IEnumerable<FieldInfo> fieldInfos = type.GetFields(BrickReflectionUtils.FLAGS_INSTANCE).Where(x => x.GetCustomAttribute<BrickGroupAttribute>() == null);
                foreach (FieldInfo field in fieldInfos)
                {
                    SerializedProperty serializedProperty = editor.serializedObject.FindProperty(field.Name);
                    if (serializedProperty != null)
                        yield return serializedProperty;
                }
            }
        }

        public static IEnumerable<SerializedProperty> GetPropertiesByGroup(this SerializedObject serializedObject, List<Type> nestedTypes, string groupName)
        {
            foreach (Type type in nestedTypes)
            {
                IEnumerable<FieldInfo> fieldInfos = type.GetFields(BrickReflectionUtils.FLAGS_INSTANCE).Where(x => x.CompareGroupID(groupName));
                foreach (FieldInfo field in fieldInfos)
                {
                    SerializedProperty serializedProperty = serializedObject.FindProperty(field.Name);
                    if (serializedProperty != null)
                        yield return serializedProperty;
                }
            }
        }

        public static IEnumerable<SerializedProperty> GetUngroupProperties(this SerializedObject serializedObject, List<Type> nestedTypes)
        {
            foreach (Type type in nestedTypes)
            {
                IEnumerable<FieldInfo> fieldInfos = type.GetFields(BrickReflectionUtils.FLAGS_INSTANCE).Where(x => x.GetCustomAttribute<BrickGroupAttribute>() == null);
                foreach (FieldInfo field in fieldInfos)
                {
                    SerializedProperty serializedProperty = serializedObject.FindProperty(field.Name);
                    if (serializedProperty != null)
                        yield return serializedProperty;
                }
            }
        }

        public static bool IsAnyObjectVisible(this IEnumerable<BrickGUIRenderer> renderers)
        {
            foreach (BrickGUIRenderer renderer in renderers)
            {
                if (renderer.IsVisible)
                    return true;
            }

            return false;
        }
    }
}