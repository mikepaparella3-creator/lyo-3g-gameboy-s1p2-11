
using UnityEngine;

public class PlayerAnimationSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Animator _anim;
    [SerializeField] PlayerDashSystem _dash;

    [Header("Animator Controllers")]
    [SerializeField] RuntimeAnimatorController _baseController;
    [SerializeField] AnimatorOverrideController _greatSwordController;
    [SerializeField] AnimatorOverrideController _bowController;

    [Header("Attack playback")]
    [SerializeField, Min(1f)] float _bowAttackAnimationSpeed = 6f;

    bool _isDead;
    bool _temporaryAttackSpeed;
    bool _attackAnimationStarted;
    float _attackSpeedStartTime;

    void Awake()
    {
        if (_anim == null)
            _anim = transform.root.GetComponentInChildren<Animator>(true);

        if (_anim == null)
            return;

        PlayerAttackAnimationEventRelay eventRelay =
            _anim.GetComponent<PlayerAttackAnimationEventRelay>();

        if (eventRelay == null)
            eventRelay = _anim.gameObject.AddComponent<PlayerAttackAnimationEventRelay>();

        eventRelay.Initialize(
            transform.root.GetComponentInChildren<PlayerAttackSystem>(true));
    }

    public bool IsAttackAnimationPlaying
    {
        get
        {
            if (_anim == null)
                return false;

            if (_anim.GetCurrentAnimatorStateInfo(0).IsTag("Attack"))
                return true;

            return _anim.IsInTransition(0) &&
                _anim.GetNextAnimatorStateInfo(0).IsTag("Attack");
        }
    }

    void Update()
    {
        if (!_temporaryAttackSpeed || _anim == null)
            return;

        bool animationPlaying = IsAttackAnimationPlaying;
        if (animationPlaying)
            _attackAnimationStarted = true;

        bool animationFinished = _attackAnimationStarted && !animationPlaying;
        bool animationDidNotStart = !_attackAnimationStarted &&
            Time.unscaledTime - _attackSpeedStartTime > 0.5f;

        if (animationFinished || animationDidNotStart)
            ResetAttackPlaybackSpeed();
    }

    public void AnimatePlayer(Vector2 input, bool isSprinting = false)
    {
        if (_anim == null)
            return;

        bool isDashing = _dash != null && _dash.IsDashing;

        if (isDashing)
            input = Vector2.zero;

        float moveX = input.x * 0.5f;
        float moveY = input.y * 0.5f;

        bool running = isSprinting && input.y > 0.1f && Mathf.Abs(input.y) >= Mathf.Abs(input.x);

        if (running)
        {
            moveY = input.y;
        }

        _anim.SetFloat("MoveX", moveX, 0.08f, Time.deltaTime);
        _anim.SetFloat("MoveY", moveY, 0.08f, Time.deltaTime);
    }


    public bool TriggerAttack(WeaponType weaponType, string customTrigger = null)
    {
        if (_isDead)
            return false;

        bool triggered = SetTriggerIfPresent(
            ResolveAttackTrigger(weaponType, customTrigger));

        if (triggered)
            BeginAttackPlayback(weaponType);

        return triggered;
    }

    void BeginAttackPlayback(WeaponType weaponType)
    {
        ResetAttackPlaybackSpeed();

        if (_anim == null || weaponType != WeaponType.Ranged)
            return;

        _anim.speed = Mathf.Max(1f, _bowAttackAnimationSpeed);
        _temporaryAttackSpeed = true;
        _attackAnimationStarted = false;
        _attackSpeedStartTime = Time.unscaledTime;
    }

    void ResetAttackPlaybackSpeed()
    {
        if (_anim != null)
            _anim.speed = 1f;

        _temporaryAttackSpeed = false;
        _attackAnimationStarted = false;
    }

    string ResolveAttackTrigger(
    WeaponType weaponType,
    string customTrigger)
    {
        if (weaponType == WeaponType.Melee &&
            (customTrigger == "HeavyAttack" ||
             customTrigger == "GreatSwordBigAttack"))
        {
            return "HeavyAttack";
        }

        return "Attack";
    }

    public void TriggerHit()
    {
        if (_isDead)
            return;

        SetTriggerIfPresent("Hit");
    }

    public void TriggerDeath()
    {
        if (_isDead)
            return;

        _isDead = true;
        ResetAttackPlaybackSpeed();
        ResetMovementAnimations();
        ResetTriggerIfPresent("Hit");
        SetBoolIfPresent("IsDead", true);
    }

    public void SetWeapon(bool greatSword, bool bow)
    {
        if (_anim == null)
        {
            Debug.LogError("PlayerAnimationSystem : Animator manquant !");
            return;
        }

        ResetAttackPlaybackSpeed();

        RuntimeAnimatorController newController;

        if (greatSword)
            newController = _greatSwordController;
        else if (bow)
            newController = _bowController;
        else
            newController = _baseController;

        if (newController == null)
        {
            Debug.LogError("Animator Controller non assigné !");
            return;
        }

        if (_anim.runtimeAnimatorController != newController)
        {
            _anim.runtimeAnimatorController = newController;
        }

        SetBoolIfPresent("IsDead", _isDead);

        Debug.Log("Controller actif : " +
                  _anim.runtimeAnimatorController.name);
    }

    void OnDisable()
    {
        ResetAttackPlaybackSpeed();
    }


    void ResetMovementAnimations()
    {
        if (_anim == null)
            return;

        _anim.SetFloat("MoveX", 0f);
        _anim.SetFloat("MoveY", 0f);
    }

    bool SetTriggerIfPresent(string parameterName)
    {
        if (_anim == null ||
            !HasParameter(parameterName, AnimatorControllerParameterType.Trigger))
            return false;

        _anim.SetTrigger(parameterName);
        return true;
    }

    bool SetBoolIfPresent(string parameterName, bool value)
    {
        if (_anim == null ||
            !HasParameter(parameterName, AnimatorControllerParameterType.Bool))
            return false;

        _anim.SetBool(parameterName, value);
        return true;
    }

    bool ResetTriggerIfPresent(string parameterName)
    {
        if (_anim == null ||
            !HasParameter(parameterName, AnimatorControllerParameterType.Trigger))
            return false;

        _anim.ResetTrigger(parameterName);
        return true;
    }

    bool HasParameter(string parameterName, AnimatorControllerParameterType type)
    {
        if (_anim == null)
            return false;

        foreach (AnimatorControllerParameter parameter in _anim.parameters)
        {
            if (parameter.name == parameterName && parameter.type == type)
                return true;
        }

        return false;
    }
}
