using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public sealed class BrickTimerRewardsHolder : BrickRewardsHolder
    {
        private const string DEFAULT_BUTTON_TEXT = "FREE";

        [BrickGroup("Settings")]
        [SerializeField] string saveID = "uniqueTimerSaveID";

        [BrickGroup("Settings"), Space]
        [SerializeField] Button button;

        [BrickGroup("Settings")]
        [SerializeField] TMP_Text timerText;
        [BrickGroup("Settings")]
        [SerializeField] int timerDurationInMinutes;

        private BrickSimpleLongSave save;
        private DateTime timerStartTime;

        private StringBuilder sb;

        private void Start()
        {
            InitializeComponents();

            save = BrickSaveController.GetSaveObject<BrickSimpleLongSave>($"TimerProduct_{saveID}");

            timerStartTime = DateTime.FromBinary(save.Value);

            sb = new StringBuilder();

            button.onClick.AddListener(OnButtonClicked);
        }

        private string FormatTimer(TimeSpan timeSpan)
        {
            sb.Clear();

            if(timeSpan.Hours > 0)
            {
                sb.Append(timeSpan.Hours);
                sb.Append(':');
            }

            sb.Append(timeSpan.Minutes.ToString("00"));
            sb.Append(':');

            sb.Append(timeSpan.Seconds.ToString("00"));

            return sb.ToString();
        }

        private void Update()
        {
            TimeSpan timer = DateTime.Now - timerStartTime;
            TimeSpan duration = TimeSpan.FromMinutes(timerDurationInMinutes);
            if (timer > duration)
            {
                button.enabled = true;

                timerText.text = DEFAULT_BUTTON_TEXT;
            }
            else
            {
                button.enabled = false;

                timerText.text = FormatTimer(duration - timer);

                float prefferedWidth = timerText.preferredWidth;
                if (prefferedWidth < 270) prefferedWidth = 270;

                timerText.rectTransform.sizeDelta = timerText.rectTransform.sizeDelta.SetX(prefferedWidth + 5);
                button.image.rectTransform.sizeDelta = button.image.rectTransform.sizeDelta.SetX(prefferedWidth + 10);
            }
        }

        public bool IsAvailable()
        {
            TimeSpan timer = DateTime.Now - timerStartTime;
            TimeSpan duration = TimeSpan.FromMinutes(timerDurationInMinutes);

            return timer > duration;
        }

        private void OnButtonClicked()
        {
#if MODULE_HAPTIC
            BrickHaptic.Play(BrickHaptic.HAPTIC_HARD);
#endif

            BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);

            save.Value = DateTime.Now.ToBinary();
            timerStartTime = DateTime.Now;

            rewardSet.ApplyReward();

            BrickSaveController.MarkAsSaveIsRequired();
        }
    }
}