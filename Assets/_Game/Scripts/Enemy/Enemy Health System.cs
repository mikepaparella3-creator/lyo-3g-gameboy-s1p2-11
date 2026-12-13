using System.Collections;
using UnityEngine;

public class EnemyHealthSystem : MonoBehaviour
{
    [Header("Références")]
    [SerializeField, InspectorName("Collider de l'ennemi")] Collider _enemyCollider;
    [SerializeField, InspectorName("Visuel de l'ennemi")] GameObject _visual;
    [SerializeField, InspectorName("Zone de dégâts visible")] GameObject _damageZone;
    [SerializeField, InspectorName("Effet à la mort")] GameObject _deathEffect;
    [SerializeField] EnemyAnimationSystem _animation;

    [Header("Réglage")]
    [SerializeField, Min(1), InspectorName("Vie maximum")] int _maxHealth = 60;
    [SerializeField, Min(0.01f)] float _hitFeedbackDuration = 0.12f;
    [SerializeField, Min(0f)] float _deathVisualDelay = 0.8f;

    int _health;
    bool _dead;
    bool _initialized;
    Coroutine _hitRoutine;
    Vector3 _visualInitialScale;

    public bool IsDead => _dead;
    public int Health => _health;
    public int MaxHealth => _maxHealth;

    void Awake()
    {
        if (_enemyCollider == null)
        {
            _enemyCollider = GetComponent<Collider>();
        }

        if (_visual == null)
        {
            _visual = transform.childCount > 0 ? transform.GetChild(0).gameObject : gameObject;
        }

        if (_animation == null)
        {
            _animation = GetComponent<EnemyAnimationSystem>();
        }

        Initialize();
    }

    public void Initialize()
    {
        _health = _maxHealth;
        _dead = false;
        _initialized = true;

        if (_visual != null)
        {
            _visual.SetActive(true);
            _visualInitialScale = _visual.transform.localScale;
        }

        if (_deathEffect != null)
        {
            _deathEffect.SetActive(false);
        }
    }

    public bool TakeDamage(int damage)
    {
        return TakeDamage(new DamageInfo(damage, null, transform.position, ElementType.None));
    }

    public bool TakeDamage(DamageInfo damage)
    {
        if (!_initialized)
        {
            Initialize();
        }

        if (_dead || damage.Amount <= 0)
        {
            return false;
        }

        _health = Mathf.Max(0, _health - damage.Amount);

        _animation?.PlayHit();
        PlayHitFeedback();

        if (_health > 0)
        {
            return false;
        }

        Die();
        return true;
    }

    void PlayHitFeedback()
    {
        if (_visual == null || !isActiveAndEnabled)
        {
            return;
        }

        if (_hitRoutine != null)
        {
            StopCoroutine(_hitRoutine);
        }

        _hitRoutine = StartCoroutine(HitPulse());
    }

    IEnumerator HitPulse()
    {
        Transform visualTransform = _visual.transform;
        Vector3 startScale = _visualInitialScale == Vector3.zero ? visualTransform.localScale : _visualInitialScale;
        float elapsed = 0f;

        while (elapsed < _hitFeedbackDuration && visualTransform != null)
        {
            elapsed += Time.deltaTime;
            float pulse = Mathf.Sin(Mathf.Clamp01(elapsed / _hitFeedbackDuration) * Mathf.PI);
            visualTransform.localScale = startScale * (1f + pulse * 0.12f);
            yield return null;
        }

        if (visualTransform != null)
        {
            visualTransform.localScale = startScale;
        }

        _hitRoutine = null;
    }

    void Die()
    {
        _dead = true;

        foreach (Collider collider in GetComponentsInChildren<Collider>(true))
        {
            collider.enabled = false;
        }

        if (_enemyCollider != null)
        {
            _enemyCollider.enabled = false;
        }

        if (_damageZone != null)
        {
            _damageZone.SetActive(false);
        }

        if (_deathEffect != null)
        {
            _deathEffect.SetActive(true);
        }

        _animation?.PlayDeath();
        StartCoroutine(HideVisualAfterDeath());
    }

    IEnumerator HideVisualAfterDeath()
    {
        if (_deathVisualDelay > 0f)
        {
            yield return new WaitForSeconds(_deathVisualDelay);
        }

        if (_visual != null)
        {
            _visual.SetActive(false);
        }
    }
}
