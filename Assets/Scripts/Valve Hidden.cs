using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Is responsible for making the valve visible and destryoing the wall.
/// </summary>
public class ValveHidden : MonoBehaviour
{
    private const string DestroyWall = "DestroyWall";
    [SerializeField] private AudioClip breakingWallSound;

    [SerializeField] private AudioSource audioSource;
    public void ShowValve()
    {
        //Will access the Meshrenderer of the invisible valve
        MeshRenderer renderer = GetComponent<MeshRenderer>();

        //Will make the invisible valve visible
        renderer.enabled = true; 

        //To destroy the wall
        GameObject wall = GameObject.Find(DestroyWall); 
        audioSource.PlayOneShot(breakingWallSound);
        Destroy(wall);

    }
}
