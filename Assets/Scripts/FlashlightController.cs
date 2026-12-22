using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The logic for the flashlight.
/// </summary>
public class FlashlightController : MonoBehaviour
{
    //The light that represents the flash light
    [SerializeField] private Light flashlightSource; 

    [SerializeField] private AudioSource flashlightSound; 

    private bool isOn = false;

    PlayerControls flashlight;

    void OnEnable()
    {
        //Will initialize the input system for flashlight
        flashlight = new();
        flashlight.Enable();
        flashlight.Player.Flashlight.performed += Flashlight;
    }

    void OnDisable()
    {
        //Will deactivate the input system for flashlight
        flashlight.Player.Flashlight.performed -= Flashlight;
        flashlight.Disable();
    }

    void Flashlight(InputAction.CallbackContext context)
    {
        //To switch current state of flashlight
        if (Time.timeScale == 0f) return;

        isOn = !isOn;

        //Flash light will turn on/off
        flashlightSource.enabled = isOn;
        flashlightSound.Play();
    }
}
