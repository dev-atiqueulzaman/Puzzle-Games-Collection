using UnityEngine;
using UnityEditor;
using System;

namespace BrickFlow
{
    [CustomEditor(typeof(BrickRopeEffectBehavior))]
    public class BrickRopeEffectBehaviorEditor : BrickCustomInspector
    {
        private static BrickBlockType blockType;

        private BrickRopeEffectEditorHandler editHandler;
        private bool isPreviewActive => editHandler != null;

        private SerializedProperty prefabSerializedProperty;
        private SerializedProperty ropePositionDatasProperty;

        private BrickRopeEffectBehavior ropeBehavior;

        protected override void OnEnable()
        {
            base.OnEnable();

            ropeBehavior = (BrickRopeEffectBehavior)target;

            prefabSerializedProperty = serializedObject.FindProperty("ropePrefab");
            ropePositionDatasProperty = serializedObject.FindProperty("ropePositionDatas");

            editHandler = ropeBehavior.transform.GetComponentInChildren<BrickRopeEffectEditorHandler>();
            if(editHandler != null)
                blockType = editHandler.BrickBlockType;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            BrickEditorGUILayoutCustom.BeginBoxGroup("Configuration Tool");

            blockType = (BrickBlockType)EditorGUILayout.EnumPopup("Block Type", blockType);

            EditorGUI.BeginDisabledGroup(isPreviewActive);
            if (GUILayout.Button("Preview"))
            {
                EnablePreview();

                if(GetRopesPositionsIndex(blockType) == -1)
                {
                    CreateNewRopesType(blockType);
                }
            }
            EditorGUI.EndDisabledGroup();

            if(isPreviewActive)
            {
                if (GUILayout.Button("Spawn Rope"))
                {
                    SpawnRope();
                }

                GUILayout.Space(8);

                if (GUILayout.Button("Save"))
                {
                    Save();
                }

                if (GUILayout.Button("Reset"))
                {
                    DisablePreview();
                }
            }

            BrickEditorGUILayoutCustom.EndBoxGroup();
        }

        private void SpawnRope()
        {
            if (!isPreviewActive) return;

            GameObject ropePrefab = prefabSerializedProperty.objectReferenceValue as GameObject;
            GameObject ropeObject = Instantiate(ropePrefab, editHandler.RopesObject.transform);
            ropeObject.transform.localPosition = new Vector3(0, 1, 0);

            Selection.activeGameObject = ropeObject;
        }

        private int GetRopesPositionsIndex(BrickBlockType blockType)
        {
            if (!isPreviewActive) return -1;

            int blockTypeInt = (int)blockType;
            int arraySize = ropePositionDatasProperty.arraySize;
            for(int i = 0; i < arraySize; i++)
            {
                SerializedProperty element = ropePositionDatasProperty.GetArrayElementAtIndex(i);
                int blockTypeValue = element.FindPropertyRelative("blockType").intValue;

                if (blockTypeInt == blockTypeValue)
                    return i;
            }

            return -1;
        }

        private int CreateNewRopesType(BrickBlockType blockType)
        {
            ropePositionDatasProperty.serializedObject.Update();

            int arraySize = ropePositionDatasProperty.arraySize;

            ropePositionDatasProperty.arraySize++;

            SerializedProperty element = ropePositionDatasProperty.GetArrayElementAtIndex(arraySize);
            element.FindPropertyRelative("blockType").intValue = (int)blockType;
            element.FindPropertyRelative("transformDatas").arraySize = 0;

            ropePositionDatasProperty.serializedObject.ApplyModifiedProperties();

            return arraySize;
        }

