using UnityEngine;

public class Sec3_CutSceneController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    
    [Header("ball spawn functionality")]
    [SerializeField] private Rigidbody2D rbBall;
    [SerializeField] private GameObject ball;
    
    private GameObject playerREF;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerREF = GameObject.FindGameObjectWithTag("Player");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            
            rbBall = collision.GetComponent<Rigidbody2D>();
            ball = collision.gameObject;
            ball.SetActive(false);
            animator.SetTrigger("Trigger");
            Invoke("EndCutScene", 8f);
            playerREF.GetComponent<MovementScript>().Frozen = true; 
            if (rbBall != null )
            {
                rbBall.bodyType = RigidbodyType2D.Static;
            }     
        }
    }

    private void EndCutScene()
    {
        playerREF.GetComponent<MovementScript>().Frozen = false;
    }
}
