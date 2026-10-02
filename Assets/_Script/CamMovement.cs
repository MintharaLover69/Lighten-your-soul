using UnityEngine;

public class CamMovement : MonoBehaviour
{
    private Vector3 offset = new Vector3(0, 0, -20);
    private float smoothSpeed = 0.125f;
    private Vector3 velocity = Vector3.zero;

    [SerializeField] private Transform target;

    private void Update()
    {
        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothSpeed);
    }
}
