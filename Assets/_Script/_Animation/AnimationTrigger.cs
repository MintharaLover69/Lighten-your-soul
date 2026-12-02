using UnityEngine;

public class AnimationTrigger : MonoBehaviour
{
    [SerializeField] private Animation myAnimation;
    private bool canPlay = true;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Playing cutscene");
        if (canPlay) PlayAnimation();
    }
    public void PlayAnimation()
    {
        myAnimation.Play();
        canPlay = false;
    }
    public void StopAnimation()
    {
        myAnimation.Stop();
    }
}