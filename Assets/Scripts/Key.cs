using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Will destroy the key object when collected.
/// </summary>
public class Key : MonoBehaviour
{
    private const string KeyCollected = "Key collected!";

    public void CollectKey()
    {
        Debug.Log(KeyCollected);
        Destroy(gameObject); 
    }
}
