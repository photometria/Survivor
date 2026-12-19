using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 12f;

    private EnemyChase target;

    public void Initialize(EnemyChase enemy)
    {
        target = enemy;
    }

    private void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 targetPosition = target.transform.position;
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if ((targetPosition - transform.position).sqrMagnitude <= 0.01f)
        {
            Destroy(target.gameObject);
            Destroy(gameObject);
        }
    }
}