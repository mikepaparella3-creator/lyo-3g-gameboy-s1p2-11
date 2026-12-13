using System.Collections.Generic;
using UnityEngine;
public class PlayerAttackSystem : MonoBehaviour
{
    [Header("Références existantes")]
    [SerializeField, InspectorName("Joueur")] Transform _playerTransform;

    [Header("Équipement et animation")]
    [SerializeField] PlayerEquipmentSystem _equipment;
    [SerializeField] PlayerAnimationSystem _animationSystem;
    [SerializeField] Transform _projectileOrigin;
    [SerializeField] LayerMask _damageMask = ~0;

    [Header("Valeurs de secours sans WeaponDefinition")]
    [SerializeField, Min(0.1f), InspectorName("Temps entre deux attaques")] float _attackDelay = 0.48f;
    [SerializeField, Min(1), InspectorName("Dégâts de l'épée")] int _attackDamage = 1;
    [SerializeField, Min(0.1f), InspectorName("Distance de l'attaque")] float _attackDistance = 1.25f;
    [SerializeField, Min(0.1f), InspectorName("Taille de l'attaque")] float _attackRadius = 1.05f;

    [Header("Avancée de l'attaque lourde")]
    [SerializeField, Min(0f)] float _heavyLungeSpeed = 0.4f;

    [Header("Impacts de l'attaque lourde")]
    [SerializeField] float[] _heavyHitDamageMultipliers = { 0.3f, 0.4f, 0.8f };

    float _attackTimer;
    float _attackDuration;
    float _cooldownTimer;
    bool _damageAlreadyApplied;
    bool _isHeavyAttack;
    bool _heavyAnimationStarted;
    int _heavyImpactMask;
    WeaponDefinition _weaponUsed;
    PlayerMovementSystem _movementSystem;
    float _damageMultiplier = 1f;

    public bool IsAttacking => _attackTimer > 0f ||
        (_animationSystem != null && _animationSystem.IsAttackAnimationPlaying);

    public bool IsHeavyAttacking => _isHeavyAttack;

    public float DamageMultiplier
    {
        get => _damageMultiplier;
        set => _damageMultiplier = Mathf.Max(0f, value);
    }

    public bool BlocksManualMovement => IsAttacking &&
        (_isHeavyAttack || GetCurrentWeaponType() == WeaponType.Ranged);

    void Awake()
    {
        Transform root = transform.root;
        if (_playerTransform == null) _playerTransform = root;
        if (_equipment == null) _equipment = root.GetComponentInChildren<PlayerEquipmentSystem>(true);
        if (_animationSystem == null) _animationSystem = root.GetComponentInChildren<PlayerAnimationSystem>(true);
        if (_movementSystem == null) _movementSystem = root.GetComponentInChildren<PlayerMovementSystem>(true);
        if (_projectileOrigin == null) _projectileOrigin = _playerTransform;
    }


    public void UpdateSystem()
    {
        float previousAttackTimer = _attackTimer;

        _attackTimer = Mathf.Max(
            0f,
            _attackTimer - Time.deltaTime
        );

        _cooldownTimer = Mathf.Max(
            0f,
            _cooldownTimer - Time.deltaTime
        );

        float impactTime = _attackDuration * 0.48f;

        if (previousAttackTimer > 0f &&
            _attackTimer <= impactTime &&
            !_isHeavyAttack &&
            !_damageAlreadyApplied)
        {
            if (GetCurrentWeaponType() == WeaponType.Ranged)
            {
                // Secours si l'événement de l'animation de l'arc n'a pas été reçu.
                RegisterRangedRelease();
            }
            else
            {
                _damageAlreadyApplied = true;
                Debug.Log("[ATTACK] Impact détecté !");
                ApplyAttack();
            }
        }

        UpdateHeavyLunge();
    }



