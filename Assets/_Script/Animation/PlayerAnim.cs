using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    // idle, walking, jump, climb

    [SerializeField] Animator anim;
    [SerializeField] MovementScript movementScript;
    [SerializeField] Climbing climbingScript;
    [SerializeField] SpriteRenderer sprite;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        sprite.flipX = !movementScript.isFacingRight;

        // Makes the climbing animation play
        if (climbingScript.isClimbing == true)
        {
            anim.SetBool("isClimbing", true);
        }
        else 
        {
            anim.SetBool("isClimbing", false);
        }

        anim.SetFloat("ClimbIdle", Mathf.Abs(rb.linearVelocityY) < 0.01f? 0 : 1);

        // plays the jump animation
        if (movementScript.jumped == true)
        {
            anim.SetBool("Jumping", true);
        }
        else
        {
            anim.SetBool("Jumping", false);
        }

        // plays the walk animation
        if (Mathf.Abs(rb.linearVelocity.x) > 0.01f)
        {
            anim.SetFloat("isWalking", 1);
        }
        else
        {
            anim.SetFloat("isWalking", 0);
        }
    }
}