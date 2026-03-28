using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Paralax : MonoBehaviour
{
    // Start is called before the first frame update
    Material material;
    [SerializeField]
    float paralaxFactor = 0.01f;
    float offset;
    void Start()
    {
        material = GetComponent<Renderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        ParalaxScroll();
    }
    void ParalaxScroll()
    {
        float speed = (GameController.Ins.GameSpeed - 3f) * paralaxFactor;
        offset += Time.deltaTime * speed;
        material.SetTextureOffset("_MainTex", Vector2.right * offset);
    }
}
