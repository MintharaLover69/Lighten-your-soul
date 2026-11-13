using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HoverSelect : MonoBehaviour, IPointerEnterHandler
{
    private Selectable _seclectableUIElement;

    public void OnPointerEnter(PointerEventData eventData)
    {
        _seclectableUIElement.Select();
    }

    void Awake()
    {
        _seclectableUIElement = this.gameObject.GetComponent<Selectable>();
    }
}
