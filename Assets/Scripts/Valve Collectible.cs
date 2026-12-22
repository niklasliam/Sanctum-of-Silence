using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// To manage the collectible valve.
/// </summary>
public class ValveCollectible : MonoBehaviour
{
    //Reference to the invisible valve on the pipe
    [SerializeField] private ValveHidden valve; 

    public void Collect()
    {
        //Destroy Valve after collecting it
        Destroy(gameObject);
    }
}
