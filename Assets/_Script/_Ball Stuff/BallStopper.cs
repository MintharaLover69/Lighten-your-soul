using UnityEngine;

public class BallStopper : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rbBall;

    [SerializeField] private GameObject bridge, ball, wall, dirt;

    [SerializeField] private GameObject littleGuy, textLittleGuy;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if (bridge != null) { bridge.SetActive(false); }
        if (littleGuy != null) { littleGuy.SetActive(true); }
        if (textLittleGuy != null) { textLittleGuy.SetActive(true); }
        if (wall != null) { wall.SetActive(true); }
        if (dirt != null) { dirt.SetActive(false); }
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
                if (bridge != null) { bridge.SetActive(true); }
                if (textLittleGuy != null) { textLittleGuy.SetActive(false); }

                if (littleGuy != null ) { Invoke("TeleportLittleGuy", 2f); }
            }
        }
    }

    void TeleportLittleGuy()
    {
        if (littleGuy != null) { littleGuy.SetActive(false); }
        ball.SetActive(false);
        if (wall != null) {  wall.SetActive(false); }
        if (dirt != null) { dirt.SetActive(true); }
        Destroy(gameObject);
    }
}
