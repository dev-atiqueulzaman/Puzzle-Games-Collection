using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace BrickFlow
{
    public abstract class BrickRewardsHolder : MonoBehaviour, BrickIUIPageElement, BrickIRewardHolder
    {
        [BrickGroup("System")]
        [SerializeField, BrickCreateScriptableObject] 
        protected BrickRewardsSet rewardSet;

        [SerializeReference] List<BrickRewardView> rewardsView = new List<BrickRewardView>();

        [BrickGroup("Events")]
        [SerializeField] UnityEvent rewardReceived;
        public UnityEvent RewardReceived => rewardReceived;

        [BrickGroup("Settings")]
        [SerializeField, Space]
        private bool showPopup = true;

        protected bool isPageActive;
        protected bool isInitialized;

        protected bool isDirty;
        public bool IsDirty => isDirty;

        protected void InitializeComponents()
        {
            if (isInitialized) return;

            if(rewardSet == null)
            {
                Debug.LogError("Rewards Set isn't linked!");

                return;
            }

            isInitialized = true;

            List<BrickReward> rewards = rewardSet.Rewards;
            if(!rewards.IsNullOrEmpty())
            {
                foreach (BrickReward reward in rewards)
                {
                    Type viewType = BrickRewardsUtils.GetViewTypeFor(reward.GetType());
                    if (viewType == null) continue;

                    BrickRewardView view = GetView(viewType);
                    if (view == null) continue;

                    view.Init(reward, this);
                }
            }

            if (CheckDisableState())
                gameObject.SetActive(false);

            rewardSet.RewardRecieved += OnRewardRecieved;
        }

        public void Init(BrickUIPage page)
        {
            isPageActive = page.IsPageDisplayed;
        }

        private void Update()
        {
            if (!isInitialized) return;
            if (!isPageActive) return;
            if (!isDirty) return;

            List<BrickReward> rewards = rewardSet.Rewards;
            if (!rewards.IsNullOrEmpty())
            {
                foreach (BrickReward reward in rewards)
                {
                    if (reward == null) continue;
                    if (reward.CheckDisableState())
                    {
                        Debug.Log(reward.ToString());

                        gameObject.SetActive(false);

                        break;
                    }
                }

                isDirty = false;
            }
        }

        private void OnDestroy()
        {
            if (!rewardsView.IsNullOrEmpty())
            {
                for (int i = 0; i < rewardsView.Count; i++)
                {
                    rewardsView[i]?.OnDestroy();
                }
            }

            if(rewardSet != null)
            {
                rewardSet.RewardRecieved -= OnRewardRecieved;
            }
        }

        public bool CheckDisableState()
        {
            if (!isInitialized) return false;

            List<BrickReward> rewards = rewardSet.Rewards;
            if (!rewards.IsNullOrEmpty())
            {
                foreach (BrickReward reward in rewards)
                {
                    if (reward == null) continue;
                    if (reward.CheckDisableState())
                        return true;
                }
            }

            return false;
        }

        private void OnRewardRecieved()
        {
            if (!isInitialized) return;

            void InvokeRewardCallback()
            {
                rewardReceived?.Invoke();

                if (!rewardsView.IsNullOrEmpty())
                {
                    for (int i = 0; i < rewardsView.Count; i++)
                    {
                        rewardsView[i].OnPurchased();
                    }
                }
            }

            if (showPopup)
            {
                if(!BrickUIRewardsConfirmation.Display(rewardSet.GetPreviews(), () => InvokeRewardCallback()))
                {
                    InvokeRewardCallback();
                }
            }
            else
            {
                InvokeRewardCallback();
            }
        }

        public void OnPageStateChanged(bool state)
        {
            isPageActive = state;

            if (!isInitialized) return;

            if (state)
            {
                List<BrickReward> rewards = rewardSet.Rewards;
                if (!rewards.IsNullOrEmpty())
                {
                    foreach (BrickReward reward in rewards)
                    {
                        if (reward == null) continue;
                        if (reward.CheckDisableState())
                        {
                            gameObject.SetActive(false);

                            break;
                        }
                    }

                    isDirty = false;
                }
            }
        }

        public void MarkAsDirty()
        {
            isDirty = true;
        }

        public BrickRewardView GetView(Type type)
        {
            foreach(BrickRewardView view in rewardsView)
            {
                if(view.GetType() == type) return view;
            }

            return null;
        }
    }
}