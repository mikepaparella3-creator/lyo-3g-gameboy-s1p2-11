using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DefaultExecutionOrder(1000)]
public class PlayerEquipmentSystem : MonoBehaviour
{
    [Header("Équipement de départ")]
    [SerializeField] WeaponDefinition _meleeWeapon;
    [SerializeField] WeaponDefinition _rangedWeapon;
    [SerializeField] WeaponType _activeType = WeaponType.Melee;

    [Header("Armes attachées aux mains")]
    [SerializeField] GameObject _swordObject;
    [SerializeField] GameObject _bowObject;

    [Header("Références")]
    [SerializeField] PlayerHealthSystem _healthSystem;
    [SerializeField] PlayerAnimationSystem _animationSystem;
    [SerializeField] Transform _projectileOrigin;
    [SerializeField] Text _equipmentText;

    [Header("Munitions de l'arc")]
    [SerializeField, Min(1)] int _maximumArrows = 30;
    [SerializeField, Min(0)] int _startingArrows = 12;

    [Header("Potions")]
    [SerializeField, Min(1)] int _maximumPotions = 3;
    [SerializeField, Min(1)] int _healPerPotion = 35;
    [SerializeField, Min(0)] int _startingPotions = 1;

    [Header("Effets des potions")]
    [SerializeField, Min(1f)] float _speedPotionMultiplier = 1.5f;
    [SerializeField, Min(0.1f)] float _speedPotionDuration = 8f;
    [SerializeField, Min(1f)] float _strengthPotionMultiplier = 1.5f;
    [SerializeField, Min(0.1f)] float _strengthPotionDuration = 8f;

    PlayerBrain _playerBrain;
    PlayerMovementSystem _movementSystem;
    PlayerAttackSystem _attackSystem;
    int _arrows;
    int _healPotions;
    int _speedPotions;
    int _strengthPotions;
    float _speedPotionTimer;
    float _strengthPotionTimer;

    public WeaponDefinition ActiveWeapon => _activeType == WeaponType.Melee ? _meleeWeapon : _rangedWeapon;
    public Transform ProjectileOrigin => _projectileOrigin;
    public int ArrowCount => _arrows;
    public int MaximumArrows => _maximumArrows;
    public bool HasArrows => _arrows > 0;

    void Awake()
    {
        _playerBrain = GetComponent<PlayerBrain>();
        if (_playerBrain == null) _playerBrain = transform.root.GetComponentInChildren<PlayerBrain>(true);
        if (_healthSystem == null) _healthSystem = transform.root.GetComponentInChildren<PlayerHealthSystem>(true);
        _arrows = Mathf.Clamp(_startingArrows, 0, _maximumArrows);
        _healPotions = Mathf.Clamp(_startingPotions, 0, _maximumPotions);
        if (_animationSystem == null) _animationSystem = transform.root.GetComponentInChildren<PlayerAnimationSystem>(true);
        _attackSystem = transform.root.GetComponentInChildren<PlayerAttackSystem>(true);
        _movementSystem = transform.root.GetComponentInChildren<PlayerMovementSystem>(true);
    }

    void Start()
    {
        Equip(_activeType);
    }

    void Update()
    {
        if (_playerBrain != null && _playerBrain.GameplayLocked)
        {
            return;
        }

        UpdatePotionEffects();

        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;

        bool canChangeWeapon = _attackSystem == null || !_attackSystem.IsAttacking;
        if (canChangeWeapon && ((keyboard != null && keyboard.digit1Key.wasPressedThisFrame) ||
            (gamepad != null && gamepad.dpad.left.wasPressedThisFrame)))
        {
            Equip(WeaponType.Melee);
        }

        if (canChangeWeapon && ((keyboard != null && keyboard.digit2Key.wasPressedThisFrame) ||
            (gamepad != null && gamepad.dpad.right.wasPressedThisFrame)))
        {
            Equip(WeaponType.Ranged);
        }

        if ((keyboard != null && keyboard.hKey.wasPressedThisFrame) ||
            (gamepad != null && gamepad.dpad.up.wasPressedThisFrame))
        {
            UsePotion(PotionType.Heal);
        }

        if (keyboard != null && keyboard.jKey.wasPressedThisFrame)
        {
            UsePotion(PotionType.Speed);
        }

        if (keyboard != null && keyboard.kKey.wasPressedThisFrame)
        {
            UsePotion(PotionType.Strength);
        }
    }


    public void Equip(WeaponType type)
    {
        WeaponDefinition requested = type == WeaponType.Melee ? _meleeWeapon : _rangedWeapon;

        if (requested == null)
            return;

        _activeType = type;

        RefreshAttachedWeapons();
        RefreshHud();

        _animationSystem?.SetWeapon(type == WeaponType.Melee,type == WeaponType.Ranged);
    }


    public WeaponDefinition ReplaceWeapon(WeaponDefinition newWeapon)
    {
        if (newWeapon == null)
        {
            return null;
        }

        WeaponDefinition previous;
        if (newWeapon.Type == WeaponType.Melee)
        {
            previous = _meleeWeapon;
            _meleeWeapon = newWeapon;
        }
        else
        {
            previous = _rangedWeapon;
            _rangedWeapon = newWeapon;
        }

        Equip(newWeapon.Type);
        return previous;
    }

