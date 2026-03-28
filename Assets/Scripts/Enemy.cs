using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ememy : MonoBehaviour
{
    public AudioClip soundHit;
    private void OnCollisionEnter2D(Collision2D col)
    {
        if(col.gameObject.CompareTag("Player") && soundHit != null)
        {
            float distance = Vector2.Distance(gameObject.transform.position, col.gameObject.transform.position);
            Vector2 direction = (col.gameObject.transform.position - gameObject.transform.position).normalized;
            if (distance >= 0.5f && Vector2.Dot(direction, Vector2.left) > 0.9f) 
                AUController.Ins.PlaySound(soundHit);
        }
    }
}
