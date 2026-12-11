using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{

    //general walk and jump values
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


    //dash values
    public float dashspeed = 25f;
    public float dashDuration = 0.15f;
    public float dashCooldwon = 1f;

    public bool isDashUnlocked = true;
    
    //Health

    public float maxHealth = 100f;
    public float health = 100f;
    float timeSinceDamage = 0f;

    float nextDamageTime = 0f;
    public float damageCooldown = 0.2f;
    


    //Stamina values
    public float maxStamina = 100.0f;
    public float stamina = 100.0f;
    public float dashstaminaCost = 25f;
    public float doublejumpStaminaCost = 10f;
    public float StaminaRegenerate = 15f;
    public float staminaRegenDelay = 1f;
    private float regendelayleft = 0f;


    //parry

    public float parryWindow = 0.3f;
    public float parryCooldown = 1f;
    float parryTimer = 0f;
    float cooldownTimer = 0f;
    
   
    //Dash cooldown
    float dashtimeleft = 0f;
    float dashcooldownleft = 0f;
    private Vector3 dashDirection;


    //double jump

    public int maxJumps = 1;
    public bool isDoubleJumpUnlocked = true;
    private int jumpsLeft;

    //movement
    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0;
    private CharacterController characterController;
    public bool canMove = true;

    public bool isTimeSlowActive = false;
    public bool isTimeSlowUnlocked = true;
    public float slowScale = 0.3f;
    public float durationOfTimeSlow = 5f;
    public float TimeSlowCooldown = 30f;
    float endTimeTimeslow = 0f;
    float nextusetimeTimeslow = 0f;
    float defaultFixDeltaTimeslow;

    private DieScript DS;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
       

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        DS = FindAnyObjectByType<DieScript>();

        defaultFixDeltaTimeslow = Time.fixedDeltaTime;
    }

    void Update()
    {

        //shortcut for input system here for mouse and keyboard also some null checks
        Keyboard keyboard = Keyboard.current;

        Mouse mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;

        //declaration of forward and right
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);


  

        float v = 0f;
        if (keyboard.wKey.isPressed)
        {

            v += 1f;

        }
        if(keyboard.sKey.isPressed)
        {

            v -= 1f;

        }

        float h = 0f;
        if(keyboard.dKey.isPressed)
        {

            h+= 1f;

        }
        if (keyboard.aKey.isPressed)
        {
            h -= 1f;
        }


        bool isrunning = keyboard.leftShiftKey.isPressed;
        bool iscrouching = keyboard.cKey.isPressed && canMove;

        float speed = walkSpeed;
        if (isrunning)
        {
            speed = runSpeed;
        }

        if (iscrouching)
        {

            speed = crouchSpeed;

        }
        float curSpeedX = 0f;
        float curSpeedY = 0f;
        if (canMove)
        {

            curSpeedX = speed * v;
            curSpeedY = speed * h;

        }

        float movementDirectionY = moveDirection.y;
        moveDirection = (forward * curSpeedX) + (right * curSpeedY);

        //stamina and dash
        dashcooldownleft -= Time.deltaTime;
        dashtimeleft -= Time.deltaTime;
        
        regendelayleft -= Time.deltaTime;



        if(regendelayleft <= 0f)
        {

            stamina = Mathf.Min(stamina + StaminaRegenerate * Time.deltaTime, maxStamina);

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
               // Debug.Log(stamina);

            }
            if (dashtimeleft > 0f)
            {

                moveDirection.x = dashDirection.x * dashspeed;
                moveDirection.z = dashDirection.z * dashspeed;

            }

        }



        //double jump.. checks if is grounded so takes the stamina just from the double and not the first jump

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

        //gravity and canmove checks here

        if (!characterController.isGrounded) {

            moveDirection.y -= gravity * Time.deltaTime;
        }
        if (iscrouching)
        {

            characterController.height = crouchHeight;

        }
        else
        {

            characterController.height = defaultHeight;

        }


        characterController.Move(moveDirection * Time.deltaTime);

        if (canMove)
        {
            Vector2 look = mouse.delta.ReadValue();

            rotationX += -look.y * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, look.x * lookSpeed, 0);
        }



        if (isTimeSlowUnlocked && keyboard.eKey.wasPressedThisFrame && isTimeSlowActive == false && Time.unscaledTime >= nextusetimeTimeslow)
        {
            StartTimeSlow();

        }

        if(isTimeSlowActive && Time.unscaledTime >= endTimeTimeslow)
        {

            StopTimeSlow();
        }

        if(health < maxHealth)
        {

            timeSinceDamage += Time.deltaTime;


            if(timeSinceDamage >= 2f)
            {

                health = Mathf.Min(health + 10f, maxHealth);
                timeSinceDamage = 0f;


            }

        }
        

    }


    void StartTimeSlow()
    {

        isTimeSlowActive = true;
        endTimeTimeslow = Time.unscaledTime + durationOfTimeSlow;

        Time.timeScale = slowScale;
        Time.fixedDeltaTime = defaultFixDeltaTimeslow * slowScale;

    }

    void StopTimeSlow()
    {

        isTimeSlowActive = false;
        nextusetimeTimeslow = Time.unscaledTime + TimeSlowCooldown;

        Time.timeScale = 1f;
        Time.fixedDeltaTime = defaultFixDeltaTimeslow;

    }

    public void DisableDoubleJump()
    {

        maxJumps = 1;


    }

    public void EnableDoubleJump()
    {

        maxJumps = 2;

    }

    public void takeDamage(float amountOfDmg) {

        if(Time.time < nextDamageTime)
        {

            return;

        }

        nextDamageTime = Time.time + damageCooldown;
        health -= amountOfDmg;
        timeSinceDamage = 0f;
        
        if(health <= 0f)
        {

            health = 0f;
            Debug.Log("Player Died");
            DS.hasPlayerDied = true;

        }

    }

}

