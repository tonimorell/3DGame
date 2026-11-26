using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Game Over screen: shows the final score, the stored best score and
/// a "New Record!" message when the record was beaten. Offers Retry
/// (back to the last played level) and Menu buttons.
/// </summary>
public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text bestScoreText;
    [SerializeField] private GameObject newRecordText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button menuButton;

    private void Start()
    {
        titleText.text = GameManager.LastGameWasVictory ? "YOU WIN!" : "GAME OVER";
        scoreText.text = $"Score: {GameManager.LastScore}";
        bestScoreText.text = $"Best: {HighScore.Get()}";
        newRecordText.SetActive(GameManager.IsNewRecord);

        retryButton.onClick.AddListener(() => GameManager.Instance.RetryLastLevel());
        menuButton.onClick.AddListener(() => GameManager.Instance.ReturnToMenu());
    }
}
