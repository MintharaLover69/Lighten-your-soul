using TMPro;
using UnityEngine;

public class CampFireHeals : MonoBehaviour
{

    [SerializeField] private GameManager gameManager;

    [SerializeField] private GameObject fireFlies;

    private bool healingActivated = false;

    private void Start()
    {
        fireFlies.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && gameManager.playerHealth < 3)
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
            if (gameManager.playerHealth != 3)
            {
                gameManager.playerHealth += 1;
                gameManager.UpdateHealth();
            }
        }
        else
        {
            fireFlies.SetActive(false);
            healingActivated = false;
        }
    }

}
