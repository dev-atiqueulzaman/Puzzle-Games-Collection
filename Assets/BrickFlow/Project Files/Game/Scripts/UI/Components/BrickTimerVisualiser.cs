using System;
using TMPro;
using UnityEngine;

namespace BrickFlow
{
    public class BrickTimerVisualiser : MonoBehaviour
    {
        [SerializeField] TMP_Text timer_Text;
        private BrickGameplayTimer timer;

        [SerializeField] BrickSlicedFilledImage fillImage;

        public void Show(BrickGameplayTimer timer)
        {
            this.timer = timer;

            gameObject.SetActive(true);

            timer.OnTimeSpanChanged += OnTimeChanged;

            OnTimeChanged(timer.CurrentTimeSpan);
        }

        private void OnDestroy()
        {
            if (timer != null)
                timer.OnTimeSpanChanged -= OnTimeChanged;
        }

        public void Hide()
        {
            gameObject.SetActive(false);

            if (timer != null)
                timer.OnTimeSpanChanged -= OnTimeChanged;
        }

        public void SetFreezeFillAmount(float t)
        {
            fillImage.fillAmount = t;
        }

        public void OnTimeChanged(TimeSpan timeSpan)
        {
            timer_Text.text = string.Format("{0:mm\\:ss}", timeSpan);
        }
    }
}
