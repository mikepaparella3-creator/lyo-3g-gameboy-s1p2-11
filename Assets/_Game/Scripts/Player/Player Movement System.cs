using UnityEngine;

public class PlayerMovementSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Transform _target;
    [SerializeField] Transform _cameraTransform;
    [SerializeField] PlayerDashSystem _dash;

    [Header("Movement")]
    [SerializeField, Min(0f)] float _speed = 3f;
    [SerializeField, Range(0f, 1f)] float _inputDeadZone = 0.1f;

    Rigidbody _body;
    Vector2 _moveInput;
    Vector3 _forcedMoveDirection;
    float _forcedMoveSpeed;
    float _speedMultiplier = 1f;
    bool _forcedMoveActive;
    bool _rotationEnabled = true;

    public float Speed
    {
        get => _speed;
        set => _speed = Mathf.Max(0f, value);
    }

    public float SpeedMultiplier
    {
        get => _speedMultiplier;
        set => _speedMultiplier = Mathf.Max(0f, value);
    }

    public float MoveAmount => _moveInput.magnitude;
    public bool HasMoveInput => _moveInput.sqrMagnitude > 0f;
    public bool IsForcedMoving => _forcedMoveActive;

    void Awake()
    {
        if (_target == null)
            _target = transform.root;

        _body = _target.GetComponent<Rigidbody>();
        _dash ??= transform.root.GetComponentInChildren<PlayerDashSystem>(true);

        if (_cameraTransform == null && Camera.main != null)
            _cameraTransform = Camera.main.transform;
    }

    public void Move(Vector2 input)
    {
        if (!isActiveAndEnabled)
            return;

        _moveInput = input.sqrMagnitude >= _inputDeadZone * _inputDeadZone
            ? Vector2.ClampMagnitude(input, 1f)
            : Vector2.zero;
    }

    void FixedUpdate()
    {
        if (_target == null || _body == null)
            return;

        if (_rotationEnabled)
            FaceAwayFromCamera();
        else
            _body.angularVelocity = Vector3.zero;

        if (_dash != null && _dash.IsDashing)
            return;

        if (_forcedMoveActive)
        {
            ApplyPlanarVelocity(_forcedMoveDirection * _forcedMoveSpeed);
            return;
        }

        Vector3 direction = GetWorldMoveDirection();

        if (direction.sqrMagnitude < 0.001f)
        {
            StopMovement();
            return;
        }

        ApplyPlanarVelocity(direction * (_speed * _speedMultiplier * MoveAmount));
    }

    public void StartForwardLunge(Vector3 direction, float speed)
    {
        Vector3 planarDirection = Vector3.ProjectOnPlane(direction, Vector3.up);
        if (planarDirection.sqrMagnitude < 0.001f || speed <= 0f)
            return;

        _forcedMoveDirection = planarDirection.normalized;
        _forcedMoveSpeed = speed;
        _forcedMoveActive = true;
        _moveInput = Vector2.zero;
    }

    public void CancelForcedMovement()
    {
        _forcedMoveDirection = Vector3.zero;
        _forcedMoveSpeed = 0f;
        _forcedMoveActive = false;
    }

    public void SetRotationEnabled(bool enabled)
    {
        _rotationEnabled = enabled;

        if (!enabled && _body != null)
            _body.angularVelocity = Vector3.zero;
    }

    void FaceAwayFromCamera()
    {
        Vector3 cameraForward = GetCameraForward();
        _body.MoveRotation(Quaternion.LookRotation(cameraForward, Vector3.up));
        _body.angularVelocity = Vector3.zero;
    }

    public Vector3 GetWorldMoveDirection()
    {
        if (!HasMoveInput)
            return Vector3.zero;

        if (_cameraTransform == null && Camera.main != null)
            _cameraTransform = Camera.main.transform;

        Vector3 forward = GetCameraForward();
        Vector3 right = Vector3.Cross(Vector3.up, forward);
        Vector3 direction = forward * _moveInput.y + right * _moveInput.x;

        return direction.sqrMagnitude > 0.001f ? direction.normalized : Vector3.zero;
    }

    Vector3 GetCameraForward()
    {
        if (_cameraTransform == null && Camera.main != null)
            _cameraTransform = Camera.main.transform;

        Vector3 forward = _cameraTransform != null
            ? Vector3.ProjectOnPlane(_cameraTransform.forward, Vector3.up)
            : Vector3.forward;

        if (forward.sqrMagnitude < 0.001f)
            forward = _target != null
                ? Vector3.ProjectOnPlane(_target.forward, Vector3.up)
                : Vector3.forward;

        return forward.sqrMagnitude > 0.001f ? forward.normalized : Vector3.forward;
    }

    void OnDisable()
    {
        _moveInput = Vector2.zero;
        _rotationEnabled = true;
        CancelForcedMovement();
        StopMovement();
    }

    void ApplyPlanarVelocity(Vector3 planarVelocity)
    {
        if (_body == null)
            return;

        Vector3 velocity = _body.linearVelocity;
        velocity.x = planarVelocity.x;
        velocity.z = planarVelocity.z;
        _body.linearVelocity = velocity;
    }

    void StopMovement()
    {
        if (_body == null)
            return;

        Vector3 velocity = _body.linearVelocity;

        velocity.x = 0f;
        velocity.z = 0f;

        _body.linearVelocity = velocity;
        _body.angularVelocity = Vector3.zero;
    }
}

