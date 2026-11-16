using UnityEngine;

/// <summary>
/// CampFireHeals.cs functionality was moved here
/// </summary>
public class Campfire : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private GameObject player;
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject fireFlies;
    private bool healingActivated = false;
    private int _unlocks;
    public int Unlocks
    {
        get{return _unlocks;}
        set
        {
            spriteRenderer.sprite = sprites[value];
            _unlocks = value;
        }
    }
    private void Start()
    {
        fireFlies.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && gameManager.PlayerHealth < 3)
        {
            fireFlies.SetActive(true);
            healingActivated = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            fireFlies.SetActive(false);
            healingActivated = false;
        }
    }
    private void Update()
    {
        if (healingActivated)
        {
            if (gameManager.PlayerHealth != 3)
            {
                gameManager.PlayerHealth += 1;
            }
        }
        else
        {
            fireFlies.SetActive(false);
            healingActivated = false;
        }
    }
}
