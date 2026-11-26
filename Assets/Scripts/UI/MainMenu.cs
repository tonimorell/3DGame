using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Main menu logic: Play, Level 2 (locked until Level 1 is completed),
/// Settings placeholder with a volume slider, and Quit.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button level2Button;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider volumeSlider;

    private void Start()
    {
        playButton.onClick.AddListener(() => GameManager.Instance.StartGame(GameConstants.Level1Scene));
        level2Button.onClick.AddListener(() => GameManager.Instance.StartGame(GameConstants.Level2Scene));
        settingsButton.onClick.AddListener(ToggleSettingsPanel);
        closeButton.onClick.AddListener(ToggleSettingsPanel);
        quitButton.onClick.AddListener(() => GameManager.Instance.QuitGame());

        level2Button.interactable =
            PlayerPrefs.GetInt(GameConstants.Level2UnlockedKey, 0) == 1;

        volumeSlider.value = AudioListener.volume;
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

        settingsPanel.SetActive(false);
    }

    private void ToggleSettingsPanel()
    {
        settingsPanel.SetActive(!settingsPanel.activeSelf);
    }

    private static void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
    }
}
