using UnityEngine;

public class AnimTrigger : MonoBehaviour
{
    [SerializeField] private Animator animator;

    public void Start()
    {
        if(animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Trigger entered by player");
            if (animator != null)
            {
                animator.SetTrigger("Trigger");
                Debug.Log("Trigger animation played");
            }
        }
    }
}
