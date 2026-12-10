using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class ThirdPersonController : MonoBehaviour
{

    private Rigidbody rb;

    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 7f;
    [SerializeField] private int extraJumps = 1;

    private int jumpsRemaining;

    [Header("Camera Controls")]
    public Transform camera;
    public float mouseSensititvity = 0.12f;
    public float cameraDistance = 5f;
    public float cameraHeight = 1.6f;

    private float yaw;
    private float pitch;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        //automatically hides mouse and puts it in middle of screen
        Cursor.lockState = CursorLockMode.Locked;
    }
 
    void Update()
    {
        Look();
        Jump();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void LateUpdate()
    {
        //late update stops camera looking jittery, as it is being updated after new player position is already decided
        PositionCamera();
    }

    void Look()
    {
        //lets us find how far the mouse moved between each frame
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        yaw = yaw + mouseDelta.x * mouseSensititvity;
        pitch = pitch - mouseDelta.y * mouseSensititvity;
        //limits how far the player can look up and down
        pitch = Mathf.Clamp(pitch, -40f, 70f);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    Vector3 GetMovementInput()
    {
        var kb = Keyboard.current;

        float x = 0f, z = 0f;
        if(kb.wKey.isPressed)
        {
            z = z + 1f;
        }
        if (kb.sKey.isPressed)
        {
            z = z - 1f;
        }
        if (kb.dKey.isPressed)
        {
            x = x + 1f;
        }
        if (kb.aKey.isPressed)
        {
            x = x - 1f;
        }
            
        return new Vector3(x, 0f, z).normalized;
    }

    void Jump()
    {
        //this web page helped make my double jump better https://discussions.unity.com/t/2d-jumping-and-doublejump-height/690565 as I swtiched from add froce
        if (IsGrounded())
        {
            jumpsRemaining = extraJumps;
        }
        if(Keyboard.current.spaceKey.wasPressedThisFrame && IsGrounded())
        {
            rb.linearVelocity = Vector3.up * jumpForce;
        }
        else if (Keyboard.current.spaceKey.wasPressedThisFrame && jumpsRemaining > 0)
        {  
            rb.linearVelocity = Vector3.up * jumpForce;
            jumpsRemaining = jumpsRemaining - 1;
        }
    }

    bool IsGrounded()
    {
        //figure out what this does
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }

    void PositionCamera()
    {
        Quaternion cameraRotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = transform.position + Vector3.up * cameraHeight;

        camera.position = focusPoint - cameraRotation * Vector3.forward * cameraDistance;
        camera.rotation = cameraRotation;
    }

    void Move()
    {
        Vector3 input = GetMovementInput();
        Vector3 moveDirection = transform.forward * input.z + transform.right * input.x;

        Vector3 velocity = moveDirection * moveSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }
}
