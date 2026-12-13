using UnityEngine;

public class PlayerDashSystem : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] Transform _target;

    [Header("Dash")]
    [SerializeField] float _dashDistance = 5f;
    public float _dashDuration = 0.15f;
    public float _dashCooldown = 3f;

    Rigidbody _body;
    Vector3 _dashDirection;

    public float _dashTimer;
    public float _cooldownTimer;

    bool _isDashing;

    public bool IsDashing => _isDashing;

    void Awake()
    {
        if (_target == null)
            _target = transform.root;

        _body = _target.GetComponent<Rigidbody>();
    }

    public void Dash(Vector3 direction)
    {
        direction.y = 0f;

        if (!isActiveAndEnabled ||
            _body == null ||
            _isDashing ||
            _cooldownTimer > 0f ||
            direction.sqrMagnitude < 0.001f)
        {
            return;
        }

        _dashDirection = direction.normalized;
        _dashTimer = _dashDuration;
        _isDashing = true;
    }

    void Update()
    {
        if (_cooldownTimer > 0f)
        {
            _cooldownTimer = Mathf.Max(
                0f,
                _cooldownTimer - Time.deltaTime
            );
        }
    }

    void FixedUpdate()
    {
        if (!_isDashing || _body == null || _body.isKinematic)
            return;

        float dashSpeed = _dashDistance /
            Mathf.Max(0.01f, _dashDuration);
        // The last physics step may be shorter than fixedDeltaTime.
        // Scale that step so a 5 m dash actually covers 5 m.
        dashSpeed *= Mathf.Clamp01(_dashTimer / Time.fixedDeltaTime);

        Vector3 velocity = _body.linearVelocity;

        velocity.x = _dashDirection.x * dashSpeed;
        velocity.z = _dashDirection.z * dashSpeed;

        _body.linearVelocity = velocity;
        _body.angularVelocity = Vector3.zero;

        _dashTimer -= Time.fixedDeltaTime;

        if (_dashTimer <= 0f)
        {
            _dashTimer = 0f;
            _isDashing = false;
            _cooldownTimer = _dashCooldown;
        }
    }

    public void CancelDash()
    {
        _isDashing = false;
        _dashTimer = 0f;

        if (_body == null || _body.isKinematic)
            return;

        Vector3 velocity = _body.linearVelocity;
        velocity.x = 0f;
        velocity.z = 0f;
        _body.linearVelocity = velocity;
        _body.angularVelocity = Vector3.zero;
    }

    void OnDisable()
    {
        CancelDash();
    }
}
