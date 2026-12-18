using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] EnemyFactory[] factories;
    private EnemyFactory currentFactory;

    private void Start()
    {
        StartRound();
    }

    private void StartRound()
    {
        RandomFactory();
        currentFactory.SpawnEnemies(0);
        RandomFactory();
        currentFactory.SpawnEnemies(1); //height for rows
        RandomFactory();
        currentFactory.SpawnEnemies(2);
    }

    private void RandomFactory()
    {
        currentFactory = factories[Random.Range(0, factories.Length)];
    }
}
