using UnityEngine.EventSystems;

namespace BrickFlow
{
    public class BrickSettingsRestoreButton : BrickSettingsButtonBase
    {
        public override void Init()
        {
#if MODULE_MONETIZATION
            gameObject.SetActive(BrickMonetization.IsActive);
#else
            gameObject.SetActive(false);
#endif
        }

        public override void OnClick()
        {
#if MODULE_MONETIZATION
            BrickIAPManager.RestorePurchases();
#endif

            // Play button sound
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }

        public override void Select()
        {
            IsSelected = true;

            Button.Select();

            EventSystem.current.SetSelectedGameObject(null); //clear any previous selection (best practice)
            EventSystem.current.SetSelectedGameObject(Button.gameObject, new BaseEventData(EventSystem.current));
        }

        public override void Deselect()
        {
            IsSelected = false;

            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}