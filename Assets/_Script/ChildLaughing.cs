using UnityEngine;

public class ChildLaughing : MonoBehaviour
{
    [SerializeField] private HideNSeek hideNSeekScript;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Transform player;
    [SerializeField] private float maxDistance = 100f;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip laughingClip;
    [SerializeField] private AudioClip gaspClip;

    private bool isLaughing = false;
    private bool isGasping = false;
    private bool playerRight = false;

    void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
        isLaughing = false;
        isGasping = false;
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);
        float volume = Mathf.Clamp01(0.3f - (distance / maxDistance));

        audioSource.volume = volume;

        LeftOrRight();
        if (playerRight && !isGasping)
        {
            audioSource.panStereo = -1f;
        }
        else
        {
            audioSource.panStereo = 1f;
        }

        if (distance < maxDistance && hideNSeekScript.playAgain == false && !isLaughing)
        {
            isGasping = false;
            isLaughing = true;
            audioSource.Stop();
            audioSource.loop = true;
            audioSource.clip = laughingClip;
            audioSource.Play();

        }
        else if (hideNSeekScript.playAgain == true && !isGasping)
        {
            audioSource.panStereo = 0f;
            isLaughing = false;
            isGasping = true;
            audioSource.Stop();
            audioSource.loop = false;
            audioSource.clip = gaspClip;
            audioSource.Play();
        }

        if (hideNSeekScript._isOver)
        {
            audioSource.Stop();
            audioSource.loop = false;
            isLaughing = true;
            isGasping = true;
        }
    }

    void LeftOrRight()
    {
        if (player.position.x < transform.position.x)
        {
            playerRight = false;
        }
        else
        {
            playerRight = true;
        }
    }
}
