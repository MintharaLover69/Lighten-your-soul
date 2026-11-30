using UnityEngine;

public class Sec3_CutSceneController : MonoBehaviour
{
    public bool isOver = false;

    [SerializeField] private Animator animator;
    [SerializeField] private float delayTime = 8;
    [SerializeField] private string cutSceneName;
    [SerializeField] private bool shouldDestroyAfterCutScene = false;
    [SerializeField] private GameObject wall, fireFlies;
    
    [Header("ball spawn functionality")]
    [SerializeField] private Rigidbody2D rbBall;
    [SerializeField] private GameObject ball;
    
    [SerializeField] private GameObject playerREF;
    [SerializeField] private GameObject canopyBlocker;
    [SerializeField] private GameObject tileBlocker;
    private Collider2D cutSceneCollider;
    private bool canPlayCutScene3 = false;
    private bool playerInRange = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if(wall == null)
        {
            wall = GameObject.FindGameObjectWithTag("Wall");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball") && cutSceneName == "Sec3_CutScene")
        {
              cutSceneCollider = collision;
              canPlayCutScene3 = true;
        }

        if (collision.CompareTag("Player") && cutSceneName == "Sec17_CutScene")
        {
            isOver = false;
            Invoke("playerDelay", 0.5f);
            animator.SetTrigger("Trigger");
            Invoke("EndCutScene", delayTime);
        }

        if (collision.CompareTag("Player") && cutSceneName == "Sec3_CutScene")
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && cutSceneName == "Sec3_CutScene")
        {
            playerInRange = false;
        }
    }

    private void Update()
    {
        if (canPlayCutScene3 && playerInRange)
        {
            PlayCutScene3(cutSceneCollider);
            canPlayCutScene3 = false;
        }
    }

    private void playerDelay()
    {
        playerREF.GetComponent<MovementScript>().Frozen = true;
    }

    private void PlayCutScene3(Collider2D collision)
    {
        rbBall = collision.GetComponent<Rigidbody2D>();
            ball = collision.gameObject;
            ball.SetActive(false);
            animator.SetTrigger("Trigger");
            Invoke("EndCutScene", delayTime);
            Invoke("CanopyFall", 8f);
            Invoke("playerDelay", 1f);
            if (rbBall != null )
            {
                rbBall.bodyType = RigidbodyType2D.Static;
            }   
    }

    private void CanopyFall()
    {
        canopyBlocker.GetComponent<Animator>().SetTrigger("Trigger");
    }


    private void EndCutScene()
    {
        isOver = true;
        playerREF.GetComponent<MovementScript>().Frozen = false;
        
        tileBlocker.GetComponent<Animator>().SetTrigger("Trigger");
        if(wall != null)
        {
            wall.SetActive(false);
        }
        if (fireFlies != null)
        {
            fireFlies.SetActive(true);
        }
        if (shouldDestroyAfterCutScene)
        {
            //Destroy(gameObject);
        }
    }
}
