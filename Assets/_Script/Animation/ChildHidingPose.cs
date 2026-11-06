using UnityEngine;

public class ChildHidingPose : MonoBehaviour
{
    public HideNSeek hideScript;

    private int playerCounter;
    private Animator animator;
    private int poseNumber = 3;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void RandomPose()
    {
        
        if (poseNumber == 0)
        {
            poseNumber = 3;
        }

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
        animator.SetBool("finalPose", true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerCounter++;
        }
    }

    private void Update()
    {
        if (playerCounter == 4 && !hideScript._isOver)
        {
            hideScript.HideNSeekOver();
        }
    }
}
