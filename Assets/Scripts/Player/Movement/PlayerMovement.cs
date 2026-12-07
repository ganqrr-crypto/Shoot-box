using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public Camera playerCamera;
    public float walkSpeed = 6f;
    public float runSpeed = 12f;
    public float jumpPower = 7f;
    public float gravity = 10f;
    public float lookSpeed = 0.1f; 
    public float lookXLimit = 70f;
    public float defaultHeight = 2f;
    public float crouchHeight = 1f;
    public float crouchSpeed = 3f;

    public float dashspeed = 25f;
    public float dashDuration = 0.15f;
    public float dashCooldwon = 1f;

    public bool isDashUnlocked = true;



    public float maxStamina = 100.0f;
    public float stamina = 100.0f;
    public float dashstaminaCost = 25f;
    public float doublejumpStaminaCost = 10f;
    public float StaminaRegenrate = 15f;
    public float staminaRegenDelay = 1f;
    private float regendelayleft = 0f;
   
    float dashtimeleft = 0f;
    float dashcooldownleft = 0f;
    private Vector3 dashDirection;




    public int maxJumps = 2;
    public bool isDoubleJumpUnlocked = true;
    private int jumpsLeft;

    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0;
    private CharacterController characterController;
    private bool canMove = true;

    void Start()
    {
        characterController = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;

        Mouse mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;

        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);


        float v = (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0);
        float h = (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0);

        bool isrunning = keyboard.leftShiftKey.isPressed;
        bool iscrouching = keyboard.cKey.isPressed && canMove;


        float speed = iscrouching ? crouchSpeed : (isrunning ? runSpeed : walkSpeed);

        float curSpeedX = canMove ? speed * v : 0;
        float curSpeedY = canMove ? speed * h : 0;

        float movementDirectionY = moveDirection.y;
        moveDirection = (forward * curSpeedX) + (right * curSpeedY);

        dashcooldownleft -= Time.deltaTime;
        dashtimeleft -= Time.deltaTime;
        
        regendelayleft -= Time.deltaTime;

        if(regendelayleft <= 0f)
        {

            stamina = Mathf.Min(stamina + StaminaRegenrate * Time.deltaTime, maxStamina);

        }

        if (isDashUnlocked) {

            if (keyboard.leftAltKey.wasPressedThisFrame && canMove && dashcooldownleft <= 0f && stamina >= dashstaminaCost)
            {

                Vector3 inputDir = (forward * v + right * h);

                dashDirection = inputDir.sqrMagnitude > 0.01f ? inputDir.normalized : forward;
                dashtimeleft = dashDuration;
                dashcooldownleft = dashCooldwon;
                stamina -= dashstaminaCost;
                regendelayleft = staminaRegenDelay;
                Debug.Log(stamina);

            }
            if (dashtimeleft > 0f)
            {

                moveDirection.x = dashDirection.x * dashspeed;
                moveDirection.z = dashDirection.z * dashspeed;

            }

        }




        if (characterController.isGrounded)
        {
            jumpsLeft = maxJumps;
        }

        moveDirection.y = movementDirectionY;

        if (keyboard.spaceKey.wasPressedThisFrame && canMove && jumpsLeft > 0)
        {
            if (characterController.isGrounded)
            {
                moveDirection.y = jumpPower;
                jumpsLeft -= 1;

            }
            else if (stamina >= doublejumpStaminaCost)
            {

                moveDirection.y = jumpPower;
                jumpsLeft -= 1;
                stamina -= doublejumpStaminaCost;

            }

        }

        if (!characterController.isGrounded)
            moveDirection.y -= gravity * Time.deltaTime;

        characterController.height = iscrouching ? crouchHeight : defaultHeight;


        characterController.Move(moveDirection * Time.deltaTime);

        if (canMove)
        {
            Vector2 look = mouse.delta.ReadValue();

            rotationX += -look.y * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, look.x * lookSpeed, 0);
        }




    }
}