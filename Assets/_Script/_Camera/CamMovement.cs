using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class CamMovement : MonoBehaviour
{

    public bool followPlayer = true;
    public bool showForestWall = false;
    public bool showLightHouseWall = false;

    [Header("Camera Movement")]
    [SerializeField] private Transform forestWallPos;
    [SerializeField] private Transform lightHouseWallPos;

    [SerializeField] private Vector3 offset = new Vector3(0, 0, -5);
    [SerializeField] private float smoothSpeed = 0.125f;
    [SerializeField] private float smoothSpeedSlower = 5f;
    private Vector3 velocity = Vector3.zero;

    [SerializeField] private Transform target;


    private void Update()
    {
        if (followPlayer)
        {
            FollowPlayer();
        }
        else if (showForestWall)
        {
            ShowForest();
        }
        else if (showLightHouseWall)
        {
            ShowLightHouse();
        }
        else
        {
            FollowPlayer();
        }
    }


    private void FollowPlayer()
    {
        Vector3 desiredPos = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothSpeed);
    }

    private void ShowForest()
    {
        Vector3 desiredPos = forestWallPos.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothSpeedSlower);
    }

    private void ShowLightHouse()
    {
        Vector3 desiredPos = lightHouseWallPos.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothSpeedSlower);
    }

}
