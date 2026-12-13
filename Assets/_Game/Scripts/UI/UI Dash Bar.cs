using UnityEngine;
using UnityEngine.UI;


public class UiDashBar : MonoBehaviour
{
    [SerializeField] PlayerDashSystem _dash;
    [SerializeField] Slider _slider;
    void Reset()
    {
        _slider = GetComponent<Slider>();
        _dash = GameObject.FindFirstObjectByType<PlayerDashSystem>();
    }

    public void Bind(PlayerDashSystem dash)
    {
        _dash = dash;
        _slider ??= GetComponent<Slider>();
    }

    void Update()
    {
        if (_slider == null || _dash == null)
            return;

        _slider.value = 1f - (_dash._cooldownTimer / _dash._dashCooldown);
    }
}
