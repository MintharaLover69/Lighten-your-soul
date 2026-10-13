using UnityEngine;

public class MoveSpawner : MonoBehaviour
{
    [SerializeField] private Transform spawner;
    [SerializeField] private Transform newSpawnPoint;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            spawner.position = newSpawnPoint.position;
        }
    }
}
