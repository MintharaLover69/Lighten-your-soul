using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class CampFireFlickeringLight : MonoBehaviour
{
    [SerializeField] Light2D light2DScript;
    [SerializeField] float pulseTime = 5f;

    private bool playerInRadius = false;
    private float lightIntensity;

    private void Start()
    {
        lightIntensity = light2DScript.intensity;
    }

    private void Update()
    {
        if (playerInRadius)
        {
            light2DScript.intensity = Mathf.PingPong(Time.time, pulseTime);
        }

        if (!playerInRadius)
        {
            light2DScript.intensity = lightIntensity;
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRadius = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRadius = false;
        }
    }
}
