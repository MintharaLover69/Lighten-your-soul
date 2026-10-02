using UnityEditor.SearchService;
using UnityEngine;

public class AnimTrigger : MonoBehaviour
{
    [SerializeField] private Animator animator;

    public void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (animator != null)
            {
                animator.SetTrigger("Trigger");
                Debug.Log("Animation triggered by player collision.");
            }
        }
    }
}
