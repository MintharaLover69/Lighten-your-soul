using System.Net;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject prefab;
    [SerializeField] GameObject spawnedObject;
    [SerializeField] private Transform transformObject;

    public int counter;

    private void Update()
    {
        if (spawnedObject == null && counter == 1)
        {
            counter--;
        }

        if (counter == 0)
        {
            spawnedObject = Instantiate(prefab, spawnPoint);
            counter++;
        }
    }

    public void Dead()
    {
        transformObject.position = spawnPoint.position;
    }
}
