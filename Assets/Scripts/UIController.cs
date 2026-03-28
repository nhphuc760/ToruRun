using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIController : Singleton<UIController>
{
    public TextMeshProUGUI scoreText;
    public override void Awake()
    {
        MakeSingleton(false);
    }
    public override void Start()
    {
        scoreText.text = string.Empty;
    }
    public void ScoreUpdate(int score)
    {
        if (scoreText)
        {
            scoreText.text = score.ToString();
        }
    }
}
