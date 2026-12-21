using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyChase enemyPrefab;
    [SerializeField] private PlayerHealth player;
    [SerializeField] private Transform[] spawnPoints;

    [SerializeField, Min(0.1f)] private float startingInterval = 2f;
    [SerializeField, Min(0.1f)] private float fastestInterval = 0.5f;
    [SerializeField, Min(1f)] private float rampDuration = 60f;

    private float elapsedTime;
    private float timeUntilSpawn;

    private void Update()
    {
        if (player == null || player.IsDead || enemyPrefab == null ||
            spawnPoints == null || spawnPoints.Length == 0)
            return;

        elapsedTime += Time.deltaTime;
        timeUntilSpawn -= Time.deltaTime;

        if (timeUntilSpawn > 0f)
            return;

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        EnemyChase enemy = Instantiate(
            enemyPrefab,
            spawnPoint.position,
            Quaternion.identity
        );
        enemy.SetTarget(player.transform);

        float progress = Mathf.Clamp01(elapsedTime / rampDuration);
        timeUntilSpawn = Mathf.Lerp(startingInterval, fastestInterval, progress);
    }
}