using UnityEngine;

public class CutScene : MonoBehaviour
{
    public bool playerInTrigger;
    [SerializeField] private GameObject ballTrigger;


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
