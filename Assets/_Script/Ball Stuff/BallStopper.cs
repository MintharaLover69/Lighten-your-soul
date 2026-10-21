using UnityEngine;

public class BallStopper : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rbBall;

    [SerializeField] private GameObject bridge, ball;

    [SerializeField] private GameObject littleGuy, textLittleGuy;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        bridge.SetActive(false);
        littleGuy.SetActive(true);
        textLittleGuy.SetActive(true);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            rbBall = collision.GetComponent<Rigidbody2D>();
            ball = collision.gameObject;
            
            if (rbBall != null )
            {
                rbBall.bodyType = RigidbodyType2D.Static;
                bridge.SetActive(true);
                textLittleGuy.SetActive(false);

                if (littleGuy != null ) { Invoke("TeleportLittleGuy", 8f); }
            }
        }
    }

    void TeleportLittleGuy()
    {
        littleGuy.SetActive(false);
        ball.SetActive(false);
        Destroy(gameObject);
    }
}
