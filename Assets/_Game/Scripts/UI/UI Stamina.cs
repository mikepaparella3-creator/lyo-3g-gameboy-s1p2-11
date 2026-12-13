using System;
using UnityEngine;
using UnityEngine.UI;
public class UIStamina : MonoBehaviour
{
    [SerializeField] PlayerSprintSystem _sprint;
    [SerializeField] Slider _slider;

    void Reset()
    {
        _slider = GetComponent<Slider>();
        _sprint = GameObject.FindFirstObjectByType<PlayerSprintSystem>();
    }

    public void Bind(PlayerSprintSystem sprint)
    {
        _sprint = sprint;
        _slider ??= GetComponent<Slider>();
    }

    void Update()
    {
        if (_slider == null || _sprint == null)
            return;

        _slider.value = _sprint._stamina;
    }
}
