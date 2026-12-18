using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickPUUIBehavior : MonoBehaviour
    {
        [BrickGroup("Refs")]
        [SerializeField] Image background_Image;

        [BrickGroup("Refs")]
        [SerializeField] Image icon_Image;

        [BrickGroup("Refs")]
        [SerializeField] GameObject defaultElements_Objects;

        [BrickGroup("Refs")]
        [SerializeField] GameObject amount_ContainerObject;

        [BrickGroup("Refs")]
        [SerializeField] TextMeshProUGUI amount_Text;

        [BrickGroup("Refs")]
        [SerializeField] GameObject amount_PurchaseObject;

        [BrickGroup("Refs")]
        [SerializeField] GameObject busyStateVisuals_Object;

        [BrickGroup("Refs")]
        [SerializeField] GameObject selectedOutline_Object;

        [Space]
        [SerializeField] GameObject timer_Object;
        [SerializeField] TextMeshProUGUI timer_Text;
        [SerializeField] Image timer_Background;

        [Space]
        [SerializeField] GameObject lock_StateObject;
        [SerializeField] TextMeshProUGUI lock_Text;

        [Space]
        [SerializeField] BrickSimpleBounce bounce;

        protected BrickPUBehavior behavior;
        public BrickPUBehavior Behavior => behavior;

        protected BrickPUSettings settings;
        public BrickPUSettings Settings => settings;

        private Button button;

        private bool isTimerActive;
        private Coroutine timerCoroutine;

        private bool isActive = false;
        public bool IsActive => isActive;

        private bool isLocked = false;
        public bool IsLocked => isLocked;

        private void Awake()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(() => OnButtonClicked());
        }

        public void Initialise(BrickPUBehavior powerUpBehavior)
        {
            behavior = powerUpBehavior;
            settings = powerUpBehavior.Settings;

            ApplyVisuals();

            Redraw();

            bounce.Init(transform);

            gameObject.SetActive(false);

            isActive = false;
        }

        protected virtual void ApplyVisuals()
        {
            icon_Image.sprite = settings.Icon;
            icon_Image.color = Color.white;

            background_Image.color = settings.BackgroundColor;
        }

        public void SetBlockState(int levelNumber)
        {
            if(levelNumber >= settings.RequiredLevel)
            {
                lock_StateObject.SetActive(false);

                defaultElements_Objects.SetActive(true);

                isLocked = false;
            }
            else
            {
                lock_StateObject.SetActive(true);
                lock_Text.text = string.Format("LEVEL {0}", settings.RequiredLevel);

                defaultElements_Objects.SetActive(false);

                isLocked = true;
            }
        }

        public void Activate()
        {
            isActive = true;

            gameObject.SetActive(true);

            transform.localScale = Vector3.zero;
            transform.DOScale(1.0f, 0.3f).SetEasing(BrickEase.Type.BackOut);

            Redraw();
        }

        public void Disable()
        {
            isActive = false;

            gameObject.SetActive(false);
        }

        public void OnLevelStarted(int levelNumber)
        {
            if (timerCoroutine != null)
                StopCoroutine(timerCoroutine);
        }

        public void OnLevelFinished()
        {
            if (isTimerActive)
            {
                if (timerCoroutine != null)
                {
                    StopCoroutine(timerCoroutine);
                }

                timer_Object.SetActive(false);
                icon_Image.color = Color.white;

                isTimerActive = false;
            }
        }

        private IEnumerator TimerCoroutine(BrickPUTimer timer)
        {
            isTimerActive = true;

            timer_Object.SetActive(true);
            timer_Background.fillAmount = 1.0f;
            timer_Text.text = timer.Seconds;

            icon_Image.color = new Color(1, 1, 1, 0.3f);

            while (timer.IsActive)
            {
                yield return null;
                yield return null;

                timer_Background.fillAmount = 1.0f - timer.State;
                timer_Text.text = timer.Seconds;

                behavior.OnTimerTick();

                if (timer_Background.fillAmount <= 0.0f)
                    break;
            }

            timer_Object.SetActive(false);
            icon_Image.color = Color.white;

            isTimerActive = false;
        }

        public void OnButtonClicked()
        {
            if (isLocked) return;

            // Boosters bought in packs live in the shared wallet; use one before asking for coins
            if (settings.Save.Amount <= 0) BrickPUController.TryDrainWallet(settings.Type);

            if (settings.Save.Amount > 0)
            {
                if (!behavior.IsBusy)
                {
                    BrickGameController.ActivateGame();

                    if (behavior.IsSelectable())
                    {
                        if(BrickPUController.SelectPowerUp(settings.Type))
                        {
                            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

                            bounce.Bounce();
                        }
                    }
                    else
                    {
                        if (BrickPUController.UsePowerUp(settings.Type))
                        {
                            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

                            bounce.Bounce();
                        }
                    }

#if MODULE_HAPTIC
                    BrickHaptic.Play(BrickHaptic.HAPTIC_MEDIUM);
#endif
                }
            }
            else
            {
                if (!behavior.IsBusy)
                {
                    BrickPUController.UnselectPowerUp();

                    BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

                    BrickPUUIPurchasePanel.Show(settings);
                    Debug.Log("Not enough coins to get power up: " + settings.Type);
                    //BrickPUUINotEnoughCoinsPanel.Show(settings);
                }
            }
        }

        public void Redraw()
        {
            int amount = settings.Save.Amount;
            if (amount > 0)
            {
                amount_ContainerObject.SetActive(true);
                amount_PurchaseObject.SetActive(false);

                amount_Text.text = amount.ToString();
            }
            else
            {
                amount_ContainerObject.SetActive(false);
                amount_PurchaseObject.SetActive(true);
            }

            BrickPUTimer timer = behavior.GetTimer();
            if (!isTimerActive)
            {
                if (timer != null)
                {
                    timerCoroutine = StartCoroutine(TimerCoroutine(timer));
                }
            }

            if (settings.VisualiseActiveState)
                RedrawBusyVisuals(behavior.IsBusy);

            if(behavior.IsSelectable())
                selectedOutline_Object.SetActive(behavior.IsSelected);

            behavior.OnRedrawn();
        }

        protected virtual void RedrawBusyVisuals(bool state)
        {
            busyStateVisuals_Object.SetActive(behavior.IsBusy);
        }
    }
}
