using System;
using TMPro;
using UnityEngine;

namespace BrickFlow
{
    public sealed class BrickBombEffectBehavior : BrickBlockEffectBehavior
    {
        [SerializeField] TextMeshProUGUI timerText;

        [Space]
        [SerializeField] ParticleSystem explosionEffect;
        [SerializeField] AudioClip explosionSound;

        [Space]
        [SerializeField] float offsetY = 0.1f;

        private BrickGameplayTimer timer;

        public override int EffectSortingOrder => 2;

        public override void OnCreated(BrickLevelBlockBehavior blockBehavior)
        {
            Bounds bounds = blockBehavior.Figure.GetHorizontalCenterBounds();

            transform.position = blockBehavior.transform.position + bounds.center + new Vector3(0, offsetY * orderID, 0);

            timer = new BrickGameplayTimer();
            timer.SetMaxTime(effectData.bombDuration);
            timer.OnTimeSpanChanged += UpdateTimerText;
            timer.OnTimerFinished += OnTimerFinished;

            timerText.text = effectData.bombDuration.ToString();

            if(BrickGameController.IsGameActivated)
                timer.Start();
        }

        public override void OnDisabled(BrickLevelBlockBehavior blockBehavior)
        {
            timer.Pause();
            timer = null;
        }

        public override bool OnGateEntered(BrickGateBehavior gateBehavior, BrickGateDirection gateDirection)
        {
            timer.Pause();

            return base.OnGateEntered(gateBehavior, gateDirection);
        }

        private void OnTimerFinished()
        {
            explosionEffect.transform.SetParent(null);

            BrickParticleCase particleCase = explosionEffect.PlayCase();
            particleCase.Disabled += () =>
            {
                Destroy(explosionEffect.gameObject);
            };

            BrickAudioController.PlaySound(explosionSound);

            BrickHaptic.Play(BrickHaptic.HAPTIC_HARD);

            BrickGameController.GameOver(true, 0.35f);

            DisableEffect();
        }

        private void UpdateTimerText(TimeSpan timespan)
        {
            timerText.text = $"{timespan.Seconds + timespan.Minutes * 60}";
        }

        public override void OnGameStarted()
        {
            timer?.Start();
        }

        public override void OnGameEnded()
        {
            timer?.Pause();
        }

        public override void OnRevived()
        {
            timer?.Resume();
        }

        private void Update()
        {
            timer.Update();
        }

        public override bool CanBeReapplied()
        {
            return false;
        }

        public override BrickBlockEffectData GetCurrentEffectData()
        {
            return new BrickBlockEffectData(effectData) { bombDuration = timer.CurrentTimeSpan.Seconds };
        }
    }
}
