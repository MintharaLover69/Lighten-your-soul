using UnityEngine;

public class CutSceneTrigger : MonoBehaviour
{
    public bool playerInTrigger;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInTrigger = true;
            Invoke("DestrySelf", 5f);
        }
    }

    private void DestrySelf()
    {
        Destroy(gameObject);
        playerInTrigger = false;
    }

}
