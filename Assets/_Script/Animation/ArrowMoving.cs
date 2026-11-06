using UnityEngine;
using UnityEngine.UIElements;

public class ArrowMoving : MonoBehaviour
{
    public bool cutSceneOver = false;

    [SerializeField] private Animator animator;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && cutSceneOver)
        {
            animator.SetTrigger("TurnTheArrow");
        }
    }
}
