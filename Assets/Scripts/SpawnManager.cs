using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject objectToSpawn;  // Prefab yang akan di-spawn (misal PickUp)
    public int spawnCount = 11;       // Berapa banyak objek yang muncul
    public float spawnRange = 15f;     // Jarak acak dari titik tengah

    void Start()
    {
        SpawnObjects();
    }

    void SpawnObjects()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(-spawnRange, spawnRange),
                0.5f, // tinggi sedikit di atas tanah
                Random.Range(-spawnRange, spawnRange)
            );

            Instantiate(objectToSpawn, randomPos, Quaternion.identity);
        }
    }
}

