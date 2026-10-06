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
        }

        foreach (var collider in shieldColliders)
        {
            collider.enabled = true;

        }
        Invoke("DryOut", 15f);
    }

    private void DryOut()
    {
        foreach (var renderer in shieldRenderer)
        {
            renderer.material.color = dryColor;
        }

        foreach (var collider in shieldColliders)
        {
            collider.enabled = false;

        }
    }
}

