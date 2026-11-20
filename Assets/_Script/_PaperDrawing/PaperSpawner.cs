using System.Collections.Generic;
using UnityEngine;

public class PaperSpawner : MonoBehaviour
{

    [SerializeField] private GameObject paperPrefab;
    
    [SerializeField] private int paperPieces;

    [SerializeField] private List<Transform> spawnPoints = new List<Transform>();
    public int counter;


    private void Start()
    {
        SpawnPaper();
    }

    public void SpawnPaper()
    {
        //Runs a for loop for as many times as there are paper pieces
        for(int i = 0; i < paperPieces; i++)
        {
            Debug.Log(i);
            //Selects a random spawnpoint from the spawnpoints left
            int randomIndex = Random.Range(0, spawnPoints.Count);
            Transform position = spawnPoints[randomIndex];
            GameObject paper = Instantiate(paperPrefab, position);
            spawnPoints.Remove(position);

            //Assign the sprite based on loop number
            SpriteRenderer sr = paper.GetComponent<SpriteRenderer>();
            sr.sprite = paper.GetComponent<PickUpObjects>().sprites[i];
        }
    }
}
