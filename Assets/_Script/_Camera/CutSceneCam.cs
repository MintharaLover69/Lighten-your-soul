using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class CutSceneCam : MonoBehaviour
{
    // needs a trigger with the CutScene script on it!!
    public CutScene cutScene;
    public MovementScript movementScript;

    [Header("Customization")]
    [SerializeField] private float normalLens = 5f;
    [SerializeField] private float biggerLens = 10f;
    [SerializeField] private float smootherSpeed = 1f;
    [SerializeField] private float timer = 3f;

    private Vector3 offset = new Vector3(0, 0, -20);
    private float smoothSpeed = 0.125f;
    private Vector3 velocity = Vector3.zero;
    private Vector3 desiredPos = Vector3.zero;
    private float normalSmoothSpeed;

    [SerializeField] private Transform target, player, Spot1, Spot2;
    [SerializeField] private GameObject camSpotLight;
    [SerializeField] private CinemachineCamera cam;

    private void Start()
    {
        target = player.transform;
        camSpotLight.SetActive(false);
        normalSmoothSpeed = smoothSpeed;
    }

    private void Update()
    {
        desiredPos = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothSpeed);

        if (cutScene.playerInTrigger == true)
        {
            StartCoroutine(CutSceneCorutine(timer));
        }
    }

    IEnumerator CutSceneCorutine(float waitTime)
    {
        cutScene.playerInTrigger = false;
        smoothSpeed = smootherSpeed;
        cam.Lens.OrthographicSize = biggerLens;
        camSpotLight.SetActive(true);
        movementScript.Frozen = true;

        if (Spot1 != null)
        {
            target = Spot1.transform;
        }

        yield return new WaitForSeconds(waitTime);

        if (Spot2 != null)
        {
            target = Spot2.transform;
        }

        yield return new WaitForSeconds(waitTime);

        Debug.Log("Ending CutScene");
        movementScript.Frozen = false;
        camSpotLight.SetActive(false);
        target = player.transform;
        smoothSpeed = normalSmoothSpeed;
        cam.Lens.OrthographicSize = normalLens;
    }
}
