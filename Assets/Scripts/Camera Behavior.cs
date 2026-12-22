using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// This script is responible for the camera logic.
/// The following code was created with the help
/// of the OVL "Spielmechaniken - Chapter 1 - Morgens"
/// </summary>
public class CameraBehavior : MonoBehaviour
{
    //Rotation in degrees for each pixel the mouse moves.
    [SerializeField] private float mouseDegreesPerPixel = 0.12f;

    //Sensitivity for controller
    [SerializeField] private float controllerSensitivity = 180f;

    //Using the input system
    private PlayerControls cameraInput;

    //Will catch the movement of the camera
    private InputAction lookAround;

    //Responsible for camera rotation
    Vector3 eulerAngles;


    void Awake()
    {
        //Initializes the controls of the input system
        cameraInput = new PlayerControls();

        //Start at the rotation set in the scene instead of facing the wall.
        eulerAngles = transform.eulerAngles;
        eulerAngles.x = Mathf.DeltaAngle(0f, eulerAngles.x);

        //Will save the "Look" action from the action map
        lookAround = cameraInput.Player.Look;
    }

    // Will activate lookAround, when scirpt is active. 
    void OnEnable()
    {
        lookAround.Enable();
    }

    // Will deactivate lookAround, when scirpt is inactive. 
    void OnDisable()
    {
        lookAround.Disable();
    }

    void Update()
    {
        ControlCamera();
    }

    /// <summary>
    /// Is responsible for the movement of the camera.
    /// </summary>
    void ControlCamera()
    {
        //Don't move the camera while the player is reading a note or using a menu.
        if (Time.timeScale == 0f) return;

        Vector2 lookInput = lookAround.ReadValue<Vector2>();

        //The mouse already returns the distance moved during this frame.
        //Only the controller needs to be multiplied by the time between frames.
        float sensitivity = lookAround.activeControl?.device is Mouse
            ? mouseDegreesPerPixel
            : controllerSensitivity * Time.deltaTime;

        eulerAngles.x -= lookInput.y * sensitivity;
        eulerAngles.y += lookInput.x * sensitivity;

        //Responsible for limiting the camera movement
        eulerAngles.x = Mathf.Clamp(eulerAngles.x, -90f, 90f);

        //Will use the rotation for the camera
        transform.eulerAngles = eulerAngles;
    }
}
