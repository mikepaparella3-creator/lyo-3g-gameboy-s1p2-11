using UnityEngine;

public enum EnemyBehavior
{
    Melee = 0,
    Ranged = 1,
    Hybrid = 2
}

[RequireComponent(typeof(Collider))]
[DisallowMultipleComponent]
public class EnemyBrain : MonoBehaviour, IDamageable
{
    [Header("Références de scène facultatives")]
    [SerializeField, InspectorName("Joueur à attaquer")] PlayerBrain _player;
    //[SerializeField, InspectorName("Système de l'objectif")] ObjectiveSystem _objectiveSystem;

    [Header("Systèmes de l'ennemi")]
    [SerializeField, InspectorName("Système de déplacement")] EnemyMovementSystem _movementSystem;
    [SerializeField, InspectorName("Système d'attaque")] EnemyAttackSystem _attackSystem;
    [SerializeField, InspectorName("Système de vie")] EnemyHealthSystem _healthSystem;
    [SerializeField] EnemyAnimationSystem _animation;

    [Header("Type d'ennemi")]
    [SerializeField, InspectorName("Comportement")] EnemyBehavior _behavior;

    public bool IsDead => _healthSystem == null || _healthSystem.IsDead;
    public EnemyBehavior Behavior => _behavior;

    void Awake()
    {
        _player ??= PlayerTargetRegistry.CurrentPlayer;
        _player ??= FindFirstObjectByType<PlayerBrain>();
        //_objectiveSystem ??= FindFirstObjectByType<ObjectiveSystem>();
        _healthSystem?.Initialize();
        _attackSystem?.Initialize();
    }

    void OnEnable()
    {
        PlayerTargetRegistry.PlayerChanged += SetPlayerTarget;

        if (_player == null)
            SetPlayerTarget(PlayerTargetRegistry.CurrentPlayer);
    }

    void OnDisable()
    {
        PlayerTargetRegistry.PlayerChanged -= SetPlayerTarget;
    }

    public void SetPlayerTarget(PlayerBrain player)
    {
        _player = player;
    }

    void Update()
    {
        _attackSystem?.UpdateSystem();

        if (_healthSystem == null || _movementSystem == null || _attackSystem == null)
        {
            return;
        }

        if (_healthSystem.IsDead || _player == null || _player.IsDead )//|| (_objectiveSystem != null && _objectiveSystem.IsFinished))
        {
            _animation?.SetMoving(false);
            return;
        }

        float distanceToPlayer = _movementSystem.GetDistanceToPlayer(transform, _player.transform);
        bool inCombat = distanceToPlayer <= _movementSystem.DetectionDistance;
        _animation?.SetCombat(inCombat);

        if (!inCombat)
        {
            _animation?.SetMoving(false);
            return;
        }

        _movementSystem.LookAtPlayer(transform, _player.transform);

        switch (_behavior)
        {
            case EnemyBehavior.Melee:
                UpdateMeleeEnemy(distanceToPlayer);
                break;
            case EnemyBehavior.Ranged:
                UpdateRangedEnemy();
                break;
            case EnemyBehavior.Hybrid:
                UpdateHybridEnemy(distanceToPlayer);
                break;
        }
    }

    public void TakeDamage(int damage)
    {
        TakeDamage(new DamageInfo(damage, null, transform.position, ElementType.None));
    }

    public void TakeDamage(DamageInfo damage)
    {
        if (_healthSystem == null)
        {
            return;
        }

        bool enemyHasJustDied = _healthSystem.TakeDamage(damage);
        if (!enemyHasJustDied)
        {
            return;
        }

        _attackSystem?.StopSystem();
        _animation?.SetMoving(false);
        //_objectiveSystem?.EnemyDefeated();
    }

    void UpdateMeleeEnemy(float distanceToPlayer)
    {
        bool shouldMove = distanceToPlayer > _movementSystem.AttackDistance;
        _animation?.SetMoving(shouldMove);

        if (shouldMove)
        {
            _movementSystem.MoveToPlayer(transform, _player.transform);
            return;
        }

        _attackSystem.TryMeleeAttack(_player);
    }

    void UpdateRangedEnemy()
    {
        _animation?.SetMoving(false);
        _attackSystem.TryRangedAttack(transform, _player);
    }

    void UpdateHybridEnemy(float distanceToPlayer)
    {
        _animation?.SetMoving(false);

        if (distanceToPlayer <= _movementSystem.AttackDistance)
        {
            _attackSystem.TryMeleeAttack(_player);
        }
        else
        {
            _attackSystem.TryRangedAttack(transform, _player);
        }
    }
}
