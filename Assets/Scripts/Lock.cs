using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Is responsible for the sounds of the 
/// locked door and unlocking the door.
/// </summary>
public class Lock : MonoBehaviour
{
    private const string Player = "Player";
    private const string Unlocked = "The lock has been unlocked!";
    [SerializeField] private AudioClip unlockingSound;

    //Source of this sound is the door
    [SerializeField] private AudioSource DoorAudioSource;

    //Source of this sound is the invisible wall in front of door  
    [SerializeField] private AudioSource LockAudioSource;
    
    /// <summary>
    /// The sound that will play, when unlocking the door.
    /// </summary>
    public void DestroyLock()
    {
        DoorAudioSource.PlayOneShot(unlockingSound);
        Debug.Log(Unlocked);

        //Destroy the invisible wall
        Destroy(gameObject); 
    }

    //The lock sound that will play, when colliding with invisible wall
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(Player) && !LockAudioSource.isPlaying)
        {
            LockAudioSource.Play();
        }
    }
}
