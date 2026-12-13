using UnityEngine;

public enum PotionType
{
    Heal,
    Speed,
    Strength
}

public class PotionPickup : Interactable
{
    [SerializeField] PotionType _type = PotionType.Heal;
    [SerializeField, Min(1)] int _amount = 1;

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int ColorId = Shader.PropertyToID("_Color");

    public PotionType Type => _type;

    void Awake()
    {
        ApplyVisualTint();
    }

    void OnValidate()
    {
        ApplyVisualTint();
    }

    public override void Interact()
    {
        PlayerEquipmentSystem equipment = FindFirstObjectByType<PlayerEquipmentSystem>();
        if (equipment != null && equipment.TryAddPotions(_type, _amount))
        {
            Destroy(gameObject);
        }
    }

    void ApplyVisualTint()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        MaterialPropertyBlock properties = new MaterialPropertyBlock();

        foreach (Renderer renderer in renderers)
        {
            Material[] materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
            {
                Material material = materials[i];
                if (material == null)
                    continue;

                string materialName = material.name.ToLowerInvariant();
                if (materialName.Contains("cork"))
                    continue;

                properties.Clear();

                Color tint = GetTint(_type);
                if (materialName.Contains("glass"))
                    tint = Color.Lerp(tint, Color.white, 0.35f);
                else if (materialName.Contains("gem"))
                    tint = Color.Lerp(tint, Color.white, 0.15f);

                properties.SetColor(BaseColorId, tint);
                properties.SetColor(ColorId, tint);
                renderer.SetPropertyBlock(properties, i);
            }
        }
    }

    static Color GetTint(PotionType type)
    {
        return type switch
        {
            PotionType.Speed => new Color(0.1f, 0.65f, 1f, 1f),
            PotionType.Strength => new Color(1f, 0.35f, 0.05f, 1f),
            _ => Color.red
        };
    }
}
