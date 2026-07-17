using System.Collections.Generic;
using UnityEngine;

public class RoadGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private GameObject roadTilePrefab;

    [Header("Generation Settings")]
    [SerializeField] private int initialTilesToSpawn = 6;
    [SerializeField] private float tileLength = 30f; // Length of each road tile on the Z axis
    [SerializeField] private float spawnBuffer = 45f; // Distance behind player to trigger recycling

    private Queue<GameObject> activeTiles = new Queue<GameObject>();
    private float nextSpawnZ = 0f;

    private void Start()
    {
        if (playerTransform == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }

        // Spawn the first batch of road tiles
        for (int i = 0; i < initialTilesToSpawn; i++)
        {
            SpawnTile();
        }
    }

    private void Update()
    {
        if (playerTransform == null) return;

        // Check if the player has driven past the oldest tile
        float playerZ = playerTransform.position.z;
        float oldestTileZ = activeTiles.Peek().transform.position.z;

        // If the player is far enough ahead, recycle the oldest tile to the front
        if (playerZ - oldestTileZ > tileLength + spawnBuffer)
        {
            RecycleTile();
        }
    }

    private void SpawnTile()
    {
        // Instantiates a tile (runs only at the start)
        GameObject tile = Instantiate(roadTilePrefab, new Vector3(0, 0, nextSpawnZ), Quaternion.identity, transform);
        activeTiles.Enqueue(tile);
        nextSpawnZ += tileLength;
    }

    private void RecycleTile()
    {
        // Take the oldest tile from the back...
        GameObject oldestTile = activeTiles.Dequeue();

        // ...and teleport it right to the very front!
        oldestTile.transform.position = new Vector3(0, 0, nextSpawnZ);

        // Put it back in our list of active tiles
        activeTiles.Enqueue(oldestTile);
        nextSpawnZ += tileLength;

        // Tell this tile to clear its old coins and spawn fresh ones!
        if (oldestTile.TryGetComponent<TileDecorator>(out var decorator))
        {
            decorator.DecorateTile();
        }
    }
}