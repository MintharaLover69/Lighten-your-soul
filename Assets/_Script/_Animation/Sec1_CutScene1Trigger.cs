using UnityEngine;

public class Sec1_CutScene1Trigger : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private bool endCutSceneTrigger = false;

    [Header("ball spawn functionality")]
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Transform ballSpawnPoint;
    [SerializeField] private GameObject creature;
    private Collider2D myCollider;
    private Collider2D creatureCollider;

    //reference to player
    private GameObject player;
    private MovementScript movementScript;


    public void Start()
    {
        animator = GetComponent<Animator>();
        myCollider = GetComponent<Collider2D>();
        creatureCollider = creature.GetComponent<Collider2D>();
        //Invoke("testing",10f);
        //find player by tag and assign to player variable
        player = GameObject.FindGameObjectWithTag("Player");
        //get MOvementScript component from player
        if (player != null)
        {
            movementScript = player.GetComponent<MovementScript>();
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            movementScript = collision.GetComponent<MovementScript>();
            animator.SetTrigger("Trigger");
            movementScript.Frozen = true;
            Invoke("SpawnBall", 2f);
        }
    }
    
    public void SpawnBall()
    {
        Debug.Log("Ball has spawned in!");
        ballPrefab.SetActive(true);
        myCollider.enabled = false;
        movementScript.Frozen = false;
    }

    public void EndCutScene()
    {
        ballPrefab.SetActive(false);
        animator.SetTrigger("EndCutScene");
        gameManager.cutSceneOver = true;
    }
}
