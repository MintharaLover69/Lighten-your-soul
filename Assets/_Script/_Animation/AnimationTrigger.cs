using UnityEngine;

public class AnimationTrigger : MonoBehaviour
{
    public enum TriggerType
    {
        Play,
        Stop,
        Reset,
    }
    [SerializeField] private Animation myAnimation;
    [SerializeField] private TriggerType triggerType;
    private bool canPlay = true;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (canPlay) PlayAnimation();
        switch (triggerType)
        {
            case TriggerType.Play:
                PlayAnimation();
                break;
            case TriggerType.Stop:
                StopAnimation();
                break;
            case TriggerType.Reset:
                ResetAnimation();
                break;
            default:
                break;
        }
    }
    public void PlayAnimation()
    {
        myAnimation.Play();
        canPlay = false;
    }
    public void ResetAnimation()
    {
        myAnimation.Rewind();
        myAnimation.Sample();
        myAnimation.Stop();
    }
    public void StopAnimation()
    {
        myAnimation.Stop();
    }
}