using System.Collections.Generic;
using UnityEngine;

public class TileDecorator : MonoBehaviour
{
    [Header("Spawn Points")]
    [SerializeField] private Transform[] laneSpawnPoints;

    [Header("Pool Tags")]
    [SerializeField] private string coinPoolTag = "Coin";
    [SerializeField] private string obstaclePoolTag = "Obstacle";

    [Header("Spawn Chances (0 to 1)")]
    [Range(0f, 1f)][SerializeField] private float coinSpawnChance = 0.5f;
    [Range(0f, 1f)][SerializeField] private float obstacleSpawnChance = 0.4f;

    private List<GameObject> activeSpawnedObjects = new List<GameObject>();

    public void DecorateTile()
    {
        CleanUp();

        if (laneSpawnPoints == null || laneSpawnPoints.Length == 0) return;

        // Create a list of available lanes (0, 1, 2)
        List<int> availableLanes = new List<int> { 0, 1, 2 };

        // 1. Roll to spawn an Obstacle (Traffic Car)
        if (Random.value < obstacleSpawnChance)
        {
            int randomLaneIndex = Random.Range(0, availableLanes.Count);
            int selectedLane = availableLanes[randomLaneIndex];

            // Remove this lane so a coin doesn't spawn in the exact same spot!
            availableLanes.RemoveAt(randomLaneIndex);

            Vector3 spawnPosition = laneSpawnPoints[selectedLane].position + Vector3.up * 0.75f;
            SpawnItem(obstaclePoolTag, spawnPosition);
        }

        // 2. Roll to spawn a Coin in one of the remaining lanes
        if (Random.value < coinSpawnChance && availableLanes.Count > 0)
        {
            int randomLaneIndex = Random.Range(0, availableLanes.Count);
            int selectedLane = availableLanes[randomLaneIndex];

            Vector3 spawnPosition = laneSpawnPoints[selectedLane].position + Vector3.up * 0.6f;
            SpawnItem(coinPoolTag, spawnPosition);
        }
    }

    private void SpawnItem(string poolTag, Vector3 position)
    {
        if (SimpleObjectPool.Instance != null)
        {
            GameObject obj = SimpleObjectPool.Instance.SpawnFromPool(poolTag, position, Quaternion.identity, transform);
            if (obj != null)
            {
                activeSpawnedObjects.Add(obj);
            }
        }
    }

    public void CleanUp()
    {
        foreach (GameObject obj in activeSpawnedObjects)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }
        activeSpawnedObjects.Clear();
    }

    private void OnDestroy()
    {
        CleanUp();
    }
}