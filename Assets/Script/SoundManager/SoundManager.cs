using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public enum SoundName
    {
        Click,
        PopupOpen,
        PopupClose,
        LevelComplete,
        GameOver,
        CoinCollect,
        CarMove,
        CarDash,
        PassengerAdd
    }
    [System.Serializable]
    public class Sound
    {
        public SoundName name;
        public AudioClip clip;
    }

    public List<Sound> sounds;

    private Dictionary<SoundName, AudioClip> SoundDict;

    public AudioSource audioSource;
    public AudioSource BGMAudio;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            Debug.Log("SoundManager Destroy");
            return;
        }

        Instance = this;

        SoundDict = new Dictionary<SoundName, AudioClip>();

        foreach(var sound in sounds)
        {
            if(!SoundDict.ContainsKey(sound.name))
            {
                SoundDict.Add(sound.name, sound.clip);
            }
        }
    }

    public void PlaySound(SoundName name)
    {
        if(SoundDict.TryGetValue(name, out AudioClip clip))
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void MuteSound(bool val)
    {
        audioSource.mute = val;
    }

    public void MuteMusic(bool val)
    {
        BGMAudio.mute = val;
    }
}
