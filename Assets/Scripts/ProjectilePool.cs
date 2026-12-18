using UnityEngine;

public class ProjectilePool : MonoBehaviour
{
    public static ProjectilePool Instance { get; private set; }
    [SerializeField] private GameObject progectilePrefab;
    private Projectile[] objectPool = new Projectile[40];

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        LoadObjectPool();
    }

    private void LoadObjectPool()
    {
        for (int i = 0; i < objectPool.Length; i++)
        {
            objectPool[i] = Instantiate(progectilePrefab, this.transform).GetComponent<Projectile>();
            objectPool[i].gameObject.SetActive(false);
        }
    }

    public void SpawnProjectile(Vector3 position, bool team)
    {
        for (int i = 0; i < objectPool.Length; i++)
        {
            if (!objectPool[i].gameObject.activeInHierarchy)
            {
                objectPool[i].transform.position = position;
                objectPool[i].gameObject.SetActive(true);

                objectPool[i].Initialize(team);
                return;
            }
        }
    }
}
