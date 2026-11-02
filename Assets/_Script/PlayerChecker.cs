using UnityEngine;

public class PlayerChecker : MonoBehaviour
{
    public bool playerInRaduis;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRaduis = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRaduis = false;
        }
    }
}
