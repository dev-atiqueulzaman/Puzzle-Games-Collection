// // ©2015 - 2024 Candy Smith
// // All rights reserved
// // Redistribution of this software is strictly not allowed.
// // Copy of this software can be obtained from unity asset store only.
// // THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// // IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// // FITNESS FOR A PARTICULAR PURPOSE AND NON-INFRINGEMENT. IN NO EVENT SHALL THE
// // AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// // LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// // OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// // THE SOFTWARE.

using BlockPuzzleGameToolkit.Scripts.Audio;
using BlockPuzzleGameToolkit.Scripts.Services;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace BlockPuzzleGameToolkit.Scripts.Popups
{
    public class AudioSettingsUI : MonoBehaviour
    {
        [Header("Music Toggle")]
        [SerializeField]
        private Toggle musicToggle;

        [SerializeField]
        private Image musicToggleBackground;

        [SerializeField]
        private RectTransform musicToggleHandle;

        [SerializeField]
        private Color musicToggleOnColor = new Color(0.2f, 0.8f, 0.2f);

        [SerializeField]
        private Color musicToggleOffColor = new Color(0.5f, 0.7f, 0.9f);

        [Header("Sound Toggle")]
        [SerializeField]
        private Toggle soundToggle;

        [SerializeField]
        private Image soundToggleBackground;

        [SerializeField]
        private RectTransform soundToggleHandle;

        [SerializeField]
        private Color soundToggleOnColor = new Color(0.2f, 0.8f, 0.2f);

        [SerializeField]
        private Color soundToggleOffColor = new Color(0.5f, 0.7f, 0.9f);

        [Header("Audio Mixer")]
        [SerializeField]
        private AudioMixer mixer;

        [SerializeField]
        private string musicParameter = "musicVolume";

        [SerializeField]
        private string soundParameter = "soundVolume";

        [Header("Animation Settings")]
        [SerializeField]
        private float toggleAnimationDuration = 0.2f;

        [SerializeField]
        private Ease toggleEase = Ease.OutQuad;

        private Vector2 musicHandleOnPosition;
        private Vector2 musicHandleOffPosition;
        private Vector2 soundHandleOnPosition;
        private Vector2 soundHandleOffPosition;
        public TextMeshProUGUI versionText;

        private void Start()
        {
            versionText.text = "Ver " + Application.version;
        }

        private void OnDisable()
        {
            if (musicToggle != null)
                musicToggle.onValueChanged.RemoveListener(ToggleMusic);

            if (soundToggle != null)
                soundToggle.onValueChanged.RemoveListener(ToggleSound);

            musicToggleBackground?.DOKill();
            musicToggleHandle?.DOKill();
            soundToggleBackground?.DOKill();
            soundToggleHandle?.DOKill();
        }

        private void OnEnable()
        {
            CalculateTogglePositions(musicToggleHandle, out musicHandleOnPosition, out musicHandleOffPosition);
            CalculateTogglePositions(soundToggleHandle, out soundHandleOnPosition, out soundHandleOffPosition);
            UpdateMusicState();
            UpdateSoundState();

            if (musicToggle != null)
                musicToggle.onValueChanged.AddListener(ToggleMusic);

            if (soundToggle != null)
                soundToggle.onValueChanged.AddListener(ToggleSound);
        }

        private void UpdateMusicState()
        {
            var isOn = DataSaverBridge.IsMusicOn();
            mixer.SetFloat(musicParameter, isOn ? 0 : -80);
            musicToggle?.SetIsOnWithoutNotify(isOn);
            UpdateMusicToggleVisual(isOn, false);
        }

        private void UpdateSoundState()
        {
            var isOn = DataSaverBridge.IsSoundOn();
            mixer.SetFloat(soundParameter, isOn ? 0 : -80);
            soundToggle?.SetIsOnWithoutNotify(isOn);
            UpdateSoundToggleVisual(isOn, false);
        }

        private void ToggleMusic(bool isOn)
        {
            SoundBase.instance.PlaySound(SoundBase.instance.click);
            DataSaverBridge.SetMusic(isOn);
            mixer.SetFloat(musicParameter, isOn ? 0 : -80);
            UpdateMusicToggleVisual(isOn, true);
        }

        private void ToggleSound(bool isOn)
        {
            DataSaverBridge.SetSound(isOn);
            mixer.SetFloat(soundParameter, isOn ? 0 : -80);
            UpdateSoundToggleVisual(isOn, true);

            if (isOn)
            {
                SoundBase.instance.PlaySound(SoundBase.instance.click);
            }
        }

        private static void CalculateTogglePositions(
            RectTransform handle,
            out Vector2 onPosition,
            out Vector2 offPosition)
        {
            onPosition = Vector2.zero;
            offPosition = Vector2.zero;

            if (handle == null || !(handle.parent is RectTransform toggleRect))
                return;

            var padding = (toggleRect.rect.width - handle.rect.width) * 0.5f;
            onPosition = new Vector2(padding, handle.anchoredPosition.y);
            offPosition = new Vector2(-padding, handle.anchoredPosition.y);
        }

        private void UpdateMusicToggleVisual(bool isOn, bool animate)
        {
            UpdateToggleVisual(
                musicToggleBackground,
                musicToggleHandle,
                isOn ? musicToggleOnColor : musicToggleOffColor,
                isOn ? musicHandleOnPosition : musicHandleOffPosition,
                animate);
        }

        private void UpdateSoundToggleVisual(bool isOn, bool animate)
        {
            UpdateToggleVisual(
                soundToggleBackground,
                soundToggleHandle,
                isOn ? soundToggleOnColor : soundToggleOffColor,
                isOn ? soundHandleOnPosition : soundHandleOffPosition,
                animate);
        }

        private void UpdateToggleVisual(
            Image background,
            RectTransform handle,
            Color targetColor,
            Vector2 targetPosition,
            bool animate)
        {
            if (background == null || handle == null)
                return;

            background.DOKill();
            handle.DOKill();

            if (animate && toggleAnimationDuration > 0f)
            {
                DOTween.To(
                        () => background.color,
                        value => background.color = value,
                        targetColor,
                        toggleAnimationDuration)
                    .SetTarget(background)
                    .SetEase(toggleEase);
                DOTween.To(
                        () => handle.anchoredPosition,
                        value => handle.anchoredPosition = value,
                        targetPosition,
                        toggleAnimationDuration)
                    .SetTarget(handle)
                    .SetEase(toggleEase);
                return;
            }

            background.color = targetColor;
            handle.anchoredPosition = targetPosition;
        }
    }
}
