using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bootstrap()
    {
        if (SceneManager.GetActiveScene().name != LevelManager.MainMenuSceneName)
            return;

        if (FindFirstObjectByType<MainMenuUI>() == null)
            new GameObject("MainMenuUI").AddComponent<MainMenuUI>();
    }

    void Awake()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        EnsureBackgroundCamera();
        RuntimeUIFactory.EnsureEventSystem();
        BuildInterface();
    }

    void EnsureBackgroundCamera()
    {
        if (Camera.main != null)
            return;

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color32(13, 16, 22, 255);
    }

    void BuildInterface()
    {
        Canvas canvas = RuntimeUIFactory.CreateCanvas("MainMenuCanvas");

        GameObject background = RuntimeUIFactory.CreatePanel(
            "Background",
            canvas.transform,
            new Color32(13, 16, 22, 255),
            Vector2.zero,
            true);

        GameObject card = RuntimeUIFactory.CreatePanel(
            "MenuCard",
            background.transform,
            new Color32(31, 35, 43, 250),
            new Vector2(760f, 520f),
            false);

        RuntimeUIFactory.CreateText(
            "Title",
            card.transform,
            "DUNGEON",
            72,
            FontStyle.Bold,
            new Vector2(680f, 100f),
            new Vector2(0f, 145f),
            new Color32(238, 190, 83, 255));

        RuntimeUIFactory.CreateText(
            "Subtitle",
            card.transform,
            "Explorez un nouveau donjon a chaque partie",
            27,
            FontStyle.Normal,
            new Vector2(650f, 70f),
            new Vector2(0f, 70f),
            new Color32(225, 225, 225, 255));

        Button playButton = RuntimeUIFactory.CreateButton(
            "PlayButton",
            card.transform,
            "JOUER",
            new Vector2(400f, 72f),
            new Vector2(0f, -45f),
            out _);
        playButton.onClick.AddListener(LevelManager.PlayNewLevel);

        Button quitButton = RuntimeUIFactory.CreateButton(
            "QuitButton",
            card.transform,
            "QUITTER",
            new Vector2(400f, 64f),
            new Vector2(0f, -135f),
            out _);
        quitButton.onClick.AddListener(LevelManager.QuitGame);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(playButton.gameObject);
    }
}
