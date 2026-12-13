using UnityEngine;

public class PlayerAttackAnimationEventRelay : MonoBehaviour
{
    PlayerAttackSystem _attackSystem;

    public void Initialize(PlayerAttackSystem attackSystem)
    {
        _attackSystem = attackSystem;
    }

    public void HeavyAttackImpact(int impactIndex)
    {
        if (_attackSystem == null)
        {
            _attackSystem = transform.root.GetComponentInChildren<PlayerAttackSystem>(true);
        }

        _attackSystem?.RegisterHeavyImpact(impactIndex);
    }

    public void BowAttackRelease()
    {
        if (_attackSystem == null)
        {
            _attackSystem = transform.root.GetComponentInChildren<PlayerAttackSystem>(true);
        }

        _attackSystem?.RegisterRangedRelease();
    }
}
