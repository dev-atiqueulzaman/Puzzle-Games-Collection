using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickLevelPanel : MonoBehaviour
    {
        [SerializeField] Text level_Text;
        [SerializeField] Image lvl_Icon;

        private Vector2 defaultTextPos;

        private void Awake()
        {
            // Save original position (normal level layout)
            defaultTextPos = level_Text.rectTransform.anchoredPosition;
        }

        public void Init(int levelIndex)
        {
            BrickGameData gameData = BrickGameData.Data;
            BrickLevelDatabase levelDatabase = gameData.BrickLevelDatabase;
            BrickLevelRepresentation levelRepresentation = BrickLevelController.BrickLevelRepresentation;

            BrickLevelData levelData = levelRepresentation.BrickLevelData;
            BrickMapLevelData mapLevelData = levelDatabase.GetMapLevelData(levelData.Type);

            // ONLY update level number
            level_Text.text = (levelIndex + 1).ToString();

            // FORCE RESET POSITION (NO CHANGE EVER)
            level_Text.rectTransform.anchoredPosition = defaultTextPos;

            Sprite customIcon = mapLevelData.Icon;

            if (customIcon != null)
            {
                lvl_Icon.sprite = customIcon;
                lvl_Icon.gameObject.SetActive(true);
                Debug.Log("ture");
            }
            else
            {
                lvl_Icon.gameObject.SetActive(false);
            }
        }
    }
}