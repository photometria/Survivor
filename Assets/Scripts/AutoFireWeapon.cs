using UnityEngine;

public class AutoFireWeapon : MonoBehaviour
{
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private float shotInterval = 0.5f;

    private float nextShotTime;

    private void Update()
    {
        if (Time.time < nextShotTime || projectilePrefab == null)
            return;

        nextShotTime = Time.time + shotInterval;

        EnemyChase target = FindNearestEnemy();
        if (target == null)
            return;

        Projectile projectile = Instantiate(
            projectilePrefab,
            transform.position,
            Quaternion.identity
        );

        projectile.Initialize(target);
    }

    private EnemyChase FindNearestEnemy()
    {
        EnemyChase nearestEnemy = null;
        float nearestDistanceSquared = float.PositiveInfinity;

        EnemyChase[] enemies = FindObjectsByType<EnemyChase>(
            FindObjectsSortMode.None
        );

        foreach (EnemyChase enemy in enemies)
        {
            float distanceSquared =
                (enemy.transform.position - transform.position).sqrMagnitude;

            if (distanceSquared < nearestDistanceSquared)
            {
                nearestEnemy = enemy;
                nearestDistanceSquared = distanceSquared;
            }
        }

        return nearestEnemy;
    }
}