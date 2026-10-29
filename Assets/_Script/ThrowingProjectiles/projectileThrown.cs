using UnityEngine;
using UnityEngine.InputSystem;

public class projectileThrown : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    private GameObject gameMangerGetter;
    [SerializeField] private Sprite[] projectileSprites;

    private GameObject player;
    private Transform playerTransform;
    private Rigidbody2D projectileRB;
    private float speed = 30f;
    private Vector3 rotateSpeedPLUS = new Vector3(0, 0, 100);
    private Vector3 rotateSpeedMINUS = new Vector3(0, 0, -100);
    private float stoppingDistance = 0.1f;

    private Transform throwerTranform;
    private GameObject throwerGO;

    private bool reachedPos = false;

    private Vector3 targetPos;

    private bool throwerRight = false;

    private void Awake()
    {
        int randomNum = Random.Range(0, projectileSprites.Length);

        GetComponent<SpriteRenderer>().sprite = projectileSprites[randomNum];


        gameMangerGetter = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gameMangerGetter.GetComponent<GameManager>();

        throwerGO = GameObject.FindGameObjectWithTag("Thrower");
        throwerTranform = throwerGO.transform;

        if (throwerTranform.position.x < throwerTranform.position.x)
        {
            throwerRight = false;
        }
        else
        {
            throwerRight = true;
        }

        player = GameObject.FindGameObjectWithTag("Player");
        playerTransform = player.transform;

        projectileRB = gameObject.GetComponent<Rigidbody2D>();

        if (player == null)
        {
            Debug.Log("No player Found");
        }

        targetPos = playerTransform.position;
        reachedPos = false;

        speed = Random.Range(15f, 30f);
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

            if (throwerRight)
            {
                transform.Rotate(rotateSpeedPLUS * Time.deltaTime);
            }
            else
            {
                transform.Rotate(rotateSpeedMINUS * Time.deltaTime);
            }
        }
        else if (!reachedPos)
        {
            reachedPos = true;
        }
        else
        {
            if (throwerRight)
            {
                transform.Rotate(rotateSpeedPLUS * Time.deltaTime);
            }
            else
            {
                transform.Rotate(rotateSpeedMINUS * Time.deltaTime);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameManager.TakeDamage();
        }

        if (!collision.CompareTag("Thrower"))
        {
            Destroy(gameObject);
        }
            

    }
}
