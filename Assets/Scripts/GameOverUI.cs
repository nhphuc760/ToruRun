using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] GameObject GameOverScreen;
    [SerializeField] Button pause;
    [SerializeField] AudioClip soundActiveDialog;
    [SerializeField] Text curScore;
    [SerializeField] Text bestScore;
    bool isOnDialog;
    Animator m_ani;
    private void Start()
    {
     m_ani = GameOverScreen.GetComponent<Animator>();
     m_ani.updateMode = AnimatorUpdateMode.UnscaledTime;
    }
    void Update()
    {

        if (GameController.Ins.IsGameOver && !isOnDialog)
        {
            if(curScore && bestScore)
            {curScore.text = GameController.Ins.Score.ToString();
                bestScore.text = PlayerPrefs.GetInt("HighScore", GameController.Ins.Score).ToString();
            }
            pause.enabled = false;
            Time.timeScale = 0f;
            AUController.Ins.musicAus.Pause();
            isOnDialog = true;
            StartCoroutine(DelayGameoverScreen());
        }
    }
    public void PlayAgain()
    {

        GameController.Ins.IsGameOver = false;
        Time.timeScale = 1f;
        GameOverScreen.SetActive(false);
        SceneManager.LoadScene("GamePlay");    
        isOnDialog=false;
    }
    public void Home()
    {
        GameController.Ins.IsGameOver = false ;
        Time.timeScale = 1f;
        GameOverScreen.SetActive(false);     
        SceneManager.LoadScene("MainMenu");
        isOnDialog=false;
    }
    IEnumerator DelayGameoverScreen()
    {
        yield return new WaitForSecondsRealtime(0.6f);
        AUController.Ins.PlaySound(AUController.Ins.gameOVer);
        yield return new WaitForSecondsRealtime(3.6f);
        if (soundActiveDialog != null)
            AUController.Ins.PlaySound(soundActiveDialog);
        GameOverScreen.SetActive(true);
    }
}
