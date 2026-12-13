using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class GameplayHUD : MonoBehaviour
{
    static readonly FieldInfo EquipmentTextField = typeof(PlayerEquipmentSystem)
        .GetField("_equipmentText", BindingFlags.Instance | BindingFlags.NonPublic);
    static readonly MethodInfo RefreshEquipmentHudMethod = typeof(PlayerEquipmentSystem)
        .GetMethod("RefreshHud", BindingFlags.Instance | BindingFlags.NonPublic);

    Slider _healthBar;
    Text _healthText;
    Text _objectiveText;
    Text _equipmentText;
    Image _hitFlash;
    UIStamina _staminaBar;
    UiDashBar _dashBar;
    UIInteract _interactionPrompt;
    PlayerBrain _boundPlayer;

    void Awake()
    {
        ResolveInterface();

        if (GetComponent<GameFlowUI>() == null)
            gameObject.AddComponent<GameFlowUI>();
    }

    void OnEnable()
    {
        PlayerTargetRegistry.PlayerChanged += BindPlayer;
        BindPlayer(PlayerTargetRegistry.CurrentPlayer);
    }

    void OnDisable()
    {
        PlayerTargetRegistry.PlayerChanged -= BindPlayer;
    }

    void ResolveInterface()
    {
        _healthBar = FindNamedComponent<Slider>("HealthBarPlayer");
        _healthText = FindNamedComponent<Text>("HealthText");
        _objectiveText = FindNamedComponent<Text>("Objectif");
        _equipmentText = FindNamedComponent<Text>("EquipmentHUD");
        _hitFlash = FindNamedComponent<Image>("HitFlash");
        _staminaBar = GetComponentInChildren<UIStamina>(true);
        _dashBar = GetComponentInChildren<UiDashBar>(true);
        _interactionPrompt = GetComponentInChildren<UIInteract>(true);

        if (_equipmentText != null)
        {
            _equipmentText.supportRichText = true;
            _equipmentText.fontSize = Mathf.Max(_equipmentText.fontSize, 22);

            Outline outline = _equipmentText.GetComponent<Outline>();
            if (outline == null)
                outline = _equipmentText.gameObject.AddComponent<Outline>();

            outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            outline.useGraphicAlpha = false;
        }
    }

    void BindPlayer(PlayerBrain player)
    {
        if (player == null)
        {
            _boundPlayer = null;
            _staminaBar?.Bind(null);
            _dashBar?.Bind(null);
            _interactionPrompt?.Bind(null);
            return;
        }

        if (_boundPlayer == player)
            return;

        _boundPlayer = player;
        Transform playerRoot = player.transform.root;
        PlayerHealthSystem health = playerRoot.GetComponentInChildren<PlayerHealthSystem>(true);
        PlayerEquipmentSystem equipment = playerRoot.GetComponentInChildren<PlayerEquipmentSystem>(true);
        PlayerFeedbackSystem feedback = playerRoot.GetComponentInChildren<PlayerFeedbackSystem>(true);

        if (health != null)
        {
            health.Configure(_healthBar, _healthText, _objectiveText, health.MaxHealth);
            health.Initialize();
        }

        if (equipment != null)
        {
            EquipmentTextField?.SetValue(equipment, _equipmentText);
            RefreshEquipmentHudMethod?.Invoke(equipment, null);
        }

        feedback?.BindInterface(_hitFlash);
        _staminaBar?.Bind(playerRoot.GetComponentInChildren<PlayerSprintSystem>(true));
        _dashBar?.Bind(playerRoot.GetComponentInChildren<PlayerDashSystem>(true));
        _interactionPrompt?.Bind(playerRoot.GetComponentInChildren<InteractionSystem>(true));
    }

    T FindNamedComponent<T>(string objectName) where T : Component
    {
        foreach (T component in GetComponentsInChildren<T>(true))
        {
            if (component.gameObject.name == objectName)
                return component;
        }

        return null;
    }
}
