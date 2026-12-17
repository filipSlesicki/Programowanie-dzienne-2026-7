using System.Collections.Generic;
using UnityEngine;

public class PointsSpawner : MonoBehaviour
{
    public Collectable coinPrefab;
    public Transform[] spawnPoints;
    int lastSpawnIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        SpawnPoint();
    }

    public void SpawnPoint()
    {
        float x = Random.Range(-8f, 8f);
        float y = Random.Range(-5f, 5f);
        //int spawnIndex = Random.Range(0, spawnPoints.Length);
        //if(spawnIndex == lastSpawnIndex)
        //{
        //    spawnIndex += 1;
        //    if (spawnIndex == spawnPoints.Length - 1)
        //    {
        //        spawnIndex = 0;
        //    }
        //    //spawnIndex = (spawnIndex +1 ) % spawnPoints.Length; // dzielenie z reszt¹. Robi to co poprzednie 5 linijek
        //}
        //lastSpawnIndex = spawnIndex;
        //Vector3 spawnPosition = spawnPoints[Random.Range(0, spawnPoints.Length)].position;
        // Quaternion.identity to rotacja (0,0,0)
        Collectable coin = Instantiate(coinPrefab, new Vector3(x, y, 0), Quaternion.identity);
        coin.spawner = this;
    }
}