    public bool TryAddArrows(int amount)
    {
        if (amount <= 0 || _arrows >= _maximumArrows)
        {
            return false;
        }

        _arrows = Mathf.Min(_maximumArrows, _arrows + amount);
        RefreshHud();
        return true;
    }

    public bool TryConsumeArrow()
    {
        if (_arrows <= 0)
        {
            return false;
        }

        _arrows--;
        RefreshHud();
        return true;
    }

    public bool TryAddPotions(int amount)
    {
        return TryAddPotions(PotionType.Heal, amount);
    }

    public bool TryAddPotions(PotionType type, int amount)
    {
        int currentAmount = GetPotionCount(type);
        if (amount <= 0 || currentAmount >= _maximumPotions)
        {
            return false;
        }

        SetPotionCount(type, Mathf.Min(_maximumPotions, currentAmount + amount));
        RefreshHud();
        return true;
    }

    public bool UsePotion()
    {
        return UsePotion(PotionType.Heal);
    }

    public bool UsePotion(PotionType type)
    {
        int currentAmount = GetPotionCount(type);
        if (currentAmount <= 0)
        {
            return false;
        }

        bool used = type switch
        {
            PotionType.Heal => TryUseHealPotion(),
            PotionType.Speed => TryUseSpeedPotion(),
            PotionType.Strength => TryUseStrengthPotion(),
            _ => false
        };

        if (!used)
            return false;

        SetPotionCount(type, currentAmount - 1);
        RefreshHud();
        return true;
    }

    bool TryUseHealPotion()
    {
        if (_healthSystem == null || _healthSystem.IsDead || _healthSystem.Health >= _healthSystem.MaxHealth)
            return false;

        _healthSystem.Heal(_healPerPotion);
        return true;
    }

    bool TryUseSpeedPotion()
    {
        if (_movementSystem == null)
            return false;

        _speedPotionTimer = _speedPotionDuration;
        _movementSystem.SpeedMultiplier = _speedPotionMultiplier;
        return true;
    }

    bool TryUseStrengthPotion()
    {
        if (_attackSystem == null)
            return false;

        _strengthPotionTimer = _strengthPotionDuration;
        _attackSystem.DamageMultiplier = _strengthPotionMultiplier;
        return true;
    }

    void UpdatePotionEffects()
    {
        bool effectEnded = false;

        if (_speedPotionTimer > 0f)
        {
            _speedPotionTimer = Mathf.Max(0f, _speedPotionTimer - Time.deltaTime);
            if (_speedPotionTimer <= 0f && _movementSystem != null)
            {
                _movementSystem.SpeedMultiplier = 1f;
                effectEnded = true;
            }
        }

        if (_strengthPotionTimer > 0f)
        {
            _strengthPotionTimer = Mathf.Max(0f, _strengthPotionTimer - Time.deltaTime);
            if (_strengthPotionTimer <= 0f && _attackSystem != null)
            {
                _attackSystem.DamageMultiplier = 1f;
                effectEnded = true;
            }
        }

        if (_speedPotionTimer > 0f || _strengthPotionTimer > 0f || effectEnded)
            RefreshHud();
    }

    void OnDisable()
    {
        _speedPotionTimer = 0f;
        _strengthPotionTimer = 0f;

        if (_movementSystem != null)
            _movementSystem.SpeedMultiplier = 1f;

        if (_attackSystem != null)
            _attackSystem.DamageMultiplier = 1f;
    }

    int GetPotionCount(PotionType type)
    {
        return type switch
        {
            PotionType.Speed => _speedPotions,
            PotionType.Strength => _strengthPotions,
            _ => _healPotions
        };
    }

    void SetPotionCount(PotionType type, int amount)
    {
        switch (type)
        {
            case PotionType.Speed:
                _speedPotions = amount;
                break;
            case PotionType.Strength:
                _strengthPotions = amount;
                break;
            default:
                _healPotions = amount;
                break;
        }
    }

    void RefreshHud()
    {
        if (_equipmentText == null)
        {
            return;
        }

        WeaponDefinition weapon = ActiveWeapon;
        string weaponName = weapon != null ? weapon.DisplayName : "Aucune arme";
        string weaponColor = weapon != null ? ColorUtility.ToHtmlStringRGB(weapon.UiColor) : "FFFFFF";
        
        string speedStatus = _speedPotionTimer > 0f ? $"J Vitesse {_speedPotions}/{_maximumPotions}  <color=#58D8FF>ACTIVE {_speedPotionTimer:0}s</color>"
                                                    : $"J Vitesse {_speedPotions}/{_maximumPotions}";
        
        string strengthStatus = _strengthPotionTimer > 0f ? $"K Force {_strengthPotions}/{_maximumPotions}  <color=#FFB347>ACTIVE {_strengthPotionTimer:0}s</color>"
                                                          : $"K Force {_strengthPotions}/{_maximumPotions}";

        _equipmentText.text = $"{(_activeType == WeaponType.Melee ? "1" : "2")}  <color=#{weaponColor}>{weaponName}</color>   |   Flèches {_arrows}/{_maximumArrows}\n" +
                              $"H Soin {_healPotions}/{_maximumPotions}   •   {speedStatus}   •   {strengthStatus}";
        
        _equipmentText.color = Color.white;
    }

    void RefreshAttachedWeapons()
    {
        if (_swordObject != null)
            _swordObject.SetActive(_activeType == WeaponType.Melee);

        if (_bowObject != null)
            _bowObject.SetActive(_activeType == WeaponType.Ranged);
    }
}
