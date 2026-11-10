using UnityEngine;

public class NomralHiding : MonoBehaviour
{
    [SerializeField] private Animator animator;
    


    private void Awake()
    {
        animator = GetComponent<Animator>();

        int randomNum = Random.Range(0, 4);

        if (randomNum == 0)
        {
            animator.SetBool("bushHiding", true);
            animator.SetBool("signHiding", false);
            animator.SetBool("treeHiding", false);
        }
        else if (randomNum == 1)
        {
            animator.SetBool("bushHiding", false);
            animator.SetBool("signHiding", true);
            animator.SetBool("treeHiding", false);
        }
        else
        {
            animator.SetBool("bushHiding", false);
            animator.SetBool("signHiding", false);
            animator.SetBool("treeHiding", true);
        }
    }
}
