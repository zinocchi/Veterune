using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public GameObject enemyPrefab;   // Assign your enemy prefab here
    public int enemyCount = 10;      // Number of enemies to spawn
    public float spawnRadius = 0.5f; // Minimum distance between enemies

    [Header("Spawn Area")]
    public Vector2 spawnAreaMin;     // Bottom-left corner of the spawn area
    public Vector2 spawnAreaMax;     // Top-right corner of the spawn area

    void Start()
    {
        SpawnEnemies();
    }

    void SpawnEnemies()
    {
        int spawned = 0;
        int attempts = 0;
        int maxAttempts = enemyCount * 10; // Prevent infinite loops

        while (spawned < enemyCount && attempts < maxAttempts)
        {
            attempts++;

            // Random position inside spawn area
            float x = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
            float y = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
            Vector2 spawnPos = new Vector2(x, y);

            // Check for overlaps
            //if (!Physics2D.OverlapCircle(spawnPos, spawnRadius))
            //{
                Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
                spawned++;
            //}
        }

        if (spawned < enemyCount)
        {
            Debug.LogWarning("Could not spawn all enemies without overlapping.");
        }
    }   
}
