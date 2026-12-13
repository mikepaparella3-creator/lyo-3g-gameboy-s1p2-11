using UnityEngine;
public class Projectile : MonoBehaviour
{
    [SerializeField, Min(0.1f)] float _defaultSpeed = 12f;
    [SerializeField, Min(0.1f)] float _lifetime = 5f;
    [SerializeField, Min(0.01f)] float _collisionRadius = 0.12f;
    [SerializeField] LayerMask _collisionMask = ~0;
    [SerializeField] bool _alignWithDirection = true;
    [SerializeField, Tooltip("Rotation locale du modèle après son alignement avec la trajectoire.")]
    Vector3 _rotationOffset;

    Vector3 _direction;
    float _speed;
    float _remainingLifetime;
    int _damage;
    ElementType _element;
    GameObject _owner;
    bool _launched;
    readonly RaycastHit[] _hits = new RaycastHit[32];

    public void Launch(Vector3 direction, int damage, GameObject owner, ElementType element, float speed = 0f)
    {
        _direction = direction.sqrMagnitude > 0.001f ? direction.normalized : transform.forward;
        _damage = Mathf.Max(1, damage);
        _owner = owner;
        _element = element;
        _speed = speed > 0f ? speed : _defaultSpeed;
        _remainingLifetime = _lifetime;
        _launched = true;

        if (_alignWithDirection && _direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(_direction, Vector3.up) *
                Quaternion.Euler(_rotationOffset);
        }
    }

    void Update()
    {
        if (!_launched)
        {
            return;
        }

        float distance = _speed * Time.deltaTime;
        Vector3 origin = transform.position;

        int count = Physics.SphereCastNonAlloc(origin, _collisionRadius, _direction,
            _hits, distance, _collisionMask, QueryTriggerInteraction.Ignore);
        int closest = -1;
        float closestDistance = float.PositiveInfinity;
        for (int index = 0; index < count; index++)
        {
            RaycastHit candidate = _hits[index];
            if (!BelongsToOwner(candidate.collider) && candidate.distance < closestDistance)
            {
                closest = index;
                closestDistance = candidate.distance;
            }
        }

        if (closest >= 0)
        {
            RaycastHit hit = _hits[closest];
            transform.position = hit.point;
            DamageUtility.TryApply(hit.collider, new DamageInfo(_damage, _owner, hit.point, _element));
            Destroy(gameObject);
            return;
        }

        transform.position = origin + _direction * distance;
        _remainingLifetime -= Time.deltaTime;

        if (_remainingLifetime <= 0f)
        {
            Destroy(gameObject);
        }
    }

    bool BelongsToOwner(Collider collider)
    {
        if (_owner == null || collider == null)
        {
            return false;
        }

        return collider.transform.root == _owner.transform.root;
    }
}
