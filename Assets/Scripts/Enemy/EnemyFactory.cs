using UnityEngine;
using System.Collections;

public class EnemyFactory : MonoBehaviour
{
    [SerializeField] private GameObject enemy;
    [SerializeField] private float enemyPerRow = 6f;
    [SerializeField] private float enemySpacing = 1f;
    private float height = 0f;
    [SerializeField] Transform spawnLocation;

    public void SpawnEnemies(float spawnHeight)
    {
        height = -spawnHeight;
        
        spawnLocation.localPosition = new Vector3(0f, height, 0f);

        for(int i = 0; i < enemyPerRow/2; i++)
        {
            Instantiate(enemy, spawnLocation.position, spawnLocation.rotation);
            spawnLocation.localPosition = spawnLocation.localPosition - new Vector3(enemySpacing, 0f, 0f);
        }

        spawnLocation.localPosition = new Vector3(enemySpacing, height, 0f);

        for(int i = 0; i < (enemyPerRow/2) - 1; i++)
        {
            Instantiate(enemy, spawnLocation.position, spawnLocation.rotation);
            spawnLocation.localPosition = spawnLocation.localPosition + new Vector3(enemySpacing, 0f, 0f);
        }
    }
}
