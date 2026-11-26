using TMPro;
using UnityEngine;

/// <summary>
/// Updates the HUD (score and lives) reading from the GameManager.
/// </summary>
public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;

    private void Update()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        scoreText.text = $"Score: {GameManager.Instance.Score}";
        livesText.text = $"Lives: {GameManager.Instance.Lives}";
    }
}
