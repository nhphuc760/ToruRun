using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player_Prefs : MonoBehaviour
{
    [SerializeField] Slider volumeSlider;
    [SerializeField] Toggle mute;
    int highScore;
    bool isUpdateHighScore;
    const string HIGHSCORE = "HighScore";
    const string MUSICVOLUME = "MusicVolume";
    const string SOUNDENEBLE = "SoundEneble";

    // Start is called before the first frame update

    private void Start()
    {
        highScore = PlayerPrefs.GetInt(HIGHSCORE, 0);
        bool isOn = PlayerPrefs.GetInt(SOUNDENEBLE, 0) == 1;
        if(volumeSlider)
            volumeSlider.value = PlayerPrefs.GetFloat(MUSICVOLUME, 0.5f);
        if(mute){
            mute.isOn = isOn;
        }
        AudioListener.pause = isOn;
        AudioListener.volume = PlayerPrefs.GetFloat(MUSICVOLUME, 1);
        isUpdateHighScore = false;
    }

    private void Update()
    {
        if (GameController.Ins.IsGameOver && !isUpdateHighScore)
        {
            UpdateHighScore(GameController.Ins.Score);
            isUpdateHighScore=true;
        }
    }

    void UpdateHighScore(int score)
    {
        if (score < highScore) return;
        PlayerPrefs.SetInt(HIGHSCORE, score);
        PlayerPrefs.Save();
    }

    public void onVolumeChanged()
    {
        if (!volumeSlider) return;
        AudioListener.volume = volumeSlider.value;
        PlayerPrefs.SetFloat(MUSICVOLUME, volumeSlider.value);
        PlayerPrefs.Save();
    }

    public void MuteVolume(bool isOn)
    {
        if (!mute) return;
        AudioListener.pause = isOn;
        PlayerPrefs.SetInt(SOUNDENEBLE, isOn ? 1 : 0);
        PlayerPrefs.Save();
    }
    
}
