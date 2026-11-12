using UnityEngine;

public class BallRemover : MonoBehaviour
{
    [SerializeField] private Spawner ballSpawner;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            ballSpawner.Dead();
        }
    }
}
