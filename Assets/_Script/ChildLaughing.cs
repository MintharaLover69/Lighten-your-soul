using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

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
        AudioVolume();
        AudioPanStereo();


        if (hideNSeekScript._isOver)
        {
            audioSource.Stop();
            audioSource.loop = false;
            isLaughing = true;
            isGasping = true;
        }
    }

    void AudioVolume()
    {
        float distance = Vector3.Distance(transform.position, player.position);
        float volume = Mathf.Clamp01(0.3f - (distance / maxDistance));

        audioSource.volume = volume;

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
    }

    void AudioPanStereo()
    {
        if (!isGasping)
        {
            Vector2 dir = player.position - transform.position;
            float distance = dir.magnitude;
            dir.Normalize();

            float panRangeMax = 1f;

            audioSource.panStereo = Vector2.Dot(Vector2.left, dir) * Mathf.Clamp01(distance / panRangeMax);           
        }
        else
        {
            audioSource.panStereo = 0f;
        }
    }
}
