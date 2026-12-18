using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private float cooldown = 0.25f;
    [SerializeField] private Transform spawnLocation;
    private bool onCooldown = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !onCooldown)
        {
            Shoot();
            onCooldown = true;
            Invoke(nameof(ResetCooldown), cooldown);
        }
    }

    private void Shoot()
    {
        ProjectilePool.Instance.SpawnProjectile(spawnLocation.position, true);
    }

    private void ResetCooldown()
    {
        onCooldown = false;
    }
}
