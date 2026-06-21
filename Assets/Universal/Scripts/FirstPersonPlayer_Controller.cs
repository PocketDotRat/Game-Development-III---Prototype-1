using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonPlayerController : MonoBehaviour
{
    [Header("General Properties")]
    [SerializeField] private GroundChecker groundChecker;
    //[SerializeField] private FoodHolder foodHolder;
    [SerializeField] private CharacterController controller;
    [SerializeField] private GameObject playerCam;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float throwPower;

    [Header("Movement Properties")]
    [SerializeField] private float gravity = -0.3f;
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float jumpPower = 6f;
    [SerializeField] private float maxJumpVelocity = 1f;
    [SerializeField] private float speed = 4;

    [Header("Camera Properties")]
    [SerializeField] private float mouseSensitivity = 100f;
    [SerializeField] private float xRotation = 0f;

    private Vector2 moveInput;
    private Vector2 lookInput;
    private Vector3 gravVelocity;
    private Vector3 jumpVelocity;
    private bool attemptingJump = false;
    private bool finishedJump = false;

    void Update()
    {
        Vector3 move = Vector3.zero;

        // Checks if there has been an  move input 
        if (moveInput != Vector2.zero)
        {
            // Get movement input
            move += transform.right * moveInput.x + transform.forward * moveInput.y;
        }

        // Checks if the player is attempting to jump
        if (attemptingJump == true)
        {
            jumpVelocity.y += jumpPower * Time.deltaTime;
            move += jumpVelocity;

            if (jumpVelocity.y > maxJumpVelocity)
            {
                attemptingJump = false;
                finishedJump = true;
            }
        }
        else if (finishedJump == true)
        {
            jumpVelocity.y -= jumpPower * Time.deltaTime;
            move += jumpVelocity;

            if (jumpVelocity.y < 0f)
            {
                finishedJump = false;
                jumpVelocity.y = 0f;
            }
        }
        else if (groundChecker.isGrounded() == false)
        {
            gravVelocity.y += gravity * Time.deltaTime;
            controller.Move(gravVelocity);
        }
        else
        {
            gravVelocity.y = 0f;
        }

        //Debug.Log($"jumpVelocity: {jumpVelocity} || gravVelocity: {gravVelocity}");
        //Debug.Log($"isGrounded: {groundChecker.isGrounded()} || attemptingJump: {attemptingJump} || finishedJump: {finishedJump}");

        controller.Move(move * speed * Time.deltaTime);

        // Checks if there has been an  move input 
        if (lookInput != Vector2.zero)
        {
            // Get camera Input 
            float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
            float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;

            // Rotates playerBody with Camera
            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            playerTransform.Rotate(Vector3.up * mouseX);
        }
    }

    public void PrimaryClick(bool _isHeld)
    {
        //foodHolder.ThrowFood(throwPower);
    }


    private void OnMove(InputValue _inputValue)
    {
        moveInput = _inputValue.Get<Vector2>();
    }

    public void Sprint(bool isSprinting)
    {
        if (isSprinting) speed = sprintSpeed;
        else speed = walkSpeed;
    }

    public void Jump()
    {
        //if (groundChecker.isGrounded() == false) return;

        attemptingJump = true;
        finishedJump = false;
    }

    private void OnLook(InputValue _inputValue)
    {
        lookInput = _inputValue.Get<Vector2>();
    }

    private void OnOne(InputValue _inputValue)
    {
        //foodHolder.StartHoldingFood(1);
    }

    
}
