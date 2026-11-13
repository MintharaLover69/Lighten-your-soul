using System.Collections.Generic;
using UnityEngine;

public class PaperSpawner : MonoBehaviour
{

    [SerializeField] private bool spawnInPaper = true;

    [SerializeField] private GameObject paperPrefab;
    
    [SerializeField] private int paperPieces;

    [SerializeField] private List<Transform> spawnPoints = new List<Transform>();
    public int counter;


    private void Update()
    {
        if (counter < paperPieces)
        {
            SpawnPaper();
        }
    }

    public void SpawnPaper()
    {
            Debug.Log("Counter: " + counter +" paper pieces: " + paperPieces);

            int randomIndex = Random.Range(0, paperPieces);


            Transform position = spawnPoints[randomIndex];

            Instantiate(paperPrefab, position);
            spawnPoints.Remove(position);
            counter++;
            spawnInPaper = true;
    }

}
