using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AcornSpawner : MonoBehaviour
{
    public GameObject acornPrefab;

    //spawn area
    public Vector2 xRange = new Vector2(-5f, 5f);
    public Vector2 yRange = new Vector2(1f, 3f);
    public float minZ = 10f; //spawn only abouve this Z
    public float zSpawnRange = 5f; //How far above min Z allowed to spawn

    //spawn timing
    public float spawnInterval = 2f;

    private float timer = 0f;

    void Update()
    {
        //increase timer by the time passed since the last frame
        timer += Time.deltaTime;

        //if enough time has passes, spawn a new acorn
        if (timer >= spawnInterval)
        {
            SpawnAcorn();
            timer = 0f; //reset timer after spawning
        }

    }

    // spawns an acorn at a random position within XYZ ranges
    void SpawnAcorn()
    {
        float randomX = Random.Range(xRange.x, xRange.y);
        float randomY = Random.Range(yRange.x, yRange.y);
        float randomZ = Random.Range(minZ, minZ + zSpawnRange);

        //create the spawn position vector
        Vector3 spawnPosition = new Vector3(randomX, randomY, randomZ);

        //Spawn the acorn at the calculated position
        Instantiate(acornPrefab, spawnPosition, Quaternion.identity);
    }
}
