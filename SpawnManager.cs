using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] SpawnPrefab;
    private float spawnPositionX = 17.5f;
    private float spawnPositionZ = 25f;
    private float startDelay = 2;
    private float spawnInterval = 1.5f;
    void Start()
    {
        InvokeRepeating("SpawnRandomAnimal", startDelay, spawnInterval);
    }
    void SpawnRandomAnimal()
    {
        Vector3 spawnPositionTop = new Vector3(Random.Range(-spawnPositionX, spawnPositionX), 0, spawnPositionZ);
        Vector3 spawnPositionRight = new Vector3(spawnPositionX, 0, Random.Range(-spawnPositionZ, spawnPositionZ));
        Vector3 spawnPositionDown = new Vector3(Random.Range(-spawnPositionX, spawnPositionX), 0, (-spawnPositionZ + 10f));
        int randomIndex = Random.Range(0, SpawnPrefab.Length);
        Instantiate(SpawnPrefab[randomIndex], spawnPositionTop, SpawnPrefab[randomIndex].transform.rotation);
        Instantiate(SpawnPrefab[randomIndex], spawnPositionRight, Quaternion.Euler(0, -90, 0));
        Instantiate(SpawnPrefab[randomIndex], spawnPositionDown, Quaternion.Euler(0, 0, 0));
    }
}
