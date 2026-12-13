using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelManager
{
    public const string LevelSceneName = "Level";
    public const string MainMenuSceneName = "MainMenu";

    public static int seed;
    static bool _hasSeed;

    public static bool IsGenerating { get; private set; }

    public static event Action LevelCompleted;
    public static event Action GenerationStarted;
    public static event Action GenerationFinished;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        seed = 0;
        _hasSeed = false;
        IsGenerating = false;
        LevelCompleted = null;
        GenerationStarted = null;
        GenerationFinished = null;
        Time.timeScale = 1f;
    }

    public static int EnsureSeed()
    {
        if (!_hasSeed)
        {
            seed = CreateSeed();
            _hasSeed = true;
        }

        return seed;
    }

    public static void Replay()
    {
        EnsureSeed();
        LoadScene(LevelSceneName);
    }

    public static void PlayNewLevel()
    {
        seed = CreateSeed();
        _hasSeed = true;
        Replay();
    }

    public static void PlayCustomLevel(int customSeed)
    {
        seed = customSeed;
        _hasSeed = true;
        Replay();
    }

    public static void CompleteLevel()
    {
        if (LevelCompleted == null)
        {
            PlayNewLevel();
            return;
        }

        LevelCompleted.Invoke();
    }

    public static void BeginGeneration()
    {
        IsGenerating = true;
        GenerationStarted?.Invoke();
    }

    public static void FinishGeneration()
    {
        IsGenerating = false;
        GenerationFinished?.Invoke();
    }

    public static void LoadMainMenu()
    {
        LoadScene(MainMenuSceneName);
    }

    public static void QuitGame()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    static int CreateSeed()
    {
        return Guid.NewGuid().GetHashCode();
    }

    static void LoadScene(string sceneName)
    {
        IsGenerating = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
