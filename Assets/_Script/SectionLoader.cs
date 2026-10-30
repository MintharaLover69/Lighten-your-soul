using UnityEngine;

public class SectionLoader : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        foreach (Transform child in transform)
        {
            if(child == transform) return;
            child.gameObject.SetActive(true);
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Player")) return;
        foreach (Transform child in transform)
        {
            if(child == transform) return;
            child.gameObject.SetActive(false);
        }
    }
}
