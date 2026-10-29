using UnityEngine;

public class Sec1_CutScene1Trigger : MonoBehaviour
{
    [SerializeField] private Animator animator;

    [Header("ball spawn functionality")]
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Transform ballSpawnPoint;

    public void Start()
    {
        animator = GetComponent<Animator>();
        Invoke("testing",10f);
    }

    private void testing()
    {
        Debug.Log("Testing function called");
        animator.SetTrigger("Trigger");
        Invoke("SpawnBall", 2f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            animator.SetTrigger("Trigger");
            Invoke("SpawnBall", 2f);
        }
    }
    
    public void SpawnBall()
    {
        ballPrefab.SetActive(true);
    }
}
