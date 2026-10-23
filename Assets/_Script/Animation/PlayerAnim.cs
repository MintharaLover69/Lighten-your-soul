using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnim : MonoBehaviour
{
    [SerializeField] private WalkingSounds walkingAudio;

    private static readonly int ClimbIdle = Animator.StringToHash("ClimbIdle");
    private static readonly int Jumping = Animator.StringToHash("Jumping");
    private static readonly int IsClimbing = Animator.StringToHash("isClimbing");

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
        anim.SetBool(IsClimbing, movementScript.IsClimbing);

        anim.SetFloat(ClimbIdle, Mathf.Abs(rb.linearVelocityY) < 0.01f? 0 : 1);

        // plays the jump animation
        anim.SetBool(Jumping, movementScript.jumped);

        // plays the walk animation
        if (move.ReadValue<Vector2>().magnitude > 0.01f)
        {
            anim.SetFloat("isWalking", 1);
            walkingAudio.isWalking = true;
        }
        else
        {
            anim.SetFloat("isWalking", 0);
            walkingAudio.isWalking = false;
        }
    }
}