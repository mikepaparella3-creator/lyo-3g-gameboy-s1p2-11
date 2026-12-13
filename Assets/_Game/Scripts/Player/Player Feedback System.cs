using UnityEngine;
using UnityEngine.UI;

public class PlayerFeedbackSystem : MonoBehaviour
{
    [SerializeField] PlayerHealthSystem _health;
    [SerializeField] Image _flash;
    [SerializeField] AudioSource _audio;
    [SerializeField] AudioClip _hitSound;

    float _flashAlpha;

    public void BindInterface(Image flash)
    {
        _flash = flash;
    }

    public void PlayHit()
    {
        _flashAlpha = 0.5f;

        if (_audio != null && _hitSound != null)
        {
            _audio.PlayOneShot(_hitSound);
        }
    }

    void Update()
    {
        if (_flash == null)
        {
            return;
        }

        if (_flashAlpha > 0f)
        {
            _flashAlpha = Mathf.Max(0f, _flashAlpha - 2f * Time.deltaTime);
        }

        float missingHealth = 0f;
        if (_health != null && _health.MaxHealth > 0)
        {
            missingHealth = 1f - (float)_health.Health / _health.MaxHealth;
        }

        float healthAlpha = missingHealth * missingHealth * 0.35f;

        Color color = _flash.color;
        color.a = Mathf.Max(_flashAlpha, healthAlpha);
        _flash.color = color;
    }
}