        private void Save()
        {
            if (!isPreviewActive) return;

            int arrayIndex = GetRopesPositionsIndex(editHandler.BrickBlockType);
            if (arrayIndex == -1)
                arrayIndex = CreateNewRopesType(editHandler.BrickBlockType);

            ropePositionDatasProperty.serializedObject.Update();

            SerializedProperty element = ropePositionDatasProperty.GetArrayElementAtIndex(arrayIndex);
            SerializedProperty transformDatas = element.FindPropertyRelative("transformDatas");

            BrickRopeBehavior[] ropeBehaviors = editHandler.RopesObject.GetComponentsInChildren<BrickRopeBehavior>();
            transformDatas.arraySize = ropeBehaviors.Length;

            for (int i = 0; i < ropeBehaviors.Length; i++)
            {
                SerializedProperty transformProperty = transformDatas.GetArrayElementAtIndex(i);
                transformProperty.FindPropertyRelative("position").vector3Value = ropeBehaviors[i].transform.localPosition;
                transformProperty.FindPropertyRelative("rotation").vector3Value = ropeBehaviors[i].transform.localEulerAngles;
                transformProperty.FindPropertyRelative("scale").vector3Value = ropeBehaviors[i].transform.localScale;

                transformProperty.FindPropertyRelative("ropeType").intValue = (int)ropeBehaviors[i].BrickRopeType;
            }

            ropePositionDatasProperty.serializedObject.ApplyModifiedProperties();

            Debug.Log($"Ropes visuals ({editHandler.BrickBlockType}) are saved!");
        }

        private void DisablePreview()
        {
            if (!isPreviewActive) return;

            if (editHandler.BlockObject != null)
                DestroyImmediate(editHandler.BlockObject);

            if (editHandler.RopesObject != null)
                DestroyImmediate(editHandler.RopesObject);

            DestroyImmediate(editHandler.gameObject);

            editHandler = null;
        }

        private void EnablePreview()
        {
            if (isPreviewActive) return;

            BrickBlocksVisualsData blocksVisualsData = BrickEditorUtils.GetAsset<BrickBlocksVisualsData>();
            if (blocksVisualsData == null)
            {
                Debug.LogError("Failed to find BrickBlocksVisualsData.");

                return;
            }

            BrickBlockData blockData = blocksVisualsData.GetBlockData(blockType);
            if (blockData == null)
            {
                Debug.LogError("Failed to get Block Data from BrickBlocksVisualsData");

                return;
            }

            GameObject editHandlerObject = new GameObject("[EDIT HANDLER]");
            editHandlerObject.hideFlags = HideFlags.HideAndDontSave;
            editHandlerObject.transform.SetParent(ropeBehavior.transform);

            editHandler = editHandlerObject.AddComponent<BrickRopeEffectEditorHandler>();
            editHandler.BrickBlockType = blockType;

            GameObject blockObject = Instantiate(blockData.Prefab);
            blockObject.hideFlags = HideFlags.DontSave;
            blockObject.transform.SetParent(ropeBehavior.transform);

            editHandler.BlockObject = blockObject;

            BrickLevelBlockBehavior levelBlockBehavior = blockObject.GetComponent<BrickLevelBlockBehavior>();

            Bounds bounds = levelBlockBehavior.Figure.GetHorizontalCenterBounds();
            levelBlockBehavior.transform.localPosition = -bounds.center;

            GameObject ropesGameObject = new GameObject("[ROPES]");
            ropesGameObject.hideFlags = HideFlags.DontSave;
            ropesGameObject.transform.SetParent(ropeBehavior.transform);

            editHandler.RopesObject = ropesGameObject;

            BrickRopeEffectBehavior.RopePositionData positionData = ropeBehavior.GetPositionData(blockType);
            if(positionData != null)
            {
                GameObject ropePrefab = prefabSerializedProperty.objectReferenceValue as GameObject;
                foreach (BrickRopeEffectBehavior.RopeTransform transformData in positionData.TransformDatas)
                {
                    GameObject ropeObject = Instantiate(ropePrefab, ropesGameObject.transform);
                    Transform ropeTransform = ropeObject.transform;
                    BrickRopeBehavior ropeBehavior = ropeObject.GetComponent<BrickRopeBehavior>();

                    ropeTransform.localPosition = transformData.Position;
                    ropeTransform.localEulerAngles = transformData.Rotation;
                    ropeTransform.localScale = transformData.Scale;

                    SerializedObject ropeSerializedObject = new SerializedObject(ropeBehavior);
                    ropeSerializedObject.Update();
                    ropeSerializedObject.FindProperty("ropeType").enumValueIndex = (int)transformData.BrickRopeType;
                    ropeSerializedObject.ApplyModifiedProperties();

                    ropeBehavior.OnRopeTypeChanged();
                }
            }
        }
    }
}
