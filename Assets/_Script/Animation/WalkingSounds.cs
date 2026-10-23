using UnityEngine;
using System.Collections;

public class WalkingSounds : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] Animator animator;
    [SerializeField] AudioSource audioSource;

    [Header("Settings")]
    public AudioClip[] footStepsSound;

    [Header("State")] // For later
    public bool isWalking = false;
    [SerializeField] private float soundSpeed = 0.5f;

    private bool soundPlaying = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (isWalking)
        {
            if (!soundPlaying)
            {
                soundPlaying = true;
                //FootStep();
                StartCoroutine(PlayFootstepRoutine(soundSpeed));
            }
        }
    }

    private IEnumerator PlayFootstepRoutine(float wait)
    {
        int random = Random.Range(0, footStepsSound.Length);
        var clip = footStepsSound[random];
        audioSource.pitch = Random.Range(0.90f, 1.10f);
        audioSource.PlayOneShot(clip);
        
        yield return new WaitForSeconds(wait);

        soundPlaying = false;

    }

    /* FOR LATER
    public void FootStep()
    {
        int random = Random.Range(0, footStepsSound.Length);
        var clip = footStepsSound[random];
         audioSource.PlayOneShot(clip);
        soundPlaying = false;
    }*/
}
