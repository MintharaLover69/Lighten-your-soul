using UnityEngine;

/// <summary>
/// Enables sections of the map if the player camera collides with the trigger
/// </summary>
public class SectionLoader : MonoBehaviour
{
    [SerializeField] private bool _loadingEnabled = true;
    [SerializeField] private bool _StartLoaded = false; 
    private GameObject loadedSection;
    void Start()
    {
        loadedSection = transform.GetChild(0).gameObject;
        if (!_StartLoaded) loadedSection.SetActive(false);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(!other.CompareTag("Camera") && _loadingEnabled) return;
        loadedSection.SetActive(true);
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(!other.CompareTag("Camera") && _loadingEnabled) return;
        loadedSection.SetActive(false);
    }
}
