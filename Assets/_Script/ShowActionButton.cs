using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

public class ShowActionButton : MonoBehaviour
{
    [SerializeField] private Sprite actionButtonE;
    [SerializeField] private SpriteRenderer _renderer;

    [SerializeField] private GameManager gameManager;

    [Header("Moving Up&Down")]
    [SerializeField] private float freq;
    [SerializeField] private float amp;

    private Vector3 currentPos;
    private bool actionButtonActive = false;

    private void Start()
    {
        _renderer = GetComponent<SpriteRenderer>();

        _renderer.sprite = null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Tree"))
        {
            if (gameManager.unlockedClimbing)
            {
                actionButtonActive = true;
            }
        }

        if (collision.CompareTag("Fire") || collision.CompareTag("Ball") || collision.CompareTag("Child") || collision.CompareTag("Drawing"))
        {
            actionButtonActive = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
       if (collision.CompareTag("Tree") || collision.CompareTag("Ball") || collision.CompareTag("Fire") || collision.CompareTag("Child") || collision.CompareTag("Drawing"))
        {
            actionButtonActive = false;
        }
    }

    private void Update()
    {
        if (actionButtonActive)
        {
            _renderer.sprite = actionButtonE;
            //transform.position = new Vector3(currentPos.x, Mathf.Sin(Time.time * freq) * amp + currentPos.y, currentPos.z);

        }
        else
        {
            _renderer.sprite = null;
        }
    }
}
