using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace BrickFlow
{
    public class BrickPURewardUIBehavior : MonoBehaviour
    {
        [SerializeField] Image iconImage;
        [SerializeField] TextMeshProUGUI amountText;
        [SerializeField] string amountFormat = "x{0}";

        public void Initialise(BrickPUPrice price)
        {
            BrickPUBehavior behavior = BrickPUController.GetPowerUpBehavior(price.PowerUpType);
            iconImage.sprite = behavior.Settings.Icon;
            amountText.text = string.IsNullOrEmpty(amountFormat) ? price.Amount.ToString() : string.Format(amountFormat, price.Amount);
        }
    }
}
