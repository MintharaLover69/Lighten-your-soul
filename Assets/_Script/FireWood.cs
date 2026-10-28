using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UIElements;

public class FireWood : MonoBehaviour
{
    [Header("Game Manager")]
    [SerializeField] private GameManager gameManager;
    private GameObject gameMangerGetter;

    [Header("Moving Up&Down")]
    [SerializeField] private Sprite[] fireSprites;
    [SerializeField] private float freq;
    [SerializeField] private float amp;

    private Vector3 currentPos;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(true);
        int randomNum = Random.Range(0, fireSprites.Length);

        GetComponent<SpriteRenderer>().sprite = fireSprites[randomNum];
        currentPos = transform.position;

        if (gameManager == null)
        {
            gameMangerGetter = GameObject.FindGameObjectWithTag("GameManager");
            gameManager = gameMangerGetter.GetComponent<GameManager>();

        }

    }

    // Update is called once per frame
    void Update()
    {
        // code to move the firewood up and down so it is more visible that you can pick it up. 
        transform.position = new Vector3(currentPos.x, Mathf.Sin(Time.time * freq) * amp + currentPos.y, currentPos.z);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameManager.FireWood();
            Destroy(gameObject);
        }
    }
}
