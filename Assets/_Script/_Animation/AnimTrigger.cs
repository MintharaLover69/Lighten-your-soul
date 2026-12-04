using UnityEngine;

public class AnimTrigger : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private StoryManager storyManager;
    [SerializeField] private GameObject _player;
    [SerializeField] private MovementScript movementScript;

    [SerializeField] private GameObject _hideAnim;

    public void Start()
    {
        if(animator == null)
        {
            animator = GetComponent<Animator>();
        }
         if (_hideAnim != null)
        {
            _hideAnim.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Trigger entered by player");
            if (animator != null)
            {
                if (_hideAnim != null)
                {
                    _hideAnim.SetActive(true);
                }
                animator.SetTrigger("Trigger");
                Debug.Log("Trigger animation played");
                if (storyManager != null)
                {
                    _player.SetActive(false);
                    movementScript.Frozen = true;
                    storyManager.StartingSoon();
                }
            }
        }
    }
}
