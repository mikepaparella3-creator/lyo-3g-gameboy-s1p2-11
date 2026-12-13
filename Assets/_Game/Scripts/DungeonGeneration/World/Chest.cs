using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] ChestItemsPool chestItemsPool;
    [SerializeField] int minItemCount, maxItemCount;
    [SerializeField] Transform itemSpawnPos;
    [SerializeField] Animator animator;
    [SerializeField, Min(0f)] float dropFallbackDelay = 1.2f;
    [SerializeField, Min(0f)] float itemDropDistance = 0.8f;
    [SerializeField, Min(0f)] float itemSpacing = 0.9f;
    [SerializeField, Min(0f)] float groundProbeHeight = 1.5f;
    [SerializeField, Min(0f)] float groundProbeDistance = 4f;
    [SerializeField, Min(0f)] float groundClearance = 0.25f;
    [SerializeField] LayerMask groundMask = ~0;

    bool isOpen;
    bool itemsDropped;
    Vector3 dropDirection;
    Vector3 dropCenter;
    public bool IsOpen => isOpen;

    public bool Open()
    {
        return Open(transform.position + transform.forward);
    }

    public bool Open(Vector3 dropTargetPosition)
    {
        if (isOpen)
            return false;

        isOpen = true;
        Vector3 dropOrigin = itemSpawnPos != null
            ? itemSpawnPos.position
            : transform.position;
        dropCenter = dropTargetPosition;
        dropDirection = Vector3.ProjectOnPlane(
            dropTargetPosition - dropOrigin,
            Vector3.up);

        if (dropDirection.sqrMagnitude < 0.001f)
            dropDirection = Vector3.ProjectOnPlane(transform.forward, Vector3.up);

        dropDirection = dropDirection.sqrMagnitude > 0.001f
            ? dropDirection.normalized
            : Vector3.forward;

        if (animator != null)
        {
            animator.SetBool("IsOpen", true);

            if (dropFallbackDelay > 0f)
                Invoke(nameof(DropItems), dropFallbackDelay);
            else
                DropItems();
        }
        else
        {
            DropItems();
        }

        return true;
    }

    public void DropItems()
    {
        if (itemsDropped)
            return;

        itemsDropped = true;
        CancelInvoke(nameof(DropItems));

        if (chestItemsPool == null || itemSpawnPos == null)
        {
            Debug.LogWarning($"{name} : table de loot ou point d'apparition manquant.", this);
            return;
        }

        int count = GetCount();
        Vector3 sideDirection = Vector3.Cross(Vector3.up, dropDirection).normalized;

        for (int i = 0; i < count; i++)
        {
            GameObject item = chestItemsPool.GetItem();
            if (item == null)
            {
                Debug.LogWarning($"{name} : aucun objet valide dans la table de loot.", this);
                continue;
            }

            float centeredIndex = i - (count - 1) * 0.5f;
            Vector3 candidatePosition = dropCenter +
                dropDirection * itemDropDistance +
                sideDirection * (centeredIndex * itemSpacing);

            Vector3 spawnPosition = FindGroundPosition(candidatePosition);

            GameObject spawnedItem = Instantiate(
                item,
                spawnPosition,
                Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));

            Debug.Log(
                $"[COFFRE] {spawnedItem.name} déposé en {spawnPosition}.",
                spawnedItem);
        }
    }

    Vector3 FindGroundPosition(Vector3 candidatePosition)
    {
        Vector3 rayOrigin = candidatePosition + Vector3.up * groundProbeHeight;
        if (Physics.Raycast(
            rayOrigin,
            Vector3.down,
            out RaycastHit groundHit,
            groundProbeHeight + groundProbeDistance,
            groundMask,
            QueryTriggerInteraction.Ignore))
        {
            return groundHit.point + Vector3.up * groundClearance;
        }

        candidatePosition.y = dropCenter.y + groundClearance;
        return candidatePosition;
    }

    int GetCount()
    {
        int minimum = Mathf.Max(0, Mathf.Min(minItemCount, maxItemCount));
        int maximum = Mathf.Max(minimum, Mathf.Max(minItemCount, maxItemCount));
        return Random.Range(minimum, maximum + 1);
    }
}
