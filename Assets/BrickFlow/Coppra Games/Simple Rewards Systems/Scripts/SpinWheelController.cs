using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using BrickFlow;

namespace CoppraGames
{
    public class SpinWheelController : MonoBehaviour
    {
        [System.Serializable]
        public class RewardItem
        {
            public RewardType rewardType;
            public Sprite icon;
            public int count;
        }

        // Main menu copy: pays shared coins and has its own free spin timer
        public bool hubMode;

        public RewardItem[] rewards;
        public RewardItemComponent[] rewardItemComponents;

        public Transform Wheel;
        public AnimationCurve Curve;

        public Collider2D SpinWheelArrowCollider;

        public GameObject ResultPanel;
        public Image ResultIcon;
        public TextMeshProUGUI ResultCount;
        public GameObject freeSpinBtn;
        public GameObject spinOnVideoBtn;

        public bool _isStarted;
        private float _startAngle;
        private float _endAngle;
        private int _randomRewardIndex = 0;
        private float _currentRotationTime;
        private float _maxRotationTime;

        // ------------------ Free spin cooldown ------------------
        private const string LastFreeSpinPrefKey = "last_free_spin_ticks_utc";
        private string SpinKey => hubMode ? "hub_" + LastFreeSpinPrefKey : LastFreeSpinPrefKey;
        private static readonly TimeSpan FreeSpinCooldown = TimeSpan.FromHours(24);

        private void Awake()
        {
            HideResult();
        }

        public void Init()
        {
            ApplyValues();
        }

        /// <summary>
        /// True if the player hasn't used their free spin in the last 24 hours.
        /// Use this to drive the button label (e.g. "FREE SPIN" vs "WATCH AD TO SPIN").
        /// </summary>
        public bool IsFreeSpinAvailable()
        {
            long lastSpinTicks = 0;
            long.TryParse(PlayerPrefs.GetString(SpinKey, "0"), out lastSpinTicks);
            if (lastSpinTicks <= 0)
                return true; // never used a free spin before

            DateTime lastSpinUtc = new DateTime(lastSpinTicks, DateTimeKind.Utc);
            return DateTime.UtcNow - lastSpinUtc >= FreeSpinCooldown;
        }

        /// <summary>How long until the free spin is available again. Zero if it's available now.</summary>
        public TimeSpan GetTimeUntilNextFreeSpin()
        {
            long lastSpinTicks = 0;
            long.TryParse(PlayerPrefs.GetString(SpinKey, "0"), out lastSpinTicks);
            if (lastSpinTicks <= 0)
                return TimeSpan.Zero;

            DateTime nextFreeSpinUtc = new DateTime(lastSpinTicks, DateTimeKind.Utc).Add(FreeSpinCooldown);
            TimeSpan remaining = nextFreeSpinUtc - DateTime.UtcNow;
            return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }

        private void MarkFreeSpinUsed()
        {
            freeSpinBtn.SetActive(false);
            spinOnVideoBtn.SetActive(true);
            PlayerPrefs.SetString(SpinKey, DateTime.UtcNow.Ticks.ToString());
            PlayerPrefs.Save();
        }

        public void TurnWheel()
        {
            if (_isStarted)
                return;

            if (IsFreeSpinAvailable())
            {
                MarkFreeSpinUsed();
                BeginSpin();
                FirebaseManager.LogEvent("free_spin");
            }
            //else
            //{

            //}

            //SpinWheelArrowCollider.gameObject.SetActive(true);

            //SpinWheelArrowCollider.enabled = true;

            //_isStarted = true;
            //_startAngle = Wheel.localEulerAngles.z;
            //int totalSlots = rewards.Length;
            //_randomRewardIndex = UnityEngine.Random.Range(0, totalSlots);

            //int rotationCount = UnityEngine.Random.Range(10, 15);
            //_endAngle = -(rotationCount * 360 + _randomRewardIndex * 360 / totalSlots);

            //_currentRotationTime = 0.0f;
            //_maxRotationTime = UnityEngine.Random.Range(5.0f, 9.0f);

        }

        private void BeginSpin()
        {
            SpinWheelArrowCollider.gameObject.SetActive(true);

            SpinWheelArrowCollider.enabled = true;

            _isStarted = true;
            _startAngle = Wheel.localEulerAngles.z;
            int totalSlots = rewards.Length;
            _randomRewardIndex = UnityEngine.Random.Range(0, totalSlots);

            int rotationCount = UnityEngine.Random.Range(10, 15);
            _endAngle = -(rotationCount * 360 + _randomRewardIndex * 360 / totalSlots);

            _currentRotationTime = 0.0f;
            _maxRotationTime = UnityEngine.Random.Range(5.0f, 9.0f);
        }

