using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    public SoundsManager[] sounds;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
       DontDestroyOnLoad(gameObject);

        foreach (SoundsManager s in sounds)
        {
            s.audio = gameObject.AddComponent<AudioSource>();
            s.audio.clip = s.clip;
            s.audio.playOnAwake = false;
            s.audio.volume = s.volume;
        }

        SetSoundEnabled(DataSaver.IsSoundOn());
    }

    public void Play(string name)
    {
        if (!DataSaver.IsSoundOn())
            return;

        SoundsManager snd = Array.Find(sounds, s => s.name == name);
        if (snd == null)
            return;
        
        snd.audio.Play();
    }

    public void SetSoundEnabled(bool isEnabled)
    {
        foreach (SoundsManager sound in sounds)
        {
            if (sound.audio != null)
            {
                sound.audio.mute = !isEnabled;
            }
        }
    }
}
