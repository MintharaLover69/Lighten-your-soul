using UnityEngine;
using UnityEngine.InputSystem;

public class projectileThrown : MonoBehaviour
{
    private GameObject player;
    private Transform playerTransform;
    private Rigidbody2D projectileRB;
    private float speed = 30f;
    private float stoppingDistance = 0.1f;

    private bool reachedPos = false;

    private Vector3 targetPos;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerTransform = player.transform;

        projectileRB = gameObject.GetComponent<Rigidbody2D>();

        if (player == null)
        {
            Debug.Log("No player Found");
        }

        targetPos = playerTransform.position;
        reachedPos = false;

        speed = Random.Range(20f, 50f);
    }

    private void Update()
    {
        
        Vector3 currentPos = transform.position;

        float distance = Vector3.Distance(currentPos, targetPos);



        if (distance > stoppingDistance && reachedPos == false)
        {
            Vector3 directionOfTravel = targetPos - currentPos;
            directionOfTravel.Normalize();

            projectileRB.MovePosition(currentPos + (directionOfTravel * speed * Time.deltaTime));
        }
        else if (!reachedPos)
        {
            reachedPos = true;
           /*int fallSpeed = Random.Range(1, 5);
            projectileRB.AddForce(Vector2.down, ForceMode2D.Impulse);*/
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player Takes damage");
        }

        if (!collision.CompareTag("Teenager"))
        {
            Destroy(gameObject);
        }
            

    }
}
