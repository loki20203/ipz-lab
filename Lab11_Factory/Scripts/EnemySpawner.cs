using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyCatalog catalog;
    [SerializeField] private Transform spawnPoint;
    private int spawnedCount;

    public GameObject CreateEnemy(string type)
    {
        if (catalog != null && catalog.enemies != null)
        {
            foreach (EnemyCatalog.Entry entry in catalog.enemies)
            {
                if (entry == null || entry.type != type ||
                    entry.prefab == null) continue;
                Vector3 origin = spawnPoint != null ?
                    spawnPoint.position : transform.position;
                Vector3 pos = origin + Vector3.right * 2f * spawnedCount;
                GameObject enemy = Instantiate(entry.prefab, pos,
                    Quaternion.identity);
                spawnedCount++;
                Debug.Log("Spawned: " + type);
                return enemy;
            }
        }
        Debug.LogWarning("Unknown enemy type: " + type);
        return null;
    }

    public void SpawnByType(string type)
    {
        CreateEnemy(type);
    }
}
