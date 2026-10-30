using UnityEngine;
public class Parallax : MonoBehaviour
{
    Camera mainCamera;
    void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        float count = transform.childCount - 1;
        Vector3 camPos = mainCamera.transform.position;
        foreach (Transform child in transform)
        {
            int i = child.GetSiblingIndex();
            child.position = new(camPos.x * (i / count), child.position.y, 0);
        }
    }
}