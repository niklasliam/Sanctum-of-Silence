using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

//If object doesn't already have a rigidbody, assign one
[RequireComponent(typeof(Rigidbody))]

/// <summary>
/// Is responsible for the movement of the player.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    [SerializeField] private Rigidbody rb = null;

    //Current move direction
    Vector3 moveDirection;

    //Using the input system
    PlayerControls InputMove = null;


    void Awake()
    {
        //Gets rigidbody from object
        rb = GetComponent<Rigidbody>();

        //To hide the mouse cursor
        Cursor.visible = false;
        
    }

    //The OnEnable and OnDisable methods with the contents were shown to me by Marcus
    void OnEnable()
    {
        //Will initialize the input system for movement
        InputMove = new();
        InputMove.Enable();
        InputMove.Player.Movement.performed += Movement;
        InputMove.Player.Movement.canceled += Movement;
    }

    void OnDisable()
    {
        //Will deactivate the input system for movement
        InputMove.Player.Movement.canceled -= Movement;
        InputMove.Player.Movement.performed -= Movement;
        InputMove.Disable();
    }

    void Update()
    {
        UpdatePlayerMovement();
    }

    /// <summary>
    /// Is responsible for the movement input.
    /// </summary>
    /// <param name="context">context for the movement action</param>
    void Movement(InputAction.CallbackContext context)
    {
        //When input stops, moving direction will be set to 0
        if (context.canceled)
        {
            moveDirection = Vector3.zero;
            return;
        }

        //Gets the input and will calculate the movin direction based on that
        Vector2 inputVector = context.ReadValue<Vector2>();
        moveDirection = new Vector3(inputVector.x, 0, inputVector.y) * speed;
    }
    void UpdatePlayerMovement()
    {
        //Will stop horizontal movement, when no direction input is given
        if (moveDirection == Vector3.zero)
        {
            rb.velocity = new Vector3(0, rb.velocity.y, 0);
            return;
        }

        //Will adjust movement direction with camera
        Vector3 camera = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0) * moveDirection;

        //Will update the speed of the rigidbody
        Vector3 velocity = new Vector3(camera.x, rb.velocity.y, camera.z);
        rb.velocity = velocity;
    }
}
