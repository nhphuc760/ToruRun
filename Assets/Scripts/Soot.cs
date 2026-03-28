using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Soot : MonoBehaviour
{
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameController.Ins.Score += 1;
            GameController.Ins.Tmp += 1;
            UIController.Ins.ScoreUpdate(GameController.Ins.Score);
            AUController.Ins.PlaySound(AUController.Ins.getSoot);
            gameObject.transform.SetParent(null);
            ObjectPoolManager.Ins.ReturnToPool(gameObject);
        }
    }
}
