using UnityEngine;

public class PickUpObjects : MonoBehaviour
{
    [SerializeField] private PaperSpawner paperSpawer;
    private GameObject paperGetter;

    [Header("What is this for?")]
    [SerializeField] private bool forFireWood = false;
    [SerializeField] private bool forPaperDrawing = false;

    [Header("Game Manager")]
    [SerializeField] private GameManager gameManager;
    private GameObject gameMangerGetter;

    [Header("Moving Up&Down")]
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private float freq;
    [SerializeField] private float amp;

    private Vector3 currentPos;


    void Start()
    {
        gameObject.SetActive(true);
        int randomNum = Random.Range(0, sprites.Length);
        currentPos = transform.position;

        if (gameManager == null)
        {
            gameMangerGetter = GameObject.FindGameObjectWithTag("GameManager");
            gameManager = gameMangerGetter.GetComponent<GameManager>();
        }

        if (forFireWood)
        {
            GetComponent<SpriteRenderer>().sprite = sprites[randomNum];
        }
        else if (forPaperDrawing)
        {
            paperGetter = GameObject.FindGameObjectWithTag("PaperSpawner");
            paperSpawer = paperGetter.GetComponent<PaperSpawner>();
            GetComponent<SpriteRenderer>().sprite = sprites[paperSpawer.counter - 1];
        }
        
    }

    void Update()
    {
        // code to move the pickup up and down so it is more visible that you can pick it up. 
        transform.position = new Vector3(currentPos.x, Mathf.Sin(Time.time * freq) * amp + currentPos.y, currentPos.z);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (forFireWood)
            {
                gameManager.PickUpFirewood();
                Destroy(gameObject);
            }

            if (forPaperDrawing)
            {
                gameManager.PickUpPaperDrawing();
                Destroy(gameObject);
            }
        }
    }
}
