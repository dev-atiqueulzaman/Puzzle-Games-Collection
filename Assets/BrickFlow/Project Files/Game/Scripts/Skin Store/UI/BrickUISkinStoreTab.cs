using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow.SkinStore
{
    [RequireComponent(typeof(Button))]
    public class BrickUISkinStoreTab : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] TextMeshProUGUI text;
        [SerializeField] Image enabledMask;
        [SerializeField] Image disabledMask;
        [SerializeField] Image backImage;

        public BrickTabData Data { get; private set; }
        public bool IsSelected { get; private set; }

        private BrickTabData.SimpleTabDelegate onTabSelected;

        private void Awake()
        {
            button.onClick.AddListener(OnButtonClick);
        }

        public void Init(BrickTabData data,BrickTabData.SimpleTabDelegate onTabSelected)
        {
            this.onTabSelected = onTabSelected;

            Data = data;

            text.text = Data.Name;
            backImage.color = IsSelected ? Data.TabActiveColor : Data.TabDisabledColor;
        }

        public void SetSelectedStatus(bool isSelected)
        {
            IsSelected = isSelected;

            enabledMask.enabled = isSelected;
            disabledMask.enabled = !isSelected;

            backImage.color = isSelected ? Data.TabActiveColor : Data.TabDisabledColor;

            button.enabled = !isSelected;
        }

        public void OnButtonClick()
        {
            onTabSelected?.Invoke(Data);
        }
    }
}