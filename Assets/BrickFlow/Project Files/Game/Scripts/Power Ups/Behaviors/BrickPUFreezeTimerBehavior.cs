using UnityEngine;

namespace BrickFlow
{
    public class BrickPUFreezeTimerBehavior : BrickPUBehavior
    {
        private const string TIMER_UNIQUE_NAME = "freezeTime";

        private BrickPUTimer timer;

        private BrickPUFreezeTimerSettings timerSettings;

        private BrickTimerVisualiser timerVisualiser;

        public override void Init()
        {
            timerSettings = (BrickPUFreezeTimerSettings)settings;

            timer = null;

            BrickUIGame uiGame = BrickUIController.GetPage<BrickUIGame>();
            timerVisualiser = uiGame.BrickGameplayTimer;
        }

        public override bool IsActive()
        {
            return true;
        }

        public override bool Activate()
        {
            IsBusy = true;

            BrickLevelController.BrickGameplayTimer.Pause(TIMER_UNIQUE_NAME);

            timer = new BrickPUTimer(timerSettings.TimeFreezeDuration, () =>
            {
                timer = null;
                IsBusy = false;

                BrickLevelController.BrickGameplayTimer.Resume(TIMER_UNIQUE_NAME);
            });

            return true;
        }

        public override void OnTimerTick()
        {
            if (timer != null)
            {
                timerVisualiser.SetFreezeFillAmount(1 - timer.State);
            }
            else
            {
                timerVisualiser.SetFreezeFillAmount(0);
            }
        }

        public override void OnLevelLoaded()
        {
            timerVisualiser.SetFreezeFillAmount(0);
        }

        public override void OnLevelEnded()
        {
            timerVisualiser.SetFreezeFillAmount(0);
        }

        public override void ResetBehavior()
        {
            if (timer != null)
            {
                timer.Disable();
                timer = null;
            }

            IsBusy = false;
        }

        public override BrickPUTimer GetTimer()
        {
            return timer;
        }

        public override bool ApplyToElement(BrickIClickableObject clickableObject, Vector3 clickPosition) => false;
        public override bool IsSelectable() => false;
    }
}
