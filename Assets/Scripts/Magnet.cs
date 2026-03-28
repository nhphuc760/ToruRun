using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Magnet : MonoBehaviour
{
    // Start is called before the first frame update
    public static float coolDown = 15f;
    public GameObject aura;
    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (GameController.Ins.MagnetActive)
            {
                GameController.magnetCoolDown = coolDown;
                gameObject.transform.SetParent(null);
                ObjectPoolManager.Ins.ReturnToPool(gameObject);
                return;
            }
            GameController.Ins.magnetSuctionVFX.SetActive(true);
            GameController.Ins.MagnetUI.SetActive(true);
            GameController.Ins.MagnetActive = true;
            GameController.magnetCoolDown = coolDown;
            gameObject.transform.SetParent(null);
            ObjectPoolManager.Ins.ReturnToPool(gameObject);

            //StartCoroutine(Duration());

        }
    }

}