        public void OnClickSpinOnVideo()
        {
            if (_isStarted)
                return;
            // Only spins if the ad is actually watched to completion;
            // AdsAdapter's processReward callback never fires on a failed/skipped ad.
            AdsAdapter.showRewardedVideoWithDelay(() => 
            {
                FirebaseManager.LogEvent("vid_spin");
                BeginSpin();
            });
        }

        void Update()
        {

            //if (Input.GetKeyDown(KeyCode.Space))
            //{
            //    TurnWheel();
            //}

            if (_isStarted)
            {
                float t = _currentRotationTime / _maxRotationTime;
                t = Curve.Evaluate(t);

                //t = t * t * t * (t * (a * t - b) + c);

                float angle = Mathf.Lerp(_startAngle, _endAngle, t);
                Wheel.eulerAngles = new Vector3(0, 0, angle);

                if (angle <= _endAngle)
                {
                    _isStarted = false;
                    SettleWheel();
                }

                _currentRotationTime += Time.deltaTime;

            }
        }

        void SettleWheel()
        {
            SpinWheelArrowCollider.enabled = false;
            ShowResult(_randomRewardIndex);
        }


        public void ApplyValues()
        {
            int index = 0;
            if (IsFreeSpinAvailable())
            {
                freeSpinBtn.SetActive(true);
                spinOnVideoBtn.SetActive(false);
            }
            else
            {
                freeSpinBtn.SetActive(false);
                spinOnVideoBtn.SetActive(true);
            }
            foreach (var r in rewards)
            {
                if (rewardItemComponents.Length > index)
                {
                    rewardItemComponents[index].SetData(r);
                }

                index++;
            }
        }

        public void ShowResult(int resultIndex)
        {
            StartCoroutine(_ShowResult(resultIndex));
            //SoundController.instance.PlaySoundEffect("spin_win", false, 1);
        }

        private IEnumerator _ShowResult(int resultIndex)
        {
            if (ResultPanel)
            {
                ResultPanel.SetActive(true);
                Debug.Log("resultIndex " + resultIndex);
                int actualRewardIndex = 0;
                if (resultIndex.Equals(0))    //  to avoid OutOfIndex Exception
                {
                    actualRewardIndex = resultIndex; // because wheel rounds in clockwise
                }
                else
                {
                    actualRewardIndex = (rewards.Length) - resultIndex; // because wheel rounds in clockwise
                }
                Debug.Log("actualRewardIndex " + actualRewardIndex);
                RewardItem rewardItem = rewards[actualRewardIndex];
                if (rewardItem != null && hubMode)
                {
                    global::DataSaver.AddCoins(rewardItem.count);
                }
                else if (rewardItem != null)
                {
                    switch (rewardItem.rewardType)
                    {
                        case RewardType.Coins:
                            // TODO: wire to your real currency manager
                            BrickCurrencyController.Add(BrickCurrencyType.Coins, rewardItem.count);
                            //BrickFloatingCloud.SpawnCurrency(rewardForAdsCurrency.BrickCurrencyType.ToString(), coinsForAdsText.rectTransform, Main.instance.uIMainMenu.c.RectTransform, 20, "", () =>
                            //{
                            //});
                            Debug.Log("Granted " + rewardItem.count + " Coins");
                            break;

                        case RewardType.FreezeTime:
                            BrickPUController.AddPowerUp(BrickPUType.FreezeTimer, rewardItem.count);
                            break;

                        case RewardType.Hammer:
                            BrickPUController.AddPowerUp(BrickPUType.Hammer, rewardItem.count);
                            break;

                        case RewardType.Magnet:
                            // TODO: wire to your real inventory/power-up manager
                            BrickPUController.AddPowerUp(BrickPUType.Magnet, rewardItem.count);
                            Debug.Log("Granted " + rewardItem.count + "x " + rewardItem.rewardType);
                            break;

                        case RewardType.RemoveAds:
                            //AdsAdapter.RemoveAdsForDays(rewardItem.count);
                            BrickCurrencyController.Add(BrickCurrencyType.Coins, 400);
                            BrickLivesSystem.RefillLifes();
                            break;

                        default:
                            Debug.LogError("Unhandled RewardType: " + rewardItem.rewardType);
                            break;
                    }
                }
                if (rewards.Length > actualRewardIndex)
                {
                    ResultIcon.sprite = rewards[actualRewardIndex].icon;
                    ResultIcon.SetNativeSize();
                    ResultCount.text = "x" + rewards[actualRewardIndex].count.ToString();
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


        public void OnTriggerNeedle()
        {
            //if (_isStarted)
                //SoundController.instance.PlaySoundEffect("spin_tuk", false, 1);

        }

        public void Close()
        {
            Main.instance.ShowSpinWheelWindow(false);
        }

    }
}
