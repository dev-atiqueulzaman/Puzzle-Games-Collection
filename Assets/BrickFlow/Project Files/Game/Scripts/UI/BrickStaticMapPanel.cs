using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickStaticMapPanel : MonoBehaviour
    {
        private const string BUTTON_TEXT = "LEVEL {0}";

        [SerializeField] RectTransform[] mapElementPositions;

        [Space]
        [SerializeField] Button playButton;
        [SerializeField] TextMeshProUGUI playButtonText;
        [SerializeField] TextMeshProUGUI levelTypeText;

        public void Init()
        {
            playButton.onClick.AddListener(OnPlayButtonClicked);

            BrickGameData gameData = BrickGameData.Data;
            BrickLevelDatabase levelDatabase = gameData.BrickLevelDatabase;
            BrickActiveSession session = BrickActiveSession.Current;

            int currentIndex = session.Save.DisplayLevelIndex;
            int levelIndex = currentIndex;
            for (int i = 0; i < mapElementPositions.Length; i++)
            {
                BrickLevelData levelData = levelDatabase.GetLevel(levelIndex);
                if (levelData == null)
                    levelData = levelDatabase.GetRandomLevel();

                BrickMapLevelData mapData = levelDatabase.GetMapLevelData(levelData.Type);

                RectTransform targetTransform = mapElementPositions[i];

                GameObject mapObject = Instantiate(mapData.Prefab, targetTransform);
                mapObject.transform.localPosition = Vector3.zero;

                BrickMapLevelBehavior mapLevelBehavior = mapObject.GetComponent<BrickMapLevelBehavior>();
                mapLevelBehavior.Init(levelIndex, currentIndex);

                levelIndex++;
            }

            BrickLevelData currentLevelData = levelDatabase.GetLevel(session.Save.DisplayLevelIndex);
            if (currentLevelData == null)
                currentLevelData = levelDatabase.GetRandomLevel();

            BrickMapLevelData currentMapData = levelDatabase.GetMapLevelData(currentLevelData.Type);

            playButtonText.text = string.Format(BUTTON_TEXT, session.Save.DisplayLevelIndex + 1);
            levelTypeText.text = currentMapData.Lable;
        }

        private void OnPlayButtonClicked()
        {
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            BrickMenuController.OnPlayButtonClicked();
        }
    }
}
