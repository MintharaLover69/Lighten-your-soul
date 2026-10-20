using Unity.Cinemachine;
using UnityEngine;
using System.Collections;
using System.Xml.Serialization;

public class CutScene : MonoBehaviour
{
    [SerializeField] private CinemachineCamera vcCamera;
    [SerializeField] private GameObject player, bridge;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        StartCoroutine(CutSceneCorutine());
    }

    IEnumerator CutSceneCorutine()
    {
        vcCamera.Follow = bridge.transform;
        Time.timeScale = 0;

        yield return new WaitForSeconds(3);

        Time.timeScale = 1;
        vcCamera.Follow = player.transform;
    }
}
