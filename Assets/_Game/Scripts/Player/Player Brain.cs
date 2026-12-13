using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerBrain : MonoBehaviour ,IDamageable
{
    public PlayerInput _playerInput;
    public PlayerMovementSystem _entityMove;
    public PlayerSprintSystem _entitySprint;
    public PlayerDashSystem _entityDash;
    public InteractionSystem _entityInteract;
    public PlayerAnimationSystem _entityAnimation;
    public PlayerAttackSystem _entityAttack;
    public PlayerHealthSystem _entityHealth;
    public PlayerFeedbackSystem _entityFeedback;
    //public PauseMenu _entityPause;
    //public GameOver _GameOver;

    [SerializeField] InputActionReference _moveInput;
    [SerializeField] InputActionReference _sprintInput;
    [SerializeField] InputActionReference _dashInput;
    [SerializeField] InputActionReference _interactInput;
    [SerializeField] InputActionReference _attackInput;
    [SerializeField] InputActionReference _heavyAttackInput;
    [SerializeField] InputActionReference _pauseInput;

    InputAction _moveAction;
    InputAction _sprintAction;
    InputAction _dashAction;
    InputAction _interactAction;
    InputAction _attackAction;
    InputAction _heavyAttackAction;
    InputAction _pauseAction;

    bool _gameplayLocked;
    public bool IsDead => _entityHealth != null && _entityHealth.IsDead;
    public bool GameplayLocked => _gameplayLocked;

    void Awake()
    {
        Transform root = transform.root;
        _playerInput ??= GetComponent<PlayerInput>();
        _entityMove ??= root.GetComponentInChildren<PlayerMovementSystem>(true);
        _entitySprint ??= root.GetComponentInChildren<PlayerSprintSystem>(true);
        _entityDash ??= root.GetComponentInChildren<PlayerDashSystem>(true);
        _entityAnimation ??= root.GetComponentInChildren<PlayerAnimationSystem>(true);
        _entityAttack ??= root.GetComponentInChildren<PlayerAttackSystem>(true);
        _entityHealth ??= root.GetComponentInChildren<PlayerHealthSystem>(true);
        _entityHealth?.Initialize();
    }

    void OnEnable()
    {
        PlayerTargetRegistry.Register(this);
    }

    void OnDisable()
    {
        PlayerTargetRegistry.Unregister(this);
    }

    void Start()
    {
        ResolveActions();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (WasPressed(_pauseAction, _pauseInput))
        {
            //_entityPause?.TogglePause();
            return;
        }

        _entityAttack?.UpdateSystem();

        if (WasPressed(_interactAction, _interactInput))
        {
            _entityInteract?.Interact();
        }

        if (_gameplayLocked || IsDead)
        {
            _entityAnimation?.AnimatePlayer(Vector2.zero);
            _entitySprint?.StopSprint();
            _entityMove?.Move(Vector2.zero);
            _entityDash?.CancelDash();
            return;
        }

        Vector2 input = ReadMoveInput();

        bool isAttacking = _entityAttack != null && _entityAttack.IsAttacking;
        bool blocksManualMovement = _entityAttack != null && _entityAttack.BlocksManualMovement;
        bool isDashing = _entityDash != null && _entityDash.IsDashing;

        Vector2 movementInput = (blocksManualMovement || isDashing) ? Vector2.zero : input;

        _entityMove?.Move(movementInput);

        if (!isAttacking && WasPressed(_dashAction, _dashInput) && _entityDash != null)
        {
            Vector3 dashDirection = _entityMove != null
                ? _entityMove.GetWorldMoveDirection()
                : Vector3.zero;

            if (dashDirection.sqrMagnitude < 0.001f)
                dashDirection = transform.root.forward;

            _entityDash.Dash(dashDirection);
        }

        isDashing = _entityDash != null && _entityDash.IsDashing;

        bool sprintPressed = IsPressed(_sprintAction, _sprintInput);
        bool movingForward = movementInput.y > 0.1f && Mathf.Abs(movementInput.y) >= Mathf.Abs(movementInput.x);

        if (sprintPressed && movingForward && !isDashing && !isAttacking)
        {
            _entitySprint?.Sprint();
        }
        else
        {
            _entitySprint?.StopSprint();
        }

        bool isSprinting = _entitySprint != null && _entitySprint.IsSprinting && !isDashing;
        _entityAnimation?.AnimatePlayer(movementInput, isSprinting);

        bool attackPressed = WasPressed(_attackAction, _attackInput);

        bool heavyAttackPressed = WasPressed(_heavyAttackAction,_heavyAttackInput);
        _entityAttack?.TryStartAttack( isDashing,attackPressed,heavyAttackPressed);

        if (_entityAttack != null && _entityAttack.IsAttacking)
        {
            _entitySprint?.StopSprint();

            if (_entityAttack.BlocksManualMovement)
            {
                _entityMove?.Move(Vector2.zero);
                _entityAnimation?.AnimatePlayer(Vector2.zero);
            }
            else
            {
                _entityAnimation?.AnimatePlayer(movementInput);
            }
        }
    }

    public void TakeDamage(DamageInfo damage)
    {
        if (_entityAttack != null && _entityAttack.IsHeavyAttacking)
        {
            Debug.Log("[PLAYER] Dégâts ignorés pendant l'attaque lourde.");
            return;
        }

        _entityHealth?.TakeDamage(damage.Amount);
        _entityFeedback?.PlayHit();

        if (IsDead)
        {
            _entityAnimation?.TriggerDeath();
            //_GameOver.GameOverPanel();
            SetGameplayLocked(true);
        }
        else
        {
            _entityAnimation?.TriggerHit();
        }
    }

    public void TakeDamage(int damage, ElementType element = ElementType.None)
    {
        TakeDamage(new DamageInfo(damage, null, transform.position, element));
    }

    public void SetGameplayLocked(bool locked)
    {
        _gameplayLocked = locked;
        _entityMove?.SetRotationEnabled(!locked && !IsDead);

        if (locked)
        {
            _entitySprint?.StopSprint();
            _entityMove?.Move(Vector2.zero);
            _entityMove?.CancelForcedMovement();
            _entityDash?.CancelDash();
            _entityAnimation?.AnimatePlayer(Vector2.zero);
        }

    }

    public void FreezeInput()
    {
        SetGameplayLocked(true);
    }

    public void UnfreezeInput()
    {
        SetGameplayLocked(false);
    }

    void ResolveActions()
    {
        _moveAction = FindAction(_moveInput, "Move");
        _sprintAction = FindAction(_sprintInput, "Sprint");
        _dashAction = FindAction(_dashInput, "Dash");
        _interactAction = FindAction(_interactInput, "Interact");
        _attackAction = FindAction(_attackInput, "BasicAttack");
        _pauseAction = FindAction(_pauseInput, "Pause");
        _heavyAttackAction = FindAction(_heavyAttackInput, "HeavyAttack");
    }

    InputAction FindAction(InputActionReference reference, string fallbackName)
    {
        if (_playerInput != null && _playerInput.actions != null)
        {
            InputAction action = reference != null && reference.action != null
                ? _playerInput.actions.FindAction(reference.action.id)
                : null;

            if (action != null)
                return action;

            action = _playerInput.actions.FindAction(fallbackName, false);
            if (action != null)
                return action;
        }

        return reference != null ? reference.action : null;
    }

    Vector2 ReadMoveInput()
    {
        if (_moveAction != null)
        {
            return _moveAction.ReadValue<Vector2>();
        }

        return _moveInput != null && _moveInput.action != null ? _moveInput.action.ReadValue<Vector2>() : Vector2.zero;
    }

    static bool WasPressed(InputAction action, InputActionReference fallback)
    {
        if (action != null)
        {
            return action.WasPressedThisFrame();
        }

        return fallback != null && fallback.action != null && fallback.action.WasPressedThisFrame();
    }

    static bool IsPressed(InputAction action, InputActionReference fallback)
    {
        if (action != null)
        {
            return action.IsPressed();
        }

        return fallback != null && fallback.action != null && fallback.action.IsPressed();
    }
}

