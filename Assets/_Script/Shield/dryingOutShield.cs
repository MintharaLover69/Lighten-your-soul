using UnityEngine;

public class dryingOutShield : MonoBehaviour
{
    [SerializeField] private Collider2D[] shieldColliders;
    [SerializeField] private SpriteRenderer[] shieldRenderer;


    [Header("Color Settings")]
    [SerializeField] private Color normalColor;
    [SerializeField] private Color dryColor;

    private void Awake()
    {
        shieldColliders = GetComponentsInChildren<Collider2D>();
        shieldRenderer = GetComponentsInChildren<SpriteRenderer>();

    }

    private void Start()
    {
        foreach (var renderer in shieldRenderer)
        {
            renderer.material.color = normalColor;
            Debug.Log("Renderer color set to normal: " + renderer.name);
        }

        foreach (var collider in shieldColliders)
        {
            collider.enabled = true;
            Debug.Log("Collider enabled: " + collider.name);

        }
        Invoke("DryOut", 15f);
    }

    private void DryOut()
    {
        foreach (var renderer in shieldRenderer)
        {
            renderer.material.color = dryColor;
            Debug.Log("Renderer color set to dry: " + renderer.name);
        }

        foreach (var collider in shieldColliders)
        {
            collider.enabled = false;
            Debug.Log("Collider disabled: " + collider.name);

        }
    }
}

