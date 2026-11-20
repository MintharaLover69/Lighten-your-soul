using UnityEngine;

public class Sec12_CutSceneFinal : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float delayTime = 8;
    [SerializeField] private Collider2D myCollider;
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private GameObject otherCutScene;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject playerREF;
    [SerializeField] private StoryManager storyManager;
    void Start()
    {
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            animator.SetTrigger("Trigger");
            Invoke("playerDelay", 0.8f);
            Invoke("EndCutScene", delayTime);
        }
    }
    private void playerDelay()
    {
        playerREF.GetComponent<MovementScript>().Frozen = true;
        playerREF.SetActive(false);
        otherCutScene.SetActive(false);
    }
    private void EndCutScene()
    {
        playerREF.transform.position = playerSpawnPoint.position;
        playerREF.SetActive(true);
        playerREF.GetComponent<MovementScript>().Frozen = false;
        myCollider.enabled = false;
        gameManager.unlockedClimbing = true;
        storyManager.shouldStart = true;
        storyManager.shouldStop = false;
    }
}

