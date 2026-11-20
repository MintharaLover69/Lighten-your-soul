using UnityEngine;

public class FallingProjectile : MonoBehaviour
{
    private GameManager gameManager;
    private GameObject getter;

    [Header("Pinecone")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] pineconeSprites;


    /*
    [Header("Falling")]
    [SerializeField] private float fallSpeed = 5f;
    [SerializeField] private float minWaitTime = 3f;
    [SerializeField] private float maxWaitTime = 7f;
    */

    private Rigidbody2D rb;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        getter = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = getter.GetComponent<GameManager>();

        if (gameManager == null)
        {
            Debug.LogError("GameManager not found in the scene!");
        }

        rb = GetComponent<Rigidbody2D>();
        spriteRenderer.sprite = pineconeSprites[Random.Range(0, pineconeSprites.Length)];

        rb.constraints = RigidbodyConstraints2D.FreezePositionY;


        rb.constraints = RigidbodyConstraints2D.None;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameManager.PlayerHit();
            Destroy(gameObject);
        }
        else if (!collision.CompareTag("Bird"))
        {
            Destroy(gameObject);
        }
    }
}
