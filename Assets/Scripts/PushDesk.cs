using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//If object doesn't already have a rigidbody, assign one
[RequireComponent(typeof(Rigidbody))]

/// <summary>
/// Is responsible for the sound 
/// the desk makes when being pushed.
/// </summary>
public class PushDesk : MonoBehaviour
{
    private const string Player = "Player";
    private AudioSource audioSource;

    private Rigidbody rb;

    private bool wasMoving = false;

    private bool isPlayerPushing = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        //the desks needs to be pushed with at least over 0.1f to make a sound
        bool isMoving = rb.velocity.magnitude > 0.1f; 

        if (isMoving && !wasMoving && isPlayerPushing)
        {
            PlayAudio();
        }
        else if (!isMoving && wasMoving)
        {
            audioSource.Stop();
        }

        //To save the current movement state and check for the next frame
        wasMoving = isMoving;
    }

    /// <summary>
    /// To set the bool true if the player is touching the desk.
    /// </summary>
    /// <param name="collision">the information for the collision</param>
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(Player)) 
        {
            isPlayerPushing = true;
        }
    }

    /// <summary>
    /// To set the bool false if the player isn't touching the desk anymore.
    /// </summary>
    /// <param name="collision">the information for the collision</param>
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag(Player)) 
        {
            isPlayerPushing = false;
        }
    }

    void PlayAudio()
    {
        //Only play if it isn't already playing
        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
}
