#pragma warning disable 0649

using System.Linq;
using UnityEngine;

namespace BrickFlow
{
    [CreateAssetMenu(menuName = "Data/Level/Level Database", fileName = "Level Database")]
    public class BrickLevelDatabase : ScriptableObject
    {
        [SerializeField, BrickLevelEditorSetting] BrickLevelData[] levels;
        public BrickLevelData[] Levels => levels;

        [Space]
        [SerializeField, BrickLevelEditorSetting] BrickElementTypeEditorData[] cells; // used only in level editor
        [SerializeField, BrickLevelEditorSetting] BrickEditorColorData[] editorColorData; // used only in level editor

        [Space]
        [SerializeField] BrickLevelBlockEffectData[] effects;
        public BrickLevelBlockEffectData[] Effects => effects;

        [SerializeField] BrickLevelGateEffectData[] gateEffects;
        public BrickLevelGateEffectData[] GateEffects => gateEffects;

        [SerializeField] BrickLevelInteractableObjectData[] interactableObjects;
        public BrickLevelInteractableObjectData[] InteractableObjects => interactableObjects;

        [Space]
        [SerializeField] BrickMapLevelData[] mapLevelDatas;
        public BrickMapLevelData[] MapLevelDatas => mapLevelDatas;

        public int AmountOfLevels => levels.Length;

        [BrickButton]
        private void Validate()
        {
            foreach(BrickLevelData level in levels)
            {
                level.Validate();
            }

            BrickRuntimeEditorUtils.SetDirty(this);
        }

        /// <summary>
        /// Is called when BrickLevelController is initialized
        /// </summary>
        public void Init()
        {
            foreach (BrickLevelBlockEffectData effect in effects)
            {
                effect.Init();
            }

            foreach (BrickLevelGateEffectData effect in gateEffects)
            {
                effect.Init();
            }

            foreach (BrickLevelInteractableObjectData interactableObject in interactableObjects)
            {
                interactableObject.Init();
            }
        }

        public int GetRandomLevelIndex(int displayLevelNumber, int lastPlayedLevelNumber, bool replayingLevel)
        {
            if (levels.IsInRange(displayLevelNumber))
            {
                return displayLevelNumber;
            }

            if (replayingLevel)
            {
                return lastPlayedLevelNumber;
            }

            int randomLevelIndex;
            int attempts = 0;

            do
            {
                randomLevelIndex = Random.Range(0, levels.Length);

                attempts++;
                if (attempts > 100)
                    return randomLevelIndex;
            }
            while (!levels[randomLevelIndex].UseInRandomizer && randomLevelIndex != lastPlayedLevelNumber);

            return randomLevelIndex;
        }

        public BrickLevelData GetRandomLevel()
        {
            int randomLevelIndex;

            int attempts = 0;

            do
            {
                randomLevelIndex = Random.Range(0, levels.Length);

                attempts++;
                if (attempts > 100)
                {
                    return levels[randomLevelIndex];
                }
            }
            while (!levels[randomLevelIndex].UseInRandomizer);

            return levels[randomLevelIndex];
        }

        public BrickLevelData GetLevel(int index)
        {
            if (index < AmountOfLevels && index >= 0)
                return levels[index];

            return null;
        }

        public BrickLevelBlockEffectData GetEffectData(BrickBlockEffectType effectType)
        {
            foreach (BrickLevelBlockEffectData effect in effects)
            {
                if (effect.Type == effectType)
                    return effect;
            }

            Debug.LogError($"Effect data for {effectType} not found in level database. Please check the BrickLevelDatabase asset.", this);

            return null;
        }

        public BrickLevelGateEffectData GetEffectData(BrickGateEffectType effectType)
        {
            foreach (BrickLevelGateEffectData effect in gateEffects)
            {
                if (effect.Type == effectType)
                    return effect;
            }

            Debug.LogError($"Effect data for {effectType} not found in level database. Please check the BrickLevelDatabase asset.", this);

            return null;
        }

        public BrickLevelInteractableObjectData GetInteractableObjectData(BrickInteractableObjectType objectType)
        {
            foreach (BrickLevelInteractableObjectData interactableObject in interactableObjects)
            {
                if (interactableObject.Type == objectType)
                    return interactableObject;
            }

            Debug.LogError($"Interactable object data for {objectType} not found in level database. Please check the BrickLevelDatabase asset.", this);

            return null;
        }

        public BrickMapLevelData GetMapLevelData(BrickLevelType levelType)
        {
            BrickMapLevelData mapLevelData = mapLevelDatas.First(data => data.BrickLevelType == levelType);
            if (mapLevelData == null)
            {
                Debug.LogError($"Map level data for {levelType} not found in level database. Please check the BrickLevelDatabase asset.", this);
            }

            return mapLevelData;
        }
    }
}
