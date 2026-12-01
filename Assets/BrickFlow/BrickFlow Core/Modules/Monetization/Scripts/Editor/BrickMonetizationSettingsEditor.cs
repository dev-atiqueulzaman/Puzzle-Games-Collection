using UnityEngine;
using UnityEditor;

namespace BrickFlow
{
    [CustomEditor(typeof(BrickMonetizationSettings))]
    public class BrickMonetizationSettingsEditor : BrickCustomInspector
    {
        private SerializedProperty activeProperty;
        private SerializedProperty verboseLoggingProperty;
        private SerializedProperty debugModeProperty;

        private SerializedProperty adsSettingsProperty;
        private SerializedProperty iapSettingsProperty;

        private GUIContent[] tabs;
        private static int currentTab = 0;

        private Editor tabEditor;

        private BrickMonetizationSettings settings;

        protected override void OnEnable()
        {
            base.OnEnable();

            settings = (BrickMonetizationSettings)target;

            adsSettingsProperty = serializedObject.FindProperty("adsSettings");
            iapSettingsProperty = serializedObject.FindProperty("iapSettings");

            activeProperty = serializedObject.FindProperty("isModuleActive");
            verboseLoggingProperty = serializedObject.FindProperty("verboseLogging");
            debugModeProperty = serializedObject.FindProperty("debugMode");

            tabs = new GUIContent[]
            {
                new GUIContent("  Ads", BrickEditorCustomStyles.GetIcon("icon_ads"), "Advertisement"),
                new GUIContent("  IAP", BrickEditorCustomStyles.GetIcon("icon_iap"), "IAP"), 
            };

            showScriptField = false;
        }

        public override void OnInspectorGUI()
        {
            EditorGUILayout.BeginVertical();

            serializedObject.Update();
            activeProperty.boolValue = BrickEditorGUILayoutCustom.BeginToggleBoxGroup("Mobile BrickMonetization", activeProperty.boolValue);
            serializedObject.ApplyModifiedProperties();

            if (activeProperty.boolValue)
            {
                EditorGUI.BeginChangeCheck();

                base.OnInspectorGUI();

                if(EditorGUI.EndChangeCheck())
                {
                    BrickMonetization.UpdateData(settings);
                }
            }

            BrickEditorGUILayoutCustom.EndBoxGroup();

            GUILayout.Space(15);

            EditorGUILayout.EndVertical();

            EditorGUILayout.BeginVertical();

            if (activeProperty.boolValue)
            {
                GUI.contentColor = new Color(0.8f, 0.8f, 0.8f);
                Rect toolbarRect = GUILayoutUtility.GetRect(GUIContent.none, BrickEditorCustomStyles.tab, GUILayout.Height(30));
                toolbarRect.xMin = 0;
                toolbarRect.xMax += 4;
                int tempTab = GUI.Toolbar(toolbarRect, currentTab, tabs, BrickEditorCustomStyles.tab);

                if (tempTab != currentTab)
                {
                    if (tabEditor != null)
                    {
                        DestroyImmediate(tabEditor);
                    }

                    currentTab = tempTab;

                    GUI.FocusControl(null);
                }

                GUI.contentColor = Color.white;

                if (currentTab == 0)
                {
                    if (tabEditor == null)
                        Editor.CreateCachedEditor(adsSettingsProperty.objectReferenceValue, null, ref tabEditor);

                    tabEditor.serializedObject.Update();
                    tabEditor.OnInspectorGUI();
                    tabEditor.serializedObject.ApplyModifiedProperties();
                }
                else if (currentTab == 1)
                {
                    if (tabEditor == null)
                        Editor.CreateCachedEditor(iapSettingsProperty.objectReferenceValue, null, ref tabEditor);

                    tabEditor.serializedObject.Update();
                    tabEditor.OnInspectorGUI();
                    tabEditor.serializedObject.ApplyModifiedProperties();
                }
            }

            EditorGUILayout.EndVertical();
        }

        private void OnDestroy()
        {
            if (tabEditor != null)
            {
                DestroyImmediate(tabEditor);
            }
        }

        [MenuItem("Assets/Create/Data/Core/BrickMonetization Settings")]
        public static void CreateAsset()
        {
            CreateAsset(true);
        }

        public static BrickMonetizationSettings CreateAsset(bool pingObject)
        {
            BrickMonetizationSettings monetizationSettings = BrickEditorUtils.CreateScriptableObject<BrickMonetizationSettings>("BrickMonetization Settings");

            SerializedObject serializedObject = new SerializedObject(monetizationSettings);

            SerializedProperty adsProperty = serializedObject.FindProperty("adsSettings");

            // Create ads object
            BrickAdsSettings adsSettings = ScriptableObject.CreateInstance<BrickAdsSettings>();
            adsSettings.name = "Ads Settings";

            AssetDatabase.AddObjectToAsset(adsSettings, monetizationSettings);

            SerializedProperty iapProperty = serializedObject.FindProperty("iapSettings");

            // Create IAP object
            BrickIAPSettings iapSettings = ScriptableObject.CreateInstance<BrickIAPSettings>();
            iapSettings.name = "IAP Settings";

            AssetDatabase.AddObjectToAsset(iapSettings, monetizationSettings);

            serializedObject.Update();

            iapProperty.objectReferenceValue = iapSettings;
            adsProperty.objectReferenceValue = adsSettings;

            serializedObject.ApplyModifiedProperties();

            AssetDatabase.SaveAssets();

            Selection.activeObject = monetizationSettings;

            EditorGUIUtility.PingObject(monetizationSettings);

            return monetizationSettings;
        }
    }
}
