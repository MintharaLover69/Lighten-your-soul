using UnityEngine;

public class KillerCollider : MonoBehaviour
{
    public Spawner playerSpawner;
    public Spawner ballSpawner;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerSpawner.Dead();
        }
        else if (collision.CompareTag("Ball"))
        {
            playerSpawner.Dead();
        }
        else
        {
            Destroy(collision.gameObject);
        }
    }
}
