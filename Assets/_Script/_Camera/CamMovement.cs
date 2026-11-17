using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class CamMovement : MonoBehaviour
{
    
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -5);
    [SerializeField] private float smoothSpeed = 0.125f;
    private Vector3 velocity = Vector3.zero;

    [SerializeField] private Transform target;


    private void Update()
    {
        Vector3 desiredPos = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothSpeed);
    }
}
