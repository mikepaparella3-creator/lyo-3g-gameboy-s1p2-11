using UnityEngine;

public sealed class EnemyArrowDrop : MonoBehaviour
{
    [SerializeField] EnemyHealthSystem _healthSystem;
    [SerializeField] Projectile _arrowPrefab;
    [SerializeField, Range(0f, 1f)] float _dropChance = 0.6f;
    [SerializeField, Min(3)] int _minimumArrows = 3;
    [SerializeField, Min(3)] int _maximumArrows = 5;
    [SerializeField, Min(0.1f)] float _dropRadius = 0.65f;
    [SerializeField, Min(0f)] float _groundClearance = 0.18f;

    bool _dropHandled;

    void Awake()
    {
        if (_healthSystem == null)
        {
            _healthSystem = GetComponentInChildren<EnemyHealthSystem>(true);
        }
    }

    void OnValidate()
    {
        _minimumArrows = Mathf.Max(3, _minimumArrows);
        _maximumArrows = Mathf.Max(_minimumArrows, _maximumArrows);
    }

    void Update()
    {
        if (_dropHandled || _healthSystem == null || !_healthSystem.IsDead)
        {
            return;
        }

        _dropHandled = true;

        if (_arrowPrefab == null || Random.value > _dropChance)
        {
            return;
        }

        int arrowCount = Random.Range(_minimumArrows, _maximumArrows + 1);
        Vector3[] positions = new Vector3[arrowCount];

        for (int index = 0; index < arrowCount; index++)
        {
            float angle = (Mathf.PI * 2f * index / arrowCount) + Random.Range(-0.25f, 0.25f);
            float radius = Random.Range(_dropRadius * 0.55f, _dropRadius);
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
            positions[index] = FindGroundPosition(transform.position + offset);
        }

        for (int index = 0; index < positions.Length; index++)
        {
            SpawnArrow(positions[index]);
        }
    }

    Vector3 FindGroundPosition(Vector3 candidate)
    {
        Vector3 rayOrigin = candidate + Vector3.up * 2f;
        if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 5f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            return hit.point + Vector3.up * _groundClearance;
        }

        return candidate + Vector3.up * _groundClearance;
    }

    void SpawnArrow(Vector3 position)
    {
        Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        Projectile projectile = Instantiate(_arrowPrefab, position, rotation);
        projectile.enabled = false;

        GameObject arrowObject = projectile.gameObject;
        SphereCollider pickupCollider = arrowObject.GetComponent<SphereCollider>();
        if (pickupCollider == null)
        {
            pickupCollider = arrowObject.AddComponent<SphereCollider>();
        }

        pickupCollider.isTrigger = false;
        pickupCollider.radius = 0.35f;
        pickupCollider.center = Vector3.up * 0.12f;

        ArrowPickup pickup = arrowObject.GetComponent<ArrowPickup>();
        if (pickup == null)
        {
            pickup = arrowObject.AddComponent<ArrowPickup>();
        }

        pickup.Configure(1);
    }
}
