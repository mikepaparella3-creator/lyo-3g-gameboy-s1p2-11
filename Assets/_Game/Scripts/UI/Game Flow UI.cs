using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class GameFlowUI : MonoBehaviour
{
    enum ScreenState
    {
        Hidden,
        Loading,
        Victory,
        Defeat
    }

    GameObject _overlay;
    Text _title;
    Text _message;
    Button _primaryButton;
    Text _primaryButtonText;
    Button _menuButton;

    PlayerBrain _boundPlayer;
    PlayerHealthSystem _boundHealth;
    Coroutine _defeatRoutine;
    ScreenState _state;

    void Awake()
    {
        RuntimeUIFactory.EnsureEventSystem();
        BuildInterface();
    }

    void OnEnable()
    {
        LevelManager.LevelCompleted += ShowVictory;
        LevelManager.GenerationStarted += ShowLoading;
        LevelManager.GenerationFinished += HideLoading;
        PlayerTargetRegistry.PlayerChanged += BindPlayer;
        BindPlayer(PlayerTargetRegistry.CurrentPlayer);

        if (SceneManager.GetActiveScene().name == LevelManager.LevelSceneName)
            ShowLoading();
    }

    void OnDisable()
    {
        LevelManager.LevelCompleted -= ShowVictory;
        LevelManager.GenerationStarted -= ShowLoading;
        LevelManager.GenerationFinished -= HideLoading;
        PlayerTargetRegistry.PlayerChanged -= BindPlayer;
        BindPlayer(null);

        if (_defeatRoutine != null)
        {
            StopCoroutine(_defeatRoutine);
            _defeatRoutine = null;
        }

        Time.timeScale = 1f;
    }

    void BindPlayer(PlayerBrain player)
    {
        if (_boundHealth != null)
            _boundHealth.Died -= HandlePlayerDied;

        _boundPlayer = player;
        _boundHealth = player != null
            ? player.transform.root.GetComponentInChildren<PlayerHealthSystem>(true)
            : null;

        if (_boundHealth != null)
            _boundHealth.Died += HandlePlayerDied;
    }

    void HandlePlayerDied()
    {
        if (_state == ScreenState.Victory || _state == ScreenState.Defeat)
            return;

        if (_defeatRoutine != null)
            StopCoroutine(_defeatRoutine);

        _defeatRoutine = StartCoroutine(ShowDefeatAfterDelay());
    }

    IEnumerator ShowDefeatAfterDelay()
    {
        yield return new WaitForSecondsRealtime(0.9f);
        _defeatRoutine = null;
        ShowDefeat();
    }

    void ShowLoading()
    {
        if (_state == ScreenState.Victory || _state == ScreenState.Defeat)
            return;

        _state = ScreenState.Loading;
        _title.text = "GENERATION DU DONJON";
        _message.text = "Seed : " + LevelManager.EnsureSeed() + "\nPreparation du niveau...";
        _primaryButton.gameObject.SetActive(false);
        _menuButton.gameObject.SetActive(false);
        _overlay.SetActive(true);
        _overlay.transform.SetAsLastSibling();

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void HideLoading()
    {
        if (_state != ScreenState.Loading)
            return;

        _state = ScreenState.Hidden;
        _overlay.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void ShowVictory()
    {
        ShowEndScreen(
            ScreenState.Victory,
            "VICTOIRE",
            "Le niveau est termine.\nSeed terminee : " + LevelManager.seed,
            "NIVEAU SUIVANT",
            LevelManager.PlayNewLevel);
    }

    void ShowDefeat()
    {
        ShowEndScreen(
            ScreenState.Defeat,
            "DEFAITE",
            "Recommencez le meme donjon.\nSeed : " + LevelManager.seed,
            "RECOMMENCER",
            LevelManager.Replay);
    }

    void ShowEndScreen(ScreenState state, string title, string message, string primaryLabel,
        UnityEngine.Events.UnityAction primaryAction)
    {
        _state = state;
        _title.text = title;
        _message.text = message;
        _primaryButtonText.text = primaryLabel;

        _primaryButton.onClick.RemoveAllListeners();
        _primaryButton.onClick.AddListener(primaryAction);
        _menuButton.onClick.RemoveAllListeners();
        _menuButton.onClick.AddListener(LevelManager.LoadMainMenu);

        _primaryButton.gameObject.SetActive(true);
        _menuButton.gameObject.SetActive(true);
        _overlay.SetActive(true);
        _overlay.transform.SetAsLastSibling();

        _boundPlayer?.SetGameplayLocked(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(_primaryButton.gameObject);
    }

    void BuildInterface()
    {
        _overlay = RuntimeUIFactory.CreatePanel(
            "GameFlowOverlay",
            transform,
            new Color32(8, 10, 14, 225),
            Vector2.zero,
            true);

        GameObject card = RuntimeUIFactory.CreatePanel(
            "EndGameCard",
            _overlay.transform,
            new Color32(31, 35, 43, 250),
            new Vector2(760f, 460f),
            false);

        _title = RuntimeUIFactory.CreateText(
            "Title",
            card.transform,
            "",
            58,
            FontStyle.Bold,
            new Vector2(680f, 90f),
            new Vector2(0f, 125f),
            new Color32(238, 190, 83, 255));

        _message = RuntimeUIFactory.CreateText(
            "Message",
            card.transform,
            "",
            27,
            FontStyle.Normal,
            new Vector2(660f, 110f),
            new Vector2(0f, 25f),
            new Color32(235, 235, 235, 255));

        _primaryButton = RuntimeUIFactory.CreateButton(
            "PrimaryButton",
            card.transform,
            "CONTINUER",
            new Vector2(400f, 68f),
            new Vector2(0f, -105f),
            out _primaryButtonText);

        _menuButton = RuntimeUIFactory.CreateButton(
            "MenuButton",
            card.transform,
            "MENU PRINCIPAL",
            new Vector2(400f, 62f),
            new Vector2(0f, -185f),
            out _);

        _overlay.SetActive(false);
        _state = ScreenState.Hidden;
    }
}

public static class RuntimeUIFactory
{
    static Font _font;

    public static Font Font
    {
        get
        {
            if (_font == null)
                _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            return _font;
        }
    }

    public static void EnsureEventSystem()
    {
        if (EventSystem.current != null)
            return;

        GameObject eventSystemObject = new GameObject("EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
        InputSystemUIInputModule inputModule = eventSystemObject.AddComponent<InputSystemUIInputModule>();
        inputModule.AssignDefaultActions();
    }

    public static Canvas CreateCanvas(string name)
    {
        GameObject canvasObject = new GameObject(name, typeof(RectTransform));
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    public static GameObject CreatePanel(string name, Transform parent, Color color, Vector2 size,
        bool stretch)
    {
        GameObject panel = CreateUIObject(name, parent);
        Image image = panel.AddComponent<Image>();
        image.color = color;

        RectTransform rect = panel.GetComponent<RectTransform>();
        if (stretch)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
        else
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
        }

        return panel;
    }

    public static Text CreateText(string name, Transform parent, string content, int fontSize,
        FontStyle style, Vector2 size, Vector2 position, Color color)
    {
        GameObject textObject = CreateUIObject(name, parent);
        Text text = textObject.AddComponent<Text>();
        text.font = Font;
        text.text = content;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        text.raycastTarget = false;

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return text;
    }

    public static Button CreateButton(string name, Transform parent, string label, Vector2 size,
        Vector2 position, out Text labelText)
    {
        GameObject buttonObject = CreateUIObject(name, parent);
        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color32(177, 116, 47, 255);

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.normalColor = new Color32(177, 116, 47, 255);
        colors.highlightedColor = new Color32(222, 157, 71, 255);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = new Color32(131, 81, 31, 255);
        button.colors = colors;

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        labelText = CreateText(
            "Label",
            buttonObject.transform,
            label,
            27,
            FontStyle.Bold,
            size,
            Vector2.zero,
            Color.white);

        RectTransform labelRect = labelText.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(12f, 4f);
        labelRect.offsetMax = new Vector2(-12f, -4f);
        return button;
    }

    static GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform));
        gameObject.layer = parent.gameObject.layer;
        gameObject.transform.SetParent(parent, false);
        return gameObject;
    }
}
