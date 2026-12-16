using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using BrickFlow;

namespace CoppraGames
{

    // Add new reward types here as your game grows.
    // RemoveAds uses "count" as the number of days ads are removed for.
    public enum RewardType
    {
        Coins,
        FreezeTime,
        Hammer,
        Magnet,
        RemoveAds
    }

    public class DailyRewardsWindow : MonoBehaviour
    {
        [System.Serializable]
        public class RewardData
        {
            public int day;
            public RewardType rewardType;
            public Sprite icon;
            public int count; // item/coin amount, or number of days for RemoveAds
        }

        // Main menu copy: pays shared coins, keeps its own save keys and repeats every 7 days
        public bool hubMode;
        private const int HubNoAdsDayCoins = 1000;

        public GameObject ResultPanel;
        public Image ResultIcon;
        public TextMeshProUGUI ResultCount;

        public Button ClaimButton;

        public RewardData[] rewards;
        public DailyRewardItem[] rewardItemComponents;


        void Awake()
        {
            HideResult();
            //Init();
        }

        public void Init()
        {
            ApplyValues();
        }

        public void Close()
        {
            Main.instance.ShowDailyRewardsWindow(false);
        }

        public void ApplyValues()
        {
            int index = 0;
            foreach (var r in rewards)
            {
                if (rewardItemComponents.Length > index)
                {
                    rewardItemComponents[index].SetData(r);
                }

                index++;
            }

            RefreshClaimButton();
        }

        public int GetDaysSinceSignUp()
        {
            DateTime current = DateTime.Now;
            DateTime signTime;

            string signTimeString = PlayerPrefs.GetString("sign_up_time");
            if (string.IsNullOrEmpty(signTimeString))
            {
                signTime = DateTime.Now;
                PlayerPrefs.SetString("sign_up_time", signTime.ToString());
            }
            else
            {
                // Stored as ticks (locale-safe). Fall back to old string format for existing players.
                if (long.TryParse(signTimeString, out long ticks))
                {
                    signTime = new DateTime(ticks);
                }
                else if(!DateTime.TryParse(signTimeString, out signTime))
                {
                    signTime = DateTime.Now;
                }
            }

            TimeSpan timeSpan = current.Date - signTime.Date;
            return timeSpan.Days + 1;
        }

        // Next day of the 7 day cycle to be claimed. Missing a day does not reset it
        private int HubNextDay()
        {
            int next = PlayerPrefs.GetInt("hub_daily_next", 1);
            if (next > rewards.Length && !HubClaimedToday()) next = 1;
            return next;
        }

        private bool HubClaimedToday()
        {
            return PlayerPrefs.GetString("hub_daily_date", "") == DateTime.Now.ToString("yyyyMMdd");
        }

        public bool IsDailyRewardReadyToCollect(int day)
        {
            if (hubMode) return day == HubNextDay() && !HubClaimedToday();

            int loginDay = GetDaysSinceSignUp();
            Debug.Log("Login Day: " + loginDay + "  Current Day:  " + day);
            return (loginDay >= day);
        }

        public bool IsDailyRewardClaimed(int day)
        {
            if (hubMode) return day < HubNextDay();

            string key = "reward_claimed_" + day;
            return (PlayerPrefs.GetInt(key, 0) == 1);
        }

        public void ClaimDailyReward(int day)
        {
            if (hubMode)
            {
                if (!IsDailyRewardReadyToCollect(day)) return;
                PlayerPrefs.SetInt("hub_daily_next", day + 1);
                PlayerPrefs.SetString("hub_daily_date", DateTime.Now.ToString("yyyyMMdd"));
            }
            else
                PlayerPrefs.SetInt("reward_claimed_" + day, 1);

            RewardData reward = GetRewardData(day);
            if (reward == null)
            {
                Debug.LogError("Invalid Day Entry: No BrickReward is Available for day " + day);
                return;
            }

            GrantReward(reward);

            //QuestManager.instance.OnAchieveQuestGoal(QuestManager.QuestGoals.COLLECT_DAILY_REWARDS);
        }

