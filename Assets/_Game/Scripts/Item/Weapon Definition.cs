using UnityEngine;

public enum WeaponType
{
    Melee,
    Ranged
}

[CreateAssetMenu(menuName = "Combat/Weapon", fileName = "Weapon_")]
public class WeaponDefinition : ScriptableObject
{
    [Header("Identité")]
    [SerializeField] string _displayName = "Nouvelle arme";
    [SerializeField] WeaponType _weaponType;
    [SerializeField] ElementType _element;

    [Header("Combat")]
    [SerializeField, Min(1)] int _damage = 10;
    [SerializeField, Min(0.05f)] float _cooldown = 0.5f;
    [SerializeField, Min(0.05f)] float _actionDuration = 0.35f;
    [SerializeField, Min(0.1f)] float _range = 1.4f;
    [SerializeField, Min(0.05f)] float _hitRadius = 0.8f;
    [SerializeField, Min(0.1f)] float _projectileSpeed = 12f;

    [Header("Présentation")]
    [SerializeField] GameObject _equippedVisualPrefab;
    [SerializeField] Projectile _projectilePrefab;
    [SerializeField] string _animationTrigger;
    [SerializeField] Color _uiColor = Color.white;

    public string DisplayName => _displayName;
    public WeaponType Type => _weaponType;
    public ElementType Element => _element;
    public int Damage => _damage;
    public float Cooldown => _cooldown;
    public float ActionDuration => _actionDuration;
    public float Range => _range;
    public float HitRadius => _hitRadius;
    public float ProjectileSpeed => _projectileSpeed;
    public GameObject EquippedVisualPrefab => _equippedVisualPrefab;
    public Projectile ProjectilePrefab => _projectilePrefab;
    public string AnimationTrigger => _animationTrigger;
    public Color UiColor => _uiColor;

}

