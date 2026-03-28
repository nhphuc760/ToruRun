using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Water : MonoBehaviour
{
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            AUController.Ins.PlaySound(AUController.Ins.waterSplash);
            GameController.Ins.IsGameOver = true;
        }
    }
}
