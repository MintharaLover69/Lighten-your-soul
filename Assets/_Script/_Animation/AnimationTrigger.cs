using UnityEngine;

public class AnimationTrigger : MonoBehaviour
{
    [SerializeField] private Animation myAnimation;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
    }
    public void PlayAnimation()
    {
        myAnimation.Play();
    }
    public void StopAnimation()
    {
        myAnimation.Stop();
    }
}