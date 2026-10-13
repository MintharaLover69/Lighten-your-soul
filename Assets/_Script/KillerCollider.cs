using UnityEngine;

public class KillerCollider : MonoBehaviour
{
    public Spawner spawner;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            spawner.Dead();
        }
        else
        {
            Destroy(collision.gameObject);
        }
    }
}
