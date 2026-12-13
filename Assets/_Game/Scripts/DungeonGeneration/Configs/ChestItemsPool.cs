using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ChestItemsPool", menuName = "Scriptable Objects/ChestItemsPool")]
public class ChestItemsPool : ScriptableObject
{
    [SerializeField] ItemProbabilityData[] itemProbabilityData;

    public GameObject GetItem()
    {
        if (itemProbabilityData == null || itemProbabilityData.Length == 0)
            return null;

        float totalWeight = 0f;

        foreach (ItemProbabilityData data in itemProbabilityData)
        {
            if (data != null && data.Item != null)
                totalWeight += Mathf.Max(0f, data.Probability);
        }

        if (totalWeight <= 0f)
            return null;

        float random = UnityEngine.Random.value * totalWeight;

        foreach (ItemProbabilityData data in itemProbabilityData)
        {
            if (data == null || data.Item == null)
                continue;

            float weight = Mathf.Max(0f, data.Probability);

            if (weight <= 0f)
                continue;

            random -= weight;

            if (random < 0f)
                return data.Item;
        }

        return null;
    }
}

[Serializable]
public class ItemProbabilityData
{
    [SerializeField] GameObject item;
    public GameObject Item => item;
    [SerializeField, Range(0f, 1f)] float probability;
    public float Probability => probability;
}
