using System;
using UnityEngine;
using UnityEngine.UI;
public class PlayerHealthSystem : MonoBehaviour
{
    [Header("Interface")]
    [SerializeField, InspectorName("Barre de vie")] Slider _healthBar;
    [SerializeField, InspectorName("Texte de vie")] Text _healthText;
    [SerializeField, InspectorName("Texte de l'objectif")] Text _objectiveText;

    [Header("Réglage")]
    [SerializeField, Min(1), InspectorName("Vie maximum")] int _maxHealth = 100;
    [SerializeField, Min(0f), InspectorName("Invulnérabilité après un coup")] float _invulnerabilityDuration = 0.2f;

    int _currentHealth;
    float _invulnerabilityTimer;
    bool _initialized;
    bool _deathNotified;

    public int Health => _currentHealth;
    public int MaxHealth => _maxHealth;
    public bool IsDead => _initialized && _currentHealth <= 0;
    public event Action Died;

    void Awake()
    {
        Initialize();
    }

    void Update()
    {
        _invulnerabilityTimer = Mathf.Max(0f, _invulnerabilityTimer - Time.deltaTime);
    }

    public void Initialize()
    {
        if (_initialized)
        {
            RefreshInterface();
            return;
        }

        _initialized = true;
        _currentHealth = _maxHealth;
        _deathNotified = false;
        RefreshInterface();
    }

    public void TakeDamage(int damage)
    {
        if (!_initialized)
        {
            Initialize();
        }

        if (damage <= 0 || IsDead || _invulnerabilityTimer > 0f)
        {
            return;
        }

        _currentHealth = Mathf.Max(0, _currentHealth - damage);
        _invulnerabilityTimer = _invulnerabilityDuration;
        RefreshInterface();

        if (IsDead)
        {
            if (_objectiveText != null)
            {
                _objectiveText.text = "VOUS AVEZ PERDU";
            }

            if (!_deathNotified)
            {
                _deathNotified = true;
                Died?.Invoke();
            }
        }
    }

    public void Heal(int amount)
    {
        if (!_initialized)
        {
            Initialize();
        }

        if (amount <= 0 || IsDead || _currentHealth >= _maxHealth)
        {
            return;
        }

        _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
        RefreshInterface();
    }

    public void Configure(Slider healthBar, Text healthText, Text objectiveText, int maximumHealth)
    {
        _healthBar = healthBar;
        _healthText = healthText;
        _objectiveText = objectiveText;
        _maxHealth = Mathf.Max(1, maximumHealth);
        _initialized = false;
    }

    void RefreshInterface()
    {
        if (_healthBar != null)
        {
            _healthBar.minValue = 0f;
            _healthBar.maxValue = _maxHealth;
            _healthBar.value = _currentHealth;
        }

        if (_healthText != null)
        {
            _healthText.text = _currentHealth + " / " + _maxHealth;
        }

    }
}