        private RewardData GetRewardData(int day)
        {
            foreach (var r in rewards)
            {
                if (r.day == day)
                    return r;
            }
            return null;
        }

        private void GrantReward(RewardData reward)
        {
            if (hubMode)
            {
                // On the main menu the "no ads" day also pays the coins shown on its card
                if (reward.rewardType == RewardType.RemoveAds)
                {
                    global::DataSaver.AddCoins(HubNoAdsDayCoins);
                    NoAdsPass.Grant();
                }
                else
                    global::DataSaver.AddCoins(reward.count);
                return;
            }

            switch (reward.rewardType)
            {
                case RewardType.Coins:
                    // TODO: wire to your real currency manager
                    BrickCurrencyController.Add(BrickCurrencyType.Coins, reward.count);
                    //BrickFloatingCloud.SpawnCurrency(rewardForAdsCurrency.BrickCurrencyType.ToString(), coinsForAdsText.rectTransform, Main.instance.uIMainMenu.c.RectTransform, 20, "", () =>
                    //{
                    //});
                    Debug.Log("Granted " + reward.count + " Coins");
                    break;

                case RewardType.FreezeTime:
                    BrickPUController.AddPowerUp(BrickPUType.FreezeTimer, reward.count);
                    break;

                case RewardType.Hammer:
                    BrickPUController.AddPowerUp(BrickPUType.Hammer, reward.count);
                    break;

                case RewardType.Magnet:
                    // TODO: wire to your real inventory/power-up manager
                    BrickPUController.AddPowerUp(BrickPUType.Magnet, reward.count);
                    Debug.Log("Granted " + reward.count + "x " + reward.rewardType);
                    break;

                case RewardType.RemoveAds:
                   // AdsAdapter.RemoveAdsForDays(reward.count);
                    BrickCurrencyController.Add(BrickCurrencyType.Coins, 400);
                    BrickLivesSystem.RefillLifes();
                    break;

                default:
                    Debug.LogError("Unhandled RewardType: " + reward.rewardType);
                    break;
            }
        }

        public void ShowResult(int resultIndex)
        {
            StartCoroutine(_ShowResult(resultIndex));
            //SoundController.instance.PlaySoundEffect("collection", false, 1);
        }


        private IEnumerator _ShowResult(int resultIndex)
        {
            if (ResultPanel)
            {
                ResultPanel.SetActive(true);

                if (rewards.Length > resultIndex)
                {
                    ResultIcon.sprite = rewards[resultIndex].icon;
                    ResultIcon.SetNativeSize();
                    ResultCount.text = hubMode && rewards[resultIndex].rewardType == RewardType.RemoveAds
                        ? "" : "x" + rewards[resultIndex].count.ToString();
                }

                ResultPanel.GetComponent<Animator>().Play("clip");
            }
            yield return new WaitForSeconds(3.3f);
            HideResult();
        }

        public void HideResult()
        {
            if (ResultPanel)
            {
                ResultPanel.SetActive(false);
            }
        }

        public void OnClickClaimButton()
        {
            if (DailyRewardItem.selectedItem != null)
            {
                int day = DailyRewardItem.selectedItem.GetDay();
                if (!IsDailyRewardClaimed(day) && IsDailyRewardReadyToCollect(day))
                {
                    ClaimDailyReward(day);
                    ShowResult(DailyRewardItem.selectedItem.GetDay() - 1);

                    Init();
                }
            }
        }

        public void RefreshClaimButton()
        {
            if (DailyRewardItem.selectedItem != null)
            {
                int day = DailyRewardItem.selectedItem.GetDay();
                Debug.Log("++++ Day: " + day);
                bool isClaimed = IsDailyRewardClaimed(day);
                bool isReadyToCollect = IsDailyRewardReadyToCollect(day);

                this.ClaimButton.interactable = !isClaimed && isReadyToCollect;
            }
            else
                this.ClaimButton.interactable = false;
        }

        public void OnClickCloseButton()
        {
            this.Close();
        }
    }
}
