using UnityEngine;

public class BallCreatureAnimation : MonoBehaviour
{
    [SerializeField] private GameObject cutSceneController;
    private Collider2D myCollider;
    [SerializeField] private Rigidbody2D rbBall;
    [SerializeField] private GameObject ball, crow;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //get reference to my collider
        myCollider = GetComponent<Collider2D>();
        
    }

   private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            crow.SetActive(true);
            rbBall = collision.GetComponent<Rigidbody2D>();
            ball = collision.gameObject;
            if (rbBall != null)
            {
                rbBall.bodyType = RigidbodyType2D.Static;
                ball.SetActive(false);
            }
            cutSceneController.GetComponent<Sec1_CutScene1Trigger>().EndCutScene();
            myCollider.enabled = false;
        }
    }
}
