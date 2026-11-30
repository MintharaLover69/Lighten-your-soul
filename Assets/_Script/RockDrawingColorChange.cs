using UnityEngine;
using UnityEngine.InputSystem;

public class RockDrawingColorChange : MonoBehaviour
{
    [SerializeField] private Color white;
    [SerializeField] private Color colorful;
    [SerializeField] private SpriteRenderer drawing;
    [SerializeField] private BoxCollider2D boxCollider;

    private bool isTrigger;
    private void Start()
    {
        if (drawing == null)
        {
            drawing = gameObject.AddComponent<SpriteRenderer>();
        }

        if (boxCollider == null)
        {
            boxCollider = gameObject.AddComponent<BoxCollider2D>();
        }

        drawing.color = white;
        
        isTrigger = false;
    }

    private void Update()
    {
        if (Keyboard.current[Key.E].isPressed)
        {
            InteractColor();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isTrigger = true;       
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isTrigger = false;
        }
    }

    public void InteractColor()
    {
        if (isTrigger)
        {
            drawing.color = colorful;
            boxCollider.enabled = false;
        }
    }
}
