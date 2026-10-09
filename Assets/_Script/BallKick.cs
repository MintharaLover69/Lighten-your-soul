using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BallKick : MonoBehaviour
{
    [SerializeField] float kickPower = 5f;
    [SerializeField] float kickHight = 5f;
    [SerializeField] float kickCoolDown = 15f;
    [SerializeField] private bool coolDownComplete;


    private bool playerInRaduis;
    private Rigidbody2D ballRB;
    private Transform ballTransform;
    private Transform playerTransfrom;
    private bool playerRight;
 


    private void Start()
    {
        ballRB = GetComponent<Rigidbody2D>();
        ballTransform = GetComponent<Transform>();
        StartCoroutine(KickCoolDown(kickCoolDown));
    }


    private void Update()
    {

        if (playerInRaduis && Keyboard.current[Key.F].wasPressedThisFrame && coolDownComplete)
        {
            LeftOrRight();

            ballRB.AddForce(Vector2.up * kickHight, ForceMode2D.Impulse);
            
            if (playerRight)
            {
                ballRB.AddForce(Vector2.left * kickPower, ForceMode2D.Impulse);
            }
            else
            {
                ballRB.AddForce(Vector2.right * kickPower, ForceMode2D.Impulse);
            }

                coolDownComplete = false;
            StartCoroutine(KickCoolDown(kickCoolDown));    
        }
    }

    void LeftOrRight()
    {
        if (playerTransfrom.position.x < ballTransform.position.x)
        {
            playerRight = false;
        }
        else
        {
            playerRight = true;
        }
    }

    IEnumerator KickCoolDown(float waitSeconds)
    {
        yield return new WaitForSeconds(waitSeconds);
        coolDownComplete = true;
        Debug.Log("CoolDown done");
    }

    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRaduis = true;
            
            if (playerTransfrom == null)
            {
                playerTransfrom = collision.transform;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRaduis = false;
        }
    }
}
