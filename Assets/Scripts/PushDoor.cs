using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//If object doesn't already have a rigidbody, assign one
[RequireComponent(typeof(Rigidbody))]

/// <summary>
/// Is responsible for the squeaking sound
/// the door makes when being pushed.
/// </summary>
public class PushDoor : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private Rigidbody rb;

    private bool soundIsPlaying = false;

    void Update()
    {
        //When the door moves faster then 0.5f, isMovig will be set true
        bool isMoving = rb.velocity.magnitude > 0.5f;

        //Sound will only play when the object is moving
        //and the sound isn't already playing
        if (isMoving && !soundIsPlaying)
        {
            audioSource.Play();
            soundIsPlaying = true;
        }

        //Is needed so audio won't play just once
        if (!audioSource.isPlaying)
        {
            soundIsPlaying = false;
        }
    }
}
