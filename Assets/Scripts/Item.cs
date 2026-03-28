using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Item : MonoBehaviour
{
    [SerializeField] protected float timeExits = 10f;
    [SerializeField] protected GameObject auraShield;
}
