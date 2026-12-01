using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MusicButton : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Sprite[] _musicEnableAndDisableSprites;
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
        UpdateSprite(AudioManager.IsMusicEnable);
    }

    private void OnEnable()
    {
        AudioManager.MusicStateChanged += UpdateSprite;
    }

    private void OnDisable()
    {
        AudioManager.MusicStateChanged -= UpdateSprite;
    }

    private void UpdateSprite(bool isEnabled)
    {
        if (_musicEnableAndDisableSprites == null ||
            _musicEnableAndDisableSprites.Length < 2)
        {
            return;
        }

        _button.image.sprite = _musicEnableAndDisableSprites[isEnabled ? 0 : 1];
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        AudioManager.IsMusicEnable = !AudioManager.IsMusicEnable;
    }
}
