using System.Collections;
using UnityEngine;

public class EnemyAttackSystem : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] Projectile _projectilePrefab;
    [SerializeField] Transform _projectileOrigin;
    [SerializeField] EnemyAnimationSystem _animation;

    [Header("Réglages")]
    [SerializeField, Min(0.1f), InspectorName("Temps entre deux attaques")] float _secondsBetweenAttacks = 1.5f;
    [SerializeField, Min(1), InspectorName("Dégâts infligés")] int _damage = 10;
    [SerializeField, Min(0.1f)] float _projectileSpeed = 9f;
    [SerializeField, Min(0f)] float _rangedReleaseDelay = 0.45f;
    [SerializeField] ElementType _element;

    float _attackTimer;
    Coroutine _rangedAttackRoutine;

    public void Initialize()
    {
        _animation ??= transform.root.GetComponentInChildren<EnemyAnimationSystem>(true);
        _projectileOrigin ??= transform;
    }

    public void UpdateSystem()
    {
        _attackTimer = Mathf.Max(0f, _attackTimer - Time.deltaTime);
    }

    public void TryMeleeAttack(PlayerBrain player)
    {
        if (_attackTimer > 0f || player == null || player.IsDead)
        {
            return;
        }

        _animation?.PlayAttack();
        player.TakeDamage(_damage, _element);
        _attackTimer = _secondsBetweenAttacks;
    }

    public void TryRangedAttack(Transform enemyTransform, PlayerBrain player)
    {
        if (_attackTimer > 0f || _rangedAttackRoutine != null ||
            enemyTransform == null || player == null || player.IsDead)
        {
            return;
        }

        _animation?.PlayAttack();
        _attackTimer = _secondsBetweenAttacks;

        _rangedAttackRoutine = StartCoroutine(
            ReleaseRangedProjectile(enemyTransform, player));
    }

    IEnumerator ReleaseRangedProjectile(Transform enemyTransform, PlayerBrain player)
    {
        if (_rangedReleaseDelay > 0f)
            yield return new WaitForSeconds(_rangedReleaseDelay);
        else
            yield return null;

        if (enemyTransform == null || player == null || player.IsDead)
        {
            _rangedAttackRoutine = null;
            yield break;
        }

        Vector3 start = _projectileOrigin != null
            ? _projectileOrigin.position
            : enemyTransform.position + Vector3.up * 0.8f;
        Vector3 end = GetTargetPoint(player);

        if (_projectilePrefab != null)
        {
            Vector3 direction = (end - start).normalized;
            Projectile projectile = Instantiate(_projectilePrefab, start, Quaternion.LookRotation(direction, Vector3.up));
            projectile.Launch(direction, _damage, enemyTransform.gameObject, _element, _projectileSpeed);
        }
        else
        {
            player.TakeDamage(_damage, _element);
        }

        _rangedAttackRoutine = null;
    }

    public void StopSystem()
    {
        if (_rangedAttackRoutine != null)
        {
            StopCoroutine(_rangedAttackRoutine);
            _rangedAttackRoutine = null;
        }
    }

    void OnDisable()
    {
        StopSystem();
    }

    static Vector3 GetTargetPoint(PlayerBrain player)
    {
        Collider targetCollider = player.GetComponentInChildren<Collider>();
        return targetCollider != null
            ? targetCollider.bounds.center
            : player.transform.position + Vector3.up * 0.8f;
    }
}
