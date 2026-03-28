using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    [SerializeField] TextMeshProUGUI yourRecord;
    bool isPause;

    private void Awake()
    {
        if (yourRecord != null)
            yourRecord.text = "Your Record: " + PlayerPrefs.GetInt("HighScore", 0);
    }

    public void Pause()
    {
        if(!isPause){
            pauseMenu.SetActive(true);
            isPause = true;
        }
        Time.timeScale = 0;
    }

    public void Home()
    {
        isPause = false;
        pauseMenu.SetActive(isPause);
        if(GameController.Ins.Score > PlayerPrefs.GetInt("HighScore"))
        {
            PlayerPrefs.SetInt("HighScore", GameController.Ins.Score);
            PlayerPrefs.Save();
        }
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1;
    }

    public void Resume()
    {
        isPause = false;
        pauseMenu.SetActive(isPause);
        Time.timeScale = 1;
    }

    public void PlayAgain()
    {
        isPause = false ;
        pauseMenu.SetActive(isPause);
        SceneManager.LoadScene("GamePlay");
        Time.timeScale = 1;
    }

}
