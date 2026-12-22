using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Is responsible for the sound of the player steps.
/// </summary>
public class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource; 

    [SerializeField] private AudioClip footstepSound; 

    private Rigidbody rb; 

    void Start()
    {
        rb = GetComponent<Rigidbody>(); 
    }

    void FixedUpdate()
    {
        //When the players movement is over 0.5f and the audio is not playing
        if (rb.velocity.magnitude > 0.5f && !audioSource.isPlaying) 
        {
            //Play the step sound
            audioSource.PlayOneShot(footstepSound); 
        }

        //When the players movement stops but the audio is still playing
        else if (rb.velocity.magnitude <= 0 && audioSource.isPlaying)
        {
            //Stop playing the step sound
            audioSource.Stop ();
        }
    }
}
