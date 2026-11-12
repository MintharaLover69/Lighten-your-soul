using UnityEngine;
using UnityEngine.UIElements;

public class ArrowMoving : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    [SerializeField] private Animator animator;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && gameManager.cutSceneOver)
        {
            animator.SetTrigger("TurnTheArrow");
        }
    }
}
