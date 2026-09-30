using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementScript : MonoBehaviour
{
    private static readonly WaitForSeconds landingDelay = new(0.05f);
    [SerializeField] private float normalFriction;
    [SerializeField] UImanager uiManager;
    [SerializeField] PlayerAnimation playerAnimation;
    //Movement parameters
    [Header("Movement parameters")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float airMovement;
    [SerializeField] private float maxSpeed;
    [SerializeField] private float gravity;
    [SerializeField] private float jumpPower;
    [SerializeField] private float windScale;
    [SerializeField] private float horizontalScale;
    [SerializeField] float activeDrag;
    [SerializeField] float passiveDrag;
    [SerializeField] private float coyoteTime;

    private Vector3 currentWind;
    private Collider2D myCollider;
    private Rigidbody2D rb;
    private float jumpBuffer;
    private float hangTime;
    private float jumpReductionForce;

    //Input
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction glideAction;
    private InputAction escapeAction;
    private Vector3 inputVector;

    public bool canAttack;
    private bool jumped;
    [HideInInspector] public float lastMovement;
    private bool groundCheck;
    private string[] schemes = {"Scheme 1", "Scheme 2"};

    private bool frozen;
    public bool Frozen
    {
        get{return frozen;}
        set
        {
            frozen = value;
            //Set constraints to all if frozen
            GetComponent<Rigidbody>().constraints = (RigidbodyConstraints)(value? 126 : 120);
        }
    }

    void Start()
    {
        //Get the current control scheme, and bind actions
        moveAction = InputSystem.actions.FindActionMap("Player").FindAction("Move");
        jumpAction = InputSystem.actions.FindActionMap("Player").FindAction("Jump");
        escapeAction = InputSystem.actions.FindActionMap("Player").FindAction("Escape");

        //Get objects from gameManager

        myCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        //Get current friction
        myCollider.sharedMaterial.friction = normalFriction;
    }

    void Update()
    {
        if (escapeAction.WasPressedThisFrame())
        {
            uiManager.PauseMenuVisible = !uiManager.PauseMenuVisible;
        }

        if (frozen)
        {
            canAttack = false;
            return;
        }

        //Do a ground check
        bool probe = Physics2D.Raycast(transform.position, Vector2.down, 2.1f, 1 << 6);
        groundCheck = probe;

        playerAnimation.IsFloating = groundCheck;

        if (groundCheck)
        {
            hangTime = coyoteTime;
            jumped = false;

            if(myCollider.sharedMaterial.friction <= 0)
            {
                StartCoroutine(FrictionDelay());
            }
        }
        else
        {
            myCollider.sharedMaterial.friction = 0f;
        }

        if (jumpAction.WasPressedThisFrame())
        {
            //Set jump buffer to 0.25s
            jumpBuffer = 0.25f;

            //set to maximum
            jumpReductionForce = 1f;
        }

        //Jumping
        if (hangTime > 0 && jumpBuffer > 0)
        {
            //Cancel vertical movement, then jump
            rb.linearVelocity = new(rb.linearVelocity.x, 0);
            rb.AddForce(new(0,jumpPower), ForceMode2D.Impulse);
            playerAnimation.JumpAnimation();
            jumpBuffer = 0;
        }

        if (jumpAction.WasReleasedThisFrame() && !jumped && jumpReductionForce > 0)
        {
            //Subtract reduction force on release
            rb.AddForce(new(0,-(jumpReductionForce * (jumpPower * 0.33f))), ForceMode2D.Impulse);
            jumped = true;
        }

        //Decrement timers
        jumpBuffer -= Time.deltaTime;
        hangTime -= Time.deltaTime;
        jumpReductionForce -= Time.deltaTime * 2;
    }
    /// <summary>
    /// A method that keeps the camera pointed at the player
    /// </summary>
    private void FixedUpdate()
    {
        if (frozen)
        {
            inputVector = Vector2.zero;
            return;
        }

        //TODO make variable rather than boolean
        inputVector = new(moveAction.ReadValue<Vector2>().x, 0);

        if (rb.linearVelocity.magnitude < maxSpeed && inputVector.magnitude > 0.01f)
        {
            rb.AddForce(inputVector * (groundCheck? moveSpeed:airMovement));
            lastMovement = inputVector.normalized.x;
        }
    }
    private IEnumerator FrictionDelay()
    {
        yield return landingDelay;
        myCollider.sharedMaterial.friction = normalFriction;
    }
    /// <summary>
    /// Returns the value with the greater magnitude
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    float MaxMagnitude(float a, float b)
    {
        if(math.abs(a) > math.abs(b))
        {
            return a;
        }
        else
        {
            return b;
        }
    }
}