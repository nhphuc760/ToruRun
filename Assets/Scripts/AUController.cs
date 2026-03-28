using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AUController : Singleton<AUController>
{
    // Start is called before the first frame update
    [Range(0f, 1f)]
    public float musicVolume;
    [Range(0f, 1f)]
    public float soundVolume;
   
    public AudioSource musicAus;
    public AudioSource soundAus;
    public AudioClip jumpSound;
    public AudioClip waterSplash;
    public AudioClip getSoot;
    public AudioClip bgMusic;
    public AudioClip gameOVer;
    public override void Awake()
    {
        MakeSingleton(false);
    }
    public override void Start()
    {
        soundAus.ignoreListenerPause = true;
        PlayMusic(bgMusic);
    }
    // Update is called once per frame
    public void PlaySound( AudioClip sound, AudioSource AusSound = null)
    {
        AusSound ??= soundAus;
        if (AusSound != null)
        {
            AusSound.volume = soundVolume;
            AusSound.PlayOneShot(sound);
        }

    }
    public void PlayMusic(AudioClip music, bool loop = true)
    {
        if(music != null)
        {
            musicAus.clip = music;
            musicAus.loop = loop;
            musicAus.volume = musicVolume;
            musicAus.Play();
        }
    }
}
