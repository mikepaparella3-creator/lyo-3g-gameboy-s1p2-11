using UnityEngine;

public class EnemyMovementSystem : MonoBehaviour
{
    [Header("Réglages")]
    [SerializeField, Min(0.5f), InspectorName("Distance de détection")] float _detectionDistance = 7f;
    [SerializeField, Min(0.1f), InspectorName("Vitesse de déplacement")] float _moveSpeed = 1.8f;
    [SerializeField, Min(0.5f), InspectorName("Distance d'attaque")] float _attackDistance = 1.4f;

    public float DetectionDistance => _detectionDistance;
    public float AttackDistance => _attackDistance;
    public float MoveSpeed => _moveSpeed;

    public float GetDistanceToPlayer(Transform enemyTransform, Transform playerTransform)
    {
        return Vector3.Distance(enemyTransform.position, playerTransform.position);
    }

    public void LookAtPlayer(Transform enemyTransform, Transform playerTransform)
    {
        Vector3 direction = playerTransform.position - enemyTransform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            enemyTransform.rotation = Quaternion.Slerp(enemyTransform.rotation, targetRotation, 12f * Time.deltaTime);
        }
    }

    public void MoveToPlayer(Transform enemyTransform, Transform playerTransform)
    {
        Vector3 destination = playerTransform.position;
        destination.y = enemyTransform.position.y;

        enemyTransform.position = Vector3.MoveTowards(
            enemyTransform.position,
            destination,
            _moveSpeed * Time.deltaTime);
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, _detectionDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _attackDistance);
    }
}
