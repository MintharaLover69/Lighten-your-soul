using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    // idle, walking, jump, climb

    [SerializeField] Animator anim;
    [SerializeField] MovementScript movementScript;
    [SerializeField] Climbing climbingScript;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Makes the climbing animation play
        if (climbingScript.isClimbing == true)
        {
            anim.SetBool("isClimbing", true);
        }
        else 
        {
            anim.SetBool("isClimbing", false);
        }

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
