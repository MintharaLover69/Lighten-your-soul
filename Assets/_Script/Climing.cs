using UnityEngine;
using UnityEngine.InputSystem;

public class Climing : MonoBehaviour
{
    [SerializeField] private bool isTree;
    [SerializeField] private bool isClimbing;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private MovementScript movement;

    private float vertical;
    private float speed = 8f;
    private float defaultGravityScale;
    private bool pressedE = false;

    private InputAction move;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        defaultGravityScale = rb.gravityScale;

        move = InputSystem.actions.FindAction("Move");
    }

    private void Update()
    {
        vertical = move.ReadValue<Vector2>().y;

        if (isTree && Mathf.Abs(vertical) > 0f)
        {
            isClimbing = true;
        }

        if (Keyboard.current[Key.E].wasPressedThisFrame)
        {
            pressedE = true;
        }
    }

    private void FixedUpdate()
    {
        if (pressedE && isClimbing) 
        {
            Debug.Log("player is climbing");
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, vertical * speed);
        }

        if (Keyboard.current[Key.Space].wasPressedThisFrame)
        {
            pressedE = false;
            isClimbing = false;
            movement.jumped = true;
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Tree"))
        {
            isTree = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Tree"))
        {
            rb.gravityScale = defaultGravityScale;
            isTree = false;
            isClimbing = false;
            pressedE = false;
        }
    }
}

