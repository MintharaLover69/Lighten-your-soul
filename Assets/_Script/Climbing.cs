using UnityEngine;
using UnityEngine.InputSystem;

public class Climbing : MonoBehaviour
{
    [SerializeField] private bool isTree;
    [SerializeField] private bool isClimbing;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private MovementScript movement;
    [SerializeField] private BoxCollider2D treeBoxCollider;
    [SerializeField] private GameObject tree;
    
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
            movement.canMove = false;

            Debug.Log("player is climbing");
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, vertical * speed);

            rb.linearVelocity = new Vector2(0, vertical * speed);

            transform.position = new Vector3(
            treeBoxCollider.bounds.center.x,
            transform.position.y,
            transform.position.z);

            // change the layer of the tree.
            if (treeBoxCollider != null)
            {
                tree.layer = LayerMask.NameToLayer("Ground");
            }
        }

        if (Keyboard.current[Key.Space].wasPressedThisFrame)
        {
            movement.canMove = true;

            pressedE = false;
            isClimbing = false;

            rb.linearVelocity = new Vector2(0f, 12f);

            rb.gravityScale = defaultGravityScale;

            tree.layer = LayerMask.NameToLayer("Default");
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Tree"))
        {
            isTree = true;
            treeBoxCollider = collision.GetComponent<BoxCollider2D>();
            // get the game object that we collided with
            tree = collision.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Tree"))
        {
            movement.canMove = true;

            rb.gravityScale = defaultGravityScale;
            isTree = false;
            isClimbing = false;
            pressedE = false;
            rb.linearVelocity = Vector3.zero;
            tree.layer = LayerMask.NameToLayer("Default");
        }
    }
}

