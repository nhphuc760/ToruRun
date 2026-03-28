using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] AudioClip button;
    [SerializeField] AudioClip item;
    [SerializeField] AudioClip back;
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync(1);
    }
    public void SoundButton()
    {
        if(button)
            AUController.Ins.PlaySound(button);
    }
    public void SoundItemBtn()
    {
        if(item)
            AUController.Ins.PlaySound(item);
    }
    public void SoundBack()
    {
        if(back)
            AUController.Ins.PlaySound(back);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
