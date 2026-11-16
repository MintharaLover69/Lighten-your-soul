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
        //Collision filtering is done via layers
        fireFlies.SetActive(true);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        //Collision filtering is done via layers
        fireFlies.SetActive(true);
    }
    void OnTriggerStay2D(Collider2D collision)
    {
        //Heals the player to full health
        if (gameManager.PlayerHealth < 3)
        {
            gameManager.PlayerHealth += 1;
        }
    }
}
