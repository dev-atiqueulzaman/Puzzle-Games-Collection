#pragma warning disable 649

using System;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{
    public class BrickSettingsSoundToggleButton : BrickSettingsButtonBase
    {
        [SerializeField] bool universal;

        [BrickHideIf("universal")]
        [SerializeField] BrickAudioType type;

        [Space]
        [SerializeField] Image targetImage;

        [Space]
        [SerializeField] Sprite activeSprite;
        [SerializeField] Sprite disableSprite;

        private bool isActive = true;

        private BrickAudioType[] availableAudioTypes;

        private bool ReadState()
        {
            if (universal)
                return DataSaver.IsMusicOn() && DataSaver.IsSoundOn();

            return type == BrickAudioType.Music ? DataSaver.IsMusicOn() : DataSaver.IsSoundOn();
        }

        public override void Init()
        {
            if (universal)
                availableAudioTypes = BrickEnumUtils.GetEnumArray<BrickAudioType>();

            isActive = ReadState();

            ApplyAudioState();
            Redraw();
        }

        private void OnEnable()
        {
            isActive = ReadState();

            ApplyAudioState();
            Redraw();
        }

        private void Redraw()
        {
            if (targetImage == null)
            {
                Debug.LogError("Target Image is NULL!");
                return;
            }

            targetImage.sprite = isActive ? activeSprite : disableSprite;
        }

        public override void OnClick()
        {
            isActive = !isActive;

            ApplyAudioState();
            Redraw();

            Debug.Log(type + " Toggle: " + isActive);

            if (isActive)
                BrickAudioController.PlaySound(BrickAudioController.BrickAudioClips.buttonSound);
        }

        // Applies the toggle and persists it through BrickAudioController, which is
        // itself backed by the shared DataSaver (see BrickAudioController.SetVolume).
        private void ApplyAudioState()
        {
            if (universal)
            {
                foreach (var audioType in availableAudioTypes)
                {
                    BrickAudioController.SetVolume(audioType, isActive ? 1f : 0f);
                }
            }
            else
            {
                BrickAudioController.SetVolume(type, isActive ? 1f : 0f);
            }
        }

        public override void Select() { }
        public override void Deselect() { }
    }
}