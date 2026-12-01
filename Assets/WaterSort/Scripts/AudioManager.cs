using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManager : Singleton<AudioManager>
{
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] private AudioClip _buttonClickClip;

    private AudioSource _soundEffectsSource;

    public static event Action<bool> SoundStateChanged;
    public static event Action<bool> MusicStateChanged;

    public static bool IsSoundEnable
    {
        get { return DataSaver.IsSoundOn(); }
        set
        {
            if (value == IsSoundEnable)
            {
                return;
            }

            DataSaver.SetSound(value);
            SoundStateChanged?.Invoke(value);
        }
    }

    public static bool IsMusicEnable
    {
        get { return DataSaver.IsMusicOn(); }
        set
        {
            if (value == IsMusicEnable)
            {
                return;
            }

            DataSaver.SetMusic(value);
            Instance?.ApplyMusicState(value);
            MusicStateChanged?.Invoke(value);
        }
    }

    protected override void OnInit()
    {
        base.OnInit();
        _soundEffectsSource = gameObject.AddComponent<AudioSource>();
        _soundEffectsSource.playOnAwake = false;
        _soundEffectsSource.spatialBlend = 0f;

        SceneManager.sceneLoaded += OnSceneLoaded;
        RegisterButtonClickSounds(SceneManager.GetActiveScene());
        ApplyMusicState(IsMusicEnable);
    }

    protected override void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        base.OnDestroy();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
    {
        RegisterButtonClickSounds(scene);
    }

    private void RegisterButtonClickSounds(Scene scene)
    {
        foreach (var rootObject in scene.GetRootGameObjects())
        {
            foreach (var button in rootObject.GetComponentsInChildren<Button>(true))
            {
                button.onClick.RemoveListener(PlayButtonClickSound);
                button.onClick.AddListener(PlayButtonClickSound);
            }
        }
    }

    private void PlayButtonClickSound()
    {
        if (!IsSoundEnable || _buttonClickClip == null || _soundEffectsSource == null)
        {
            return;
        }

        _soundEffectsSource.PlayOneShot(_buttonClickClip);
    }

    private void ApplyMusicState(bool isEnabled)
    {
        if (_musicSource == null)
        {
            return;
        }

        _musicSource.loop = true;

        if (isEnabled)
        {
            if (!_musicSource.isPlaying)
            {
                _musicSource.Play();
            }
        }
        else
        {
            _musicSource.Pause();
        }
    }
}
