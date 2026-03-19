using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public GameObject enemyPrefab;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (enemyPrefab != null)
            {
                Instantiate(enemyPrefab, transform.position, Quaternion.identity);
                Debug.Log("Spawned new Enemy at: " + transform.position);
            }
            else
            {
                Debug.LogWarning("Enemy Prefab is unassigned in EnemySpawner!");
            }
        }
    }
}
