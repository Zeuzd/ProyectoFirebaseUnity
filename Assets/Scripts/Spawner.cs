using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject circlePrefab;
    public float spawnRate = 1.5f;
    public float minX = -9f;
    public float maxX = 1f;
    public float spawnHeight = 10f;

    void Start()
    {
        InvokeRepeating("SpawnCircle", 1f, spawnRate);
    }

    void SpawnCircle()
    {
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition = new Vector3(randomX, spawnHeight, 0);

        Instantiate(circlePrefab, spawnPosition, Quaternion.identity);
    }
}