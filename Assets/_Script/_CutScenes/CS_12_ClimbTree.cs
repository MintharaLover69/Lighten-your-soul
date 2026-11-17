using UnityEngine;

public class CS_12_ClimbTree : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float delayTime = 8;
    [SerializeField] private Collider2D myCollider;
   

    private GameObject playerREF;
    void Start()
    {
        playerREF = GameObject.FindGameObjectWithTag("Player");
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            animator.SetTrigger("Trigger");
            Invoke("playerDelay", 0.5f);
            Invoke("EndCutScene", delayTime);
        }
    }
    private void playerDelay()
    {
        playerREF.GetComponent<MovementScript>().Frozen = true;
    }
    private void EndCutScene()
    {
        playerREF.GetComponent<MovementScript>().Frozen = false;
        myCollider.enabled = false;

    }
}
