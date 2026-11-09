using UnityEngine;

public class Wobble : MonoBehaviour
{
    [SerializeField] private Animator _anim;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _anim.SetTrigger("Wobble");
        }
    }
}
