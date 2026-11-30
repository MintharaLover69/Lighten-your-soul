using Polly.Caching;
using System.Security.Cryptography;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

public class BirdFlying : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    [Header("Flying")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private Transform[] waypoints;
    public bool crashed = false;

    private int currentWaypointIndex = 0;
    private SpriteRenderer spriteRenderer;

    [Header("Animation")]
    [SerializeField] Animator animator;

    [Header("Pinecone")]
    [SerializeField] private GameObject pineconePrefab;
    [SerializeField] private Transform pineconeSpawnPoint;
    [SerializeField] private float waitTime = 15f;

    [Header("Light")]
    [SerializeField] private Transform birdVision;

    private bool isDroppingPinecone = false;
    private bool flipR = false;
    private bool flipL = false;
    private int num = 90;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        crashed = false;
        isDroppingPinecone = false;
    }

    private void Update()
    {
        if (!crashed)
        {
            Move();
            if (animator != null)
            {
                animator.SetBool("isFlying", true);
            }
        }
        else
        {
            Invoke(nameof(BirdCoolDown), 5f);
            if (animator != null)
            {
                animator.SetBool("isFlying", false);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            crashed = true;
            gameManager.PlayerHit();
            // Handle collision with the player
            Debug.Log("Bird collided with the player!");

        }
    }

    private void BirdCoolDown()
    {
        crashed = false;
        if (animator != null)
        {
            animator.SetBool("isFlying", true);
        }
    }

    private void Move()
    {
        if (waypoints.Length == 0) return;

        Transform targetWaypoint = waypoints[currentWaypointIndex];
        if (targetWaypoint == null) return;
        transform.position = Vector3.MoveTowards(transform.position, targetWaypoint.position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetWaypoint.position) < 0.1f)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }


        if (targetWaypoint.position.x > transform.position.x)
        {
            spriteRenderer.flipX = true; // Face right
            flip();
        }
        else
        {
            spriteRenderer.flipX = false; // Face left
            flip();
        }

        if (!isDroppingPinecone)
        {
            DropPinecone();
        }
    }

    private void flip()
    {
        if (spriteRenderer.flipX && !flipR)
        {
            flipR = true;
            flipL = false;
            
            birdVision.Rotate(0, 0, num);
            num = -180;
        }
        else if (!spriteRenderer.flipX && !flipL)
        {
            flipL = true;
            flipR = false;
            birdVision.Rotate(0, 0, 180);

        }
    }

    private void DropPinecone()
    {
        if (!isDroppingPinecone && !crashed)
        {
            isDroppingPinecone = true;
            Instantiate(pineconePrefab, pineconeSpawnPoint.position, Quaternion.identity);
            Invoke(nameof(ResetDrop), waitTime);
        }
    }

    private void ResetDrop()
    {
        isDroppingPinecone = false;
    }
}

