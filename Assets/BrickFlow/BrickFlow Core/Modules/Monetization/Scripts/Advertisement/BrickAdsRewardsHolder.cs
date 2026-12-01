using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public sealed class BrickAdsRewardsHolder : BrickRewardsHolder
    {
        [BrickGroup("Settings"), BrickUniqueID]
        [SerializeField] string rewardID;

        [BrickGroup("Settings"), Space]
        [SerializeField] Button adsButton;

        [BrickGroup("Settings")]
        [SerializeField] bool disableAfterPurchase;

        [BrickGroup("Settings"), Space]
        [SerializeField] string analyticsEvent = "Default";

        private BrickSimpleBoolSave save;

        private void Start()
        {
            InitializeComponents();

            save = BrickSaveController.GetSaveObject<BrickSimpleBoolSave>($"CurrencyProduct_{rewardID}");

            if (disableAfterPurchase && save.Value)
            {
                // Disable holder game object
                gameObject.SetActive(false);

                return;
            }

            adsButton.onClick.AddListener(OnPurchased);
        }

        private void OnPurchased()
        {
#if MODULE_HAPTIC
            BrickHaptic.Play(BrickHaptic.HAPTIC_HARD);
#endif

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            AdsAdapter.showRewardedVideoWithDelay(() => 
            {
                rewardSet.ApplyReward();
                FirebaseManager.LogEvent("vid_reward_set");
                save.Value = true;

                if (disableAfterPurchase)
                {
                    // Disable holder game object
                    gameObject.SetActive(false);
                }

                BrickSaveController.MarkAsSaveIsRequired();
            });

            //AdsManager.ShowRewardBasedVideo((reward) =>
            //{
            //    if (reward)
            //    {
            //        rewardSet.ApplyReward();

            //        save.Value = true;

            //        if (disableAfterPurchase)
            //        {
            //            // Disable holder game object
            //            gameObject.SetActive(false);
            //        }

            //        BrickSaveController.MarkAsSaveIsRequired();
            //    }
            //}, analyticsEvent);
        }
    }
}
