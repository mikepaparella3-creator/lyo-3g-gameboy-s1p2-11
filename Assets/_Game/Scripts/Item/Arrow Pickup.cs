using UnityEngine;

public sealed class ArrowPickup : Interactable
{
    [SerializeField, Min(1)] int _amount = 1;

    public void Configure(int amount)
    {
        _amount = Mathf.Max(1, amount);
    }

    public override void Interact()
    {
        PlayerEquipmentSystem equipment = FindFirstObjectByType<PlayerEquipmentSystem>();
        if (equipment != null && equipment.TryAddArrows(_amount))
        {
            Destroy(gameObject);
        }
    }
}
