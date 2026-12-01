using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Editor = UnityEditor.Editor;

namespace BrickFlow
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(MonoBehaviour), true)]
    public sealed class BrickMonoBehaviorInspector : BrickCustomInspector { }

    [CanEditMultipleObjects]
    [CustomEditor(typeof(ScriptableObject), true)]
    public sealed class BrickScriptableObjectInspector : BrickCustomInspector { }

    public class BrickCustomInspector : Editor
    {
        private List<Type> nestedClassTypes;
        public List<Type> NestedClassTypes => nestedClassTypes;

        private BrickGUIRenderer[] renderers;

        private bool isTabsActive;
        private EditorTabs editorTabs;

        protected bool showScriptField = true;

        private bool elementsExist;
        public bool ElementsExist => elementsExist;

        private SerializedProperty scriptProperty;
        public SerializedProperty ScriptProperty => scriptProperty;

        private Dictionary<string, BrickEditorFoldoutBool> foldouts;

        protected virtual void OnEnable()
        {
            BrickEditorCustomStyles.CheckStyles();

            if (target == null) return;

            Type targetType = target.GetType();

            foldouts = new Dictionary<string, BrickEditorFoldoutBool>();

            showScriptField = Attribute.GetCustomAttribute(targetType, typeof(BrickHideScriptFieldAttribute)) == null;

            // Cache scripts property
            scriptProperty = serializedObject.FindProperty("m_Script");

            // Cache nested classes
            nestedClassTypes = BrickPropertyUtility.GetClassNestedTypes(targetType);

            SerializedProperty propertiesIterator = serializedObject.GetIterator();

            List<BrickGUIRenderer> enumerableRenderers = CacheGUIRenderers(propertiesIterator);

            elementsExist = enumerableRenderers.Any();
            isTabsActive = enumerableRenderers.Any(x => x.BrickTabAttribute != null);

            if(isTabsActive)
            {
                editorTabs = new EditorTabs(this, enumerableRenderers);
            }
            else
            {
                renderers = BrickPropertyUtility.GroupRenderers(this, enumerableRenderers);
            }

            propertiesIterator.Dispose();
        }

        private void OnDisable()
        {
            nestedClassTypes = null;
            renderers = null;

            foldouts = null;

            if(editorTabs != null)
            {
                editorTabs.Unload();
                editorTabs = null;
            }
        }

        public override void OnInspectorGUI()
        {
            if(!BrickCoreEditor.UseCustomInspector)
            {
                DrawDefaultInspector();

                return;
            }

            if (showScriptField)
            {
                if (scriptProperty != null)
                {
                    using (new EditorGUI.DisabledScope(disabled: true))
                    {
                        EditorGUILayout.PropertyField(scriptProperty);
                    }
                }
            }

            serializedObject.UpdateIfRequiredOrScript();

            if(!isTabsActive)
            {
                if (renderers != null && renderers.Length > 0)
                {
                    foreach (BrickGUIRenderer renderer in renderers)
                    {
                        renderer.OnGUI();
                    }
                }
            }
            else
            {
                editorTabs.OnInpectorGUI();
            }

            serializedObject.ApplyModifiedProperties();

            if(GUI.changed)
            {
                if(isTabsActive)
                {
                    editorTabs.OnGUIChanged();
                }
                else
                {
                    if (renderers != null && renderers.Length > 0)
                    {
                        foreach (BrickGUIRenderer renderer in renderers)
                        {
                            renderer.OnGUIChanged();
                        }
                    }
                }
            }
        }

        private void CacheNested(SerializedProperty serializedProperty, FieldInfo baseFieldInfo, object targetObject, ref List<BrickGUIRenderer> renderers)
        {
            List<BrickGUIRenderer> nestedRenderers = new List<BrickGUIRenderer>();

            object nestedObject = baseFieldInfo.GetValue(targetObject);

            List<Type> nestedTypes = BrickPropertyUtility.GetClassNestedTypes(nestedObject.GetType());

            SerializedProperty nestedProperty = serializedProperty.Copy();

            SerializedProperty end = nestedProperty.GetEndProperty();

            nestedProperty.NextVisible(enterChildren: true);

            int propertyDepth = nestedProperty.depth;

            do
            {
                if (SerializedProperty.EqualContents(nestedProperty, end))
                {
                    break;
                }

                if (propertyDepth != nestedProperty.depth)
                    continue;

                FieldInfo propertyField = nestedObject.GetType().GetField(nestedProperty.name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);

                if (nestedProperty.propertyType == SerializedPropertyType.Generic)
                {
                    if (propertyField.GetCustomAttribute<BrickUnpackNestedAttribute>() != null)
                    {
                        CacheNested(nestedProperty, propertyField, nestedObject, ref nestedRenderers);

                        continue;
                    }
                }

                SerializedProperty targetProperty = serializedObject.FindProperty(nestedProperty.propertyPath);
                if(targetProperty.isArray)
                {
                    nestedRenderers.Add(new BrickSerializedArrayGUIRenderer(this, serializedObject.FindProperty(nestedProperty.propertyPath), propertyField, nestedObject, nestedTypes));
                }
                else
                {
                    nestedRenderers.Add(new BrickSerializedPropertyGUIRenderer(this, serializedObject.FindProperty(nestedProperty.propertyPath), propertyField, nestedObject, nestedTypes));
                }
            }
            while (nestedProperty.NextVisible(enterChildren: true));

            IEnumerable<MethodInfo> methodInfos = nestedObject.GetType().GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static).Where(m => m.GetCustomAttribute(typeof(BrickButtonAttribute), true) != null);
            foreach (MethodInfo method in methodInfos)
            {
                IEnumerable<BrickButtonAttribute> buttonAttributes = method.GetCustomAttributes<BrickButtonAttribute>(false);
                foreach (BrickButtonAttribute buttonAttribute in buttonAttributes)
                {
                    nestedRenderers.Add(new BrickMethodGUIRenderer(this, method, nestedObject, buttonAttribute));
                }
            }

            renderers.Add(new BrickUnwrapNestedGUIRenderer(this, baseFieldInfo, BrickPropertyUtility.GroupRenderers(this, nestedRenderers), targetObject, BrickPropertyUtility.GetClassNestedTypes(targetObject.GetType())));
        }

        private List<BrickGUIRenderer> CacheGUIRenderers(SerializedProperty serializedProperty, SerializedProperty endProperty = null)
        {
            List<BrickGUIRenderer> renderers = new List<BrickGUIRenderer>();

            if (serializedProperty.NextVisible(true))
            {
                do
                {
                    if (!serializedProperty.name.Equals("m_Script", StringComparison.OrdinalIgnoreCase))
                    {
                        FieldInfo propertyField = GetField(serializedProperty.name);
                        if (serializedProperty.propertyType == SerializedPropertyType.Generic)
                        {
                            if (Attribute.GetCustomAttribute(propertyField, typeof(BrickUnpackNestedAttribute)) != null)
                            {
                                CacheNested(serializedProperty, propertyField, target, ref renderers);

                                continue;
                            }
                        }

                        SerializedProperty targetProperty = serializedObject.FindProperty(serializedProperty.propertyPath);
                        if (targetProperty.isArray)
                        {
                            renderers.Add(new BrickSerializedArrayGUIRenderer(this, serializedObject.FindProperty(serializedProperty.propertyPath), propertyField, target, nestedClassTypes));
                        }
                        else
                        {
                            renderers.Add(new BrickSerializedPropertyGUIRenderer(this, serializedObject.FindProperty(serializedProperty.propertyPath), propertyField, target, nestedClassTypes));
                        }

                    }
                }
                while (serializedProperty.NextVisible(false));
            }

            // Draw non-serialized fields
            List<FieldInfo> fields = GetFields(f => Attribute.GetCustomAttribute(f, typeof(BrickShowNonSerializedAttribute)) != null);
            foreach (FieldInfo field in fields)
            {
                renderers.Add(new BrickNonSerializedFieldGUIRenderer(field, target));
            }

            List<PropertyInfo> properties = GetProperties(f => Attribute.GetCustomAttribute(f, typeof(BrickShowNonSerializedAttribute)) != null);
            foreach (PropertyInfo property in properties)
            {
                renderers.Add(new BrickPropertyGUIRenderer(property, target));
            }

            // Cache methods with DrawerAttribute
            List<MethodInfo> methods = GetMethods(m => m.GetCustomAttributes(typeof(BrickButtonAttribute), true) != null);
            foreach (MethodInfo method in methods)
            {
                IEnumerable<BrickButtonAttribute> buttonAttributes = method.GetCustomAttributes<BrickButtonAttribute>(false);
                foreach(BrickButtonAttribute buttonAttribute in buttonAttributes)
                {
                    renderers.Add(new BrickMethodGUIRenderer(this, method, target, buttonAttribute));
                }
            }

            // Cache help buttons
            List<BrickHelpButtonAttribute> helpButtons = GetHelpButtons();
            foreach (BrickHelpButtonAttribute helpButton in helpButtons)
            {
                renderers.Add(new BrickHelpButtonGUIRenderer(helpButton));
            }

            return renderers;
        }

        public FieldInfo GetField(string name)
        {
            foreach (var type in nestedClassTypes)
            {
                FieldInfo fieldInfo = type.GetField(name, BrickReflectionUtils.FLAGS_STATIC);
                if (fieldInfo != null)
                    return fieldInfo;
            }

            return null;
        }

        public MethodInfo GetMethod(string name)
        {
            foreach (var type in nestedClassTypes)
            {
                MethodInfo methodInfo = type.GetMethod(name, BrickReflectionUtils.FLAGS_INSTANCE);
                if (methodInfo != null)
                    return methodInfo;
            }

            return null;
        }

        public PropertyInfo GetProperty(string name)
        {
            foreach (var type in nestedClassTypes)
            {
                PropertyInfo propertyInfo = type.GetProperty(name, BrickReflectionUtils.FLAGS_INSTANCE);
                if (propertyInfo != null)
                    return propertyInfo;
            }

            return null;
        }

        private List<FieldInfo> GetFields(Func<FieldInfo, bool> predicate)
        {
            List<FieldInfo> fields = new List<FieldInfo>();
            foreach (var type in nestedClassTypes)
            {
                IEnumerable<FieldInfo> fieldInfos = type.GetFields(BrickReflectionUtils.FLAGS_STATIC).Where(predicate);

                fields.InsertRange(0, fieldInfos);
            }

            return fields;
        }

        private List<PropertyInfo> GetProperties(Func<PropertyInfo, bool> predicate)
        {
            List<PropertyInfo> properties = new List<PropertyInfo>();
            foreach (var type in nestedClassTypes)
            {
                IEnumerable<PropertyInfo> propertyInfos = type.GetProperties(BrickReflectionUtils.FLAGS_STATIC).Where(predicate);

                properties.AddRange(propertyInfos);
            }

            return properties;
        }

        private List<MethodInfo> GetMethods(Func<MethodInfo, bool> predicate)
        {
            List<MethodInfo> methods = new List<MethodInfo>();
            foreach (var type in nestedClassTypes)
            {
                IEnumerable<MethodInfo> methodInfos = type.GetMethods(BrickReflectionUtils.FLAGS_STATIC).Where(predicate);

                foreach (MethodInfo method in methodInfos)
                {
                    if (!methods.Any(x => x.MetadataToken == method.MetadataToken))
                    {
                        methods.Add(method);
                    }
                }
            }

            return methods;
        }

        private List<BrickHelpButtonAttribute> GetHelpButtons()
        {
            List<BrickHelpButtonAttribute> buttonAttributes = new List<BrickHelpButtonAttribute>();
            foreach (Type type in nestedClassTypes)
            {
                Attribute[] attributes = Attribute.GetCustomAttributes(type, typeof(BrickHelpButtonAttribute));
                foreach (Attribute attribute in attributes)
                {
                    BrickHelpButtonAttribute helpButtonAttribute = (BrickHelpButtonAttribute)attribute;
                    if(helpButtonAttribute != null)
                    {
                        buttonAttributes.Add(helpButtonAttribute);
                    }
                }
            }

            return buttonAttributes;
        }

        public BrickEditorFoldoutBool GetFoldout(string key, bool defaultValue = true)
        {
            if (foldouts.ContainsKey(key))
                return foldouts[key];

            BrickEditorFoldoutBool foldoutBool = new BrickEditorFoldoutBool(string.Format("{0}_{1}", key, target.GetType()), defaultValue);

            foldouts.Add(key, foldoutBool);

            return foldoutBool;
        }

        public void SetScriptFieldState(bool state)
        {
            showScriptField = state;
        }

        public class EditorTabs
        {
            private BrickCustomInspector editor;

            private Tab[] tabs;
            private Tab activeTab;

            private GUIContent[] filteredTabs;

            private BrickGUIRenderer[] renderersWithoutTab;

            private int filteredTabIndex;

            public EditorTabs(BrickCustomInspector editor, IEnumerable<BrickGUIRenderer> renderers)
            {
                this.editor = editor;

                IGrouping<BrickTabAttribute, BrickGUIRenderer>[] tabRenderers = renderers.Where(p => p.BrickTabAttribute != null).GroupBy(p => p.BrickTabAttribute).ToArray();
                if (tabRenderers.Length > 0)
                {
                    IEnumerable<BrickGUIRenderer>[] tabArrayRenderers = new IEnumerable<BrickGUIRenderer>[tabRenderers.Length];

                    tabs = new Tab[tabRenderers.Length];

                    for (int i = 0; i < tabRenderers.Length; i++)
                    {
                        tabArrayRenderers[i] = BrickPropertyUtility.GroupRenderers(editor, tabRenderers[i]);
                        tabs[i] = new Tab(editor, tabRenderers[i].Key, tabArrayRenderers[i]);
                    }

                    filteredTabs = GetActiveTabs().ToArray();

                    filteredTabIndex = 0;

                    activeTab = tabs[0];

                    renderersWithoutTab = BrickPropertyUtility.GroupRenderers(editor, renderers.Where(p => p.BrickTabAttribute == null));
                }
            }

            private int GetFilteredTabIndex(Tab tab)
            {
                for (int i = 0; i < filteredTabs.Length; i++) 
                {
                    if (filteredTabs[i].text == tab.Content.text)
                    {
                        return i;
                    }
                }

                return 0;
            }

            private Tab GetTab(GUIContent tabContent)
            {
                for (int i = 0; i < tabs.Length; i++)
                {
                    if (tabs[i].Content.text == tabContent.text)
                    {
                        return tabs[i];
                    }
                }

                return tabs[0];
            }

            private IEnumerable<GUIContent> GetActiveTabs()
            {
                for (int i = 0; i < tabs.Length; i++)
                {
                    if(tabs[i].IsActive)
                    {
                        yield return tabs[i].Content;
                    }
                }
            }

            public void OnInpectorGUI()
            {
                Rect panelRect = EditorGUILayout.BeginVertical();

                if (filteredTabs.Length > 0)
                {
                    GUILayout.Space(35);

                    int tempTab = GUI.Toolbar(new Rect(0, panelRect.y, Screen.width, 30), filteredTabIndex, filteredTabs, BrickEditorCustomStyles.tab);
                    if (tempTab != filteredTabIndex)
                    {
                        if (tempTab < 0 || tempTab >= filteredTabs.Length)
                        {
                            tempTab = 0;
                        }

                        filteredTabIndex = tempTab;

                        activeTab = GetTab(filteredTabs[tempTab]);
                    }
                }

                activeTab.DrawRenderers();

                if (renderersWithoutTab.Any())
                {
                    GUILayout.Space(12);

                    BrickEditorGUILayoutCustom.LineSpacer();

                    foreach (BrickGUIRenderer renderer in renderersWithoutTab)
                    {
                        renderer.OnGUI();
                    }
                }

                EditorGUILayout.EndVertical();
            }

            public void OnGUIChanged()
            {
                UpdateActiveTabs();

                foreach(var tab in tabs)
                {
                    tab.OnGUIChanged();
                }

                foreach (BrickGUIRenderer renderer in renderersWithoutTab)
                {
                    renderer.OnGUIChanged();
                }
            }

            public void UpdateActiveTabs()
            {
                bool updateRequired = false;
                for(int i = 0; i < tabs.Length; i++)
                {
                    if (tabs[i].UpdateState())
                    {
                        updateRequired = true;
                    }
                }
                
                if(updateRequired)
                {
                    filteredTabs = GetActiveTabs().ToArray();

                    if (!activeTab.IsActive)
                    {
                        for(int i = 0; i < tabs.Length; i++)
                        {
                            if (tabs[i].IsActive)
                            {
                                activeTab = tabs[i];

                                break;
                            }
                        }
                    }

                    filteredTabIndex = GetFilteredTabIndex(activeTab);
                }
            }

            public void Unload()
            {
                renderersWithoutTab = null;
                tabs = null;
                filteredTabs = null;
            }

            private class Tab
            {
                public GUIContent Content { get; private set; }

                public bool IsActive { get; private set; }

                private IEnumerable<BrickGUIRenderer> renderers;
                private BrickTabAttribute tabAttribute;

                private BrickCustomInspector editor;

                public Tab(BrickCustomInspector editor, BrickTabAttribute tabAttribute, IEnumerable<BrickGUIRenderer> renderers)
                {
                    this.editor = editor;
                    this.renderers = renderers;
                    this.tabAttribute = tabAttribute;

                    Content = new GUIContent(tabAttribute.Title, !string.IsNullOrEmpty(tabAttribute.IconName) ? BrickEditorCustomStyles.GetIcon(tabAttribute.IconName) : null);

                    UpdateState();
                }

                public void DrawRenderers()
                {
                    foreach (BrickGUIRenderer renderer in renderers)
                    {
                        renderer.OnGUI();
                    }
                }

                public bool UpdateState()
                {
                    bool tabState = true;

                    if (!string.IsNullOrEmpty(tabAttribute.ShowIf))
                    {
                        List<Type> nestedTypes = editor.NestedClassTypes;
                        foreach (Type type in nestedTypes)
                        {
                            FieldInfo conditionField = type.GetField(tabAttribute.ShowIf, BrickReflectionUtils.FLAGS_INSTANCE);
                            if (conditionField != null && conditionField.FieldType == BrickPropertyUtility.TYPE_BOOL && !(bool)conditionField.GetValue(editor.target))
                            {
                                tabState = false;

                                break;
                            }

                            PropertyInfo propertyInfo = type.GetProperty(tabAttribute.ShowIf, BrickReflectionUtils.FLAGS_INSTANCE);
                            if (propertyInfo != null && propertyInfo.PropertyType == BrickPropertyUtility.TYPE_BOOL && !(bool)propertyInfo.GetValue(editor.target))
                            {
                                tabState = false;

                                break;
                            }

                            MethodInfo conditionMethod = type.GetMethod(tabAttribute.ShowIf, BrickReflectionUtils.FLAGS_INSTANCE);
                            if (conditionMethod != null && conditionMethod.ReturnType == BrickPropertyUtility.TYPE_BOOL && conditionMethod.GetParameters().Length == 0 && !(bool)conditionMethod.Invoke(editor.target, null))
                            {
                                tabState = false;

                                break;
                            }
                        }
                    }

                    bool stateChanged = IsActive != tabState;

                    IsActive = tabState;

                    return stateChanged;
                }

                public void OnGUIChanged()
                {
                    foreach (BrickGUIRenderer renderer in renderers)
                    {
                        renderer.OnGUIChanged();
                    }
                }
            }
        }
    }
}