using UnityEngine;

public class EnemyAnimationSystem : MonoBehaviour
{
    [SerializeField] Animator _animator;
    [SerializeField] string _combatParameter = "InCombat";
    [SerializeField] string _movingParameter = "IsMoving";
    [SerializeField] string _attackParameter = "Attack";
    [SerializeField] string _hitParameter = "Hit";
    [SerializeField] string _deathParameter = "Death";
    public void SetCombat(bool inCombat)
    {
        SetBool(_combatParameter, inCombat);
    }

    public void SetMoving(bool moving)
    {
        SetBool(_movingParameter, moving);
    }

    public void PlayAttack()
    {
        SetTrigger(_attackParameter);
    }

    public void PlayHit()
    {
        SetTrigger(_hitParameter);
    }

    public void PlayDeath()
    {
        SetMoving(false);
        SetCombat(false);
        ResetTrigger(_attackParameter);
        ResetTrigger(_hitParameter);
        SetTrigger(_deathParameter);
    }

    void Awake()
    {
        _animator ??= GetComponentInChildren<Animator>(true);
    }

    void OnDisable()
    {
        SetMoving(false);
        SetCombat(false);
    }

    void SetBool(string parameterName, bool value)
    {
        if (_animator != null && HasParameter(parameterName, AnimatorControllerParameterType.Bool))
        {
            _animator.SetBool(parameterName, value);
        }
    }

    void SetTrigger(string parameterName)
    {
        if (_animator != null && HasParameter(parameterName, AnimatorControllerParameterType.Trigger))
        {
            _animator.SetTrigger(parameterName);
        }
    }

    void ResetTrigger(string parameterName)
    {
        if (_animator != null && HasParameter(parameterName, AnimatorControllerParameterType.Trigger))
        {
            _animator.ResetTrigger(parameterName);
        }
    }

    bool HasParameter(string parameterName, AnimatorControllerParameterType type)
    {
        if (_animator == null || string.IsNullOrWhiteSpace(parameterName))
        {
            return false;
        }

        foreach (AnimatorControllerParameter parameter in _animator.parameters)
        {
            if (parameter.name == parameterName && parameter.type == type)
            {
                return true;
            }
        }

        return false;
    }
}