    public void TryStartAttack(bool playerIsDodging,bool attackPressed, bool heavyAttackPressed = false)
    {
        if (playerIsDodging || IsAttacking || _cooldownTimer > 0f)
            return;

        bool heavyAttack = heavyAttackPressed;

        if (!attackPressed && !heavyAttack)
            return;

        _weaponUsed = _equipment != null
            ? _equipment.ActiveWeapon
            : null;

        WeaponType weaponType = _weaponUsed != null
            ? _weaponUsed.Type
            : WeaponType.Melee;

        if (weaponType == WeaponType.Ranged &&
            _equipment != null &&
            !_equipment.HasArrows)
        {
            return;
        }

        if (heavyAttack && weaponType != WeaponType.Melee)
            return;

        _isHeavyAttack = heavyAttack;
        _heavyAnimationStarted = false;
        _heavyImpactMask = 0;

        _attackDuration = _weaponUsed != null
            ? _weaponUsed.ActionDuration
            : 0.34f;

        if (heavyAttack)
            _attackDuration *= 1.5f;

        _attackTimer = _attackDuration;

        //Debug.Log($"[ATTACK START] Durée : {_attackDuration} | " + $"Timer : {_attackTimer}");

        _cooldownTimer = _weaponUsed != null
            ? _weaponUsed.Cooldown
            : _attackDelay;

        if (heavyAttack)
            _cooldownTimer *= 1.5f;

        _damageAlreadyApplied = false;

        string trigger = heavyAttack
            ? "HeavyAttack"
            : "Attack";

        _animationSystem?.TriggerAttack(weaponType, trigger);

        if (_isHeavyAttack && _movementSystem != null && _playerTransform != null)
        {
            _movementSystem.StartForwardLunge(
                _playerTransform.forward,
                _heavyLungeSpeed);
        }
    }

    void OnDisable()
    {
        _attackTimer = 0f;
        StopHeavyLunge();
    }

    void UpdateHeavyLunge()
    {
        if (!_isHeavyAttack)
            return;

        bool animationPlaying = _animationSystem != null &&
            _animationSystem.IsAttackAnimationPlaying;

        if (animationPlaying)
            _heavyAnimationStarted = true;

        bool animationFinished = _heavyAnimationStarted && !animationPlaying;
        bool animationUnavailable = !_heavyAnimationStarted && _attackTimer <= 0f;

        if (animationFinished || animationUnavailable)
            StopHeavyLunge();
    }

    void StopHeavyLunge()
    {
        _isHeavyAttack = false;
        _heavyAnimationStarted = false;
        _movementSystem?.CancelForcedMovement();
    }

    public void RegisterHeavyImpact(int impactIndex)
    {
        if (!_isHeavyAttack || impactIndex < 0 || impactIndex >= 3)
            return;

        int impactBit = 1 << impactIndex;
        if ((_heavyImpactMask & impactBit) != 0)
            return;

        _heavyImpactMask |= impactBit;

        float damageMultiplier = GetHeavyHitDamageMultiplier(impactIndex);
        Debug.Log($"[ATTAQUE LOURDE] Impact {impactIndex + 1}/3 ({damageMultiplier:P0})");
        ApplyAttack(damageMultiplier);
    }

    public void RegisterRangedRelease()
    {
        if (_damageAlreadyApplied ||
            _weaponUsed == null ||
            _weaponUsed.Type != WeaponType.Ranged)
        {
            return;
        }

        if (_equipment != null && !_equipment.TryConsumeArrow())
        {
            _damageAlreadyApplied = true;
            return;
        }

        _damageAlreadyApplied = true;
        FireProjectile();
    }

    float GetHeavyHitDamageMultiplier(int impactIndex)
    {
        if (_heavyHitDamageMultipliers != null &&
            impactIndex < _heavyHitDamageMultipliers.Length)
        {
            return Mathf.Max(0f, _heavyHitDamageMultipliers[impactIndex]);
        }

        return impactIndex switch
        {
            0 => 0.3f,
            1 => 0.4f,
            _ => 0.8f
        };
    }

    WeaponType GetCurrentWeaponType()
    {
        return _weaponUsed != null ? _weaponUsed.Type : WeaponType.Melee;
    }

    void ApplyAttack(float damageMultiplier = 1f)
    {
        Debug.Log("[ATTACK] ApplyAttack appelée !");

        WeaponType weaponType = _weaponUsed != null ? _weaponUsed.Type : WeaponType.Melee;

        if (weaponType == WeaponType.Ranged)
        {
            FireProjectile();
        }
        else
        {
            HitEnemies(damageMultiplier);
        }
    }


