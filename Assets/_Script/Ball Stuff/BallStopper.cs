using UnityEngine;

public class BallStopper : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rbBall;

    [SerializeField] private GameObject bridge;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        bridge.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            rbBall = collision.GetComponent<Rigidbody2D>();
            
            if (rbBall != null )
            {
                rbBall.bodyType = RigidbodyType2D.Static;
                bridge.SetActive(true);
            }
        }
    }
}
