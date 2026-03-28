using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Clover : MonoBehaviour
{
    // Start is called before the first frame update
    public static float coolDown = 15f;
    public GameObject aura;
    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if(GameController.Ins.CloverActive)
            {
                GameController.cloverCoolDown = coolDown;
                gameObject.transform.SetParent(null);
                ObjectPoolManager.Ins.ReturnToPool(gameObject);
                return;
            }
            GameController.Ins.ProtectShield.SetActive(true);
            GameController.Ins.CloverUI.SetActive(true);
            GameController.Ins.CloverActive = true;
            GameController.cloverCoolDown = coolDown;
            gameObject.transform.SetParent(null);
            ObjectPoolManager.Ins.ReturnToPool(gameObject);

            //StartCoroutine(Duration());

        }
    }
}
