using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField, Min(0f)] private float contactDistance = 0.4f;

    private PlayerHealth playerHealth;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void Start()
    {
        if (target != null)
            playerHealth = target.GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (target == null || (playerHealth != null && playerHealth.IsDead))
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        float distanceSquared = (target.position - transform.position).sqrMagnitude;

        if (playerHealth != null && distanceSquared <= contactDistance * contactDistance)
            playerHealth.TakeHit();
    }
}