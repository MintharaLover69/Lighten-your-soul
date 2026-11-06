using UnityEngine;

public class ChildHidingPose : MonoBehaviour
{
    public HideNSeek hideScript;

    private Animator animator;
    private int poseNumber = 3;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void RandomPose()
    {
        if (poseNumber == 3)
        {
            animator.SetBool("bushHiding", true);
        }
        else if (poseNumber == 2)
        {
            animator.SetBool("signHiding", true);
        }
        else if (poseNumber == 1)
        {
            animator.SetBool("treeHiding", true);
        }
        poseNumber -= 1;
    }

    public void ResetPose()
    {
        animator.SetBool("bushHiding", false);
        animator.SetBool("signHiding", false);
        animator.SetBool("treeHiding", false);
    }

    public void FinalPose()
    {
        animator.SetBool("treeHiding", false); // temp
        // animator.SetBool("finalPose", true);
    }
}
