using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    
    public GameObject[] animalPrefabs;
    public PlayerController playerController;

    private int animalIndex;
    //public float spawnRangeX = 15;

    void Start()
    {
        InvokeRepeating(nameof(Spawn), 1, 1f);
    }

    void Spawn()
    {
        animalIndex = Random.Range(0, animalPrefabs.Length);
        Vector3 spawnPos = new(Random.Range(playerController.minX, playerController.maxX),
            transform.position.y,
            transform.position.z
        );
        Instantiate(
            animalPrefabs[animalIndex],
            spawnPos,
            animalPrefabs[animalIndex].transform.rotation
        );
    }
}
