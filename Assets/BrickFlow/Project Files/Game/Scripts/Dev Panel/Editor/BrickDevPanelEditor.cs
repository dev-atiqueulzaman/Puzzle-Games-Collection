using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BrickFlow
{
    [InitializeOnLoad]
    public static class BrickDevPanelEditor
    {
        private const string MenuName = "Actions/Show Dev Panel";

        static BrickDevPanelEditor()
        {
            BrickDevPanelSettings settings = BrickEditorUtils.GetAsset<BrickDevPanelSettings>();

            if (settings != null) return;

            BrickDevPanelEnabler.LinkSettings(settings);

            // Subscribe to play mode state change event
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;

            // Subscribe to scene opened event
            EditorSceneManager.sceneOpened += OnSceneOpened;

            // Set the initial state of the menu item based on the settings
            EditorApplication.delayCall += () =>
            {
                try
                {
                    Menu.SetChecked(MenuName, settings.IsEnabled);
                }
                catch
                {
                    // Ignore any exceptions that may occur during the initial setup
                }
            };
        }

        [MenuItem(MenuName, priority = 201)]
        private static void ToggleAction()
        {
            BrickDevPanelSettings settings = BrickEditorUtils.GetAsset<BrickDevPanelSettings>();

            if (settings == null) return;

            SerializedObject serializedObject = new SerializedObject(settings);
            serializedObject.Update();

            SerializedProperty activeProperty = serializedObject.FindProperty("isEnabled");
            activeProperty.boolValue = !activeProperty.boolValue;

            serializedObject.ApplyModifiedProperties();

            EditorUtility.SetDirty(settings);

            BrickDevPanelEnabler.UpdateState();

            BrickDevPanel[] devPanels = GameObject.FindObjectsByType<BrickDevPanel>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (!devPanels.IsNullOrEmpty())
            {
                foreach (BrickDevPanel panel in devPanels)
                {
                    panel.gameObject.SetActive(activeProperty.boolValue);
                }
            }

            Menu.SetChecked(MenuName, activeProperty.boolValue);
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            BrickDevPanelSettings settings = BrickEditorUtils.GetAsset<BrickDevPanelSettings>();

            if (settings != null) return;

            BrickDevPanelEnabler.LinkSettings(settings);

            Menu.SetChecked(MenuName, settings.IsEnabled);

            UpdateDevPanelState();
        }

        private static void OnSceneOpened(Scene scene, OpenSceneMode mode)
        {
            Menu.SetChecked(MenuName, BrickDevPanelEnabler.IsActive);

            UpdateDevPanelState();
        }

        private static void UpdateDevPanelState()
        {
            BrickDevPanelSettings settings = BrickEditorUtils.GetAsset<BrickDevPanelSettings>();

            if (settings == null) return;

            BrickDevPanel[] devPanels = GameObject.FindObjectsByType<BrickDevPanel>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (!devPanels.IsNullOrEmpty())
            {
                foreach (BrickDevPanel panel in devPanels)
                {
                    panel.gameObject.SetActive(settings.IsEnabled);
                }
            }
        }
    }
}