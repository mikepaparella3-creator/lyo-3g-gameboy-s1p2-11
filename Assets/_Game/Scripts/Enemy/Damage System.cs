using UnityEngine;

public enum ElementType
{
    None,
    Fire,
    Ice,
    Electricity
}

public readonly struct DamageInfo
{
    public int Amount { get; }
    public GameObject Source { get; }
    public Vector3 HitPoint { get; }
    public ElementType Element { get; }

    public DamageInfo(int amount, GameObject source, Vector3 hitPoint, ElementType element)
    {
        Amount = Mathf.Max(0, amount);
        Source = source;
        HitPoint = hitPoint;
        Element = element;
    }
}

public interface IDamageable
{
    bool IsDead { get; }
    void TakeDamage(DamageInfo damage);
}

public static class DamageUtility
{
    public static bool TryApply(Collider collider, DamageInfo damage)
    {
        if (collider == null)
        {
            return false;
        }

        if (TryFindDamageable(collider.GetComponentsInParent<MonoBehaviour>(true), out IDamageable damageable))
        {
            damageable.TakeDamage(damage);
            return true;
        }

        Transform root = collider.transform.root;
        if (root != null && TryFindDamageable(root.GetComponentsInChildren<MonoBehaviour>(true), out damageable))
        {
            damageable.TakeDamage(damage);
            return true;
        }

        return false;
    }

    static bool TryFindDamageable(MonoBehaviour[] behaviours, out IDamageable damageable)
    {
        foreach (MonoBehaviour behaviour in behaviours)
        {
            if (behaviour is IDamageable candidate && !candidate.IsDead)
            {
                damageable = candidate;
                return true;
            }
        }

        damageable = null;
        return false;
    }
}
