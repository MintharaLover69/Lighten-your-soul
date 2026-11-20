using UnityEngine;

public class BarrierAnim : MonoBehaviour
{
    public bool playAnim = false;

    [SerializeField] private float _waitTime = 5f;
    [SerializeField] private float _waitBeforeAnim = 3f;

    private Animator _animator;


    private void Awake()
    {
        _animator = GetComponent<Animator>();
        playAnim = false;
    }

    private void Update()
    {
        if (playAnim)
        {
            Invoke("WaitBeforeAnim", _waitBeforeAnim);
        }
    }

    private void WaitBeforeAnim()
    {
        _animator.SetTrigger("BarrierAnim");
        Invoke("RemoveBarrier", _waitTime);
    }

    private void RemoveBarrier()
    {
        gameObject.SetActive(false);
    }
}