    void HitEnemies(float damageMultiplier)
    {
        Vector3 attackPosition = GetAttackPosition();

        float radius = _weaponUsed != null
            ? _weaponUsed.HitRadius
            : _attackRadius;

        int baseDamage = _weaponUsed != null
            ? _weaponUsed.Damage
            : _attackDamage;

        int damage = Mathf.Max(1, Mathf.RoundToInt(baseDamage * damageMultiplier * _damageMultiplier));

        ElementType element = _weaponUsed != null
            ? _weaponUsed.Element
            : ElementType.None;

        // Détection incluant temporairement les Triggers
        Collider[] colliders = Physics.OverlapSphere(
            attackPosition,
            radius,
            _damageMask,
            QueryTriggerInteraction.Collide
        );

        Debug.Log(
            $"[ATTACK] Colliders détectés : {colliders.Length}"
        );

        HashSet<int> damagedRoots = new HashSet<int>();

        foreach (Collider col in colliders)
        {
            Transform targetRoot = col.transform.root;

            if (targetRoot == _playerTransform.root)
                continue;

            if (!damagedRoots.Add(targetRoot.GetInstanceID()))
                continue;

            DamageInfo damageInfo = new DamageInfo(
                damage,
                _playerTransform.gameObject,
                col.ClosestPoint(attackPosition),
                element
            );

            bool success = DamageUtility.TryApply(
                col,
                damageInfo
            );

            Debug.Log(
                $"[ATTACK] Objet : {col.name} | " +
                $"Dégâts transmis : {success}"
            );
        }
    }


    void FireProjectile()
    {
        if (_weaponUsed == null || _weaponUsed.ProjectilePrefab == null)
        {
            FireFallbackRay();
            return;
        }

        Transform origin = GetProjectileOrigin();
        Vector3 attackDirection = GetAttackDirection(origin);
        Projectile projectile = Instantiate(
            _weaponUsed.ProjectilePrefab,
            origin.position + attackDirection * 0.18f,
            Quaternion.LookRotation(attackDirection, Vector3.up));
        int damage = Mathf.Max(1, Mathf.RoundToInt(_weaponUsed.Damage * _damageMultiplier));
        projectile.Launch(attackDirection, damage, _playerTransform.gameObject, _weaponUsed.Element, _weaponUsed.ProjectileSpeed);
    }

    void FireFallbackRay()
    {
        Transform origin = GetProjectileOrigin();
        float range = _weaponUsed != null ? _weaponUsed.Range : 10f;
        int baseDamage = _weaponUsed != null ? _weaponUsed.Damage : _attackDamage;
        int damage = Mathf.Max(1, Mathf.RoundToInt(baseDamage * _damageMultiplier));
        ElementType element = _weaponUsed != null ? _weaponUsed.Element : ElementType.None;
        Vector3 attackDirection = GetAttackDirection(origin);

        if (Physics.Raycast(origin.position, attackDirection, out RaycastHit hit, range, _damageMask, QueryTriggerInteraction.Ignore))
        {
            DamageUtility.TryApply(hit.collider, new DamageInfo(damage, _playerTransform.gameObject, hit.point, element));
        }
    }

    Vector3 GetAttackDirection(Transform fallbackOrigin)
    {
        if (_playerTransform != null && _playerTransform.forward.sqrMagnitude > 0.001f)
            return _playerTransform.forward.normalized;

        return fallbackOrigin != null ? fallbackOrigin.forward : Vector3.forward;
    }

    Transform GetProjectileOrigin()
    {
        if (_equipment != null && _equipment.ProjectileOrigin != null)
            return _equipment.ProjectileOrigin;
        return _projectileOrigin != null ? _projectileOrigin : _playerTransform;
    }

    Vector3 GetAttackPosition()
    {
        if (_playerTransform == null)
        {
            return transform.position;
        }

        float distance = _weaponUsed != null ? _weaponUsed.Range : _attackDistance;
        return _playerTransform.position + _playerTransform.forward * distance + Vector3.up * 0.55f;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(GetAttackPosition(), _weaponUsed != null ? _weaponUsed.HitRadius : _attackRadius);
    }
}
