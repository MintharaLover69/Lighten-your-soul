using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class CampfireInteraction : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private GameObject player;
    [SerializeField] private Sprite[] sprites;
    public int Unlocks
    {
        get{return _unlocks;}
        set
        {
            spriteRenderer.sprite = sprites[value];
            _unlocks = value;
        }
    }
    private int _unlocks;

    void Update()
    {
        spriteRenderer.material.color = new Vector4(1,1,1,Mathf.Clamp01(2f - (Vector2.Distance(transform.position, player.transform.position)) / 2.5f));
        Debug.Log(spriteRenderer.material.color.a);
    }
}
