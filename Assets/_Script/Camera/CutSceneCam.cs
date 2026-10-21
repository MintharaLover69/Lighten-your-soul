using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class CutSceneCam : MonoBehaviour
{
    public CutScene cutScene;
    public MovementScript movementScript;

    private Vector3 offset = new Vector3(0, 0, -20);
    private float smoothSpeed = 0.125f;
    private Vector3 velocity = Vector3.zero;
    private Vector3 desiredPos = Vector3.zero;

    [SerializeField] private Transform target, player, bridge, littleGuy;
    [SerializeField] private GameObject camSpotLight;
    [SerializeField] private CinemachineCamera cam;

    private void Start()
    {
        target = player.transform;
        camSpotLight.SetActive(false);
    }

    private void Update()
    {
        desiredPos = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothSpeed);

        if (cutScene.playerInTrigger == true)
        {
            StartCoroutine(CutSceneCorutine(5));
        }
    }

    IEnumerator CutSceneCorutine(float waitTime)
    {
        cutScene.playerInTrigger = false;
        smoothSpeed = 1f;
        Debug.Log("Starting CutScene");
        target = bridge.transform;
        cam.Lens.OrthographicSize = 10f;
        camSpotLight.SetActive(true);
        movementScript.Frozen = true;

        yield return new WaitForSeconds(waitTime);

        target = littleGuy.transform;

        yield return new WaitForSeconds(waitTime);

        Debug.Log("Ending CutScene");
        movementScript.Frozen = false;
        camSpotLight.SetActive(false);
        target = player.transform;
        smoothSpeed = 0.125f;
        cam.Lens.OrthographicSize = 5f;
    }
}
