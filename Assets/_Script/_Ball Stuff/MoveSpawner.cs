using UnityEngine;

public class MoveSpawner : MonoBehaviour
{
    [SerializeField] private Transform spawner;
    [SerializeField] private Transform newSpawnPoint;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Vector3 pos = collision.transform.position;
            spawner.position = newSpawnPoint.position;
            collision.transform.position = pos;
        }
    }
}
