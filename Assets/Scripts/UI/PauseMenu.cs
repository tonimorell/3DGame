using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Pause menu toggled with Escape. Freezes the game with
/// Time.timeScale = 0 while active (UF4 extension).
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button menuButton;

    private bool isPaused;

    private void Start()
    {
        pausePanel.SetActive(false);
        resumeButton.onClick.AddListener(TogglePause);
        menuButton.onClick.AddListener(() => GameManager.Instance.ReturnToMenu());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    private void TogglePause()
    {
        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }
}
