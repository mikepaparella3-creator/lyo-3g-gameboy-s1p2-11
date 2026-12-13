using UnityEngine;

[DisallowMultipleComponent]
public class WeaponPickup : Interactable
{
    [SerializeField] WeaponDefinition _weapon;
    [SerializeField] Transform _visualRoot;

    public override void Interact()
    {
        PlayerEquipmentSystem equipment = FindFirstObjectByType<PlayerEquipmentSystem>();
        if (equipment == null || _weapon == null)
        {
            return;
        }

        WeaponDefinition previousWeapon = equipment.ReplaceWeapon(_weapon);
        if (previousWeapon == null)
        {
            Destroy(gameObject);
            return;
        }

        _weapon = previousWeapon;
        RefreshRuntimeVisual();
    }

    void RefreshRuntimeVisual()
    {
        if (_visualRoot == null)
        {
            return;
        }

        for (int index = _visualRoot.childCount - 1; index >= 0; index--)
        {
            Destroy(_visualRoot.GetChild(index).gameObject);
        }

        if (_weapon != null && _weapon.EquippedVisualPrefab != null)
        {
            GameObject visual = Instantiate(_weapon.EquippedVisualPrefab, _visualRoot);
            visual.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }
    }
}
