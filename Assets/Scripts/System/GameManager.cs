using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Unique game manager (Singleton pattern, persists across scenes).
/// Owns score, lives and the full game flow:
/// menu -> level -> game over -> retry -> menu.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game rules")]
    [SerializeField] private int startingLives = 3;

    private int score;
    private int lives;
    private int coinsRemaining;
    private string lastPlayedLevel = GameConstants.Level1Scene;

    public int Score => score;
    public int Lives => lives;

    /// <summary>Score of the last finished game, read by the Game Over screen.</summary>
    public static int LastScore { get; private set; }

    /// <summary>True if the last game ended by completing the final level.</summary>
    public static bool LastGameWasVictory { get; private set; }

    /// <summary>True if the last game beat the stored high score.</summary>
    public static bool IsNewRecord { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Safety: never stay frozen if we left a level while paused.
        Time.timeScale = 1f;

        if (scene.name.StartsWith("Level"))
        {
            coinsRemaining = FindObjectsByType<Coin>(FindObjectsSortMode.None).Length;
        }
    }

    /// <summary>Adds points and checks whether the level is complete.</summary>
    public void AddScore(int points)
    {
        score += points;
        coinsRemaining--;

        if (coinsRemaining <= 0)
        {
            CompleteLevel();
        }
    }

    /// <summary>Reloads the active scene (used by the KillZone flow).</summary>
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>Called when the player dies (KillZone or enemy).</summary>
    public void LoseLife()
    {
        lives--;

        if (lives > 0)
        {
            RestartLevel();
        }
        else
        {
            EndGame(false);
        }
    }

    /// <summary>Starts a new game at the given level.</summary>
    public void StartGame(string levelName)
    {
        score = 0;
        lives = startingLives;
        lastPlayedLevel = levelName;
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelName);
    }

    /// <summary>Restarts the level where the last game ended.</summary>
    public void RetryLastLevel()
    {
        StartGame(lastPlayedLevel);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(GameConstants.MenuScene);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif
    }

    private void CompleteLevel()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == GameConstants.Level1Scene)
        {
            UnlockLevel2();
            lastPlayedLevel = GameConstants.Level2Scene;
            SceneManager.LoadScene(GameConstants.Level2Scene);
        }
        else
        {
            EndGame(true);
        }
    }

    private void EndGame(bool victory)
    {
        LastScore = score;
        LastGameWasVictory = victory;
        IsNewRecord = HighScore.TrySet(score);
        SceneManager.LoadScene(GameConstants.GameOverScene);
    }

    private static void UnlockLevel2()
    {
        PlayerPrefs.SetInt(GameConstants.Level2UnlockedKey, 1);
        PlayerPrefs.Save();
    }
}
