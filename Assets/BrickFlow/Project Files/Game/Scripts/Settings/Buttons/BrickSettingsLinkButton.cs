#pragma warning disable 0649 

using UnityEngine;

namespace BrickFlow
{
    public class BrickSettingsLinkButton : BrickSettingsButtonBase
    {
        [SerializeField] string url;

        public override void Init()
        {

        }

        public override void OnClick()
        {
            Application.OpenURL(url);

            // Play button sound
            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }
    }
}