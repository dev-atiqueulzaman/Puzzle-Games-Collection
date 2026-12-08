#pragma warning disable 0649 

using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickSettingsHapticToggleButton : BrickSettingsButtonBase
    {
        [SerializeField] Image targetImage; // sirf ek image

        [Space]
        [SerializeField] Sprite activeSprite;
        [SerializeField] Sprite disableSprite;

        private bool isActive = true;

        private const string HAPTIC_KEY = "HAPTIC_STATE";

        public override void Init()
        {
            isActive = PlayerPrefs.GetInt(HAPTIC_KEY, 1) == 1;
            Redraw();
        }

        private void OnEnable()
        {
            isActive = PlayerPrefs.GetInt(HAPTIC_KEY, 1) == 1;
            Redraw();
        }

        private void Redraw()
        {
            targetImage.sprite = isActive ? activeSprite : disableSprite;
        }

        public override void OnClick()
        {
            isActive = !isActive;

            // ✅ Save state
            PlayerPrefs.SetInt(HAPTIC_KEY, isActive ? 1 : 0);
            PlayerPrefs.Save();
BrickHaptic.IsActive = isActive;

            Redraw();

            Debug.Log("Vibration UI Toggle: " + isActive);

            if (isActive)
                BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }

        // ❌ selection system remove
        public override void Select() { }
        public override void Deselect() { }
    }
}