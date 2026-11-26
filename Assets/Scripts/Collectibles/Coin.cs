using UnityEngine;

/// <summary>
/// Collectible coin. When the player enters the trigger it adds points
/// to the GameManager, logs the score and destroys itself.
/// </summary>
public class Coin : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(GameConstants.PlayerTag))
        {
            return;
        }

        GameManager.Instance.AddScore(coinValue);
        Debug.Log($"Coin collected! Score: {GameManager.Instance.Score}");
        Destroy(gameObject);
    }
}
