using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class MovementScript : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    
    private static readonly WaitForSeconds landingDelay = new(0.05f);
    public bool isFacingRight;
    [SerializeField] private float normalFriction;
    [SerializeField] private PlayerAnim _playerAnimation;
    //Movement parameters
    [Header("Movement parameters")]
    public float moveSpeed;
    [SerializeField] private float jumpPower;
    public bool canMoveHorizontally;
    private bool sliding;

    private Collider2D myCollider;
    private Rigidbody2D rb;
    [SerializeField] private float _timeSinceJumpInput = 1;
    [SerializeField] private float _timeSinceGroundCheck = 1;
    [SerializeField] private float _jumpBufferTime = 0.25f;
    [SerializeField] private float _coyoteTime = 0.25f;
    private float jumpReductionForce;

    //Input
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction dashAction;

    public bool canAttack;
    public bool jumped;
    [HideInInspector] public Vector2 lastMovement;
    public bool groundCheck;
    private string[] schemes = { "Scheme 1", "Scheme 2" };
    private bool frozen;

    [Header("Climbing")]
    [SerializeField] private bool treeCheck;
    private BoxCollider2D treeBoxCollider;
    [SerializeField] private bool _isClimbing;
    private float defaultGravityScale;
    [SerializeField] private float _climbingSpeed = 8;
    private Vector2 _dash = Vector2.zero;
    private bool _dashed;

    private bool _isLeft;
    private bool stunnedPlayer;
    public bool Frozen
    {
        get { return frozen; }
        set
        {
            frozen = value;
            //Set constraints to all if frozen
            GetComponent<Rigidbody2D>().constraints = (RigidbodyConstraints2D)(value ? 7 : 4);
        }
    }
    public bool IsClimbing
    {
        get {return _isClimbing;}
        set
        {
            if(value) jumped = false;
            canMoveHorizontally = !value;
            rb.gravityScale = value? 0f : defaultGravityScale;
            _isClimbing = value;
        }
    }

    void Start()
    {
        canMoveHorizontally = true;
        //Get the current control scheme, and bind actions
        moveAction = InputSystem.actions.FindActionMap("Player").FindAction("Move");
        jumpAction = InputSystem.actions.FindActionMap("Player").FindAction("Jump");
        dashAction = InputSystem.actions.FindActionMap("Player").FindAction("Sprint");

        /*
        moveAction.RegisterAnalytics(s => s.WithPosition(transform.position));
        jumpAction.RegisterAnalytics(s => s.WithPosition(transform.position));
        dashAction.RegisterAnalytics(s => s.WithPosition(transform.position));
        */

        //Get objects from gameManager

        myCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        defaultGravityScale = rb.gravityScale;

        //Get current friction
        myCollider.sharedMaterial.friction = normalFriction;
    }
    public void JumpButton()
    {
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(Key.Space));
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
    }
    public void DashButton()
    {
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(Key.LeftShift));
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
    }
    public void InteractButton()
    {
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(Key.E));
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
    }

    void Update()
    {
        if (frozen)
        {
            return;
        }

        lastMovement = moveAction.ReadValue<Vector2>();

        if(math.abs(lastMovement.x) > 0.01f)
        {
            isFacingRight = lastMovement.x > 0;
        }

        ClimbingChecks();

        if (IsClimbing)
        {
            if (jumpAction.WasPressedThisFrame())
            {
                JumpOffTree();
            }
            return;
        }

        //Do a ground check
        RaycastHit2D probeHit = Physics2D.BoxCast(transform.position, size: new(0.49f,1f), 0, Vector2.down, distance: 0.6f, layerMask: 1 << 6);

        //Is the ground a slide
        if (probeHit)
        {
            sliding = probeHit.transform.CompareTag("Slide");
        }

        groundCheck = probeHit;

        if (groundCheck)
        {
            _timeSinceGroundCheck = 0;
            jumped = false;
            _dashed = false;

            if (myCollider.sharedMaterial.friction <= 0)
            {
                StartCoroutine(FrictionDelay());
            }
        }
        else
        {
            myCollider.sharedMaterial.friction = 0f;
        }

        //If the jump input was detected
        if (jumpAction.WasPressedThisFrame())
        {
            //Set the jump buffer to buffer the input before hitting the ground
            _timeSinceJumpInput = 0f;

            //set to maximum
            jumpReductionForce = 1f;
        }
        if ((_timeSinceGroundCheck < _coyoteTime) && (_timeSinceJumpInput < _jumpBufferTime))
        {
            rb.linearVelocity = new(rb.linearVelocity.x, jumpPower);

            _playerAnimation.JumpAnim();

            //Set the timer to not meet the requirements
            _timeSinceGroundCheck = _jumpBufferTime + 1;
        }

        if (jumpAction.WasReleasedThisFrame() && !jumped)
        {
            //Subtract reduction force on release
            //rb.AddForce(new(0,-(jumpReductionForce * (jumpPower * 0.33f))), ForceMode2D.Impulse);
            jumped = true;
        }

        if (dashAction.WasPressedThisFrame() && _dash.sqrMagnitude < 0.1f && !_dashed && gameManager.unlockedDashing)
        {
            _dashed = true;
            _dash = moveAction.ReadValue<Vector2>() * 25;
            StartCoroutine(Dash());
        }

        //Timers
        _timeSinceJumpInput += Time.deltaTime;
        _timeSinceGroundCheck += Time.deltaTime;
        jumpReductionForce -= Time.deltaTime * 2;
    }
    private void ClimbingChecks()
    {
        /*
        if (isTree && Mathf.Abs(lastMovement.y) > 0f)
        {
            _isClimbing = true;
        }
        */

        //If next to a tree and pressing input
        if (!IsClimbing && treeCheck && Keyboard.current[Key.E].wasPressedThisFrame && gameManager.unlockedClimbing)
        {
            IsClimbing = true;
        }
        else if(IsClimbing && Keyboard.current[Key.E].wasPressedThisFrame)
        {
            IsClimbing = false;
        }
    }
    private void ClimbingFixedUpdate()
    {
        rb.linearVelocity = new Vector2(0, lastMovement.y * _climbingSpeed);

        //Set the player's position to the center of the tree

        Vector3 treeBounds = new(
            treeBoxCollider.bounds.center.x,
            transform.position.y, 
            transform.position.z
        );
        
        transform.position = Vector3.MoveTowards(transform.position, treeBounds, 0.1f);

        //Jumping off the tree
        if (jumpAction.WasPressedThisFrame())
        {
            JumpOffTree();
        }
    }
    private void JumpOffTree()
    {
        IsClimbing = false;

        rb.linearVelocity = new Vector2(0f, 12f);
    }

    /// <summary>
    /// A method that keeps the camera pointed at the player
    /// </summary>
    private void FixedUpdate()
    {
        if (frozen)
        {
            lastMovement = Vector2.zero;
            return;
        }

        if (IsClimbing)
        {
            rb.linearVelocityX = 0;
            ClimbingFixedUpdate();
            return;
        }

        if (_dash.magnitude < 0.01f)
        {
            //Normal movement
            if(sliding)
            {
                rb.linearVelocityX = Mathf.Clamp(rb.linearVelocityX, -20f, 20f);
                rb.linearVelocityY = Mathf.Clamp(rb.linearVelocityY, -20, 100);
            }
            else
            {
                rb.linearVelocityX = lastMovement.x * moveSpeed;
                rb.linearVelocityY = Mathf.Clamp(rb.linearVelocityY, -20, 100);
            }
        }
        else
        {
            //Dashing
            rb.linearVelocity = _dash;
        }

        if (stunnedPlayer)
        {
            if (_isLeft)
            {
                rb.linearVelocity = new Vector3(-4f, rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector3(4f, rb.linearVelocity.y);
            }
        }
    }

    public void StunnedPlayer()
    {

        Transform playerCurrentPOS = transform;

        stunnedPlayer = true;

        Invoke("UnstunnedPlayer", 1f);
    }

    public void UnstunnedPlayer()
    {
        stunnedPlayer = false;
    }

    private IEnumerator Dash()
    {
        yield return new WaitForSeconds(0.2f);
        rb.linearVelocity = rb.linearVelocity * 0.1f;
        _dash = Vector2.zero;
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
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Collisions with climbable trees
        if (collision.CompareTag("Tree"))
        {
            treeCheck = true;
            treeBoxCollider = collision.GetComponent<BoxCollider2D>();
        }

        if (collision.CompareTag("Bird"))
        {
           Transform birdTransform = collision.transform;

            if (birdTransform.position.x < transform.position.x)
            {
                _isLeft = false;
            }
            else
            {
                _isLeft = true;
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        //Collisions with climbable trees
        if (collision.CompareTag("Tree"))
        {
            IsClimbing = false;
            treeCheck = false;
            treeBoxCollider = null;
        }
    }
    void OnDestroy()
    {
    /*
#if(!UNITY_EDITOR)
        moveAction.UnregisterAnalytics();
        jumpAction.UnregisterAnalytics();
        dashAction.UnregisterAnalytics();
#endif
    */
    }
    float MaxMagnitude(float a, float b)
    {
        if (math.abs(a) > math.abs(b))
        {
            return a;
        }
        else
        {
            return b;
        }
    }
}