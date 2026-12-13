using UnityEngine;

public class PlayerSprintSystem : MonoBehaviour
{
    [SerializeField] float _speedMax = 5f;
    [SerializeField] float _speedInit = 3f;
    [SerializeField] float _staminaMax = 100f;
    [SerializeField] PlayerMovementSystem _entitySpeed;

    public float _stamina;
    public bool IsSprinting { get; private set; }

    void Start()
    {
        _stamina = _staminaMax;

        if (_entitySpeed != null)
            _entitySpeed.Speed = _speedInit;

    }


    public void Sprint()
    {
        if (_entitySpeed == null)
        {
            IsSprinting = false;
            return;
        }

        if (_stamina <= 0f)
        {
            _stamina = 0f;
            StopSprint();
            return;
        }

        IsSprinting = true;
        _stamina = Mathf.Max(0f,_stamina - 30f * Time.deltaTime);
        _entitySpeed.Speed = Mathf.MoveTowards(_entitySpeed.Speed, _speedMax, 10f * Time.deltaTime);

    }


    public void StopSprint()
    {
        IsSprinting = false;
        _stamina = Mathf.Min(_staminaMax,_stamina + 30f * Time.deltaTime);
        MoveSpeedTowardsInitial();
    }

    void MoveSpeedTowardsInitial()
    {
        if (_entitySpeed != null)
        {
            _entitySpeed.Speed = Mathf.MoveTowards(_entitySpeed.Speed,_speedInit,10f * Time.deltaTime);
        }
    }

    void OnDisable()
    {
        IsSprinting = false;

        if (_entitySpeed != null)
            _entitySpeed.Speed = _speedInit;

    }
}
