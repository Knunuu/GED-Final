using UnityEngine;
using System.Collections;

public class ShootingEnemy : Enemy
{
    private float shootInterval = 5f;
    [SerializeField] Transform spawnLocation;

    public override void Start()
    {
        base.Start();

        StartCoroutine(Shoot());
    }

    private IEnumerator Shoot()
    {
        while(true)
        {
            yield return new WaitForSeconds(shootInterval);

            ProjectilePool.Instance.SpawnProjectile(spawnLocation.position, false);
        }
    }
}
