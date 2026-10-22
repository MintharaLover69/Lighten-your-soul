using System.Collections;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class ThrowingRocks : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float coolDown;

    [SerializeField] private bool hasThrown;

    [SerializeField] private bool inRange;
    private int randomNum;
    private int randomCoolDown;

    private void Start()
    {
        hasThrown = false;

        spawnPoints = new Transform[transform.childCount];

        for (int i = 0; i < transform.childCount; i++)
        {
            spawnPoints[i] = transform.GetChild(i);
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inRange = true;
            StartCoroutine(RageAwaken());
        }

    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasThrown)
        {
            StartCoroutine(RageAwaken());
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inRange = false;
            StopAllCoroutines();
        }
    }

    IEnumerator RageAwaken()
    {
        hasThrown = true;


        for (int j = 0; j < spawnPoints.Length; j++)
        {
            randomNum = Random.Range(0, spawnPoints.Length);
            randomCoolDown = Random.Range(1, 5);
            yield return new WaitForSeconds(randomCoolDown);
            Debug.Log(randomNum);
            Instantiate(projectilePrefab, spawnPoints[randomNum].position, Quaternion.identity);

        }
        coolDown = Random.Range(5, 15);
        yield return new WaitForSeconds(coolDown);
        hasThrown = false;
    }
}
