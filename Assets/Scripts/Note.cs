using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This is needed for the note system.
/// This  video helped me with my note system:
/// https://youtu.be/cMTCx4_5Jqc?si=svzQpOEd0ms6FfoQ
/// </summary>
public class Note : MonoBehaviour
{
    [SerializeField] private GameObject noteCanvas;

    public GameObject GetNoteCanvas()
    {
        return noteCanvas;
    }
}
