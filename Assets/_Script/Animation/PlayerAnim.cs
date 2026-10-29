using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnim : MonoBehaviour
{
    [SerializeField] private WalkingSounds walkingAudio;

    private static readonly int climbIdle = Animator.StringToHash("ClimbIdle");
    private static readonly int jump = Animator.StringToHash("Jump");
    private static readonly int isClimbing = Animator.StringToHash("isClimbing");
    private static readonly int isGrounded = Animator.StringToHash("isGrounded");

    // idle, walking, jump, climb

    [SerializeField] Animator anim;
    [SerializeField] MovementScript movementScript;
    [SerializeField] Climbing climbingScript;
    [SerializeField] SpriteRenderer sprite;

    InputAction move;
    private Rigidbody2D rb;

    private void Start()
    {
        move = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        sprite.flipX = !movementScript.isFacingRight;

        // Makes the climbing animation play
        anim.SetBool(isClimbing, movementScript.IsClimbing);

        anim.SetFloat(climbIdle, Mathf.Abs(rb.linearVelocityY) < 0.01f? 0 : 1);

        anim.SetBool(isGrounded, movementScript.groundCheck);

        // plays the walk animation
        if (move.ReadValue<Vector2>().magnitude > 0.01f)
        {
            anim.SetFloat("isWalking", 1);
            CancelInvoke(nameof(StopWalking));
        }
        else
        {
            Invoke(nameof(StopWalking), 0.1f);
        }
    }
    private void StopWalking()
    {
        anim.SetFloat("isWalking", 0);
    }
    /// <summary>
    /// Sets the jump trigger
    /// </summary>
    public void JumpAnim()
    {
        // plays the jump animation
        anim.SetTrigger(jump);
    }
}