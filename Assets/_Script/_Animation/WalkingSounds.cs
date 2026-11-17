using UnityEngine;

public class WalkingSounds : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void FootStep()
    {
        audioSource.Play();
    }
}
