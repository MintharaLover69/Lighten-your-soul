using UnityEngine;

public class Sec17_CutsceneEnding : MonoBehaviour
{
    [SerializeField] Animator animator;

    private void Start()
    {
        animator.SetTrigger("Trigger");
    }
}
