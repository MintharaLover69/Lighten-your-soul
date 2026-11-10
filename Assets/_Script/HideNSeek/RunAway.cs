using UnityEngine;

public class RunAway : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        animator.SetTrigger("Runaway");
    }

}
