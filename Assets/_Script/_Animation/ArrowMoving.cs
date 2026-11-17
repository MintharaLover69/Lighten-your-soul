using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

public class ArrowMoving : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    [SerializeField] private Animator animator;

    private int AnimationCount = 0;

    private void Start()
    {
        GameManager.FindAnyObjectByType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && gameManager.cutSceneOver && AnimationCount < 1)
        {
            //Debug.Log("Trigger entered");

            animator.SetTrigger("TurnTheArrow");

            //Debug.Log("Arrow show move");

            AnimationCount++;
        }
    }
}
